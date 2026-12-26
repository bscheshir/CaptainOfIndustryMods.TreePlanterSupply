using Mafi;
using Mafi.Core;
using Mafi.Core.Products;
using Mafi.Core.Syncers;
using Mafi.Core.Vehicles.Trucks;
using Mafi.Localization;
using Mafi.Unity.Ui;
using Mafi.Unity.Ui.Inspectors;
using Mafi.Unity.Ui.Library;
using Mafi.Unity.Ui.Library.Inspectors;
using Mafi.Unity.UiToolkit.Component;
using Mafi.Unity.UiToolkit.Library;

namespace TreePlanterSupplyMod;

public sealed class SupplyTreePlanterInspector : VehicleInspector<SupplyTreePlanter>
{

    private static readonly LocStr s_assignTooltip = Loc.Str(
        TreePlanterSupplyModIds.ID_PREFIX + "AssignedTrucksTooltip",
        "Assign trucks to deliver saplings directly to this tree planter in the field.",
        "Tooltip shown on the Assigned Trucks panel of a tree planter"
    );

    public SupplyTreePlanterInspector(UiContext context)
        : base(context, context.VehiclesPathabilityOverlayRenderer)
    {
        this.Observe(() => Entity.CurrentJobInfo.Value).Do(jobInfo => {
            Status.As(string.IsNullOrEmpty(jobInfo) ? Tr.EntityStatus__NoJobs : jobInfo.AsLoc(), DisplayState.Neutral);
        });
        SetTutorial(IdsCore.Messages.TutorialOnTreesPlanting);

        ProductBufferUi cargoBuffer = new ProductBufferUi(false);
        AddPanelWithHeader(cargoBuffer).Title(Tr.CargoTitle);
        cargoBuffer
            .Observe(() => Entity.IsEmpty ? Option<ProductProto>.None : Entity.Cargo.Product)
            .Observe(() => Entity.Cargo.Quantity)
            .Observe(() => Entity.Prototype.Capacity)
            .Do((p, q, c) => cargoBuffer.Values(p, q, c, false));

        this.AddVehicleAssigner<SupplyTreePlanter, TruckProto>(Tr.AssignedTrucks__Title, s_assignTooltip.AsFormatted, false);
        this.AddVehicleAssignedToUi<SupplyTreePlanter>();
        this.AddOrdersPanel(false);

        if (ProductivityCounter.HasValue)
        {
            Display odometer = new Display().MinDigits(8);
            Display lifetimeTrees = new Display().MinDigits(6);
            ProductivityCounter.Value.ExtraFloaterContent.Add(
                new HorizontalDivider(),
                new Title(Tr.TrucksStats__LifetimeStats).NoBorder(),
                new Row(2.pt()) {
                    new Label(Tr.TrucksStats__LifetimeDistance),
                    odometer,
                    new Label(Tr.Km)
                },
                new Row(2.pt()) {
                    new Label(Tr.TrucksStats__LifetimeTreesPlanted),
                    lifetimeTrees
                }
            );
            this.Observe(() => Entity.LifetimeDistanceTraveled).Do(x => odometer.Value(x.TilesToKm().ToStringRounded(1).AsLoc()));
            this.Observe(() => Entity.LifetimeTreesPlanted).Do(x => lifetimeTrees.Value(x.ToString("N0").AsLoc()));
        }
    }

}
