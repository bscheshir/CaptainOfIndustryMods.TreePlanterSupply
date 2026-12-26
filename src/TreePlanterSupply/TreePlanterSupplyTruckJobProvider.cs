using System;
using Mafi;
using Mafi.Collections;
using Mafi.Core;
using Mafi.Core.Buildings.Forestry;
using Mafi.Core.Buildings.Storages;
using Mafi.Core.Entities.Dynamic;
using Mafi.Core.Entities.Static;
using Mafi.Core.Products;
using Mafi.Core.Vehicles;
using Mafi.Core.Vehicles.Jobs;
using Mafi.Core.Vehicles.TreePlanters;
using Mafi.Core.Vehicles.Trucks;
using Mafi.Core.Vehicles.Trucks.JobProviders;
using Mafi.Serialization;

namespace TreePlanterSupplyMod;

public sealed class TreePlanterSupplyTruckJobProvider : TruckJobProviderBase
{
    private const int TRANSFER_RADIUS_TILES = 12;

    private static readonly Action<object, BlobWriter> s_serializeDataDelayedAction =
        (obj, writer) => ((TreePlanterSupplyTruckJobProvider)obj).SerializeData(writer);
    private static readonly Action<object, BlobReader> s_deserializeDataDelayedAction =
        (obj, reader) => ((TreePlanterSupplyTruckJobProvider)obj).DeserializeData(reader);
    [ThreadStatic]
    private static Set<IEntityAssignedAsOutput> s_storagesTmp;
    private TreePlanter m_planter;
    private VehicleQueueJobFactory m_queueJobFactory;

    public TreePlanterSupplyTruckJobProvider(TreePlanter planter, TruckJobProviderContext context, VehicleQueueJobFactory queueJobFactory)
        : base(context)
    {
        m_planter = planter;
        m_queueJobFactory = queueJobFactory;
    }

    public static bool IsTruckAvailableForSupply(Truck truck) => !truck.IsDestroyed && !truck.IsPaused;

    public override bool TryGetJobFor(Truck truck)
    {
        if (truck.HasJobs)
        {
            return false;
        }
        if (TryGetVehicleRefuelingJob(truck, out bool refuelResult))
        {
            return refuelResult;
        }
        ProductProto saplingsProto = m_planter.ProductProto;
        if (truck.IsNotEmpty)
        {
            if (saplingsProto != null && truck.Cargo.Product != saplingsProto)
            {
                return TryGetRidOfCargoAndUpdateCannotDeliverNotif(truck, false);
            }
            if (m_planter.IsEmpty && m_planter.CanLoad(truck.Cargo.Product) && isFirstQueuedLoadedTruck(truck) && isWithinTransferRadius(truck))
            {
                m_cargoTransfer(truck);
                m_cancelPlanterJobIfLoaded();
                return true;
            }
            if (m_planter is SupplyTreePlanter supplyPlanter && !Context.UnreachablesManager.HasUnreachableEntity(truck, m_planter))
            {
                if (!supplyPlanter.TruckQueue.IsEnabled)
                {
                    supplyPlanter.TruckQueue.Enable();
                }
                truck.EnqueueJob(m_queueJobFactory.CreateJobForVehicleOwnedQueue<Vehicle, Truck>(truck, supplyPlanter.TruckQueue, true, false), false);
                return true;
            }
            return false;
        }
        return saplingsProto != null && m_tryEnqueueSaplingPickup(truck, saplingsProto);
    }

    public bool TryTransferIfReady(Truck truck)
    {
        if (!IsTruckAvailableForSupply(truck))
        {
            m_cancelQueueJob(truck);
            return false;
        }
        if (truck.FuelTank.HasValue && truck.FuelTank.Value is FuelTank fuelTank && fuelTank.IsUnderReserve
            && truck.CurrentJob.HasValue && truck.CurrentJob.Value is VehicleQueueJob<Truck> queueJob && !queueJob.IsBeingCancelled)
        {
            if (truck.IsNotEmpty && m_planter.IsNotFull && m_planter.CanLoad(truck.Cargo.Product) && isWithinTransferRadius(truck))
            {
                m_cargoTransfer(truck);
                m_cancelPlanterJobIfLoaded();
            }
            queueJob.RequestCancel();
            return m_planter.IsNotEmpty;
        }
        if (m_planter.IsNotEmpty || truck.IsEmpty || !m_planter.CanLoad(truck.Cargo.Product)
            || !isFirstQueuedLoadedTruck(truck) || !isWithinTransferRadius(truck))
        {
            return false;
        }
        m_cargoTransfer(truck);
        m_cancelPlanterJobIfLoaded();
        return m_planter.IsNotEmpty;
    }

