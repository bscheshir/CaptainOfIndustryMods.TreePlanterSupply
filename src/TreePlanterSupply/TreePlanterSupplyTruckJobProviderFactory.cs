using Mafi;
using Mafi.Core.Vehicles.Jobs;
using Mafi.Core.Vehicles.TreePlanters;
using Mafi.Core.Vehicles.Trucks.JobProviders;

namespace TreePlanterSupplyMod;

[GlobalDependency(RegistrationMode.AsSelf)]
public sealed class TreePlanterSupplyTruckJobProviderFactory
{

    private readonly TruckJobProviderContext m_context;
    private readonly VehicleQueueJobFactory m_queueJobFactory;

    public TreePlanterSupplyTruckJobProviderFactory(
        TruckJobProviderContext context,
        VehicleQueueJobFactory queueJobFactory
    )
    {
        m_context = context;
        m_queueJobFactory = queueJobFactory;
    }

    public TreePlanterSupplyTruckJobProvider CreateJobProvider(TreePlanter planter)
    {
        return new TreePlanterSupplyTruckJobProvider(planter, m_context, m_queueJobFactory);
    }

}
