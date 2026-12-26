using System;
using Mafi;
using Mafi.Core;
using Mafi.Core.Vehicles;
using Mafi.Core.Vehicles.Jobs;
using Mafi.Core.Vehicles.TreePlanters;
using Mafi.Core.Vehicles.Trucks;
using Mafi.Localization;
using Mafi.Serialization;

namespace TreePlanterSupplyMod;

public sealed class TreePlanterWaitForSaplingsJob : VehicleJob
{

    public sealed class Factory
    {

        private static readonly Action<object, BlobWriter> s_serializeDataDelayedAction =
            (obj, writer) => ((Factory)obj).SerializeData(writer);

        private static readonly Action<object, BlobReader> s_deserializeDataDelayedAction =
            (obj, reader) => ((Factory)obj).DeserializeData(reader);

        private VehicleJobId.Factory m_vehicleJobIdFactory;

        public Factory(VehicleJobId.Factory vehicleJobIdFactory)
        {
            m_vehicleJobIdFactory = vehicleJobIdFactory;
        }

        public void EnqueueJob(TreePlanter planter)
        {
            TreePlanterWaitForSaplingsJob job = new TreePlanterWaitForSaplingsJob(
                m_vehicleJobIdFactory.GetNextId(),
                this,
                planter
            );
            planter.EnqueueJob(job, false);
        }

        public static void Serialize(Factory value, BlobWriter writer)
        {
            if (writer.TryStartClassSerialization(value))
            {
                writer.EnqueueDataSerialization(value, s_serializeDataDelayedAction);
            }
        }

        public static Factory Deserialize(BlobReader reader)
        {
            if (reader.TryStartClassDeserialization(out Factory value, (Func<BlobReader, Type, Factory>)null, (Func<BlobReader, string, Factory>)null, false))
            {
                reader.EnqueueDataDeserialization(value, s_deserializeDataDelayedAction, null);
            }
            return value;
        }

        private void SerializeData(BlobWriter writer)
        {
        }

        private void DeserializeData(BlobReader reader)
        {
            reader.RegisterResolvedMember(this, "m_vehicleJobIdFactory", typeof(VehicleJobId.Factory), true, null);
        }

    }

    private static readonly LocStr s_jobInfo = Loc.Str(
        TreePlanterSupplyModIds.ID_PREFIX + "WaitForSaplingsJob",
        "Waiting for saplings truck",
        "Status shown on a tree planter while waiting for an assigned truck to deliver saplings"
    );

    private static readonly Action<object, BlobWriter> s_serializeDataDelayedAction =
        (obj, writer) => ((TreePlanterWaitForSaplingsJob)obj).SerializeData(writer);

    private static readonly Action<object, BlobReader> s_deserializeDataDelayedAction =
        (obj, reader) => ((TreePlanterWaitForSaplingsJob)obj).DeserializeData(reader);

    private Factory m_factory;
    private TreePlanter m_planter;

    public override VehicleFuelConsumption CurrentFuelConsumption => VehicleFuelConsumption.Idle;
    public override bool IsTrueJob => true;
    public override LocStrFormatted JobInfo => s_jobInfo.AsFormatted;
    public override bool SkipNoMovementMonitoring => true;

    public TreePlanterWaitForSaplingsJob(
        VehicleJobId id,
        Factory factory,
        TreePlanter planter
    ) : base(id)
    {
        m_factory = factory;
        m_planter = planter;
    }

    protected override bool DoJobInternal()
    {
        if (m_planter.IsNotEmpty)
        {
            return true;
        }
        if (m_planter is SupplyTreePlanter supplyPlanter)
        {
            bool hasAvailableTruck = false;
            foreach (var vehicle in supplyPlanter.AllVehicles)
            {
                if (vehicle is not Truck truck || !TreePlanterSupplyTruckJobProvider.IsTruckAvailableForSupply(truck))
                {
                    continue;
                }
                hasAvailableTruck = true;
                if (supplyPlanter.TryTransferFromTruck(truck))
                {
                    return true;
                }
            }
            if (!hasAvailableTruck)
            {
                return true;
            }
        }
        return false;
    }

    protected override void OnDestroy()
    {
    }

    protected override Duration RequestCancelReturnDeadline()
    {
        return Duration.Zero;
    }

    public static void Serialize(TreePlanterWaitForSaplingsJob value, BlobWriter writer)
    {
        if (writer.TryStartClassSerialization(value))
        {
            writer.EnqueueDataSerialization(value, s_serializeDataDelayedAction);
        }
    }

    public static TreePlanterWaitForSaplingsJob Deserialize(BlobReader reader)
    {
        if (reader.TryStartClassDeserialization(out TreePlanterWaitForSaplingsJob value, (Func<BlobReader, Type, TreePlanterWaitForSaplingsJob>)null, (Func<BlobReader, string, TreePlanterWaitForSaplingsJob>)null, false))
        {
            reader.EnqueueDataDeserialization(value, s_deserializeDataDelayedAction, null);
        }
        return value;
    }

    protected override void SerializeData(BlobWriter writer)
    {
        base.SerializeData(writer);
        Factory.Serialize(m_factory, writer);
        TreePlanter.Serialize(m_planter, writer);
    }

    protected override void DeserializeData(BlobReader reader)
    {
        base.DeserializeData(reader);
        m_factory = Factory.Deserialize(reader);
        m_planter = TreePlanter.Deserialize(reader);
    }

}
