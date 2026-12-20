using System;
using System.Collections;
using System.Reflection;
using MelonLoader;
using NewSafetyHelp.ARG.Achievements.GUI.AchievementPatches;
using NewSafetyHelp.Audio.Music.Intermission;
using NewSafetyHelp.Callers.CallerHelpers;
using NewSafetyHelp.Callers.CallerModel;
using NewSafetyHelp.CustomCampaignSystem;
using NewSafetyHelp.CustomCampaignSystem.Arcade;
using NewSafetyHelp.CustomCampaignSystem.CustomCampaignModel;
using NewSafetyHelp.CustomCampaignSystem.Modifier.Data;
using NewSafetyHelp.CustomCampaignSystem.TimedCaller;
using NewSafetyHelp.EntryManager.EntryData;
using NewSafetyHelp.JSONParsing;
using NewSafetyHelp.LoggingSystem;
using UnityEngine;
using Random = UnityEngine.Random;

namespace NewSafetyHelp.Callers.Answer
{
    public static class ProvidingAnswer
    {
        private static readonly int XmasTension = Animator.StringToHash("xmasTension");

        // Patches the caller to replace it with another with random chance.
        [HarmonyLib.HarmonyPatch(typeof(CallerController), "CheckCallerAnswer", typeof(MonsterProfile))]
        public static class ReplaceAnswerWithReplacedAnswer
        {
            private static readonly FieldInfo DynamicCaller = typeof(CallerController).GetField("dynamicCaller",
                BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);

            private static readonly MethodInfo TriggerXmasLight = typeof(CallerController).GetMethod("TriggerXmasLight",
                BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);

