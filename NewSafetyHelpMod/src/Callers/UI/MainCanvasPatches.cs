using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using MelonLoader;
using NewSafetyHelp.ARG;
using NewSafetyHelp.ARG.Achievements;
using NewSafetyHelp.Audio.Music.Arcade;
using NewSafetyHelp.Audio.Music.Intermission;
using NewSafetyHelp.Callers.CallerModel;
using NewSafetyHelp.CustomCampaignSystem;
using NewSafetyHelp.CustomCampaignSystem.Arcade;
using NewSafetyHelp.CustomCampaignSystem.ArcadeCallerModule;
using NewSafetyHelp.CustomCampaignSystem.CustomCampaignModel;
using NewSafetyHelp.CustomCampaignSystem.Helper.AccuracyHelpers;
using NewSafetyHelp.CustomCampaignSystem.Hint;
using NewSafetyHelp.CustomCampaignSystem.Modifier.Data;
using NewSafetyHelp.CustomDesktop;
using NewSafetyHelp.ImportFiles;
using NewSafetyHelp.InGameSettings;
using NewSafetyHelp.LoggingSystem;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace NewSafetyHelp.Callers.UI
{
    public static class MainCanvasPatches
    {
        // Cached animator lookups.
        private static readonly int Glitch = Animator.StringToHash("glitch");

        private static readonly List<string> DefaultDayNames = new List<string>
            { "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday" };

        [HarmonyLib.HarmonyPatch(typeof(MainCanvasBehavior), "WriteDayString")]
        public static class WriteDayStringPatch
        {
            /// <summary>
            /// Patches the main canvas day string function to use custom day strings.
            /// </summary>
            /// <param name="__result"> Result of the function. </param> 
            // ReSharper disable once UnusedMember.Local
            private static bool Prefix(ref string __result)
            {
                if (!GlobalVariables.isXmasDLC && !CustomCampaignGlobal.InCustomCampaign)
                {
                    if (GlobalVariables.arcadeMode)
                    {
                        __result = "Arcade Mode";
                    }

                    __result = DefaultDayNames[GlobalVariables.currentDay - 1];
                }
                else if (GlobalVariables.isXmasDLC && !CustomCampaignGlobal.InCustomCampaign)
                {
                    switch (GlobalVariables.currentDay)
                    {
                        case 1:
                            __result = "3 Days Until Christmas";
                            break;

                        case 2:
                            __result = "2 Days Until Christmas";
                            break;

                        case 3:
                            __result = "1 Day Until Christmas";
                            break;

                        case 4:
                            __result = "Christmas Day";
                            break;
                    }
                }
                else if (CustomCampaignGlobal.InCustomCampaign) // Custom Campaign Values
                {
                    CustomCampaign currentCustomCampaign = CustomCampaignGlobal.GetActiveCustomCampaign();

                    if (currentCustomCampaign != null)
                    {
                        string dayString;

                        // Campaign find campaign.
                        if (currentCustomCampaign.CampaignDayStrings.Count > 0)
                        {
                            if (GlobalVariables.currentDay > currentCustomCampaign.CampaignDayStrings.Count
                                || currentCustomCampaign.CampaignDays > currentCustomCampaign.CampaignDayStrings.Count)
                            {
                                LoggingHelper.WarningLog(
                                    "Amount of day strings does not correspond with the max amount of days for the custom campaign. " +
                                    "Using default values.");
                                dayString = DefaultDayNames[(GlobalVariables.currentDay - 1) % DefaultDayNames.Count];
                            }
                            else
                            {
                                dayString = currentCustomCampaign.CampaignDayStrings[
                                    (GlobalVariables.currentDay - 1) % currentCustomCampaign.CampaignDayStrings.Count];
                            }
                        }
                        else
                        {
                            dayString = DefaultDayNames[(GlobalVariables.currentDay - 1) % DefaultDayNames.Count];
                        }

                        (bool foundModifier, List<string> value) daysStrings =
                            CustomCampaignGlobal.GetActiveModifierValue(
                                c => c.DayTitleStrings,
                                v => v != null && v.Count > 0);

                        (bool foundModifier, List<int> value) unlockDays = CustomCampaignGlobal.GetActiveModifierValue(
                            c => c.UnlockDays,
                            v => v != null && v.Count > 0);

                        // Modifier
                        if (daysStrings.foundModifier)
                        {
                            // If conditional days, but we don't have enough day strings for amount of unlocked days.
                            // (And only if the campaign didn't provide one)
                            if (unlockDays.value != null
                                && daysStrings.value.Count != unlockDays.value.Count
                                && string.IsNullOrEmpty(dayString))
                            {
                                LoggingHelper.WarningLog(
                                    "Amount of day strings does not correspond with the max amount of days for the custom campaign. " +
                                    "Using default values.");
                                dayString = DefaultDayNames[(GlobalVariables.currentDay - 1) % DefaultDayNames.Count];
                            }
                            else
                            {
                                // General Days, we simply display what we can.
                                if (unlockDays.value == null)
                                {
                                    if (currentCustomCampaign.CampaignDays > daysStrings.value.Count)
                                    {
                                        LoggingHelper.WarningLog(
                                            "Amount of day strings does not correspond with the max amount of days for the custom campaign. " +
                                            "Using modulated values.");
                                    }

                                    // We simply pick what best fits.
                                    dayString = daysStrings.value[
                                        (GlobalVariables.currentDay - 1) %
                                        daysStrings.value.Count];
                                }
                                else // Not General (Conditional Modifier)
                                {
                                    // If we don't have enough to show.
                                    if (daysStrings.value.Count != unlockDays.value.Count)
                                    {
                                        LoggingHelper.WarningLog(
                                            "Amount of day strings does not correspond with the max amount of days for the custom campaign. " +
                                            "Using modulated values.");
                                        dayString = daysStrings.value[
                                            (GlobalVariables.currentDay - 1) % daysStrings.value.Count];
                                    }
                                    else // We do have enough days.
                                    {
                                        int indexUnlockDay = unlockDays.value.IndexOf(GlobalVariables.currentDay);

                                        if (indexUnlockDay != -1)
                                        {
                                            dayString = daysStrings.value[indexUnlockDay];
                                        }
                                    }
                                }
                            }
                        }

                        if (string.IsNullOrEmpty(dayString)) // If empty, we provide a default one.
                        {
                            dayString = DefaultDayNames[(GlobalVariables.currentDay - 1) % DefaultDayNames.Count];
                        }

                        if (!string.IsNullOrEmpty(
                                dayString)) // Update if not empty. It should if nothing went wrong always work.
                        {
                            __result = dayString;
                        }
                    }
                    else
                    {
                        LoggingHelper.WarningLog("Was unable of finding the current campaign. " +
                                                 "Defaulting to default values.");

                        __result = DefaultDayNames[GlobalVariables.currentDay - 1];
                    }
                }
                else
                {
                    __result = "Default";
                }

                return false; // Skip function with false.
            }
        }


        [HarmonyLib.HarmonyPatch(typeof(MainCanvasBehavior), "StartSoftwareRoutine")]
        public static class SoftwareRoutinePatches
        {
            private static readonly MethodInfo LoadVarsMethod = typeof(MainCanvasBehavior).GetMethod("LoadVars",
                BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);

            private static readonly MethodInfo PopulateEntriesListMethod = typeof(MainCanvasBehavior).GetMethod(
                "PopulateEntriesList",
                BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);

            private static readonly MethodInfo WriteDayStringMethod = typeof(MainCanvasBehavior).GetMethod(
                "WriteDayString",
                BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);

            private static readonly FieldInfo StartingSize = typeof(TextSizer).GetField(
                "startingSize",
                BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public | BindingFlags.Static);

            private static readonly FieldInfo MyImage = typeof(AdhereToPalette).GetField(
                "myImage",
                BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public | BindingFlags.Static);

            /// <summary>
            /// Patches start software routine to work better with custom campaigns.
            /// </summary>
            /// <param name="__instance"> Caller of function. </param>
            /// <param name="__result"> Coroutine of function to be called after wards </param>
            // ReSharper disable once UnusedMember.Local
            // ReSharper disable once RedundantAssignment
            private static bool Prefix(MainCanvasBehavior __instance, ref IEnumerator __result)
            {
                EndDayRoutinePatch.IsDayEnding = false; // Reset it, if not reset yet.

                __result = StartSoftwareRoutine(__instance);

                return false; // Skip function with false.
            }

            private static IEnumerator StartSoftwareRoutine(MainCanvasBehavior __instance)
            {
                if (LoadVarsMethod == null || PopulateEntriesListMethod == null || WriteDayStringMethod == null)
                {
                    LoggingHelper.ReflectionError(nameof(LoadVarsMethod),
                        nameof(PopulateEntriesListMethod), nameof(WriteDayStringMethod));
                    yield break;
                }

                MainCanvasBehavior mainCanvasBehavior = __instance;

                yield return null;

                LoadVarsMethod.Invoke(mainCanvasBehavior, null);
                PopulateEntriesListMethod.Invoke(mainCanvasBehavior, null);

                if (!GlobalVariables.arcadeMode && GlobalVariables.currentDay == 7
                                                && !CustomCampaignGlobal.InCustomCampaign)
                {
                    mainCanvasBehavior.trialScreen.SetActive(true);
                    mainCanvasBehavior.postProcessVolume.profile = mainCanvasBehavior.scaryProcessProfile;
                }
                else if (CustomCampaignGlobal.InCustomCampaign) // Custom Campaign Last Day
                {
                    // Currently just skips it.
                }

                if (GlobalVariables.isXmasDLC && (bool)(Object)GlobalVariables.cheerMeterScript)
                {
                    GlobalVariables.cheerMeterScript.UpdateMeterVisuals();
                }

                GlobalVariables.introIsPlaying = true;
                mainCanvasBehavior.clockedIn = false;
                GlobalVariables.callerControllerScript.callersToday = 0;
                GlobalVariables.callerControllerScript.correctCallsToday = 0;

                // So that the accuracy caller knows where to start.
                if (CustomCampaignGlobal.InCustomCampaign)
                {
                    AccuracyCallerHelper.StartOfDayCallerID = GlobalVariables.callerControllerScript.currentCallerID;

                    CustomCampaign customCampaign = CustomCampaignGlobal.GetActiveCustomCampaign();

                    if (customCampaign == null)
                    {
                        LoggingHelper.CampaignNullError();
                        yield break;
                    }

                    ARGHelper.InitializeInGameARG();

                    (bool foundModifier, VariableChanged<Sprite> value) inGameProgramIconVC =
                        CustomCampaignGlobal.GetActiveModifierValue(c => c.InGameProgramIcon,
                            vCs => vCs.HasChanged);

                    (bool foundModifier, VariableChanged<bool> value) inGameProgramIconCenter =
                        CustomCampaignGlobal.GetActiveModifierValue(c => c.InGameProgramIconCenter,
                            vCs => vCs.HasChanged);

                    GameObject inGameProgramIcon = GameObject.Find("MainCanvas/Panel/WindowsBar/ProgramLogo");

                    if (inGameProgramIcon == null)
                    {
                        LoggingHelper.ErrorLog("Could not find Program Logo to change.");
                        yield break;
                    }

                    if (inGameProgramIconVC.foundModifier)
                    {
                        inGameProgramIcon.GetComponent<Image>().sprite = inGameProgramIconVC.value.Data;
                    }

                    if (inGameProgramIconCenter.foundModifier && inGameProgramIconCenter.value.Data)
                    {
                        inGameProgramIcon.GetComponent<RectTransform>().pivot = new Vector2(0.75f, 0.75f);
                    }

                    (bool foundModifier, VariableChanged<Sprite> value) inGamePhoneIcon =
                        CustomCampaignGlobal.GetActiveModifierValue(c => c.InGamePhoneIcon,
                            vCs => vCs.HasChanged);

                    (bool foundModifier, VariableChanged<bool> value) inGamePhoneIconCenter =
                        CustomCampaignGlobal.GetActiveModifierValue(c => c.InGamePhoneIconCenter,
                            vCs => vCs.HasChanged);

                    GameObject mainCanvas = GameObject.Find("MainCanvas");

                    if (inGamePhoneIconCenter.foundModifier)
                    {
                        // MainCanvas/CallPopup/WindowsBar/ProgramLogo
                        mainCanvas.transform.GetChild(3).GetChild(0).GetChild(2).GetComponent<RectTransform>().pivot =
                            new Vector2(0.75f, 0.75f);
                    }

                    if (inGamePhoneIcon.foundModifier)
                    {
                        // MainCanvas/CallPopup/WindowsBar/ProgramLogo
                        mainCanvas.transform.GetChild(3).GetChild(0).GetChild(2).GetComponent<Image>().sprite =
                            inGamePhoneIcon.value.Data;

                        // MainCanvas/CallPopup/IncomingCall/Image
                        mainCanvas.transform.GetChild(3).GetChild(1).GetChild(0).GetComponent<Image>().sprite =
                            inGamePhoneIcon.value.Data;
                    }

                    (bool foundModifier, VariableChanged<string> value) incomingCallTitle =
                        CustomCampaignGlobal.GetActiveModifierValue(c => c.IncomingCallTitle,
                            vCs => vCs.HasChanged);

                    if (incomingCallTitle.foundModifier)
                    {
                        // MainCanvas/CallPopup/WindowsBar/ProgramTitle
                        GameObject.Find("MainCanvas").transform.GetChild(3).GetChild(0).GetChild(3)
                            .GetComponent<TextMeshProUGUI>().text = incomingCallTitle.value.Data;
                    }

                    (bool foundModifier, VariableChanged<string> value) incomingCallLabel =
                        CustomCampaignGlobal.GetActiveModifierValue(c => c.IncomingCallLabel,
                            vCs => vCs.HasChanged);

                    if (incomingCallLabel.foundModifier)
                    {
                        // MainCanvas/CallPopup/IncomingCall/IncomingText
                        GameObject.Find("MainCanvas").transform.GetChild(3).GetChild(1).GetChild(1)
                            .GetComponent<TextMeshProUGUI>().text = incomingCallLabel.value.Data;
                    }

                    (bool foundModifier, VariableChanged<string> value) incomingCallAnswerButtonText =
                        CustomCampaignGlobal.GetActiveModifierValue(c => c.IncomingCallAnswerButtonText,
                            vCs => vCs.HasChanged);

                    if (incomingCallAnswerButtonText.foundModifier)
                    {
                        // MainCanvas/CallPopup/IncomingCall/AnswerButton/Text (TMP)
                        GameObject.Find("MainCanvas").transform.GetChild(3).GetChild(1).GetChild(2).GetChild(0)
                            .GetComponent<TextMeshProUGUI>().text = incomingCallAnswerButtonText.value.Data;
                    }

                    (bool foundModifier, VariableChanged<Sprite> value) incomingCallAnswerButtonImage =
                        CustomCampaignGlobal.GetActiveModifierValue(c => c.IncomingCallAnswerButtonImage,
                            vCs => vCs.HasChanged);

                    if (incomingCallAnswerButtonImage.foundModifier)
                    {
                        // MainCanvas/CallPopup/IncomingCall/AnswerButton/Image
                        GameObject.Find("MainCanvas").transform.GetChild(3).GetChild(1).GetChild(2).GetChild(1)
                            .GetComponent<Image>().sprite = incomingCallAnswerButtonImage.value.Data;
                    }

                    (bool foundModifier, VariableChanged<RichAudioClip> value) inGameLogoFadeInAudio =
                        CustomCampaignGlobal.GetActiveModifierValue(c => c.InGameLogoFadeInAudio,
                            vCs => vCs.HasChanged);

                    if (inGameLogoFadeInAudio.foundModifier)
                    {
                        // MainCanvas/Panel/SoftwareIntroPanel/LogoAnimation

                        AudioSource logoAudioSource = GameObject.Find("MainCanvas").transform.GetChild(0).GetChild(12)
                            .GetChild(1)
                            .GetComponent<AudioSource>();

                        logoAudioSource.clip = inGameLogoFadeInAudio.value.Data.clip;
                        logoAudioSource.volume = inGameLogoFadeInAudio.value.Data.volume;
                    }

                    (bool foundModifier, VariableChanged<string> value) submitWindowTitle =
                        CustomCampaignGlobal.GetActiveModifierValue(c => c.SubmitWindowTitle,
                            vCs => vCs.HasChanged);

                    if (submitWindowTitle.foundModifier)
                    {
                        // MainCanvas/SubmitAnswerPopup/WindowsBar/ProgramTitle
                        GameObject.Find("MainCanvas").transform.GetChild(2).GetChild(0).GetChild(3)
                            .GetComponent<TextMeshProUGUI>().text = submitWindowTitle.value.Data;
                    }

                    (bool foundModifier, VariableChanged<string> value) submitWindowText =
                        CustomCampaignGlobal.GetActiveModifierValue(c => c.SubmitWindowText,
                            vCs => vCs.HasChanged);

                    if (submitWindowText.foundModifier)
                    {
                        // MainCanvas/SubmitAnswerPopup/Text (TMP)
                        GameObject.Find("MainCanvas").transform.GetChild(2).GetChild(1)
                            .GetComponent<TextMeshProUGUI>().text = submitWindowText.value.Data;
                    }

                    (bool foundModifier, VariableChanged<Sprite> value) submitWindowIcon =
                        CustomCampaignGlobal.GetActiveModifierValue(c => c.SubmitWindowIcon,
                            vCs => vCs.HasChanged);

                    if (submitWindowIcon.foundModifier)
                    {
                        // MainCanvas/SubmitAnswerPopup/WindowsBar/ProgramLogo
                        GameObject.Find("MainCanvas").transform.GetChild(2).GetChild(0).GetChild(2)
                            .GetComponent<Image>().sprite = submitWindowIcon.value.Data;
                    }

                    // Change Animation
                    (bool foundModifier, VariableChanged<List<Sprite>> value) clockInLogoAnimation =
                        CustomCampaignGlobal.GetActiveModifierValue(c => c.ClockInLogoAnimation,
                            vCs => vCs.HasChanged);

                    if (clockInLogoAnimation.foundModifier)
                    {
                        GameObject logoAnimationGO =
                            GameObject.Find("MainCanvas/Panel/SoftwareIntroPanel/LogoAnimation");

                        logoAnimationGO.GetComponent<Animator>().enabled = false;
                    }

                    (bool foundModifier, VariableChanged<List<Sprite>> value) clockInAnimation =
                        CustomCampaignGlobal.GetActiveModifierValue(c => c.ClockInAnimation,
                            vCs => vCs.HasChanged);

                    (bool foundModifier, VariableChanged<float> value) clockInAnimationDuration =
                        CustomCampaignGlobal.GetActiveModifierValue(c => c.ClockInAnimationDuration,
                            vCs => vCs.HasChanged);

                    (bool foundModifier, VariableChanged<float> value) clockInAnimationScale =
                        CustomCampaignGlobal.GetActiveModifierValue(c => c.ClockInAnimationScale,
                            vCs => vCs.HasChanged);

                    if (clockInAnimation.foundModifier)
                    {
                        GameObject clockInAnimationGO =
                            GameObject.Find("MainCanvas/Panel").transform.GetChild(12).GetChild(0).gameObject;

                        clockInAnimationGO.GetComponent<Animator>().enabled = false;

                        float animationDuration = 2.25f;

                        if (clockInAnimationDuration.foundModifier)
                        {
                            animationDuration = clockInAnimationDuration.value.Data;
                        }

                        Image clockInAnimationImage = clockInAnimationGO.GetComponent<Image>();

                        clockInAnimationImage.preserveAspect = true;

                        __instance.StartCoroutine(
                            CustomClockInAnimation(clockInAnimationImage, clockInAnimation.value.Data,
                                animationDuration));
                    }

                    if (clockInAnimationScale.foundModifier)
                    {
                        GameObject clockInAnimationGO =
                            GameObject.Find("MainCanvas/Panel").transform.GetChild(12).GetChild(0).gameObject;

                        RectTransform clockInAnimationRectTransform = clockInAnimationGO.GetComponent<RectTransform>();

                        clockInAnimationRectTransform.sizeDelta *= clockInAnimationScale.value.Data;
                    }

                    // Hint System
                    (bool foundModifier, VariableChanged<bool> value) enableDayStartHint =
                        CustomCampaignGlobal.GetActiveModifierValue(c => c.EnableDayStartHint,
                            vCs => vCs.HasChanged);

                    if (enableDayStartHint.foundModifier
                        && enableDayStartHint.value.Data)
                    {
                        GameObject softwareIntroGameObject =
                            GameObject.Find("MainCanvas/Panel").transform.Find("SoftwareIntroPanel").gameObject;

                        GameObject clockInPanel = softwareIntroGameObject.transform.GetChild(0).gameObject;

                        // ClockInElements/ClockInButton
                        GameObject clockInButton = clockInPanel.transform.GetChild(0).GetChild(2).gameObject;

                        clockInPanel.transform.position = new Vector3(0.01f, 0.5f, 0);

                        // Now we create the hint space.
                        GameObject hintGameObject = Object.Instantiate(clockInButton,
                            clockInPanel.transform);

                        hintGameObject.name = "HintSystemUIParent";

                        Object.Destroy(hintGameObject.GetComponent<Button>());

                        Object.Destroy(hintGameObject.GetComponent<SwapCursorHoverDisplayer>());

                        hintGameObject.transform.localPosition = new Vector3(-0.0025f, -250f, 0);

                        RectTransform hintRectTransform = hintGameObject.GetComponent<RectTransform>();

                        hintRectTransform.offsetMax = new Vector2(170.9825f, -200f);
                        hintRectTransform.offsetMin = new Vector2(-170.9875f, -304f);

                        // Color
                        hintGameObject.AddComponent<HintStartScript>();

                        // Hint For The Day Text
                        GameObject hintText = hintGameObject.transform.GetChild(0).gameObject;
                        hintText.name = "HintTextContent";

                        RectTransform hintTextRectTransform = hintText.GetComponent<RectTransform>();

                        hintTextRectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, 260f);
                        hintTextRectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, 90f);

                        Vector3 hintTextPosition = new Vector3(40, -20, 0);

                        (bool foundModifier, VariableChanged<float> value) hintForDayPadX =
                            CustomCampaignGlobal.GetActiveModifierValue(c => c.HintForDayPadX,
                                vCs => vCs.HasChanged);

                        if (hintForDayPadX.foundModifier)
                        {
                            hintTextPosition += new Vector3(hintForDayPadX.value.Data, 0, 0);
                        }

                        (bool foundModifier, VariableChanged<float> value) hintForDayY =
                            CustomCampaignGlobal.GetActiveModifierValue(c => c.HintForDayPadY,
                                vCs => vCs.HasChanged);

                        if (hintForDayY.foundModifier)
                        {
                            hintTextPosition += new Vector3(0, hintForDayY.value.Data, 0);
                        }

                        hintTextRectTransform.localPosition = hintTextPosition;

                        TextSizer hintTextSizer = hintText.GetComponent<TextSizer>();

                        StartingSize.SetValue(hintTextSizer, 20);

                        TextMeshProUGUI hintTextComponent = hintText.GetComponent<TextMeshProUGUI>();

                        (bool foundModifier, VariableChanged<float> value) hintForTheDayFontSize =
                            CustomCampaignGlobal.GetActiveModifierValue(c => c.HintForTheDayFontSize,
                                vCs => vCs.HasChanged);

                        if (hintForTheDayFontSize.foundModifier)
                        {
                            hintTextComponent.fontSize = hintForTheDayFontSize.value.Data;
                        }
                        else
                        {
                            hintTextComponent.fontSize = 20;
                        }

                        (bool foundModifier, VariableChanged<bool> value) hintAllowGoOffScreen =
                            CustomCampaignGlobal.GetActiveModifierValue(c => c.HintAllowGoOffScreen,
                                vCs => vCs.HasChanged);

                        if (hintAllowGoOffScreen.foundModifier
                            && hintAllowGoOffScreen.value.Data)
                        {
                            hintTextComponent.overflowMode = TextOverflowModes.Overflow;
                        }
                        else
                        {
                            hintTextComponent.overflowMode = TextOverflowModes.Ellipsis;
                        }

                        hintTextComponent.verticalAlignment = VerticalAlignmentOptions.Top;

                        (bool foundModifier, VariableChanged<List<string>> value) hintForTheDay =
                            CustomCampaignGlobal.GetActiveModifierValue(c => c.HintForTheDay,
                                vCs => vCs.HasChanged);

                        if (hintForTheDay.foundModifier
                            && hintForTheDay.value.HasChanged)
                        {
                            (bool foundModifier, VariableChanged<List<float>> value) hintChances =
                                CustomCampaignGlobal.GetActiveModifierValue(c => c.HintChances,
                                    vCs => vCs.HasChanged);

                            string hintString = HintHelper.GetHintFromList(hintForTheDay, hintChances);

                            if (hintString.Length <= 33)
                            {
                                hintTextComponent.verticalAlignment = VerticalAlignmentOptions.Baseline;
                            }

                            hintTextComponent.text = hintString;
                        }
                        else
                        {
                            hintTextComponent.text = HintHelper.GetRandomHint();
                        }

                        // Hint Title
                        (bool foundModifier, VariableChanged<List<string>> value) hintTitle =
                            CustomCampaignGlobal.GetActiveModifierValue(c => c.HintTitle,
                                vCs => vCs.HasChanged);

                        if (hintTitle.foundModifier
                            && hintTitle.value.HasChanged)
                        {
                            GameObject hintTitleGameObject = Object.Instantiate(hintText, hintText.transform.parent);

                            hintTitleGameObject.name = "HintTitle";

                            Vector3 hintTitlePosition = new Vector3(-20, 35, 0);

                            (bool foundModifier, VariableChanged<float> value) hintTitlePadX =
                                CustomCampaignGlobal.GetActiveModifierValue(c => c.HintTitlePadX,
                                    vCs => vCs.HasChanged);

                            if (hintTitlePadX.foundModifier)
                            {
                                hintTitlePosition += new Vector3(hintTitlePadX.value.Data, 0, 0);
                            }

                            (bool foundModifier, VariableChanged<float> value) hintTitlePadY =
                                CustomCampaignGlobal.GetActiveModifierValue(c => c.HintTitlePadY,
                                    vCs => vCs.HasChanged);

                            if (hintTitlePadY.foundModifier)
                            {
                                hintTitlePosition += new Vector3(0, hintTitlePadY.value.Data, 0);
                            }

                            hintTitleGameObject.transform.localPosition = hintTitlePosition;

                            (bool foundModifier, VariableChanged<float> value) hintTitleFontSize =
                                CustomCampaignGlobal.GetActiveModifierValue(c => c.HintTitleFontSize,
                                    vCs => vCs.HasChanged);

                            if (hintTitleFontSize.foundModifier)
                            {
                                hintTitleGameObject.GetComponent<TextMeshProUGUI>().fontSize =
                                    hintTitleFontSize.value.Data;

                                TextSizer hintTitleTextSizer = hintTitleGameObject.GetComponent<TextSizer>();

                                StartingSize.SetValue(hintTitleTextSizer, hintTitleFontSize.value.Data);
                            }
                            else
                            {
                                hintTitleGameObject.GetComponent<TextMeshProUGUI>().fontSize = 20;

                                TextSizer hintTitleTextSizer = hintTitleGameObject.GetComponent<TextSizer>();

                                StartingSize.SetValue(hintTitleTextSizer, 20);
                            }

                            hintTitleGameObject.GetComponent<TextMeshProUGUI>().fontWeight = FontWeight.Bold;
                            hintTitleGameObject.GetComponent<TextMeshProUGUI>().fontStyle = FontStyles.Bold;
                            hintTitleGameObject.GetComponent<TextMeshProUGUI>().verticalAlignment =
                                VerticalAlignmentOptions.Middle;

                            hintTitleGameObject.GetComponent<TextMeshProUGUI>().text =
                                hintTitle.value.Data[Random.Range(0, hintTitle.value.Data.Count)];
                        }

                        // Hint Text changes afterward:
                        (bool foundModifier, VariableChanged<bool> value) hintForTheDayAlignLeft =
                            CustomCampaignGlobal.GetActiveModifierValue(c => c.HintForTheDayAlignLeft,
                                vCs => vCs.HasChanged);

                        if (hintForTheDayAlignLeft.foundModifier && hintForTheDayAlignLeft.value.Data)
                        {
                            hintTextComponent.horizontalAlignment = HorizontalAlignmentOptions.Left;
                        }

                        // Create Border around Image
                        GameObject hintImageBorder = new GameObject("HintImageBorder");
                        hintImageBorder.transform.SetParent(hintGameObject.transform);

                        RectTransform hintImageBorderRectTransform = hintImageBorder.AddComponent<RectTransform>();
                        hintImageBorderRectTransform.localPosition = new Vector3(-130, 0, 0);

                        (bool foundModifier, VariableChanged<float> value) scaleImageHint =
                            CustomCampaignGlobal.GetActiveModifierValue(c => c.ScaleImageHint,
                                vCs => vCs.HasChanged);

                        if (scaleImageHint.foundModifier
                            && scaleImageHint.value.HasChanged)
                        {
                            hintImageBorderRectTransform.sizeDelta = new Vector2(scaleImageHint.value.Data + 0.1f,
                                scaleImageHint.value.Data + 0.1f);
                        }
                        else
                        {
                            hintImageBorderRectTransform.sizeDelta = new Vector2(1.1f, 1.1f);
                        }

                        (bool foundModifier, VariableChanged<bool> value) enableHintImageBorder =
                            CustomCampaignGlobal.GetActiveModifierValue(c => c.EnableHintImageBorder,
                                vCs => vCs.HasChanged);

                        if (enableHintImageBorder.foundModifier
                            && enableHintImageBorder.value.Data)
                        {
                            hintImageBorder.AddComponent<CanvasRenderer>();
                            Image hintImageBorderComponent = hintImageBorder.AddComponent<Image>();

                            (bool foundModifier, VariableChanged<Sprite> value) hintImageBorderModifierValue =
                                CustomCampaignGlobal.GetActiveModifierValue(c => c.HintImageBorder,
                                    vCs => vCs.HasChanged);

                            if (hintImageBorderModifierValue.foundModifier)
                            {
                                hintImageBorderComponent.sprite = hintImageBorderModifierValue.value.Data;
                            }
                            else
                            {
                                hintImageBorderComponent.sprite = EmbedLoader.Frame;
                            }

                            // Adhere to color palette.
                            AdhereToPalette hintImageBorderAdhereToColorPalette =
                                hintImageBorder.AddComponent<AdhereToPalette>();
                            hintImageBorderAdhereToColorPalette.colorSwatchInt = 3;

                            MyImage.SetValue(hintImageBorderAdhereToColorPalette, hintImageBorderComponent);
                        }

                        // Hint Image Background
                        GameObject hintImageBackground = new GameObject("HintImageBackground");
                        hintImageBackground.transform.SetParent(hintImageBorder.transform);

                        RectTransform hintImageBackgroundRectTransform =
                            hintImageBackground.AddComponent<RectTransform>();
                        hintImageBackgroundRectTransform.localPosition = new Vector3(0, 0, 0);
                        hintImageBackgroundRectTransform.sizeDelta = new Vector2(1, 1);

                        (bool foundModifier, VariableChanged<bool> value) disableHintImageBackground =
                            CustomCampaignGlobal.GetActiveModifierValue(c => c.DisableHintImageBackground,
                                vCs => vCs.HasChanged);

                        if (!disableHintImageBackground.foundModifier
                            || !disableHintImageBackground.value.Data)
                        {
                            hintImageBackground.AddComponent<CanvasRenderer>();
                            Image hintImageBackgroundComponent = hintImageBackground.AddComponent<Image>();

                            // Adhere to color palette.
                            AdhereToPalette hintImageBackgroundAdhereToColorPalette =
                                hintImageBackground.AddComponent<AdhereToPalette>();
                            hintImageBackgroundAdhereToColorPalette.colorSwatchInt = 0;

                            MyImage.SetValue(hintImageBackgroundAdhereToColorPalette, hintImageBackgroundComponent);
                        }

                        // Hint Image
                        GameObject hintImage = new GameObject("HintImage");
                        hintImage.transform.SetParent(hintImageBackground.transform);

                        RectTransform hintImageRectTransform = hintImage.AddComponent<RectTransform>();

                        hintImageRectTransform.localPosition = new Vector3(0, 0, 0);

                        if (scaleImageHint.foundModifier
                            && scaleImageHint.value.HasChanged)
                        {
                            hintImageRectTransform.sizeDelta = new Vector2(scaleImageHint.value.Data,
                                scaleImageHint.value.Data);

                            if (!disableHintImageBackground.foundModifier
                                || !disableHintImageBackground.value.Data)
                            {
                                hintImageBackgroundRectTransform.sizeDelta = new Vector2(scaleImageHint.value.Data,
                                    scaleImageHint.value.Data);
                            }
                        }
                        else
                        {
                            hintImageRectTransform.sizeDelta = new Vector2(1, 1f);
                        }

                        hintImage.AddComponent<CanvasRenderer>();
                        Image hintImageComponent = hintImage.AddComponent<Image>();

                        (bool foundModifier, VariableChanged<List<Sprite>> value) animatedHintImage =
                            CustomCampaignGlobal.GetActiveModifierValue(c => c.AnimatedHintImage,
                                vCs => vCs.HasChanged);

                        if (animatedHintImage.foundModifier && animatedHintImage.value.HasChanged)
                        {
                            HintAnimatedImage hintAnimatedImage = hintImage.AddComponent<HintAnimatedImage>();
                            hintAnimatedImage.animatedSprites = animatedHintImage.value.Data;
                            hintAnimatedImage.hintImageComponent = hintImageComponent;
                        }
                        else
                        {
                            (bool foundModifier, VariableChanged<List<Sprite>> value) imageHintForTheDay =
                                CustomCampaignGlobal.GetActiveModifierValue(c => c.ImageHintForTheDay,
                                    vCs => vCs.HasChanged);

                            if (imageHintForTheDay.foundModifier
                                && imageHintForTheDay.value.HasChanged)
                            {
                                hintImageComponent.sprite =
                                    imageHintForTheDay.value.Data[Random.Range(0, imageHintForTheDay.value.Data.Count)];
                            }
                            else
                            {
                                // Fallback image
                                hintImageComponent.sprite = GameObject.Find("MainCanvas/Panel").transform.GetChild(12)
                                    .GetChild(0).GetComponent<Image>().sprite;
                            }
                        }
                    }
                }

                if (!GlobalVariables.arcadeMode)
                {
                    GlobalVariables.fade.FadeIn(1f, (string)WriteDayStringMethod.Invoke(mainCanvasBehavior, null));
                }
                else
                {
                    GlobalVariables.fade.FadeIn(1f);
                    mainCanvasBehavior.arcadeStartPanel.SetActive(true);
                    GlobalVariables.fade.FadeOut(1f);
                }

                if (GlobalPreferences.SkipDayClockIn.Value)
                {
                    GlobalVariables.fade.FadeIn(1f);

                    mainCanvasBehavior.clockInPanel.SetActive(false);
                    mainCanvasBehavior.clockOutElements.SetActive(false);
                    mainCanvasBehavior.clockInElements.SetActive(false);
                    mainCanvasBehavior.clockInButton.SetActive(false);

                    GlobalVariables.fade.FadeOut(1f);
                }

                if (!GlobalVariables.arcadeMode)
                {
                    if (!GlobalPreferences.SkipDayClockIn.Value)
                    {
                        yield return new WaitForSeconds(6f);

                        mainCanvasBehavior.softwareStartupPanel.SetActive(true);
                        mainCanvasBehavior.clockInPanel.SetActive(false);
                        mainCanvasBehavior.logoPanel.SetActive(false);

                        GlobalVariables.fade.FadeOut(1f);

                        yield return new WaitForSeconds(1f);

                        mainCanvasBehavior.logoPanel.SetActive(true);
                        mainCanvasBehavior.StartCoroutine(GlobalVariables.UISoundControllerScript.FadeInLoopingSound(
                            GlobalVariables.UISoundControllerScript.computerFanSpin,
                            GlobalVariables.UISoundControllerScript.myFanSpinLoopingSource));

                        if (CustomCampaignGlobal.InCustomCampaign)
                        {
                            (bool foundModifier, VariableChanged<List<Sprite>> value) clockInLogoAnimation =
                                CustomCampaignGlobal.GetActiveModifierValue(c => c.ClockInLogoAnimation,
                                    vCs => vCs.HasChanged);

                            (bool foundModifier, VariableChanged<float> value) clockInLogoAnimationScale =
                                CustomCampaignGlobal.GetActiveModifierValue(c => c.ClockInLogoAnimationScale,
                                    vCs => vCs.HasChanged);

                            (bool foundModifier, VariableChanged<float> value) clockInLogoAnimationFadeDuration =
                                CustomCampaignGlobal.GetActiveModifierValue(c => c.ClockInLogoAnimationFadeDuration,
                                    vCs => vCs.HasChanged);

                            (bool foundModifier, VariableChanged<float> value) clockInLogoAnimationHoldDuration =
                                CustomCampaignGlobal.GetActiveModifierValue(c => c.ClockInLogoAnimationHoldDuration,
                                    vCs => vCs.HasChanged);


                            float totalFadeInOutDuration = 1.82f;
                            float totalHoldFrameDuration = 1.42f;

                            GameObject logoAnimationGameObject =
                                GameObject.Find("MainCanvas/Panel/SoftwareIntroPanel/LogoAnimation");

                            Image logoAnimationImageComponent = logoAnimationGameObject.GetComponent<Image>();

                            if (clockInLogoAnimationFadeDuration.foundModifier)
                            {
                                totalFadeInOutDuration = clockInLogoAnimationFadeDuration.value.Data;
                            }

                            if (clockInLogoAnimationHoldDuration.foundModifier)
                            {
                                totalHoldFrameDuration = clockInLogoAnimationHoldDuration.value.Data;
                            }

                            if (clockInLogoAnimationScale.foundModifier)
                            {
                                logoAnimationGameObject.GetComponent<RectTransform>().localScale =
                                    new Vector3(clockInLogoAnimationScale.value.Data,
                                        clockInLogoAnimationScale.value.Data, clockInLogoAnimationScale.value.Data);
                            }

                            if (clockInLogoAnimation.foundModifier)
                            {
                                int frameAmount = clockInLogoAnimation.value.Data.Count;

                                if (frameAmount > 0)
                                {
                                    float frameDuration = totalFadeInOutDuration / frameAmount;

                                    logoAnimationImageComponent.sprite = clockInLogoAnimation.value.Data[0];

                                    for (int i = 0; i < frameAmount; i++)
                                    {
                                        logoAnimationImageComponent.sprite = clockInLogoAnimation.value.Data[i];

                                        yield return new WaitForSeconds(frameDuration);
                                    }

                                    yield return new WaitForSeconds(totalHoldFrameDuration);

                                    for (int i = frameAmount - 1; i >= 0; i--)
                                    {
                                        logoAnimationImageComponent.sprite = clockInLogoAnimation.value.Data[i];

                                        yield return new WaitForSeconds(frameDuration);
                                    }
                                }
                            }
                            else
                            {
                                yield return new WaitForSeconds(6f);
                            }
                        }
                        else
                        {
                            yield return new WaitForSeconds(6f);
                        }

                        if (CustomCampaignGlobal.InCustomCampaign)
                        {
                            (bool foundModifier, VariableChanged<RichAudioClip> value) clockDayStartedAudio =
                                CustomCampaignGlobal.GetActiveModifierValue(c => c.ClockDayStartedAudio,
                                    vCs => vCs.HasChanged);

                            if (clockDayStartedAudio.foundModifier)
                            {
                                GlobalVariables.UISoundControllerScript.PlayUISound(clockDayStartedAudio.value.Data);
                            }
                            else
                            {
                                GlobalVariables.UISoundControllerScript.PlayUISound(GlobalVariables
                                    .UISoundControllerScript
                                    .correctSound);
                            }
                        }
                        else
                        {
                            GlobalVariables.UISoundControllerScript.PlayUISound(GlobalVariables.UISoundControllerScript
                                .correctSound);
                        }


                        if (GlobalVariables.currentDay == 7 && !CustomCampaignGlobal.InCustomCampaign)
                        {
                            mainCanvasBehavior.cameraAnimator.SetTrigger(Glitch);
                            GlobalVariables.fade.FadeIn();

                            yield return new WaitForSeconds(0.2f);

                            GlobalVariables.fade.FadeOut();
                        }
                        else if (CustomCampaignGlobal.InCustomCampaign) // Just Skip
                        {
                            // Skip
                        }

                        mainCanvasBehavior.logoPanel.SetActive(false);
                        mainCanvasBehavior.clockInPanel.SetActive(true);
                        mainCanvasBehavior.clockOutElements.SetActive(false);
                        mainCanvasBehavior.clockInElements.SetActive(true);
                        mainCanvasBehavior.clockInButton.SetActive(true);

                        while (!mainCanvasBehavior.clockedIn)
                        {
                            yield return null;
                        }

                        yield return new WaitForSeconds(5f);
                    }
                }
                else
                {
                    while (!mainCanvasBehavior.startArcadeMode)
                    {
                        yield return null;
                    }
                }

                mainCanvasBehavior.softwareStartupPanel.SetActive(false);

                if (CustomCampaignGlobal.InCustomCampaign)
                {
                    (bool foundModifier, VariableChanged<RichAudioClip> value) dayStartedAudio =
                        CustomCampaignGlobal.GetActiveModifierValue(c => c.DayStartedAudio,
                            vCs => vCs.HasChanged);

                    if (dayStartedAudio.foundModifier)
                    {
                        GlobalVariables.UISoundControllerScript.PlayUISound(dayStartedAudio.value.Data);
                    }
                    else
                    {
                        GlobalVariables.UISoundControllerScript.PlayUISound(GlobalVariables.UISoundControllerScript
                            .correctSound);
                    }
                }
                else
                {
                    GlobalVariables.UISoundControllerScript.PlayUISound(
                        GlobalVariables.UISoundControllerScript.correctSound);
                }

                if (!GlobalVariables.arcadeMode
                    && GlobalVariables.currentDay == 7
                    && !CustomCampaignGlobal.InCustomCampaign)
                {
                    yield return new WaitForSeconds(0.4f);

                    mainCanvasBehavior.cameraAnimator.SetTrigger(Glitch);
                    GlobalVariables.fade.FadeIn();

                    yield return new WaitForSeconds(0.2f);

                    GlobalVariables.fade.FadeOut();
                    GlobalVariables.musicControllerScript.StartTrialMusic();
                }
                else if (CustomCampaignGlobal.InCustomCampaign)
                {
                    // Skip
                }

                /*
                 * Arcade Mode Section
                 */
                if (GlobalVariables.arcadeMode)
                {
                    if (CustomCampaignGlobal.InCustomCampaign)
                    {
                        CustomCampaign customCampaign = CustomCampaignGlobal.GetActiveCustomCampaign();

                        (bool foundModifier, VariableChanged<List<RichAudioClip>> value) customArcadeMusic =
                            CustomCampaignGlobal.GetActiveModifierValue(c => c.CustomArcadeMusic,
                                vCb => vCb.HasChanged);

                        if (customCampaign.ArcadeMusic.Count > 0
                            && customCampaign.ArcadeMusicPlayThrough.Data)
                        {
                            mainCanvasBehavior.StartCoroutine(
                                ArcadeMusicHelper.PlayPassthroughMusicArcade(customCampaign,
                                    customCampaign.ArcadeMusic));
                        }
                        else if (customArcadeMusic.foundModifier
                                 && customArcadeMusic.value.Data.Count > 0
                                 && customCampaign.ArcadeMusicPlayThrough.Data)
                        {
                            mainCanvasBehavior.StartCoroutine(
                                ArcadeMusicHelper.PlayPassthroughMusicArcade(customCampaign,
                                    customCampaign.ArcadeMusic));
                        }

                        if (customCampaign.FixedArcadeCallers.Count > 0)
                        {
                            customCampaign.TemporaryCopyFixedArcadeCallers =
                                new List<ArcadeCaller>(customCampaign.FixedArcadeCallers);

                            ArcadeCaller chosenArcadeCaller = ArcadeHelper.GetValidArcadeCaller(customCampaign,
                                0);

                            if (chosenArcadeCaller != null)
                            {
                                GlobalVariables.callerControllerScript.currentCustomCaller.callerMonster = null;
                                GlobalVariables.callerControllerScript.currentCustomCaller.consequenceCallerProfile =
                                    null;
                                GlobalVariables.callerControllerScript.currentCustomCaller.increaseTier = false;

                                GlobalVariables.callerControllerScript.currentCustomCaller.callerName =
                                    chosenArcadeCaller.CallerName;

                                GlobalVariables.callerControllerScript.currentCustomCaller.callTranscription =
                                    chosenArcadeCaller.CallTranscript;

                                if (chosenArcadeCaller.CallerImage.HasChanged)
                                {
                                    GlobalVariables.callerControllerScript.currentCustomCaller.callerPortrait =
                                        chosenArcadeCaller.CallerImage.Data;
                                }

                                if (chosenArcadeCaller.IsCallerClipLoaded)
                                {
                                    GlobalVariables.callerControllerScript.currentCustomCaller.callerClip =
                                        chosenArcadeCaller.CallerClip;
                                }

                                ArcadeHelper.SetCurrentArcadeCaller(chosenArcadeCaller);

                                LoggingHelper.DebugLog("Replaced first arcade caller with custom " +
                                                       $"fixed arcade caller '{chosenArcadeCaller.CallerName}'.");
                            }
                            else
                            {
                                ArcadeHelper.DisableCurrentArcadeCaller();
                            }
                        }
                    }

                    mainCanvasBehavior.callTimer.SetActive(true);

                    yield return new WaitForSeconds(1f);

                    GlobalVariables.fade.FadeOut();
                }

                // Custom Enables
                if (CustomCampaignGlobal.InCustomCampaign)
                {
                    CustomCampaign customCampaign = CustomCampaignGlobal.GetActiveCustomCampaign();

                    if (customCampaign != null)
                    {
                        if (!GlobalVariables.arcadeMode
                            && customCampaign.AlwaysSkipCallButton)
                        {
                            CustomDesktopHelper.GetCallSkipButton().SetActive(true);
                        }
                        else if (GlobalVariables.arcadeMode)
                        {
                            (bool foundModifier, VariableChanged<bool> value) arcadeAlwaysEnableSkipCallWaitButton =
                                CustomCampaignGlobal.GetActiveModifierValue(
                                    c => c.ArcadeAlwaysEnableSkipCallWaitButton,
                                    vCs => vCs.HasChanged);

                            if (arcadeAlwaysEnableSkipCallWaitButton.foundModifier
                                && arcadeAlwaysEnableSkipCallWaitButton.value.Data)
                            {
                                CustomDesktopHelper.GetCallSkipButton().SetActive(true);
                            }
                        }
                    }
                }

                // Prevent the start call routine if there is already a caller active.
                if (GlobalVariables.callerControllerScript.callTimerRoutine == null)
                {
                    GlobalVariables.callerControllerScript.StartCallRoutine();
                }
                else
                {
                    LoggingHelper.DebugLog("Prevented double call, there is a caller already active.");
                    GlobalVariables.callerControllerScript.StopAllRoutines();
                }

                GlobalVariables.introIsPlaying = false;
            }

            /// <summary>
            /// Custom Coroutine for rendering a custom clock in animation.
            /// </summary>
            /// <param name="clockInAnimationImage">Image that contains the clock animation to show on.</param>
            /// <param name="clockInAnimation">List of sprites that contain the frames for the animation.</param>
            /// <param name="clockInAnimationDuration">Duration of the animation.</param>
            /// <returns>Coroutine Object to run.</returns>
            private static IEnumerator CustomClockInAnimation(Image clockInAnimationImage,
                List<Sprite> clockInAnimation, float clockInAnimationDuration)
            {
                int frameCount = clockInAnimation.Count;

                if (frameCount <= 0)
                {
                    LoggingHelper.WarningLog("Provided clock in animation has no images/frames to show.");
                    yield break;
                }

                float frameLength = clockInAnimationDuration / frameCount;

                clockInAnimationImage.sprite = clockInAnimation[0];

                float animationStart = Time.time;
                int lastShownIndex = 0;

                while (true)
                {
                    float elapsedTime = Time.time - animationStart;

                    int frameIndex = Mathf.FloorToInt(elapsedTime / frameLength) % frameCount;

                    if (lastShownIndex != frameIndex)
                    {
                        clockInAnimationImage.sprite = clockInAnimation[frameIndex];
                        lastShownIndex = frameIndex;
                    }

                    yield return null;
                }
            }
        }

        [HarmonyLib.HarmonyPatch(typeof(MainCanvasBehavior), "EndDayRoutine")]
        public static class EndDayRoutinePatch
        {
            // To avoid duplicate day ending.
            public static bool IsDayEnding;

            private static readonly MethodInfo SaveCallerAnswers = typeof(MainCanvasBehavior).GetMethod(
                "SaveCallerAnswers",
                BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);

            private static readonly MethodInfo UnlockDailySteamAchievement = typeof(MainCanvasBehavior).GetMethod(
                "UnlockDailySteamAchievement",
                BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);

            private static readonly FieldInfo ProgressDay = typeof(MainCanvasBehavior).GetField("progressDay",
                BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);

            /// <summary>
            /// Patches the EndDayRoutine coroutine to work better with custom campaigns.
            /// </summary>
            /// <param name="__instance"> Caller of function. </param>
            /// <param name="__result"> Coroutine to be called after wards. </param>
            // ReSharper disable once UnusedMember.Local
            // ReSharper disable once RedundantAssignment
            private static bool Prefix(MainCanvasBehavior __instance, ref IEnumerator __result)
            {
                LoggingHelper.DebugLog("Calling EndDayRoutine.");

                __result = EndDayRoutineChanged(__instance);

                return false; // Skip function with false.
            }

            /// <summary>
            /// Coroutine for ending the day.
            /// </summary>
            /// <param name="__instance">Instance of the main canvas behavior.</param>
            /// <returns>Coroutine to be run.</returns>
            private static IEnumerator EndDayRoutineChanged(MainCanvasBehavior __instance)
            {
                if (IsDayEnding)
                {
                    LoggingHelper.DebugLog("Skipping 'EndDayRoutine'.");
                    yield break;
                }

                IsDayEnding = true;

                MainCanvasBehavior mainCanvasBehavior = __instance;
                mainCanvasBehavior.clockedOut = false;

                // In case the intermission music is playing, we stop it.
                MelonCoroutines.Start(IntermissionMusicHelper.StopIntermissionMusic());
                IntermissionMusicHelper.StopIntermissionMusicRoutine();

                // Disable Hint
                if (CustomCampaignGlobal.InCustomCampaign)
                {
                    // If we have the hint system enabled

                    (bool foundModifier, VariableChanged<bool> value) enableDayStartHint =
                        CustomCampaignGlobal.GetActiveModifierValue(c => c.EnableDayStartHint,
                            vCs => vCs.HasChanged);

                    (bool foundModifier, VariableChanged<bool> value) disableHintsClockOutScreen =
                        CustomCampaignGlobal.GetActiveModifierValue(c => c.DisableHintsClockOutScreen,
                            vCs => vCs.HasChanged);

                    if (enableDayStartHint.foundModifier
                        && enableDayStartHint.value.Data)
                    {
                        if (!disableHintsClockOutScreen.foundModifier || !disableHintsClockOutScreen.value.Data)
                        {
                            // First we move around the elements.
                            GameObject softwareIntroGameObject =
                                GameObject.Find("MainCanvas/Panel").transform.Find("SoftwareIntroPanel").gameObject;

                            GameObject clockInPanel = softwareIntroGameObject.transform.GetChild(0).gameObject;

                            GameObject clockOutElements = clockInPanel.transform.GetChild(1).gameObject;

                            GameObject accuracyText = clockOutElements.transform.GetChild(3).gameObject;

                            accuracyText.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, -120);

                            GameObject clockOutButton = clockOutElements.transform.GetChild(2).gameObject;

                            clockOutButton.GetComponent<RectTransform>().anchoredPosition = new Vector2(-0.0015f, -160);

                            GameObject shiftEndedText = clockOutElements.transform.GetChild(0).gameObject;
                            shiftEndedText.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 200f);

                            // Refresh the tip.

                            GameObject hintParent = clockInPanel.transform.Find("HintSystemUIParent").gameObject;
                            GameObject hintDescription = hintParent.transform.Find("HintTextContent").gameObject;

                            (bool foundModifier, VariableChanged<List<string>> value) hintForTheDay =
                                CustomCampaignGlobal.GetActiveModifierValue(c => c.HintForTheDay,
                                    vCs => vCs.HasChanged);

                            if (hintForTheDay.foundModifier
                                && hintForTheDay.value.HasChanged)
                            {
                                (bool foundModifier, VariableChanged<List<float>> value) hintChances =
                                    CustomCampaignGlobal.GetActiveModifierValue(c => c.HintChances,
                                        vCs => vCs.HasChanged);

                                string hintString = HintHelper.GetHintFromList(hintForTheDay, hintChances);

                                if (hintString.Length <= 33)
                                {
                                    hintDescription.GetComponent<TextMeshProUGUI>().verticalAlignment =
                                        VerticalAlignmentOptions.Baseline;
                                }

                                hintDescription.GetComponent<TextMeshProUGUI>().text = hintString;
                            }
                            else
                            {
                                hintDescription.GetComponent<TextMeshProUGUI>().text = HintHelper.GetRandomHint();
                            }

                            // Hint Title

                            GameObject hintTitleGameObject = hintParent.transform.Find("HintTitle").gameObject;

                            (bool foundModifier, VariableChanged<List<string>> value) hintTitle =
                                CustomCampaignGlobal.GetActiveModifierValue(c => c.HintTitle,
                                    vCs => vCs.HasChanged);

                            if (hintTitle.foundModifier
                                && hintTitle.value.HasChanged)
                            {
                                hintTitleGameObject.GetComponent<TextMeshProUGUI>().text =
                                    hintTitle.value.Data[Random.Range(0, hintTitle.value.Data.Count)];
                            }

                            // Hint Image

                            (bool foundModifier, VariableChanged<List<Sprite>> value) animatedHintImage =
                                CustomCampaignGlobal.GetActiveModifierValue(c => c.AnimatedHintImage,
                                    vCs => vCs.HasChanged);

                            GameObject hintImageGameObject = hintParent.transform.Find("HintImageBorder")
                                .Find("HintImageBackground").Find("HintImage").gameObject;

                            if (!animatedHintImage.foundModifier)
                            {
                                (bool foundModifier, VariableChanged<List<Sprite>> value) imageHintForTheDay =
                                    CustomCampaignGlobal.GetActiveModifierValue(c => c.ImageHintForTheDay,
                                        vCs => vCs.HasChanged);

                                if (imageHintForTheDay.foundModifier
                                    && imageHintForTheDay.value.HasChanged)
                                {
                                    hintImageGameObject.GetComponent<Image>().sprite =
                                        imageHintForTheDay.value.Data[
                                            Random.Range(0, imageHintForTheDay.value.Data.Count)];
                                }
                                else
                                {
                                    // Fallback image
                                    hintImageGameObject.GetComponent<Image>().sprite = GameObject
                                        .Find("MainCanvas/Panel")
                                        .transform.GetChild(12)
                                        .GetChild(0).GetComponent<Image>().sprite;
                                }
                            }
                        }
                        else // If to disable.
                        {
                            GameObject softwareIntroGameObject =
                                GameObject.Find("MainCanvas/Panel").transform.Find("SoftwareIntroPanel").gameObject;

                            GameObject clockInPanel = softwareIntroGameObject.transform.GetChild(0).gameObject;

                            clockInPanel.transform.Find("HintSystemUIParent").gameObject.SetActive(false);
                        }
                    }
                }


                yield return new WaitForSeconds(5f);

                mainCanvasBehavior.inputBlocker.SetActive(false);

                GlobalVariables.UISoundControllerScript.PlayUISound(
                    GlobalVariables.UISoundControllerScript.correctSound);

                GlobalVariables.UISoundControllerScript.myMonsterSampleAudioSource.Stop();
                mainCanvasBehavior.softwareStartupPanel.SetActive(true);
                mainCanvasBehavior.clockInPanel.SetActive(true);
                mainCanvasBehavior.logoPanel.SetActive(false);
                mainCanvasBehavior.clockOutElements.SetActive(true);
                mainCanvasBehavior.clockOutButton.SetActive(true);
                mainCanvasBehavior.clockInElements.SetActive(false);

                if (ARGHelper.IsInARG)
                {
                    ARGAchievementHelper.UnlockGoldStarAchievement(GlobalVariables.callerControllerScript.GetScore());
                }

                IsDayEnding = false;
                while (!mainCanvasBehavior.clockedOut)
                {
                    yield return null;
                }

                yield return new WaitForSeconds(6f);

                if (!GlobalVariables.isXmasDLC)
                {
                    if (UnlockDailySteamAchievement == null)
                    {
                        LoggingHelper.ReflectionError(nameof(UnlockDailySteamAchievement));
                        yield break;
                    }

                    // OLD: mainCanvasBehavior.UnlockDailySteamAchievement();
                    if (!CustomCampaignGlobal.InCustomCampaign) // Only in main campaign
                    {
                        UnlockDailySteamAchievement.Invoke(mainCanvasBehavior, null);
                    }
                }

                GlobalVariables.fade.FadeIn(2f);
                mainCanvasBehavior.StartCoroutine(
                    GlobalVariables.UISoundControllerScript.FadeOutLoopingSound(GlobalVariables.UISoundControllerScript
                        .myFanSpinLoopingSource));

                yield return new WaitForSeconds(2f);

                if (!CustomCampaignGlobal.InCustomCampaign)
                {
                    PlayerPrefs.SetFloat("SavedDayScore" + GlobalVariables.currentDay,
                        GlobalVariables.callerControllerScript.GetScore());
                }
                else // Custom Campaign
                {
                    CustomCampaign customCampaign = CustomCampaignGlobal.GetActiveCustomCampaign();

                    if (customCampaign == null)
                    {
                        yield break;
                    }

                    float dayScore = GlobalVariables.callerControllerScript.GetScore();

                    // No callers for that day, so we simply set it to 100%.
                    if (float.IsNaN(dayScore) || float.IsInfinity(dayScore))
                    {
                        dayScore = 100.0f;
                    }

                    customCampaign.SavedDayScores[GlobalVariables.currentDay] = dayScore;


                    LoggingHelper.DebugLog($"Saving day score of day '{GlobalVariables.currentDay}'. " +
                                           $"With the score of '{customCampaign.SavedDayScores[GlobalVariables.currentDay]}'.");
                }

                if (ProgressDay == null)
                {
                    LoggingHelper.ReflectionError(nameof(ProgressDay));
                    yield break;
                }

                // OLD: !mainCanvasBehavior.progressDay
                if (!(bool)ProgressDay.GetValue(mainCanvasBehavior))
                {
                    ++GlobalVariables.currentDay;

                    // OLD: mainCanvasBehavior.progressDay = true;
                    ProgressDay.SetValue(mainCanvasBehavior, true);
                }

                if (!CustomCampaignGlobal.InCustomCampaign)
                {
                    GlobalVariables.saveManagerScript.savedDay = GlobalVariables.currentDay;
                    GlobalVariables.saveManagerScript.savedCurrentCaller =
                        GlobalVariables.callerControllerScript.currentCallerID + 1;
                    GlobalVariables.saveManagerScript.savedEntryTier = GlobalVariables.entryUnlockScript.currentTier;

                    if (SaveCallerAnswers == null)
                    {
                        LoggingHelper.ReflectionError(nameof(SaveCallerAnswers));
                        yield break;
                    }

                    // OLD: mainCanvasBehavior.SaveCallerAnswers();
                    SaveCallerAnswers.Invoke(mainCanvasBehavior, null);
                }
                else // Custom Campaign
                {
                    CustomCampaign customCampaign = CustomCampaignGlobal.GetActiveCustomCampaign();

                    if (customCampaign == null)
                    {
                        yield break;
                    }

                    customCampaign.CurrentDay = GlobalVariables.currentDay;
                    customCampaign.SavedCurrentCaller = GlobalVariables.callerControllerScript.currentCallerID + 1;
                    customCampaign.CurrentPermissionTier = GlobalVariables.entryUnlockScript.currentTier;

                    List<bool> flagArray = new List<bool>();

                    // Create missing values.
                    for (int index = 0; index < GlobalVariables.callerControllerScript.callers.Length; ++index)
                    {
                        flagArray.Add(false);
                    }

                    for (int index = 0; index < GlobalVariables.callerControllerScript.callers.Length; ++index)
                    {
                        if (GlobalVariables.callerControllerScript.callers[index] !=
                            null) // Sanity check in case there were some unset callers.
                        {
                            flagArray[index] = GlobalVariables.callerControllerScript.callers[index].answeredCorrectly;
                        }
                    }

                    customCampaign.SavedCallersCorrectAnswer = flagArray;
                    customCampaign.SavedCallerArrayLength = GlobalVariables.callerControllerScript.callers.Length;
                }

                GlobalVariables.saveManagerScript.SaveGameProgress();

                yield return null;

                LoggingHelper.DebugLog("Ending the EndDayRoutine.");

                mainCanvasBehavior.ExitToMenu();

                mainCanvasBehavior.StartCoroutine(mainCanvasBehavior.StartSoftwareRoutine());
            }
        }

        [HarmonyLib.HarmonyPatch(typeof(MainCanvasBehavior), "IsNetworkDown")]
        public static class IsNetworkDownPatch
        {
            /// <summary>
            /// Patches the network down patch to also check for custom callers.
            /// </summary>
            /// <param name="__result"> If to down the network. </param>
            // ReSharper disable once UnusedMember.Local
            private static bool Prefix(ref bool __result)
            {
                if (GlobalVariables.arcadeMode)
                {
                    if (GlobalVariables.callerControllerScript.downedNetworkCall)
                    {
                        __result = true;
                        return false; // Skip function with false.
                    }
                }
                else
                {
                    if (!CustomCampaignGlobal.InCustomCampaign) // Not in custom campaign, could be main or DLC.
                    {
                        foreach (int downedNetworkCall in GlobalVariables.callerControllerScript.downedNetworkCalls)
                        {
                            if (downedNetworkCall == GlobalVariables.callerControllerScript.currentCallerID)
                            {
                                __result = true;
                                return false; // Skip function with false.
                            }
                        }
                    }
                    else // Custom Campaign
                    {
                        CustomCCaller customCCaller =
                            CustomCampaignGlobal.GetCustomCallerFromActiveCampaign(GlobalVariables
                                .callerControllerScript.currentCallerID);

                        if (customCCaller == null)
                        {
                            LoggingHelper.ErrorLog("Custom campaign caller was null. " +
                                                   "Unable of checking for downed network parameter. " +
                                                   "Calling original function.");
                            return true;
                        }

                        // This is set to true if the caller is allowed to down the network.
                        if (customCCaller.DownedNetworkCaller)
                        {
                            __result = true;
                            return false;
                        }
                    }
                }

                __result = false;
                return false; // Skip function with false.
            }
        }

        [HarmonyLib.HarmonyPatch(typeof(MainCanvasBehavior), "LoadCallerAnswers")]
        public static class LoadCallerAnswersPatch
        {
            /// <summary>
            /// Patches the load caller answers to gracefully accept null values.
            /// </summary>
            // ReSharper disable once UnusedMember.Local
            private static bool Prefix()
            {
                if (GlobalVariables.saveManagerScript.savedCallerCorrectAnswers.Length !=
                    GlobalVariables.callerControllerScript.callers.Length)
                {
                    return false;
                }

                for (int index = 0; index < GlobalVariables.callerControllerScript.callers.Length; ++index)
                {
                    if (GlobalVariables.callerControllerScript.callers[index] != null)
                    {
                        GlobalVariables.callerControllerScript.callers[index].answeredCorrectly =
                            GlobalVariables.saveManagerScript.savedCallerCorrectAnswers[index];
                    }
                }

                return false; // Skip function with false.
            }
        }

        [HarmonyLib.HarmonyPatch(typeof(MainCanvasBehavior), "ExitToMenu")]
        public static class ExitToMenuPatch
        {
            /// <summary>
            /// Patches the function to stop intermission music if still playing.
            /// </summary>
            // ReSharper disable once UnusedMember.Local
            private static bool Prefix()
            {
                if (CustomCampaignGlobal.InCustomCampaign)
                {
                    IntermissionMusicHelper.StopIntermissionMusicRoutine();
                }

                GlobalVariables.arcadeMode = false;

                if (!GlobalVariables.isXmasDLC)
                {
                    SceneManager.LoadScene("MainMenuScene");
                }
                else
                {
                    SceneManager.LoadScene("MainMenuSceneXmas");
                }

                return false; // Skip function with false.
            }
        }
    }
}