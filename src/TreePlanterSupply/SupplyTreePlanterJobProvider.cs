using System;
using Mafi;
using Mafi.Core.Vehicles.Jobs;
using Mafi.Core.Vehicles.TreePlanters;
using Mafi.Core.Vehicles.Trucks;
using Mafi.Serialization;

namespace TreePlanterSupplyMod;

public sealed class SupplyTreePlanterJobProvider : IJobProvider<TreePlanter>
{

    private static readonly Action<object, BlobWriter> s_serializeDataDelayedAction =
        (obj, writer) => ((SupplyTreePlanterJobProvider)obj).SerializeData(writer);

    private static readonly Action<object, BlobReader> s_deserializeDataDelayedAction =
        (obj, reader) => ((SupplyTreePlanterJobProvider)obj).DeserializeData(reader);

    private IJobProvider<TreePlanter> m_inner;
    private TreePlanterWaitForSaplingsJob.Factory m_waitJobFactory;

    public SupplyTreePlanterJobProvider(
        IJobProvider<TreePlanter> inner,
        TreePlanterWaitForSaplingsJob.Factory waitJobFactory
    )
    {
        m_inner = inner;
        m_waitJobFactory = waitJobFactory;
    }

    public bool TryGetJobFor(TreePlanter planter)
    {
        if (planter.IsEmpty && planter is SupplyTreePlanter supplyPlanter && hasAvailableSupplyTruck(supplyPlanter))
        {
            m_waitJobFactory.EnqueueJob(planter);
            return true;
        }
        return m_inner.TryGetJobFor(planter);
    }

    private static bool hasAvailableSupplyTruck(SupplyTreePlanter supplyPlanter)
    {
        foreach (var vehicle in supplyPlanter.AllVehicles)
        {
            if (vehicle is Truck truck && TreePlanterSupplyTruckJobProvider.IsTruckAvailableForSupply(truck))
            {
                return true;
            }
        }
        return false;
    }

    public static void Serialize(SupplyTreePlanterJobProvider value, BlobWriter writer)
    {
        if (writer.TryStartClassSerialization(value))
        {
            writer.EnqueueDataSerialization(value, s_serializeDataDelayedAction);
        }
    }

    public static SupplyTreePlanterJobProvider Deserialize(BlobReader reader)
    {
        if (reader.TryStartClassDeserialization(out SupplyTreePlanterJobProvider value, (Func<BlobReader, Type, SupplyTreePlanterJobProvider>)null, (Func<BlobReader, string, SupplyTreePlanterJobProvider>)null, false))
        {
            reader.EnqueueDataDeserialization(value, s_deserializeDataDelayedAction, null);
        }
        return value;
    }

    private void SerializeData(BlobWriter writer)
    {
        writer.WriteGeneric(m_inner);
        TreePlanterWaitForSaplingsJob.Factory.Serialize(m_waitJobFactory, writer);
    }

    private void DeserializeData(BlobReader reader)
    {
        m_inner = reader.ReadGenericAs<IJobProvider<TreePlanter>>();
        m_waitJobFactory = TreePlanterWaitForSaplingsJob.Factory.Deserialize(reader);
    }

}