            /// <summary>
            /// Patch the caller answer check to be the custom caller/entry.
            /// </summary>
            /// <param name="__instance"> Function Caller Instance </param>
            /// <param name="monsterID"> Monster Profile that was selected </param>
            // ReSharper disable once UnusedMember.Local
            private static bool Prefix(CallerController __instance, ref MonsterProfile monsterID)
            {
                if (DynamicCaller == null)
                {
                    LoggingHelper.ReflectionError(nameof(DynamicCaller));
                    return true;
                }

                // Entry (Monster) is valid?
                if (monsterID != null)
                {
                    ++__instance.callersToday;

                    // Get replaced monster if valid
                    bool found = false;
                    MonsterProfile monsterToCheck = null;
                    foreach (EntryMetadata item in GlobalParsingVariables.EntriesMetadata)
                    {
                        if (item.CurrentlySelected) // We found an entry to replace the audio for.
                        {
                            // Now we unselect the item for new calls to allow replacing.
                            item.CurrentlySelected = false;

                            monsterToCheck = item.ReferenceCopyEntry;

                            found = true;
                        }
                    }

                    if (!found) // We do not replace, so we default back to the current caller.
                    {
                        monsterToCheck = __instance.callers[__instance.currentCallerID].callerProfile.callerMonster;
                        LoggingHelper.InfoLog(() =>
                            "The caller monster was: " +
                            $"'{__instance.callers[__instance.currentCallerID].callerProfile.callerMonster.monsterName}'.");
                        LoggingHelper.DebugLog("The previous caller was not replaced by any custom caller.");
                    }

                    if (monsterID == monsterToCheck) // If correct
                    {
                        __instance.callers[__instance.currentCallerID].answeredCorrectly = true;
                        ++__instance.correctCallsToday;

                        // Debug Info in case the replacement worked.
                        if (found)
                        {
                            LoggingHelper.DebugLog("Selected the correct replaced entry.");
                        }
                    }
                    else // If wrong
                    {
                        if (CustomCampaignGlobal.InCustomCampaign)
                        {
                            CustomCampaign customCampaign = CustomCampaignGlobal.GetActiveCustomCampaign();

                            if (customCampaign == null)
                            {
                                __instance.callers[__instance.currentCallerID].answeredCorrectly = false;
                                return false;
                            }

                            if (customCampaign.SkipCallersCorrectly)
                            {
                                __instance.callers[__instance.currentCallerID].answeredCorrectly = true;
                                ++__instance.correctCallsToday;
                            }
                            else
                            {
                                __instance.callers[__instance.currentCallerID].answeredCorrectly = false;
                            }
                        }
                        else
                        {
                            __instance.callers[__instance.currentCallerID].answeredCorrectly = false;

                            // If wrong and in DLC
                            if (GlobalVariables.isXmasDLC)
                            {
                                if (TriggerXmasLight == null)
                                {
                                    LoggingHelper.ReflectionError(nameof(TriggerXmasLight));
                                    return true;
                                }

                                TriggerXmasLight.Invoke(__instance, null);

                                GlobalVariables.cheerMeterScript.UpdateMeterVisuals();
                            }

                            // Debug Info in case the replacement worked.
                            if (found)
                            {
                                LoggingHelper.InfoLog("Selected the wrong replaced entry.");
                            }
                        }
                    }
                }
                // Monster not provided and a dynamic caller.
                else if (!(bool)DynamicCaller.GetValue(__instance))
                {
                    // Main Campaign
                    if (!CustomCampaignGlobal.InCustomCampaign)
                    {
                        LoggingHelper.DebugLog("The current caller is a dynamic caller. " +
                                               "No replacement effects will happen. " +
                                               "The caller will also be marked as correct.");

                        __instance.callers[__instance.currentCallerID].answeredCorrectly = true;
                    }
                    // In Custom Campaign
                    else
                    {
                        CustomCampaign customCampaign = CustomCampaignGlobal.GetActiveCustomCampaign();

                        if (customCampaign == null)
                        {
                            LoggingHelper.CampaignNullError();
                            __instance.callers[__instance.currentCallerID].answeredCorrectly = false;
                            return false;
                        }

                        CustomCCaller currentCaller =
                            CustomCampaignGlobal.GetCustomCallerFromActiveCampaign(GlobalVariables
                                .callerControllerScript.currentCallerID);

                        if (currentCaller != null
                            && currentCaller.IsTimedCaller)
                        {
                            __instance.callers[__instance.currentCallerID].answeredCorrectly = false;
                            ++__instance.callersToday;
                        }
                        else
                        {
                            __instance.callers[__instance.currentCallerID].answeredCorrectly = true;
                        }
                    }
                }

                DynamicCaller.SetValue(__instance, false);

                return false; // Skip the original function
            }
        }

        [HarmonyLib.HarmonyPatch(typeof(CallerController), "SubmitAnswer", typeof(MonsterProfile))]
        public static class SubmitAnswerPatch
        {
            private static readonly FieldInfo OnCallConcluded = typeof(CallerController).GetField("OnCallConcluded",
                BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public);

            private static readonly MethodInfo NewCallRoutine = typeof(CallerController).GetMethod("NewCallRoutine",
                BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public);

            private static readonly FieldInfo LastDayNum = typeof(CallerController).GetField("lastDayNum",
                BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static);

            private static readonly MethodInfo CheckCallerAnswer = typeof(CallerController).GetMethod(
                "CheckCallerAnswer",
                BindingFlags.Public | BindingFlags.Static | BindingFlags.Instance | BindingFlags.NonPublic);

            private static readonly FieldInfo CallerAudioSource = typeof(CallerController).GetField("callerAudioSource",
                BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public);

            private static readonly FieldInfo TriggerGameOver = typeof(CallerController).GetField("triggerGameOver",
                BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public);

            private static readonly MethodInfo ColorLifeImages = typeof(CallerController).GetMethod("ColorLifeImages",
                BindingFlags.Public | BindingFlags.Static | BindingFlags.Instance | BindingFlags.NonPublic);

            private static readonly MethodInfo CameraShake = typeof(CallerController).GetMethod("CameraShake",
                BindingFlags.Public | BindingFlags.Static | BindingFlags.Instance | BindingFlags.NonPublic);

