using System.Collections.Generic;
using NewSafetyHelp.CustomCampaignSystem.Modifier.Data;
using UnityEngine;

namespace NewSafetyHelp.CustomCampaignSystem.Arcade
{
    public static class ArcadeFixes
    {
        [HarmonyLib.HarmonyPatch(typeof(CallerController), "GenerateRandomCallText")]
        public static class GenerateRandomCallTextPatch
        {
            // ReSharper disable once UnusedMember.Global
            /// <summary>
            /// Prefix that makes sure that when we are in a custom campaign that the custom arcade logic is applied.
            /// </summary>
            /// <param name="__instance">Instance of the class.</param>
            /// <param name="__result">Result of the function.</param>
            /// <param name="monster">Monster that is calling.</param>
            /// <returns></returns>
            public static bool Prefix(CallerController __instance, ref string __result, ref MonsterProfile monster)
            {
                if (CustomCampaignGlobal.InCustomCampaign)
                {
                    string arcadeCall = $"No arcade call for '{monster.monsterName}'";

                    int arcadeCallIndex = Random.Range(0, monster.arcadeCalls.Length);
                    if (monster.arcadeCalls.Length >= arcadeCallIndex + 1)
                    {
                        arcadeCall = monster.arcadeCalls[arcadeCallIndex];
                    }

                    string introCaller;

                    (bool foundModifier, VariableChanged<List<string>> value) arcadeRandomStartTexts =
                        CustomCampaignGlobal.GetActiveModifierValue(c => c.ArcadeRandomStartTexts,
                            vCs => vCs.HasChanged && vCs.Data.Count > 0);

                    if (arcadeRandomStartTexts.foundModifier)
                    {
                        int introIndex = Random.Range(0, arcadeRandomStartTexts.value.Data.Count);
                        introCaller = arcadeRandomStartTexts.value.Data[introIndex];
                    }
                    else
                    {
                        int introIndex = Random.Range(0, __instance.randomCallerIntros.Length);
                        introCaller = __instance.randomCallerIntros[introIndex];
                    }

                    string outroCaller;

                    (bool foundModifier, VariableChanged<List<string>> value) arcadeRandomEndTexts =
                        CustomCampaignGlobal.GetActiveModifierValue(c => c.ArcadeRandomEndTexts,
                            vCs => vCs.HasChanged && vCs.Data.Count > 0);

                    if (arcadeRandomEndTexts.foundModifier)
                    {
                        int introIndex = Random.Range(0, arcadeRandomEndTexts.value.Data.Count);
                        outroCaller = arcadeRandomEndTexts.value.Data[introIndex];
                    }
                    else
                    {
                        int outroIndex = Random.Range(0, __instance.randomCallerOutros.Length);
                        outroCaller = __instance.randomCallerOutros[outroIndex];
                    }

                    __result = $"{introCaller} {arcadeCall} {outroCaller}";
                }
                // Main Campaign
                else
                {
                    int index1 = Random.Range(0, monster.arcadeCalls.Length);
                    int index2 = Random.Range(0, __instance.randomCallerIntros.Length);
                    int index3 = Random.Range(0, __instance.randomCallerOutros.Length);

                    string arcadeCall = monster.arcadeCalls[index1];

                    __result =
                        $"{__instance.randomCallerIntros[index2]} {arcadeCall} {__instance.randomCallerOutros[index3]}";
                }

                return false; // Skip original function.
            }
        }
    }
}