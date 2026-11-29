using MelonLoader;
using System;
using System.Collections.Generic;
using NewSafetyHelp.CustomCampaignSystem;
using NewSafetyHelp.CustomCampaignSystem.CustomCampaignModel;
using NewSafetyHelp.ErrorDebugging;
using NewSafetyHelp.HelperFunctions;
using NewSafetyHelp.InGameSettings;
using NewSafetyHelp.JSONParsing;
using NewSafetyHelp.LoggingSystem;
using UnityEngine;
using UnityEngine.SceneManagement;
using NewSafetyHelp.VersionChecker;

// ReSharper disable RedundantDefaultMemberInitializer
namespace NewSafetyHelp
{
    public class NewSafetyHelpMainClass : MelonMod
    {
        public override void OnInitializeMelon()
        {
            // Preferences
            GlobalPreferences.InitializeMelonPreferences();

            // Subscribe to Unity's logging system
            Application.logMessageReceived += UnityLogHook.HandleUnityLog;

            // Check for updates.
            _ = AsyncVersionChecker.CheckForUpdates();

            // Print out checksum
            ChecksumChecker.PrintModChecksum();
        }

        public override void OnLateInitializeMelon()
        {
            // We delete all temp files and recreate them later.
            // (Makes sure we are up to date and doesn't leave residue).
            EmbedHelpers.DeleteTempFiles();

            if (GlobalPreferences.SkipComputerScene.Value)
            {
                SceneManager.LoadScene("MainMenuScene");
            }
        }

        public override void OnSceneWasLoaded(int buildIndex, string sceneName)
        {
            LoggingHelper.DebugLog(() =>
                $"Scene '{sceneName}' with build index '{buildIndex}' has been loaded!");

            MelonPreferences.Save(); // Save on scene change.
        }
    }

    // Add new Entries.
    [HarmonyLib.HarmonyPatch(typeof(EntryUnlockController), "Awake")]
    public static class MainClassForMonsterEntries
    {
        // If we show the update message again.
        public static bool ShowUpdateMessage = false;

        // Check if we already added the entries, if yes, we do not do it again.
        private static bool isInitializedMainOnce = false;

        public static bool AddedEntriesToCustomCampaign = false;

        public static MonsterProfile[] CopyMonsterProfiles;
        private static int monsterProfileSize = 0;

        // Copy of Tiers (6 tiers exist)
        public static readonly List<MonsterProfile[]> CopyTierUnlocks = new List<MonsterProfile[]>();
        public static readonly List<MonsterProfile[]> CopyXmasTier = new List<MonsterProfile[]>();

        private static MonsterProfile[] copyMonsterProfilesAfterAdding;

        // ReSharper disable once NotAccessedField.Local
        private static int monsterProfileSizeAfterAdding = 0; // May be used later. Don't remove.

        /// <summary>
        /// Adds extra entries to the list.
        /// We do this preferably here in order to make sure its
        /// </summary>
        /// <param name="__instance"> Caller of function. </param>
        // ReSharper disable once UnusedMember.Local
        // ReSharper disable once InconsistentNaming
        private static void Postfix(EntryUnlockController __instance)
        {
            if (!CustomCampaignGlobal.InCustomCampaign)
            {
                // We left the custom campaign. We reset the custom campaign values / entries.
                if (AddedEntriesToCustomCampaign)
                {
                    AddedEntriesToCustomCampaign = false;
                    __instance.allEntries.monsterProfiles = copyMonsterProfilesAfterAdding;
                }

                // Check if already added entries at any point.
                if (isInitializedMainOnce)
                {
                    // We already added them once, no need to add them again.
                    LoggingHelper.DebugLog("Custom Entries were already added. " +
                                           "Skipping adding them again. (This happens on scene reload).");
                    return;
                }

                // We create copy of the entry profiles. (Before adding all entries)
                CopyMonsterProfiles = __instance.allEntries.monsterProfiles;
                monsterProfileSize = CopyMonsterProfiles.Length;

                // Copies of tier unlocks.
                CopyTierUnlocks.Add(__instance.firstTierUnlocks.monsterProfiles);
                CopyTierUnlocks.Add(__instance.secondTierUnlocks.monsterProfiles);
                CopyTierUnlocks.Add(__instance.thirdTierUnlocks.monsterProfiles);
                CopyTierUnlocks.Add(__instance.fourthTierUnlocks.monsterProfiles);
                CopyTierUnlocks.Add(__instance.fifthTierUnlocks.monsterProfiles);
                CopyTierUnlocks.Add(__instance.sixthTierUnlocks.monsterProfiles);

                CopyXmasTier.Add(__instance.xmastFirstTier.monsterProfiles);
                CopyXmasTier.Add(__instance.xmasSecondTier.monsterProfiles);
                CopyXmasTier.Add(__instance.xmasThirdTier.monsterProfiles);
                CopyXmasTier.Add(__instance.xmasFourthTier.monsterProfiles);

                StartingJSONParsing(__instance);
            }
            else // Custom Campaign
            {
                CustomCampaignInitialization(__instance);
            }
        }