            private static readonly MethodInfo ArcadeFailureRoutine = typeof(CallerController).GetMethod(
                "ArcadeFailureRoutine",
                BindingFlags.Public | BindingFlags.Static | BindingFlags.Instance | BindingFlags.NonPublic);

            /// <summary>
            /// Changes the function to work with better with custom campaigns. By also increasing tier on last call if available.
            /// </summary>
            /// <param name="__instance"> Caller of function. </param>
            /// <param name="monsterID"> Reference to parameter having the monster ID. </param>
            // ReSharper disable once UnusedMember.Local
            private static bool Prefix(CallerController __instance, ref MonsterProfile monsterID)
            {
                LoggingHelper.DebugLog("SubmitAnswer called.", LoggingHelper.LoggingCategory.SKIPPED_CALLER);

                if (OnCallConcluded == null)
                {
                    LoggingHelper.ReflectionError(nameof(OnCallConcluded));
                    return true;
                }
                else // OnCallConcluded != null
                {
                    // We use null, since it's static.
                    Delegate del = (Delegate)OnCallConcluded.GetValue(null);

                    if (del != null)
                    {
                        // Old: CallerController.OnCallConcluded();
                        del.DynamicInvoke();
                    }
                    else
                    {
                        LoggingHelper.DebugLog("OnCallConcluded has no subscribers unable of executing. " +
                                               "Will skip executing OnCallConcluded.");
                    }
                }

                if (NewCallRoutine == null)
                {
                    LoggingHelper.ReflectionError(nameof(NewCallRoutine));
                    return true;
                }

                IEnumerator newCallRoutineTenValue =
                    (IEnumerator)NewCallRoutine.Invoke(__instance, new object[] { 5f, 10f });
                IEnumerator newCallRoutineDefaultValues =
                    (IEnumerator)NewCallRoutine.Invoke(__instance, new object[] { 5f, 30f });

                GlobalVariables.UISoundControllerScript.PlayUISound(GlobalVariables.UISoundControllerScript.disconnect);

                if (CallerAudioSource == null)
                {
                    LoggingHelper.ReflectionError(nameof(CallerAudioSource));
                    return true;
                }

                if (TriggerGameOver == null)
                {
                    LoggingHelper.ReflectionError(nameof(TriggerGameOver));
                    return true;
                }

                AudioSource callerAudioSource = (AudioSource)CallerAudioSource.GetValue(__instance);

                // OLD: __instance.callerAudioSource.Stop();
                callerAudioSource.Stop();

                if (__instance.arcadeMode)
                {
                    // We clear the caller timer routine, as it may be that we ran out of time which ergo means that 
                    // we are submitting, which means we clear the timer.
                    if (__instance.callTimerRoutine != null)
                    {
                        __instance.callTimerRoutine = null;

                        LoggingHelper.DebugLog("Cleared remaining arcade call timer in SubmitAnswerPatch.");
                    }

                    if (CustomCampaignGlobal.InCustomCampaign)
                    {
                        // Dynamic Caller.
                        if (__instance.currentCustomCaller.callerMonster == null)
                        {
                            GlobalVariables.mainCanvasScript.NoCallerWindow();

                            bool replacedArcadeCaller = false;

                            CustomCampaign customCampaign = CustomCampaignGlobal.GetActiveCustomCampaign();

                            if (customCampaign.TemporaryCopyFixedArcadeCallers.Count > 0)
                            {
                                replacedArcadeCaller = ArcadeHelper.ReplaceArcadeCaller(__instance, customCampaign);
                            }

                            LoggingHelper.DebugLog($"Replaced Arcade Caller? '{replacedArcadeCaller}'.",
                                LoggingHelper.LoggingCategory.ARCADE);

                            if (!replacedArcadeCaller)
                            {
                                __instance.CreateCustomCaller();
                                ArcadeHelper.DisableCurrentArcadeCaller();
                            }

                            LoggingHelper.DebugLog("Dynamic Arcade Caller. No submitting. " +
                                                   "Not counted to arcade combo.");

                            LoggingHelper.DebugLog(
                                "Starting new call routine. (Submit Answer) (Replaced Arcade Caller)",
                                LoggingHelper.LoggingCategory.ARCADE);

                            __instance.StartCoroutine(newCallRoutineDefaultValues);

                            return false;
                        }
                    }

                    ++__instance.currentArcadeCallTotal;

                    if (__instance.callTimer > __instance.callTimerMinimum)
                    {
                        __instance.callTimer -= 5;
                    }

                    if (monsterID == __instance.currentCustomCaller.callerMonster)
                    {
                        bool replacedArcadeCaller = false;

                        if (CustomCampaignGlobal.InCustomCampaign)
                        {
                            CustomCampaign customCampaign = CustomCampaignGlobal.GetActiveCustomCampaign();

                            if (customCampaign.TemporaryCopyFixedArcadeCallers.Count > 0)
                            {
                                replacedArcadeCaller = ArcadeHelper.ReplaceArcadeCaller(__instance, customCampaign);
                            }
                        }

                        if (!replacedArcadeCaller)
                        {
                            __instance.CreateCustomCaller();
                            ArcadeHelper.DisableCurrentArcadeCaller();
                        }

                        LoggingHelper.DebugLog("Started new coroutine for new caller. (Submit Answer) " +
                                               "(Arcade) " +
                                               "(Answer correct)");

                        // OLD: this.StartCoroutine(this.NewCallRoutine(maxTime: 10f));
                        __instance.StartCoroutine(newCallRoutineTenValue);

                        GlobalVariables.mainCanvasScript.NoCallerWindow();

                        ++__instance.currentArcadeCombo;

                        float num = __instance.currentArcadeCombo;
                        if (num > 10.0)
                        {
                            num = 10f;
                        }

                        float pointsPerCall = __instance.pointsPerCall;

                        (bool foundModifier, VariableChanged<bool> value) arcadeEnableQuickSubmitBonusPoints =
                            CustomCampaignGlobal.GetActiveModifierValue(
                                c => c.ArcadeEnableQuickSubmitBonusPoints,
                                vCs => vCs.HasChanged);

                        if (arcadeEnableQuickSubmitBonusPoints.foundModifier
                            && arcadeEnableQuickSubmitBonusPoints.value.Data)
                        {
                            (bool foundModifier, VariableChanged<float> value) arcadeQuickSubmitSecondsPassed =
                                CustomCampaignGlobal.GetActiveModifierValue(
                                    c => c.ArcadeQuickSubmitSecondsPassed,
                                    vCs => vCs.HasChanged);

                            if (arcadeQuickSubmitSecondsPassed.foundModifier)
                            {
                                if (InGameAchievementPatches.GetTimeSinceHold() <=
                                    arcadeQuickSubmitSecondsPassed.value.Data)
                                {
                                    (bool foundModifier, VariableChanged<float> value) arcadeQuickSubmitBonusPoints =
                                        CustomCampaignGlobal.GetActiveModifierValue(
                                            c => c.ArcadeQuickSubmitBonusPoints,
                                            vCs => vCs.HasChanged);

                                    if (arcadeQuickSubmitBonusPoints.foundModifier)
                                    {
                                        pointsPerCall += arcadeQuickSubmitBonusPoints.value.Data;
                                    }
                                    else
                                    {
                                        pointsPerCall += 20f;
                                    }
                                }
                            }
                            else
                            {
                                if (InGameAchievementPatches.GetTimeSinceHold() <= 10f)
                                {
                                    (bool foundModifier, VariableChanged<float> value) arcadeQuickSubmitBonusPoints =
                                        CustomCampaignGlobal.GetActiveModifierValue(
                                            c => c.ArcadeQuickSubmitBonusPoints,
                                            vCs => vCs.HasChanged);

                                    if (arcadeQuickSubmitBonusPoints.foundModifier)
                                    {
                                        pointsPerCall += arcadeQuickSubmitBonusPoints.value.Data;
                                    }
                                    else
                                    {
                                        pointsPerCall += 20f;
                                    }
                                }
                            }
                        }

                        __instance.playerScore += pointsPerCall * num;

                        if (__instance.currentArcadeCombo <= __instance.highestArcadeCombo)
                        {
                            return false;
                        }

                        __instance.highestArcadeCombo = __instance.currentArcadeCombo;
                    }
                    else
                    {
                        __instance.currentArcadeCombo = 0;
                        __instance.CreateCustomCaller();
                        GlobalVariables.mainCanvasScript.NoCallerWindow();
                        ++__instance.currentStrikes;

                        if (ColorLifeImages == null || CameraShake == null || ArcadeFailureRoutine == null)
                        {
                            LoggingHelper.ReflectionError(nameof(ColorLifeImages),
                                nameof(CameraShake), nameof(ArcadeFailureRoutine));
                            return true;
                        }

                        // OLD: __instance.ColorLifeImages();
                        ColorLifeImages.Invoke(__instance, null);

                        IEnumerator cameraShake = (IEnumerator)CameraShake.Invoke(__instance, new object[] { 0.25f });

                        if (cameraShake != null)
                        {
                            // OLD: __instance.StartCoroutine(__instance.CameraShake(0.25f));
                            __instance.StartCoroutine(cameraShake);
                        }

                        if (__instance.currentStrikes >= __instance.strikesToFailure)
                        {
                            IEnumerator arcadeFailureRoutine =
                                (IEnumerator)ArcadeFailureRoutine.Invoke(__instance, null);

                            // OLD: __instance.StartCoroutine(__instance.ArcadeFailureRoutine());
                            __instance.StartCoroutine(arcadeFailureRoutine);
                        }
                        else
                        {
                            LoggingHelper.DebugLog("Started new coroutine for new caller. (Submit Answer) " +
                                                   "(Arcade) " +
                                                   "(Answer wrong)");

                            // OLD: __instance.StartCoroutine(__instance.NewCallRoutine(maxTime: 10f));
                            __instance.StartCoroutine(newCallRoutineTenValue);
                        }
                    }
                }

                // OLD: __instance.triggerGameOver
                else if ((bool)TriggerGameOver.GetValue(__instance))
                {
                    GlobalVariables.mainCanvasScript.PlayGameOverCutscene();
                }
                else // Does not happen in Arcade Mode
                {
                    if (CheckCallerAnswer == null)
                    {
                        LoggingHelper.ReflectionError(nameof(CheckCallerAnswer));
                        return true;
                    }

                    // OLD: __instance.CheckCallerAnswer(monsterID);
                    CheckCallerAnswer.Invoke(__instance, new object[] { monsterID });

                    // Before checking, it is the last call of the day, we check if we can increase the tier.

                    LoggingHelper.DebugLog(() =>
                        $"Was correct? '{__instance.callers[__instance.currentCallerID].answeredCorrectly}'.");

                    LoggingHelper.DebugLog(() =>
                        "Increase tier? " +
                        $"(For: {__instance.callers[__instance.currentCallerID].callerProfile.callerName}) " +
                        $"'{__instance.callers[__instance.currentCallerID].callerProfile.increaseTier}'.");

                    if (__instance.callers[__instance.currentCallerID].callerProfile.increaseTier)
                    {
                        __instance.IncreaseTier();
                    }

                    if (__instance.IsLastCallOfDay())
                    {
                        if (!GlobalVariables.isXmasDLC
                            && !__instance.ScoreIsPassing(__instance.gameOverThreshold)
                            && GlobalVariables.currentDay > 1
                            && GlobalVariables.saveManagerScript.savedImmunityToggle == 0)
                        {
                            // In case we are not in the DLC and our score is not passing,
                            // we show the last game over caller.

                            // Now we also check if there is immunity
                            bool showGameoverCaller = true;

                            if (CustomCampaignGlobal.InCustomCampaign)
                            {
                                CustomCampaign customCampaign = CustomCampaignGlobal.GetActiveCustomCampaign();

                                if (customCampaign == null)
                                {
                                    return true;
                                }

                                if (customCampaign.GameOverImmunity)
                                {
                                    showGameoverCaller = false;
                                }
                            }

                            if (showGameoverCaller)
                            {
                                LoggingHelper.DebugLog("Started new coroutine for new caller. (Submit Answer) " +
                                                       "(Game Over Caller)");

                                //__instance.StartCoroutine(__instance.NewCallRoutine());
                                __instance.StartCoroutine(newCallRoutineDefaultValues);

                                GlobalVariables.mainCanvasScript.NoCallerWindow();
                                return false;
                            }
                        }

                        if (GlobalVariables.isXmasDLC &&
                            GlobalVariables.cheerMeterScript.scoreDisplay * 100.0 <= __instance.xmasGameOverThreshold
                            && GlobalVariables.saveManagerScript.savedImmunityToggle == 0)
                        {
                            // We are in the DLC and our cheer score is less than the threshold,
                            // we show the last game over caller.

                            LoggingHelper.DebugLog("Started new coroutine for new caller. (Submit Answer) (DLC)");

                            //__instance.StartCoroutine(__instance.NewCallRoutine());
                            __instance.StartCoroutine(newCallRoutineDefaultValues);

                            GlobalVariables.mainCanvasScript.NoCallerWindow();
                            return false;
                        }

                        if (LastDayNum == null)
                        {
                            LoggingHelper.ReflectionError(nameof(LastDayNum));
                            return true;
                        }

                        // OLD: __instance.lastDayNum
                        if (GlobalVariables.currentDay < (int)LastDayNum.GetValue(__instance))
                        {
                            // OLD:
                            // GlobalVariables.mainCanvasScript.StartCoroutine(
                            // GlobalVariables.mainCanvasScript.EndDayRoutine());
                            GlobalVariables.mainCanvasScript.StartCoroutine(
                                GlobalVariables.mainCanvasScript.EndDayRoutine());

                            GlobalVariables.mainCanvasScript.NoCallerWindow();
                            return false;
                        }
                    }

                    // (VERY IMPORTANT: AFTER THIS FUNCTION THE NEXT CALLER GETS CALLED. IF WE WISH TO PREVENT THAT
                    // WE NEED TO END THE DAY HERE OR SKIP THE FUNCTION)
                    // Checks if we need to end the day, in case the next caller gets skipped.
                    if (CustomCampaignGlobal.InCustomCampaign)
                    {
                        if (!GlobalVariables.arcadeMode)
                        {
                            int checkResult =
                                CallerSkipping.CheckIfAnyValidCallerLeft(GlobalVariables.callerControllerScript);
                            if (checkResult > 0)
                            {
                                LoggingHelper.DebugLog("Calling end day routine from submit answer.");

                                // In case the intermission music is playing, we stop it.
                                MelonCoroutines.Start(IntermissionMusicHelper.StopIntermissionMusic());

                                for (int i = 1; i < checkResult + 1; i++)
                                {
                                    int targetIndex = __instance.currentCallerID + i;

                                    if (targetIndex < __instance.callers.Length)
                                    {
                                        __instance.callers[targetIndex].answeredCorrectly = true;
                                    }
                                }

                                // Increase caller ID, since we are skipping callers.
                                GlobalVariables.callerControllerScript.currentCallerID += checkResult;

                                // Start the end day routine and stop any caller. And we end the day.
                                GlobalVariables.mainCanvasScript.StartCoroutine(GlobalVariables.mainCanvasScript
                                    .EndDayRoutine());
                                GlobalVariables.mainCanvasScript.NoCallerWindow();
                                return false; // Skip original function.
                            }

                            CustomCampaign customCampaign = CustomCampaignGlobal.GetActiveCustomCampaign();

                            if (customCampaign == null)
                            {
                                return true;
                            }

                            // A dynamic caller. We can play intermission music.
                            // For non-dynamic callers, we play the music differently. (It gets called there)
                            if (monsterID == null)
                            {
                                if (customCampaign.CustomIntermissionMusic.Count >= 0)
                                {
                                    LoggingHelper.DebugLog("Dynamic caller called, playing intermission music now.");
                                    IntermissionMusicHelper.PlayIntermissionMusic();
                                }
                            }
                        }
                        else if (GlobalVariables.arcadeMode)
                        {
                            CustomCampaign customCampaign = CustomCampaignGlobal.GetActiveCustomCampaign();

                            if (customCampaign == null)
                            {
                                return true;
                            }

                            // A dynamic caller. We can play intermission music.
                            // For non-dynamic callers, we play the music differently. (It gets called there)
                            if (monsterID == null)
                            {
                                if (customCampaign.CustomIntermissionMusic.Count >= 0)
                                {
                                    (bool foundModifier, VariableChanged<bool> value)
                                        enableIntermissionMusicInArcadeMode =
                                            CustomCampaignGlobal.GetActiveModifierValue(c =>
                                                    c.EnableIntermissionMusicInArcadeMode,
                                                vSb => vSb.HasChanged);

                                    if (enableIntermissionMusicInArcadeMode.foundModifier
                                        && enableIntermissionMusicInArcadeMode.value.Data)
                                    {
                                        LoggingHelper.DebugLog(
                                            "Dynamic caller called, playing intermission music now. " +
                                            "(Arcade)");
                                        IntermissionMusicHelper.PlayIntermissionMusic();
                                    }
                                }
                            }
                        }
                    }

                    // Next caller after providing an answer.
                    if (__instance.currentCallerID + 1 < __instance.callers.Length)
                    {
                        LoggingHelper.DebugLog("Started new coroutine for new caller. (Submit Answer)");

                        // OLD: __instance.StartCoroutine(__instance.NewCallRoutine()); 
                        __instance.StartCoroutine(newCallRoutineDefaultValues);
                        GlobalVariables.mainCanvasScript.NoCallerWindow();
                    }

                    if (GlobalVariables.isXmasDLC && __instance.currentCallerID == __instance.callers.Length - 4)
                    {
                        GlobalVariables.mainCanvasScript.cameraAnimator.SetBool(XmasTension, true);
                    }
                    else
                    {
                        GlobalVariables.mainCanvasScript.cameraAnimator.SetBool(XmasTension, false);
                    }
                }

                return false; // Skip the original function
            }
        }

