using System.Collections;
using NewSafetyHelp.CustomCampaignSystem;
using NewSafetyHelp.CustomCampaignSystem.CustomCampaignModel;
using NewSafetyHelp.CustomCampaignSystem.Modifier.Data;
using NewSafetyHelp.LoggingSystem;
using TMPro;
using UnityEngine;

namespace NewSafetyHelp.Callers.IncomingCallWindow
{
    public static class TypeTextPatches
    {
        [HarmonyLib.HarmonyPatch(typeof(CallWindowBehavior), "TypeText", typeof(CallerProfile), typeof(bool))]
        public static class TypeTextPatch
        {
            private const float DefaultCallTimeoutTime = 3.0f;

            /// <summary>
            /// Patches the type text function to not cut off letters at the end.
            /// </summary>
            /// <param name="__instance"> Caller of function. </param>
            /// <param name="profile"> Profile of the caller. </param>
            /// <param name="skip"> If to skip. (By default: False)</param>
            /// <param name="__result"> Result of the function. In this case a coroutine. </param>
            // ReSharper disable once UnusedMember.Local
            // ReSharper disable once UnusedParameter.Local
            // ReSharper disable once RedundantAssignment
            private static bool Prefix(CallWindowBehavior __instance, ref IEnumerator __result,
                ref CallerProfile profile, ref bool skip)
            {
                __result = TypeTextCoroutine(__instance, profile, skip);

                return false; // Skip function with false.
            }

            private static IEnumerator TypeTextCoroutine(CallWindowBehavior __instance, CallerProfile profile,
                bool skip)
            {
                yield return null;

                if (profile == null)
                {
                    LoggingHelper.WarningLog("Profile is null. Possibly missing something?");
                    yield break;
                }

                int characterCount = __instance.myTranscription.textInfo.characterCount;
                int counter = 0;
                float waitTime = 0;

                // If we have a valid clip.
                if (profile.callerClip != null
                    && profile.callerClip.clip != null)
                {
                    waitTime = profile.callerClip.clip.length / characterCount;
                }
                else // No caller clip so we skip.
                {
                    skip = true;
                }

                if (skip)
                {
                    counter = characterCount + 1;
                    __instance.myTranscription.maxVisibleCharacters = counter;
                }

                while (counter < characterCount + 1)
                {
                    __instance.myTranscription.maxVisibleCharacters = counter;
                    if (waitTime > 0.006)
                    {
                        ++counter;
                    }
                    else
                    {
                        counter += 2;
                    }

                    if (waitTime > 0.005)
                    {
                        yield return new WaitForSecondsRealtime(waitTime);
                    }
                    else
                    {
                        yield return null;
                    }
                }

                // Ensures no missing characters.
                __instance.myTranscription.maxVisibleCharacters = int.MaxValue;

                if (profile.callerMonster != null)
                {
                    __instance.holdButton.SetActive(true);

                    if (GlobalVariables.arcadeMode)
                    {
                        if (!CustomCampaignGlobal.InCustomCampaign)
                        {
                            GlobalVariables.callerControllerScript.StartCallTimerRoutine();
                        }
                        else
                        {
                            CustomCampaign customCampaign = CustomCampaignGlobal.GetActiveCustomCampaign();

                            if (!customCampaign.ArcadeStartTimerOnHold.Data)
                            {
                                LoggingHelper.DebugLog("Started call timer routine in type text patch.",
                                    LoggingHelper.LoggingCategory.ARCADE);
                                GlobalVariables.callerControllerScript.StartCallTimerRoutine();
                            }
                            else
                            {
                                LoggingHelper.DebugLog(
                                    "Custom Campaign only starts timer on hold. Skipping timer start.");
                            }

                            (bool foundModifier, VariableChanged<bool> value) arcadeEnableCallTimeOut =
                                CustomCampaignGlobal.GetActiveModifierValue(c => c.ArcadeEnableCallTimeOut,
                                    vCs => vCs.HasChanged);

                            if (arcadeEnableCallTimeOut.foundModifier
                                && arcadeEnableCallTimeOut.value.Data)
                            {
                                LoggingHelper.DebugLog("Arcade Caller has call timeout enabled.");

                                (bool foundModifier, VariableChanged<float> value) arcadeCallTimeOutTime =
                                    CustomCampaignGlobal.GetActiveModifierValue(c => c.ArcadeCallTimeOutTime,
                                        vCs => vCs.HasChanged);

                                GameObject callPopup = GameObject.Find("MainCanvas").transform.Find("CallPopup")
                                    .gameObject;

                                CallWindowBehavior callPopupCallWindowBehavior =
                                    callPopup.GetComponent<CallWindowBehavior>();

                                TextMeshProUGUI holdButtonTextMeshProUGUI =
                                    callPopupCallWindowBehavior.holdButton.transform.GetChild(0)
                                        .GetComponent<TextMeshProUGUI>();

                                string originalHoldButtonText = "PUT ON HOLD";

                                float maxTimeoutTime = DefaultCallTimeoutTime;

                                if (arcadeCallTimeOutTime.foundModifier)
                                {
                                    LoggingHelper.DebugLog("Call Timeout duration (Modifier): " +
                                                           $"'{arcadeCallTimeOutTime.value.Data}'.");

                                    maxTimeoutTime = arcadeCallTimeOutTime.value.Data;
                                }
                                else
                                {
                                    LoggingHelper.DebugLog($"Call Timeout duration: '{DefaultCallTimeoutTime}'.");
                                }

                                float updateRate = 1.0f;
                                
                                (bool foundModifier, VariableChanged<float> value) arcadeCallTimeTextUpdateRate =
                                    CustomCampaignGlobal.GetActiveModifierValue(c => c.ArcadeCallTimeTextUpdateRate,
                                        vCs => vCs.HasChanged);

                                if (arcadeCallTimeTextUpdateRate.foundModifier)
                                {
                                    updateRate = arcadeCallTimeTextUpdateRate.value.Data;
                                }

                                float currentTime = 0.0f;

                                while (currentTime < maxTimeoutTime)
                                {
                                    holdButtonTextMeshProUGUI.text =
                                        $"{originalHoldButtonText} - {maxTimeoutTime - currentTime}s";

                                    currentTime += updateRate;
                                    yield return new WaitForSeconds(updateRate);
                                }

                                holdButtonTextMeshProUGUI.text =
                                    $"{originalHoldButtonText} - {maxTimeoutTime - currentTime}s";

                                yield return new WaitForSeconds(maxTimeoutTime - currentTime);

                                holdButtonTextMeshProUGUI.text =
                                    $"{originalHoldButtonText} - 0s";

                                yield return new WaitForSeconds(0.1f);

                                if (callPopup.activeInHierarchy)
                                {
                                    holdButtonTextMeshProUGUI.text = originalHoldButtonText;
                                    callPopupCallWindowBehavior.HoldButton();
                                }
                            }
                        }
                    }
                }
                else
                {
                    __instance.closeButton.SetActive(true);
                }
            }
        }
    }
}