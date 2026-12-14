using System.Collections.Generic;
using NewSafetyHelp.ARG;
using NewSafetyHelp.Audio.Music.Data;
using NewSafetyHelp.Callers.CallerModel;
using NewSafetyHelp.CustomCampaignSystem;
using NewSafetyHelp.CustomCampaignSystem.CustomCampaignModel;
using NewSafetyHelp.CustomCampaignSystem.Modifier.Data;
using NewSafetyHelp.CustomCampaignSystem.Themes;
using NewSafetyHelp.ImportFiles;
using NewSafetyHelp.JSONParsing.ParsingHelpers;
using NewSafetyHelp.LoggingSystem;
using Newtonsoft.Json.Linq;
using UnityEngine;

namespace NewSafetyHelp.JSONParsing.CCParsing
{
    public static class CustomCampaignParsing
    {
        /// <summary>
        /// Creates a custom campaign from a provided JSON file.
        /// </summary>
        /// <param name="jObjectParsed"></param>
        /// <param name="usermodFolderPath"></param>
        /// <param name="jsonFolderPath"> Contains the folder path from the JSON file.</param>
        public static void CreateCustomCampaign(JObject jObjectParsed, string usermodFolderPath = "",
            string jsonFolderPath = "")
        {
            if (jObjectParsed is null || jObjectParsed.Type != JTokenType.Object ||
                string.IsNullOrEmpty(usermodFolderPath)) // Invalid JSON.
            {
                LoggingHelper.ErrorLog(
                    "Provided JSON could not be parsed as a custom campaign. Possible syntax mistake?");
                return;
            }

            string customCampaignName = "NO_CAMPAIGN_NAME_PROVIDED";

            CustomCampaign customCampaign = ParseCampaignFile(ref jObjectParsed, ref usermodFolderPath,
                ref jsonFolderPath, ref customCampaignName);

            // Check if any callers have to be added to this campaign.
            if (GlobalParsingVariables.PendingCustomCampaignCustomCallers.Count > 0)
            {
                // Create a copy of the list to iterate over
                List<CustomCCaller> tempList =
                    new List<CustomCCaller>(GlobalParsingVariables.PendingCustomCampaignCustomCallers);

                foreach (CustomCCaller customCallerCC in tempList)
                {
                    if (customCallerCC.CustomCampaignName == customCampaignName)
                    {
                        LoggingHelper.DebugLog(
                            $"DEBUG: Adding missing custom caller '{customCallerCC.CallerName}' to the custom campaign: '{customCampaignName}'.");

                        if (customCallerCC.IsGameOverCaller)
                        {
                            customCampaign.CustomGameOverCallersInCampaign.Add(customCallerCC);
                        }
                        else if (customCallerCC.IsWarningCaller)
                        {
                            customCampaign.CustomWarningCallersInCampaign.Add(customCallerCC);
                        }
                        else
                        {
                            customCampaign.CustomCallersInCampaign.Add(customCallerCC);
                        }

                        GlobalParsingVariables.PendingCustomCampaignCustomCallers.Remove(customCallerCC);
                    }
                }
            }

            // Check if any entries have to be added to this campaign.
            PendingParsingHelper.AddPendingElementsToCampaign(ref GlobalParsingVariables.PendingCustomCampaignEntries,
                ref customCampaign.EntriesOnlyInCampaign, customCampaignName, "entries");

            // Check if any entries have to be added to this campaign.
            PendingParsingHelper.AddPendingElementsToCampaign(
                ref GlobalParsingVariables.PendingCustomCampaignReplaceEntries,
                ref customCampaign.EntryReplaceOnlyInCampaign, customCampaignName, "replace-entries");

            // Check if any emails have to be added to a custom campaign.
            PendingParsingHelper.AddPendingElementsToCampaign(ref GlobalParsingVariables.PendingCustomCampaignEmails,
                ref customCampaign.Emails, customCampaignName, "emails");

            // Check if any videos have to be added to a custom campaign.
            PendingParsingHelper.AddPendingElementsToCampaign(ref GlobalParsingVariables.PendingCustomCampaignVideos,
                ref customCampaign.CustomVideos, customCampaignName, "videos");

            // Check if any cutscenes have to be added to a custom campaign.
            PendingParsingHelper.AddPendingElementsToCampaign(ref GlobalParsingVariables.PendingCustomCampaignCutscenes,
                ref customCampaign.CustomCutscenes, customCampaignName, "cutscenes");

            // Check if any music has to be added to a custom campaign.
            if (GlobalParsingVariables.PendingCustomCampaignMusic.Count > 0)
            {
                // Create a copy of the list to iterate over
                List<CustomMusic> tempList = new List<CustomMusic>(GlobalParsingVariables.PendingCustomCampaignMusic);

                foreach (CustomMusic missingMusic in tempList)
                {
                    if (missingMusic.CustomCampaignName == customCampaignName)
                    {
                        LoggingHelper.DebugLog(() =>
                            $"DEBUG: Adding missing music to the custom campaign: '{customCampaignName}'.");

                        if (missingMusic.IsIntermissionMusic && missingMusic.IsArcadeMusic)
                        {
                            customCampaign.ArcadeIntermissionMusic.Add(missingMusic);
                        }
                        else if (missingMusic.IsIntermissionMusic)
                        {
                            customCampaign.CustomIntermissionMusic.Add(missingMusic);
                        }
                        else if (missingMusic.IsArcadeMusic)
                        {
                            customCampaign.ArcadeMusic.Add(missingMusic);
                        }
                        else
                        {
                            customCampaign.CustomMusic.Add(missingMusic);
                        }

                        GlobalParsingVariables.PendingCustomCampaignMusic.Remove(missingMusic);
                    }
                }
            }

            customCampaign.ModifierSources = new List<ModifierSource>
            {
                new ModifierSource
                {
                    ModifierName = "General Modifier (No unlock days)",
                    RequirementForAddingToModifierList = modifier =>
                        modifier.UnlockDays == null
                        && !modifier.OnlyIfGameFinished
                        && !modifier.OnlyIfGameIsFinishedIgnoringReset
                },

                new ModifierSource
                {
                    ModifierName = "General Modifier when game is finished. (No unlock days)",
                    SourceCondition = c => c.SavedGameFinishedDisplay == 1,
                    RequirementForAddingToModifierList =
                        modifier => modifier.UnlockDays == null
                                    && modifier.OnlyIfGameFinished
                                    && !modifier.OnlyIfGameIsFinishedIgnoringReset
                },

                new ModifierSource
                {
                    ModifierName = "General Modifier when game is finished even on reset. (No unlock days)",
                    SourceCondition = c => c.SavedGameFinished == 1,
                    RequirementForAddingToModifierList =
                        modifier => modifier.UnlockDays == null
                                    && !modifier.OnlyIfGameFinished
                                    && modifier.OnlyIfGameIsFinishedIgnoringReset
                },

                new ModifierSource
                {
                    ModifierName = "Day Modifier",
                    RequirementForAddingToModifierList =
                        modifier => modifier.UnlockDays != null
                                    && !modifier.OnlyIfGameFinished
                                    && !modifier.OnlyIfGameIsFinishedIgnoringReset,
                    ModifierExtraSelectionCondition = modifier =>
                        modifier.UnlockDays != null
                        && modifier.UnlockDays.Contains(GlobalVariables.currentDay)
                },

                new ModifierSource
                {
                    ModifierName = "Day Modifier when the game is finished. (With unlock days)",
                    SourceCondition = c => c.SavedGameFinishedDisplay == 1,
                    RequirementForAddingToModifierList =
                        modifier => modifier.UnlockDays != null
                                    && modifier.OnlyIfGameFinished
                                    && !modifier.OnlyIfGameIsFinishedIgnoringReset,
                    ModifierExtraSelectionCondition = modifier =>
                        modifier.UnlockDays != null && modifier.UnlockDays.Contains(GlobalVariables.currentDay)
                },

                new ModifierSource
                {
                    ModifierName = "Day Modifier when the game is finished even on reset. (With unlock days)",
                    SourceCondition = c => c.SavedGameFinished == 1,
                    RequirementForAddingToModifierList =
                        modifier => modifier.UnlockDays != null
                                    && modifier.OnlyIfGameFinished
                                    && modifier.OnlyIfGameIsFinishedIgnoringReset,
                    ModifierExtraSelectionCondition = modifier =>
                        modifier.UnlockDays != null && modifier.UnlockDays.Contains(GlobalVariables.currentDay)
                }
            };

            // Check if any modifier has to be added to a custom campaign.
            if (GlobalParsingVariables.PendingCustomCampaignModifiers.Count > 0)
            {
                // Create a copy of the list to iterate over
                List<CustomModifier> tempList =
                    new List<CustomModifier>(GlobalParsingVariables.PendingCustomCampaignModifiers);

                foreach (CustomModifier missingModifier in tempList)
                {
                    if (missingModifier.CustomCampaignName == customCampaignName)
                    {
                        LoggingHelper.DebugLog(() =>
                            $"DEBUG: Adding missing modifier to the custom campaign: '{customCampaignName}'.");

                        if (missingModifier.UnlockDays == null)
                        {
                            if (missingModifier.OnlyIfGameFinished)
                            {
                                customCampaign.ModifierSources[1].Modifiers.Add(missingModifier);
                            }
                            else if (missingModifier.OnlyIfGameIsFinishedIgnoringReset)
                            {
                                customCampaign.ModifierSources[2].Modifiers.Add(missingModifier);
                            }
                            else
                            {
                                customCampaign.ModifierSources[0].Modifiers.Add(missingModifier);
                            }
                        }
                        else
                        {
                            if (missingModifier.OnlyIfGameFinished)
                            {
                                customCampaign.ModifierSources[4].Modifiers.Add(missingModifier);
                            }
                            else if (missingModifier.OnlyIfGameIsFinishedIgnoringReset)
                            {
                                customCampaign.ModifierSources[5].Modifiers.Add(missingModifier);
                            }
                            else
                            {
                                customCampaign.ModifierSources[3].Modifiers.Add(missingModifier);
                            }
                        }

                        GlobalParsingVariables.PendingCustomCampaignModifiers.Remove(missingModifier);
                    }
                }
            }

            // Check if any theme has to be added to a custom campaign.
            if (GlobalParsingVariables.PendingCustomCampaignThemes.Count > 0)
            {
                // Create a copy of the list to iterate over
                List<CustomTheme> tempList = new List<CustomTheme>(GlobalParsingVariables.PendingCustomCampaignThemes);

                foreach (CustomTheme missingTheme in tempList)
                {
                    if (missingTheme.CustomCampaignName == customCampaignName)
                    {
                        LoggingHelper.DebugLog(() =>
                            $"DEBUG: Adding missing theme to the custom campaign: '{customCampaignName}'.");

                        if (missingTheme.UnlockDays == null)
                        {
                            customCampaign.CustomThemesGeneral.Add(missingTheme);
                        }
                        else
                        {
                            customCampaign.CustomThemesDays.Add(missingTheme);
                        }

                        GlobalParsingVariables.PendingCustomCampaignThemes.Remove(missingTheme);
                    }
                }
            }

            // Check if any ringtone has to be added to a custom campaign.
            PendingParsingHelper.AddPendingElementsToCampaign(ref GlobalParsingVariables.PendingCustomCampaignRingtones,
                ref customCampaign.CustomRingtones, customCampaignName, "ringtone");

            // Check if any text files have to be added to a custom campaign.
            PendingParsingHelper.AddPendingElementsToCampaign(ref GlobalParsingVariables.PendingCustomCampaignTextFile,
                ref customCampaign.CustomTextProgramFiles, customCampaignName, "text file");

            // Check if any custom 3D have to be added to a custom campaign.
            PendingParsingHelper.AddPendingElementsToCampaign(
                ref GlobalParsingVariables.PendingCustomCampaign3DComputerScreens,
                ref customCampaign.CustomComputer3DScreens, customCampaignName, "custom 3D screen");

            // Check if any link apps have to be added to a custom campaign.
            PendingParsingHelper.AddPendingElementsToCampaign(
                ref GlobalParsingVariables.PendingCustomCampaignLinkApps,
                ref customCampaign.LinkApps, customCampaignName, "link app");

            // Check if any arcade callers that have to be added to a custom campaign.
            PendingParsingHelper.AddPendingElementsToCampaign(
                ref GlobalParsingVariables.PendingCustomCampaignArcadeCaller,
                ref customCampaign.FixedArcadeCallers, customCampaignName, "arcade caller");

            // We finished adding all missing values and now add the campaign as available.
            CustomCampaignGlobal.CustomCampaignsAvailable.Add(customCampaign);
        }

