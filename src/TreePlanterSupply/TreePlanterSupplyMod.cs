using Mafi;
using Mafi.Collections;
using Mafi.Core;
using Mafi.Core.Mods;

namespace TreePlanterSupplyMod;

public sealed class TreePlanterSupplyMod : DataOnlyMod
{

    public TreePlanterSupplyMod(ModManifest manifest) : base(manifest)
    {
        Log.Info("TreePlanterSupply: constructed");
    }

    public override void RegisterPrototypes(ProtoRegistrator registrator)
    {
        Log.Info("TreePlanterSupply: registering prototypes");
    }

    public override void MigrateJsonConfig(VersionSlim savedVersion, Dict<string, object> savedValues)
    {
    }

}