        [HarmonyLib.HarmonyPatch(typeof(SubmitWindowBehavior), "SubmitRoutine")]
        public static class SubmitRoutinePatch
        {
            /// <summary>
            /// Changes the SubmitWindowBehavior to play intermission music after finishing.
            /// </summary>
            /// <param name="__instance"> Caller of function. </param>
            /// <param name="__result"> Coroutine to call </param>
            // ReSharper disable once UnusedMember.Local
            // ReSharper disable once RedundantAssignment
            private static bool Prefix(SubmitWindowBehavior __instance, ref IEnumerator __result)
            {
                __result = SubmitRoutine(__instance);

                return false; // Skip original function.
            }

            private static IEnumerator SubmitRoutine(SubmitWindowBehavior __instance)
            {
                bool permissionError = false;

                if (CustomCampaignGlobal.InCustomCampaign)
                {
                    TimerCallerHelper.StopTimedCallerTimer();
                    TimerCallerHelper.HideCallerTimerUI();

                    // Checks for the ARG if any achievements need to be unlocked.
                    InGameAchievementPatches.CheckARGAchievementsSubmit();
                }

                SubmitWindowBehavior submitWindowBehavior = __instance;

                if (submitWindowBehavior.answerToSubmit == null)
                {
                    GlobalVariables.mainCanvasScript.CreateError("ERROR: INSUFFICIENT PERMISSIONS.");

                    permissionError = true;
                }
                else
                {
                    submitWindowBehavior.submitButton.SetActive(false);
                    submitWindowBehavior.loadingText.SetActive(true);

                    if (GlobalVariables.arcadeMode)
                    {
                        CallerController callerController = GlobalVariables.callerControllerScript;

                        if (callerController.callTimerRoutine != null)
                        {
                            callerController.StopCoroutine(callerController.callTimerRoutine);

                            callerController.callTimerRoutine = null;

                            LoggingHelper.DebugLog("Stopped the arcade call timer routine.",
                                LoggingHelper.LoggingCategory.ARCADE);
                        }

                        if (CustomCampaignGlobal.InCustomCampaign)
                        {
                            (bool foundModifier, VariableChanged<bool> value) arcadeSubmitAnswerAreLockedIn =
                                CustomCampaignGlobal.GetActiveModifierValue(c => c.ArcadeSubmitAnswerAreLockedIn,
                                    vCs => vCs.HasChanged);

                            if (arcadeSubmitAnswerAreLockedIn.foundModifier
                                && arcadeSubmitAnswerAreLockedIn.value.Data)
                            {
                                submitWindowBehavior.gameObject.transform.Find("WindowsBar").Find("CloseButton")
                                    .gameObject.SetActive(false);
                            }
                        }
                    }

                    yield return new WaitForSeconds(Random.Range(4, 6));

                    GlobalVariables.callerControllerScript.SubmitAnswer(submitWindowBehavior.answerToSubmit);

                    if (!GlobalVariables.arcadeMode)
                    {
                        GlobalVariables.mainCanvasScript.CreateError("INFO SUCCESSFULLY SENT TO CLIENT. GOOD JOB!");
                    }
                    else
                    {
                        submitWindowBehavior.gameObject.transform.Find("WindowsBar").Find("CloseButton")
                            .gameObject.SetActive(true);
                    }

                    GlobalVariables.UISoundControllerScript.PlayUISound(GlobalVariables.UISoundControllerScript
                        .correctSound);

                    GlobalVariables.musicControllerScript.StopMusic();
                    GlobalVariables.UISoundControllerScript.StopUISoundLooping();

                    submitWindowBehavior.submitButton.SetActive(true);
                    submitWindowBehavior.loadingText.SetActive(false);
                    submitWindowBehavior.gameObject.SetActive(false);
                }

                // Disabled in arcade mode. (For now)
                if (CustomCampaignGlobal.InCustomCampaign)
                {
                    CustomCampaign customCampaign = CustomCampaignGlobal.GetActiveCustomCampaign();

                    if (customCampaign == null)
                    {
                        yield break;
                    }

                    if (!permissionError)
                    {
                        if (!GlobalVariables.arcadeMode)
                        {
                            if (customCampaign.CustomIntermissionMusic.Count >= 0)
                            {
                                LoggingHelper.DebugLog("Playing intermission music...");
                                IntermissionMusicHelper.PlayIntermissionMusic();
                            }
                        }
                        else if (GlobalVariables.arcadeMode)
                        {
                            if (customCampaign.CustomIntermissionMusic.Count >= 0)
                            {
                                (bool foundModifier, VariableChanged<bool> value)
                                    enableIntermissionMusicInArcadeMode =
                                        CustomCampaignGlobal.GetActiveModifierValue(c =>
                                                c.EnableIntermissionMusicInArcadeMode,
                                            vSb => vSb.HasChanged);

                                if (enableIntermissionMusicInArcadeMode.foundModifier
                                    && enableIntermissionMusicInArcadeMode.value.Data)
                                {
                                    LoggingHelper.DebugLog("Playing intermission music... (Arcade)");
                                    IntermissionMusicHelper.PlayIntermissionMusic();
                                }
                            }
                        }
                    }
                }
            }
        }
    }
}