    private static void m_cancelQueueJob(Truck truck)
    {
        if (truck.CurrentJob.HasValue && truck.CurrentJob.Value is VehicleQueueJob<Truck> queueJob && !queueJob.IsBeingCancelled)
        {
            queueJob.RequestCancel();
        }
    }

    private void m_cancelPlanterJobIfLoaded()
    {
        if (m_planter.IsNotEmpty && m_planter.CurrentJob.HasValue && m_planter.CurrentJob.Value is VehicleJob currentJob && !currentJob.IsBeingCancelled)
        {
            currentJob.RequestCancel();
        }
    }

    private bool isWithinTransferRadius(Truck truck)
    {
        RelTile2f diff = truck.Position2f - m_planter.Position2f;
        Fix64 maxDist = TRANSFER_RADIUS_TILES.ToFix64();
        return diff.LengthSqr <= maxDist * maxDist;
    }

    private bool isFirstQueuedLoadedTruck(Truck candidate)
    {
        if (m_planter is not SupplyTreePlanter supplyPlanter || m_planter.ProductProto == null)
        {
            return true;
        }
        Option<Truck> first = supplyPlanter.TruckQueue.TryGetFirstTruckFor(m_planter.ProductProto);
        if (first.HasValue && IsTruckAvailableForSupply(first.Value))
        {
            return first.Value == candidate;
        }
        return IsTruckAvailableForSupply(candidate) && candidate.IsNotEmpty && candidate.Cargo.Product == m_planter.ProductProto;
    }

    private bool m_tryEnqueueSaplingPickup(Truck truck, ProductProto saplingsProto)
    {
        using (ThreadStaticUtils.BorrowTmp(ref s_storagesTmp, out Set<IEntityAssignedAsOutput> storages))
        {
            Set<IEntityAssignedAsOutput> preferred = null;
            bool forcePreferredEntity = false;
            if (m_planter.AssignedTo.HasValue && m_planter.AssignedTo.Value is ForestryTower forestryTower && forestryTower.AssignedOutputStorages.Count > 0)
            {
                preferred = storages;
                foreach (Storage storage in forestryTower.AssignedOutputStorages)
                {
                    if (storage.StoredProduct.ValueOrNull == saplingsProto)
                    {
                        preferred.Add(storage);
                    }
                }
                forcePreferredEntity = !forestryTower.AllowNonAssignedOutput;
            }
            Option<RegisteredOutputBuffer> outputOpt = VehicleBuffersRegistry.TryGetProductOutputForVehicle(
                truck, saplingsProto, null, preferred, true, forcePreferredEntity
            );
            if (!outputOpt.HasValue || truck.RemainingCapacity <= Quantity.Zero)
            {
                return false;
            }
            Context.PickUpJobFactory.EnqueueJob(truck, new ProductQuantity(saplingsProto, truck.RemainingCapacity), outputOpt.Value, Option.None);
            return true;
        }
    }

    private void m_cargoTransfer(Truck truck)
    {
        ProductQuantity cargo = truck.Cargo;
        ProductQuantity taken = truck.TakeCargo(new ProductQuantity(cargo.Product, cargo.Quantity.Min(m_planter.RemainingCapacity)));
        if (taken.Quantity > Quantity.Zero)
        {
            ProductQuantity excess = m_planter.LoadCargoReturnExcess(taken);
            if (excess.Quantity > Quantity.Zero)
            {
                truck.LoadCargoReturnExcess(excess);
            }
        }
        if (truck.IsEmpty)
        {
            m_cancelQueueJob(truck);
        }
    }

    public static void Serialize(TreePlanterSupplyTruckJobProvider value, BlobWriter writer)
    {
        if (writer.TryStartClassSerialization(value))
        {
            writer.EnqueueDataSerialization(value, s_serializeDataDelayedAction);
        }
    }

    public static TreePlanterSupplyTruckJobProvider Deserialize(BlobReader reader)
    {
        if (reader.TryStartClassDeserialization(out TreePlanterSupplyTruckJobProvider value, (Func<BlobReader, Type, TreePlanterSupplyTruckJobProvider>)null, (Func<BlobReader, string, TreePlanterSupplyTruckJobProvider>)null, false))
        {
            reader.EnqueueDataDeserialization(value, s_deserializeDataDelayedAction, null);
        }
        return value;
    }

    protected override void SerializeData(BlobWriter writer)
    {
        base.SerializeData(writer);
        TreePlanter.Serialize(m_planter, writer);
    }

    protected override void DeserializeData(BlobReader reader)
    {
        base.DeserializeData(reader);
        m_planter = TreePlanter.Deserialize(reader);
        reader.RegisterResolvedMember(this, "m_queueJobFactory", typeof(VehicleQueueJobFactory), true, null);
    }
}
