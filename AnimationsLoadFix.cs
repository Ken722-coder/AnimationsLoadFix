using System;
using System.Collections;
using System.Reflection;
using HarmonyLib;
using Verse;

namespace AnimationsLoadFix
{
    [StaticConstructorOnStartup]
    public static class PatchInit
    {
        static PatchInit()
        {
            var harmony = new Harmony("custom.rimworldanimations.loadfix");

            Type targetType = AccessTools.TypeByName("Rimworld_Animations.CompExtendedAnimator");
            if (targetType == null)
            {
                Log.Warning("[AnimationsLoadFix] Could not find Rimworld_Animations.CompExtendedAnimator. Patch skipped.");
                return;
            }

            MethodInfo targetMethod = AccessTools.Method(targetType, "PostExposeData");
            if (targetMethod != null)
            {
                harmony.Patch(
                    targetMethod,
                    prefix: new HarmonyMethod(typeof(PatchInit), nameof(PrePostExposeData)),
                    finalizer: new HarmonyMethod(typeof(PatchInit), nameof(FinalizerPostExposeData))
                );
            }
        }

        public static void PrePostExposeData(object __instance)
        {
            if (Scribe.mode == LoadSaveMode.LoadingVars || Scribe.mode == LoadSaveMode.ResolvingCrossRefs)
            {
                FieldInfo field = AccessTools.Field(__instance.GetType(), "drivenPawns")
                               ?? AccessTools.Field(__instance.GetType(), "animations_drivenPawns");

                if (field != null && field.GetValue(__instance) is IList list && list.Count > 0)
                {
                    list.Clear();
                }
            }
        }

        public static Exception FinalizerPostExposeData(Exception __exception)
        {
            if (__exception != null && __exception.Message.Contains("animations_drivenPawns"))
            {
                return null;
            }
            return __exception;
        }
    }
}
