using HarmonyLib;
using KMod;
using PeterHan.PLib.Core;
using PeterHan.PLib.Options;
using UnityEngine;

namespace OniMagmaGlow
{
    public sealed class MagmaGlowMod : UserMod2
    {
        public override void OnLoad(Harmony harmony)
        {
            // The base implementation applies every [HarmonyPatch] class in this assembly.
            base.OnLoad(harmony);
            PUtil.InitLibrary();
            new POptions().RegisterOptions(this, typeof(MagmaGlowSettings));
            Debug.Log("[oni-magma-glow] OnLoad: mod loaded, Harmony patches applied");
        }
    }

    [HarmonyPatch(typeof(Game), "OnPrefabInit")]
    public static class Game_OnPrefabInit_Patch
    {
        public static void Postfix(Game __instance)
        {
            __instance.gameObject.AddOrGet<MagmaGlow>();
        }
    }
}