        /// <summary>
        /// Parses the custom campaign values.
        /// </summary>
        /// <param name="jObjectParsed">JSON Object to parse.</param>
        /// <param name="usermodFolderPath">Folder path the usermod.</param>
        /// <param name="jsonFolderPath">Folder path where the JSON is located.</param>
        /// <param name="customCampaignName">Name of the custom campaign.</param>
        /// <returns>Newly created custom campaign.</returns>
        private static CustomCampaign ParseCampaignFile(ref JObject jObjectParsed,
            ref string usermodFolderPath, ref string jsonFolderPath, ref string customCampaignName)
        {
            // Desktop
            string customCampaignDesktopName = "NO_NAME\nPROVIDED";
            Sprite customCampaignSprite = null;

            // Initialize the strings empty.
            List<List<string>> loadingTexts = new List<List<string>>
            {
                new List<string> { "" }, // First inner list with one empty string
                new List<string> { "" } // Second inner list with one empty string
            };

            // Date and Username
            string desktopUsernameText = "";
            int desktopDateStartYear = -1;
            int desktopDateStartMonth = -1;
            int desktopDateStartDay = -1;
            bool useEuropeDateFormat = false;

            // Campaign Settings
            int customCampaignDays = 7;

            List<string> customCampaignDaysNames = new List<string>();

            bool removeAllExistingEntries = false;

            // If the starter entries are supposed to have the DLC entries.
            bool useDLCEntries = false;

            bool
                resetDefaultEntriesPermission =
                    false; // If all default entries should have their permission set to 0. (Also hides NEW tag from entry name)

            bool doShowNewTagForMainGameEntries =
                false; // If to show the NEW in entry names when the permission is set 0 for the first day.

            bool skipCallersCorrectly = false; // If to always skip callers with the answer being marked as "correct".

            bool gameOverImmunity = false; // If to not be able to lose.

            // Thresholds
            int gameOverThreshold = 60; // Threshold when to trigger game over.
            int warningThreshold = 60; // Threshold when to trigger a warning call.

            List<int> warningCallThresholdCallerAmounts = new List<int>();

            // Saving

            VariableChanged<bool> shouldResetGameBeatenVariableOnReset = new VariableChanged<bool>
            {
                Data = false
            };

            // Video Cutscenes
            string endCutscenePath = "";
            string gameOverCutscenePath = "";

            // Music
            bool useRandomMusic = true;

            bool removeDefaultMusic = false; // If to remove the default music from the game.

            // Wait Time between callers
            List<float> waitBetweenCallers = new List<float>();
            bool enableCustomWaitBetweenCallers = false;

            // Enable Programs
            bool entryBrowserAlwaysActive = false;
            bool scorecardAlwaysActive = false;
            bool artbookAlwaysActive = false;
            bool arcadeAlwaysActive = false;

            bool arcadeUnlockOnGameBeaten = false;

            bool disableDefaultVideos = true;

            bool alwaysSkipCallButton = false;

            // Program Settings
            string renameMainProgram = "";
            Sprite changeMainProgramSprite = null;

            // Emails
            bool removeAllDefaultEmails = true;

            // Backgrounds
            List<Sprite> backgroundSprites = new List<Sprite>();
            Sprite backgroundFinishedGameSprite = null;

            bool disableGreenColorBackground = false;

            bool disableDesktopLogo = false;
            Sprite customDesktopLogo = null;
            float customDesktopLogoTransparency = 0.2627f;

            // Text File

            VariableChanged<bool> doNotSpeedUpTextFileScrolling = new VariableChanged<bool>
            {
                Data = false
            };

            // Themes

            bool disablePickingThemeOption = false; // If true, it will hide the option to set the theme.

            string defaultTheme = null;

            VariableChanged<bool> removeDefaultThemes = new VariableChanged<bool>
            {
                Data = false
            };

            // Ringtone

            bool doNotAccountDefaultRingtone = true;

            // Computer 3D Screen

            VariableChanged<bool> skip3DComputerScreenForCustomCampaign = new VariableChanged<bool>
            {
                Data = true
            };

            // Campaign Load Settings
            VariableChanged<bool> fadeInCustomCampaign = new VariableChanged<bool>
            {
                Data = false
            };

            // Arcade Related Things

            VariableChanged<bool> arcadeRemoveAllValidFixedCallersWhenChoosing = new VariableChanged<bool>
            {
                Data = true
            };

            List<float> arcadeWaitBetweenCallers = new List<float>();
            bool enableArcadeCustomWaitBetweenCallers = false;

            VariableChanged<bool> arcadeMusicPlayThrough = new VariableChanged<bool>
            {
                Data = true
            };

            VariableChanged<bool> arcadeStartTimerOnHold = new VariableChanged<bool>
            {
                Data = false
            };

            /*
             * Parsing the JSON File
             */

            ParsingHelper.TryAssign(jObjectParsed, "custom_campaign_name", ref customCampaignName);

            ARGHelper.GetARGFilesAtParsing(customCampaignName, usermodFolderPath);

            ParsingHelper.TryAssign(jObjectParsed, "custom_campaign_desktop_name", ref customCampaignDesktopName);
            ParsingHelper.TryAssign(jObjectParsed, "desktop_username_text", ref desktopUsernameText);
            ParsingHelper.TryAssign(jObjectParsed, "start_year", ref desktopDateStartYear);
            ParsingHelper.TryAssign(jObjectParsed, "start_month", ref desktopDateStartMonth);
            ParsingHelper.TryAssign(jObjectParsed, "start_day", ref desktopDateStartDay);
            ParsingHelper.TryAssign(jObjectParsed, "use_europe_date_format", ref useEuropeDateFormat);
            ParsingHelper.TryAssign(jObjectParsed, "custom_campaign_days", ref customCampaignDays);
            ParsingHelper.TryAssign(jObjectParsed, "custom_campaign_remove_main_entries", ref removeAllExistingEntries);

            ParsingHelper.TryAssign(jObjectParsed, "use_dlc_entries", ref useDLCEntries);

            if (jObjectParsed.TryGetValue("custom_campaign_empty_main_entries_permission",
                    out var customCampaignEmptyMainEntriesPermissionValue))
            {
                resetDefaultEntriesPermission = customCampaignEmptyMainEntriesPermissionValue.Value<bool>();

                ParsingHelper.TryAssign(jObjectParsed, "custom_campaign_show_new_tag_for_main_entries",
                    ref doShowNewTagForMainGameEntries);
            }

            // Sanity check in case it was passed but no entries have been reset to 0th permission.
            if (jObjectParsed.TryGetValue("custom_campaign_show_new_tag_for_main_entries", out _) &&
                !resetDefaultEntriesPermission)
            {
                LoggingHelper.WarningLog(
                    "Provided option to show 'NEW' tag for main game entries but main game entries are not being reset?");
            }

            ParsingHelper.TryAssign(jObjectParsed, "custom_campaign_gameover_threshold", ref gameOverThreshold);
            ParsingHelper.TryAssign(jObjectParsed, "custom_campaign_warning_threshold", ref warningThreshold);

            if (jObjectParsed.TryGetValue("custom_campaign_days_names", out var customCampaignDaysNamesValue))
            {
                JArray _customCampaignDays = (JArray)customCampaignDaysNamesValue;

                foreach (JToken campaignDay in _customCampaignDays)
                {
                    customCampaignDaysNames.Add((string)campaignDay);
                }
            }

            ImageParsingHelper.TryAssignSprite(jObjectParsed, "custom_campaign_icon_image_name",
                ref customCampaignSprite, jsonFolderPath,
                usermodFolderPath, customCampaignName);

            if (jObjectParsed.TryGetValue("custom_campaign_loading_desktop_text1",
                    out var customCampaignLoadingDesktopText1Value))
            {
                JArray _loadingText = (JArray)customCampaignLoadingDesktopText1Value;

                loadingTexts[0] = new List<string>();

                for (int i = 0; i < _loadingText.Count; i++)
                {
                    loadingTexts[0].Add((string)_loadingText[i]);
                }
            }

            if (jObjectParsed.TryGetValue("custom_campaign_loading_desktop_text2",
                    out var customCampaignLoadingDesktopText2Value))
            {
                JArray _loadingText = (JArray)customCampaignLoadingDesktopText2Value;

                loadingTexts[1] = new List<string>();

                for (int i = 0; i < _loadingText.Count; i++)
                {
                    loadingTexts[1].Add((string)_loadingText[i]);
                }
            }

            if (jObjectParsed.TryGetValue("custom_campaign_threshold_amount",
                    out var customCampaignThresholdAmountValue))
            {
                JArray thresholdAmount = (JArray)customCampaignThresholdAmountValue;

                for (int i = 0; i < thresholdAmount.Count; i++)
                {
                    warningCallThresholdCallerAmounts.Add((int)thresholdAmount[i]);
                }
            }

            // Saving
            ParsingHelper.TryAssignWithChangedBool(jObjectParsed, "reset_game_beaten_on_week_reset",
                ref shouldResetGameBeatenVariableOnReset);

            // Cutscenes
            VideoParsingHelper.TryAssignVideoPath(jObjectParsed, "custom_campaign_end_cutscene_video_name",
                ref endCutscenePath, jsonFolderPath, usermodFolderPath);

            VideoParsingHelper.TryAssignVideoPath(jObjectParsed, "custom_campaign_gameover_cutscene_video_name",
                ref gameOverCutscenePath, jsonFolderPath, usermodFolderPath);

            ParsingHelper.TryAssign(jObjectParsed, "always_randomize_music", ref useRandomMusic);
            ParsingHelper.TryAssign(jObjectParsed, "remove_default_music", ref removeDefaultMusic);

            ParsingHelper.TryAssign(jObjectParsed, "entry_browser_always_active", ref entryBrowserAlwaysActive);
            ParsingHelper.TryAssign(jObjectParsed, "scorecard_always_active", ref scorecardAlwaysActive);
            ParsingHelper.TryAssign(jObjectParsed, "artbook_always_active", ref artbookAlwaysActive);
            ParsingHelper.TryAssign(jObjectParsed, "arcade_always_active", ref arcadeAlwaysActive);

            ParsingHelper.TryAssign(jObjectParsed, "arcade_unlock_on_game_beaten", ref arcadeUnlockOnGameBeaten);

            ParsingHelper.TryAssign(jObjectParsed, "always_show_skip_call_wait_time", ref alwaysSkipCallButton);
            ParsingHelper.TryAssign(jObjectParsed, "rename_main_game_desktop_icon", ref renameMainProgram);
            ParsingHelper.TryAssign(jObjectParsed, "disable_main_campaign_videos", ref disableDefaultVideos);
            ParsingHelper.TryAssign(jObjectParsed, "remove_default_emails", ref removeAllDefaultEmails);

            ImageParsingHelper.TryAssignSprite(jObjectParsed, "main_game_desktop_icon_path",
                ref changeMainProgramSprite,
                jsonFolderPath, usermodFolderPath, customCampaignName);

            if (jObjectParsed.TryGetValue("custom_campaign_desktop_backgrounds",
                    out var customCampaignDesktopBackgrounds))
            {
                JArray backgroundNames = (JArray)customCampaignDesktopBackgrounds;

                for (int i = 0; i < backgroundNames.Count; i++)
                {
                    if (string.IsNullOrEmpty((string)backgroundNames[i]))
                    {
                        LoggingHelper.ErrorLog($"Did not find '{backgroundNames[i]}'. Adding null.");
                        backgroundSprites.Add(null);
                    }
                    else
                    {
                        backgroundSprites.Add(ImageImport.LoadImage(jsonFolderPath + "\\" + backgroundNames[i],
                            usermodFolderPath + "\\" + backgroundNames[i]));
                    }
                }
            }

            ImageParsingHelper.TryAssignSprite(jObjectParsed, "custom_campaign_desktop_game_finished_background",
                ref backgroundFinishedGameSprite, jsonFolderPath, usermodFolderPath, customCampaignName);

            // Text File
            ParsingHelper.TryAssignWithChangedBool(jObjectParsed, "disable_text_file_scroll_speed_increase",
                ref doNotSpeedUpTextFileScrolling);

            ParsingHelper.TryAssign(jObjectParsed, "disable_desktop_logo", ref disableDesktopLogo);
            ParsingHelper.TryAssign(jObjectParsed, "disable_green_color_on_desktop", ref disableGreenColorBackground);
            ParsingHelper.TryAssign(jObjectParsed, "custom_desktop_logo_transparency",
                ref customDesktopLogoTransparency);
            ParsingHelper.TryAssign(jObjectParsed, "skip_callers_correctly", ref skipCallersCorrectly);
            ParsingHelper.TryAssign(jObjectParsed, "game_over_immunity", ref gameOverImmunity);

            ImageParsingHelper.TryAssignSprite(jObjectParsed, "custom_desktop_logo_name", ref customDesktopLogo,
                jsonFolderPath, usermodFolderPath, customCampaignName);

            // Theme
            ParsingHelper.TryAssign(jObjectParsed, new List<string> { "defaultTheme", "default_theme" },
                ref defaultTheme);
            ParsingHelper.TryAssign(jObjectParsed, "disable_theme_dropdown", ref disablePickingThemeOption);

            ParsingHelper.TryAssignWithChangedBool(jObjectParsed, "remove_default_themes", ref removeDefaultThemes);

            // Ringtone
            ParsingHelper.TryAssign(jObjectParsed, "do_not_account_default_ringtone", ref doNotAccountDefaultRingtone);

            ParsingHelper.TryAssignListOrSingleElement(jObjectParsed, "waiting_time", ref waitBetweenCallers);
            if (waitBetweenCallers != null && waitBetweenCallers.Count > 0)
            {
                enableCustomWaitBetweenCallers = true;
            }

            // 3D Computer Screen
            ParsingHelper.TryAssignWithChangedBool(jObjectParsed, "skip_3D_computer_screen",
                ref skip3DComputerScreenForCustomCampaign);

            // Campaign Load Settings
            ParsingHelper.TryAssignWithChangedBool(jObjectParsed, "custom_campaign_fade_to_black",
                ref fadeInCustomCampaign);

            // Arcade Related Things
            ParsingHelper.TryAssignWithChangedBool(jObjectParsed,
                "arcade_remove_all_valid_fixed_callers_when_choosing",
                ref arcadeRemoveAllValidFixedCallersWhenChoosing);

            ParsingHelper.TryAssignListOrSingleElement(jObjectParsed, "arcade_waiting_time",
                ref arcadeWaitBetweenCallers);
            if (arcadeWaitBetweenCallers != null && arcadeWaitBetweenCallers.Count > 0)
            {
                enableArcadeCustomWaitBetweenCallers = true;
            }

            ParsingHelper.TryAssignWithChangedBool(jObjectParsed, "arcade_do_not_interrupt_song_when_caller_changes",
                ref arcadeMusicPlayThrough);

            ParsingHelper.TryAssignWithChangedBool(jObjectParsed, "arcade_start_timer_on_hold",
                ref arcadeStartTimerOnHold);

            return new CustomCampaign
            {
                CampaignName = customCampaignName,
                CampaignDays = customCampaignDays,
                CampaignIcon = customCampaignSprite,
                CampaignDayStrings = customCampaignDaysNames,
                CampaignDesktopName = customCampaignDesktopName,

                RemoveExistingEntries = removeAllExistingEntries,
                UseDLCEntries = useDLCEntries,
                ResetDefaultEntriesPermission = resetDefaultEntriesPermission,
                DoShowNewTagForMainGameEntries = doShowNewTagForMainGameEntries,

                SkipCallersCorrectly = skipCallersCorrectly,

                LoadingTexts = loadingTexts,

                DesktopUsernameText = desktopUsernameText,
                DesktopDateStartYear = desktopDateStartYear,
                DesktopDateStartMonth = desktopDateStartMonth,
                DesktopDateStartDay = desktopDateStartDay,
                UseEuropeDateFormat = useEuropeDateFormat,

                GameOverThreshold = gameOverThreshold,
                WarningThreshold = warningThreshold,
                WarningCallThresholdCallerAmounts = warningCallThresholdCallerAmounts,

                ShouldResetGameBeatenVariableOnReset = shouldResetGameBeatenVariableOnReset,

                EndCutsceneVideoName = endCutscenePath,
                GameOverCutsceneVideoName = gameOverCutscenePath,

                AlwaysRandomMusic = useRandomMusic,
                RemoveDefaultMusic = removeDefaultMusic,

                EntryBrowserAlwaysActive = entryBrowserAlwaysActive,
                ScorecardAlwaysActive = scorecardAlwaysActive,
                ArtbookAlwaysActive = artbookAlwaysActive,
                ArcadeAlwaysActive = arcadeAlwaysActive,

                ArcadeUnlockOnGameBeaten = arcadeUnlockOnGameBeaten,

                DisableAllDefaultVideos = disableDefaultVideos,

                RenameMainGameDesktopIcon = renameMainProgram,
                ChangeMainGameDesktopIcon = changeMainProgramSprite,

                AlwaysSkipCallButton = alwaysSkipCallButton,
                GameOverImmunity = gameOverImmunity,

                RemoveDefaultEmails = removeAllDefaultEmails,

                BackgroundSprites = backgroundSprites,
                GameFinishedBackground = backgroundFinishedGameSprite,

                DoNotSpeedUpTextFileScrolling = doNotSpeedUpTextFileScrolling,

                DisableDesktopLogo = disableDesktopLogo,
                CustomDesktopLogo = customDesktopLogo,
                CustomDesktopLogoTransparency = customDesktopLogoTransparency,

                DisableGreenColorBackground = disableGreenColorBackground,

                DefaultTheme = defaultTheme,
                DisablePickingThemeOption = disablePickingThemeOption,
                RemoveDefaultThemes = removeDefaultThemes,

                DoNotAccountDefaultRingtone = doNotAccountDefaultRingtone,

                Skip3DComputerScreenForCustomCampaign = skip3DComputerScreenForCustomCampaign,

                FadeInCustomCampaign = fadeInCustomCampaign,

                WaitBetweenCallers = waitBetweenCallers,
                EnableCustomWaitBetweenCallers = enableCustomWaitBetweenCallers,

                ArcadeRemoveAllValidFixedCallersWhenChoosing = arcadeRemoveAllValidFixedCallersWhenChoosing,
                ArcadeWaitBetweenCallers = arcadeWaitBetweenCallers,
                EnableArcadeCustomWaitBetweenCallers = enableArcadeCustomWaitBetweenCallers,
                ArcadeMusicPlayThrough = arcadeMusicPlayThrough,
                ArcadeStartTimerOnHold = arcadeStartTimerOnHold
            };
        }
    }
}