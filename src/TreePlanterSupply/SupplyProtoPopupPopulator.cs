using Mafi;
using Mafi.Collections.ImmutableCollections;
using Mafi.Core.Prototypes;
using Mafi.Core.Vehicles.TreePlanters;
using Mafi.Core.Vehicles.Trucks;
using Mafi.Unity;
using Mafi.Unity.Ui.ProtoPopups;

namespace TreePlanterSupplyMod;

[GlobalDependency(RegistrationMode.AsAllInterfaces)]
public sealed class SupplyProtoPopupPopulator : IProtoPopupPopulator, IHotReloadUi
{
    private readonly DefaultProtoPopupPopulator m_inner;
    private readonly ImmutableArray<TruckProto> m_allTrucks;

    public SupplyProtoPopupPopulator(
        DefaultProtoPopupPopulator inner,
        ProtosDb protosDb,
        ProtoPopupProvider popupProvider
    )
    {
        m_inner = inner;
        m_allTrucks = protosDb.All<TruckProto>().ToImmutableArray();
        popupProvider.RegisterPopulator<TreePlanterProto>(this);
    }

    public void PopulateView(ProtoPopup view, IProto proto, ProtoPopupParams popupParams)
    {
        m_inner.PopulateView(view, proto, popupParams);
        if (proto is TreePlanterProto)
        {
            bool isForResearch = popupParams.IsForResearch;
            view.SetSupportedTrucks(
                m_allTrucks.Where(x =>
                    SupplyTreePlanter.IsTruckSupported(x)
                    && (isForResearch || x.IsUnlockedAndAvailable)
                )
            );
        }
    }

    public void DisposeForHotReload()
    {
        m_inner.DisposeForHotReload();
    }
}

