using Mafi;
using Mafi.Core;
using Mafi.Core.Buildings.FuelStations;
using Mafi.Core.Entities;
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

namespace TreePlanterSupplyMod;

[GlobalDependency(RegistrationMode.AsAllInterfaces)]
public sealed class SupplyEntityFactory : IFactory<EntityProto, Entity>
{

    private readonly DefaultEntityFactory m_fallback;
    private readonly EntityId.Factory m_idFactory;
    private readonly DependencyResolver m_resolver;

    public SupplyEntityFactory(
        EntityId.Factory idFactory,
        DependencyResolver resolver
    )
    {
        m_idFactory = idFactory;
        m_resolver = resolver;
        m_fallback = new DefaultEntityFactory(idFactory, resolver);
    }

    public Entity Create(EntityProto proto)
    {
        if (proto is TreePlanterProto planterProto)
        {
            return new SupplyTreePlanter(
                m_idFactory.GetNextId(),
                planterProto,
                m_resolver.Resolve<EntityContext>(),
                m_resolver.Resolve<ISimLoopEvents>(),
                m_resolver.Resolve<TerrainManager>(),
                m_resolver.Resolve<IVehiclePathFindingManager>(),
                m_resolver.Resolve<IVehiclesManager>(),
                m_resolver.Resolve<IFuelStationsManager>(),
                new SupplyTreePlanterJobProvider(
                    m_resolver.Resolve<IJobProvider<TreePlanter>>(),
                    new TreePlanterWaitForSaplingsJob.Factory(m_resolver.Resolve<VehicleJobId.Factory>())
                ),
                m_resolver.Resolve<IVehicleSurfaceProvider>(),
                m_resolver.Resolve<GetUnstuckJob.Factory>(),
                m_resolver.Resolve<IEntityMaintenanceProvidersFactory>(),
                m_resolver.Resolve<ITreePlantingManager>(),
                m_resolver.Resolve<IProductsManager>(),
                m_resolver.Resolve<UnreachableTerrainDesignationsManager>(),
                m_resolver.Resolve<TreePlanterSupplyTruckJobProviderFactory>()
            );
        }
        return m_fallback.Create(proto);
    }

}
