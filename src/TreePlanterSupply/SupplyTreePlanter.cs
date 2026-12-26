using System;
using Mafi;
using Mafi.Base;
using Mafi.Collections.ReadonlyCollections;
using Mafi.Core;
using Mafi.Core.Buildings.FuelStations;
using Mafi.Core.Entities;
using Mafi.Core.Entities.Dynamic;
using Mafi.Core.Maintenance;
using Mafi.Core.PathFinding;
using Mafi.Core.Products;
using Mafi.Core.Simulation;
using Mafi.Core.Terrain;
using Mafi.Core.Terrain.Designation;
using Mafi.Core.Terrain.Trees;
using Mafi.Core.Vehicles;
using Mafi.Core.Vehicles.Jobs;
using Mafi.Core.Vehicles.TreePlanters;
using Mafi.Core.Vehicles.Trucks;
using Mafi.Serialization;

namespace TreePlanterSupplyMod;

public class SupplyTreePlanter : TreePlanter, IEntityAssignedWithVehicles
{

    private static readonly Action<object, BlobWriter> s_serializeDataDelayedAction =
        (obj, writer) => ((SupplyTreePlanter)obj).SerializeData(writer);

    private static readonly Action<object, BlobReader> s_deserializeDataDelayedAction =
        (obj, reader) => ((SupplyTreePlanter)obj).DeserializeData(reader);

    private AssignedVehicles<Truck, TruckProto> m_trucks;
    private TreePlanterSupplyTruckJobProvider m_trucksJobProvider;

    public IIndexable<Vehicle> AllVehicles => m_trucks.AllUntyped;
    public TruckQueue TruckQueue { get; private set; }

    public SupplyTreePlanter(
        EntityId id,
        TreePlanterProto proto,
        EntityContext context,
        ISimLoopEvents simLoopEvents,
        TerrainManager terrainManager,
        IVehiclePathFindingManager pathFindingManager,
        IVehiclesManager vehiclesManager,
        IFuelStationsManager fuelStationsManager,
        IJobProvider<TreePlanter> jobProvider,
        IVehicleSurfaceProvider surfaceProvider,
        GetUnstuckJob.Factory getUnstuckJobFactory,
        IEntityMaintenanceProvidersFactory maintenanceProvidersFactory,
        ITreePlantingManager treePlantingManager,
        IProductsManager productsManager,
        UnreachableTerrainDesignationsManager unreachablesManager,
        TreePlanterSupplyTruckJobProviderFactory trucksJobProviderFactory
    ) : base(
        id,
        proto,
        context,
        simLoopEvents,
        terrainManager,
        pathFindingManager,
        vehiclesManager,
        fuelStationsManager,
        jobProvider,
        surfaceProvider,
        getUnstuckJobFactory,
        maintenanceProvidersFactory,
        treePlantingManager,
        productsManager,
        unreachablesManager
    )
    {
        m_trucks = new AssignedVehicles<Truck, TruckProto>(this);
        TruckQueue = new TruckQueue(this);
        TruckQueue.Enable();
        m_trucksJobProvider = trucksJobProviderFactory.CreateJobProvider(this);
        Log.Info($"TreePlanterSupply: SupplyTreePlanter created (id={id})");
    }

    public static bool IsTruckSupported(TruckProto truckProto)
    {
        return truckProto.Id != Ids.Vehicles.TruckAmphibious
            && truckProto.Id != Ids.Vehicles.TruckAmphibiousH
            && (truckProto.ProductType == null || truckProto.ProductType.Value.Matches(CountableProductProto.ProductType));
    }

    public bool TryTransferFromTruck(Truck truck)
    {
        return m_trucksJobProvider.TryTransferIfReady(truck);
    }

    public bool CanVehicleBeAssigned(DynamicEntityProto proto)
    {
        return proto is TruckProto truckProto && IsTruckSupported(truckProto);
    }

    public void AssignVehicle(Vehicle vehicle, bool allowReplace)
    {
        if (vehicle is Truck truck && CanVehicleBeAssigned(truck.Prototype) && m_trucks.AssignVehicle(truck, allowReplace))
        {
            truck.SetJobProvider(m_trucksJobProvider);
        }
    }

    public void UnassignVehicle(Vehicle vehicle, bool isBeingDestroyed)
    {
        if (vehicle is Truck truck && m_trucks.UnassignVehicle(truck, isBeingDestroyed))
        {
            truck.ResetJobProvider();
        }
    }

    public static void Serialize(SupplyTreePlanter value, BlobWriter writer)
    {
        if (writer.TryStartClassSerialization(value))
        {
            writer.EnqueueDataSerialization(value, s_serializeDataDelayedAction);
        }
    }

    public static new SupplyTreePlanter Deserialize(BlobReader reader)
    {
        if (reader.TryStartClassDeserialization(out SupplyTreePlanter value, (Func<BlobReader, Type, SupplyTreePlanter>)null, (Func<BlobReader, string, SupplyTreePlanter>)null, false))
        {
            reader.EnqueueDataDeserialization(value, s_deserializeDataDelayedAction, null);
        }
        return value;
    }

    protected override void SerializeData(BlobWriter writer)
    {
        base.SerializeData(writer);
        AssignedVehicles<Truck, TruckProto>.Serialize(m_trucks, writer);
        TruckQueue.Serialize(TruckQueue, writer);
        TreePlanterSupplyTruckJobProvider.Serialize(m_trucksJobProvider, writer);
    }

    protected override void DeserializeData(BlobReader reader)
    {
        base.DeserializeData(reader);
        m_trucks = AssignedVehicles<Truck, TruckProto>.Deserialize(reader);
        TruckQueue = TruckQueue.Deserialize(reader);
        m_trucksJobProvider = TreePlanterSupplyTruckJobProvider.Deserialize(reader);
    }

}
