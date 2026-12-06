using HarmonyLib;
using Verse;

namespace FloorPipetteTool
{
    public class FloorPipetteToolMod : Mod
    {
        public FloorPipetteToolMod(ModContentPack pack) : base(pack)
        {
            new Harmony("FloorPipetteToolMod").PatchAll(System.Reflection.Assembly.GetExecutingAssembly());
        }
    }
}