        /// <summary>
        /// Function to initialize the custom campaign values.
        /// </summary>
        /// <param name="__instance">Instance of the entry unlock controller.</param>
        private static void CustomCampaignInitialization(EntryUnlockController __instance)
        {
            if (!AddedEntriesToCustomCampaign)
            {
                // Invalid loading.
                if (CopyMonsterProfiles.Length <= 0
                    || monsterProfileSize <= 0)
                {
                    LoggingHelper.CriticalErrorLog("Loading of old values to add the entries to failed! " +
                                                   "(Count == 0)");
                    return;
                }

                CustomCampaign customCampaign = CustomCampaignGlobal.GetActiveCustomCampaign();

                if (customCampaign == null)
                {
                    return;
                }

                if (customCampaign.RemoveExistingEntries)
                {
                    // Remove all entries.
                    __instance.allEntries.monsterProfiles = Array.Empty<MonsterProfile>();
                }
                else // Else we replace our current entries with the original copy and add the entries to that.
                {
                    // If to use the DLC entries instead.
                    if (customCampaign.UseDLCEntries)
                    {
                        LoggingHelper.DebugLog("Using DLC monster profiles.");
                        __instance.allEntries.monsterProfiles = __instance.allXmasEntries.monsterProfiles;
                    }
                    else
                    {
                        __instance.allEntries.monsterProfiles = CopyMonsterProfiles;
                    }
                }

                LoggingHelper.InfoLog("Entries are now being added... (Custom Campaign)",
                    consoleColor: ConsoleColor.Green);

                // Replace all entries that need replacement.
                CustomCampaignGlobal.ReplaceAllProvidedCampaignEntries(ref __instance.allEntries);

                // Read all JSON and add all monsters and campaigns (/Calls)
                CustomCampaignGlobal.AddAllCustomCampaignEntriesToArray(ref __instance.allEntries);

                AddedEntriesToCustomCampaign = true;
                LoggingHelper.InfoLog("Added/Modified all custom entries successfully! (Custom Campaign)",
                    consoleColor: ConsoleColor.Green);
            }
        }

        /// <summary>
        /// Small helper function to start the JSON parsing process.
        /// </summary>
        /// <param name="__instance">Instance of the EntryUnlockController.</param>
        public static void StartingJSONParsing(EntryUnlockController __instance)
        {
            LoggingHelper.InfoLog("Now parsing all '.json' files...", consoleColor: ConsoleColor.Green);

            // Read all JSON and add all entries and campaigns
            ParseJSONFiles.LoadAllJSON(__instance);

            // Create copy after adding all custom entries that belong to the main campaign.
            copyMonsterProfilesAfterAdding = __instance.allEntries.monsterProfiles;
            monsterProfileSizeAfterAdding = copyMonsterProfilesAfterAdding.Length;

            isInitializedMainOnce = true;
            LoggingHelper.InfoLog("Loaded all '.json' files successfully!", consoleColor: ConsoleColor.Green);
        }
    }
}