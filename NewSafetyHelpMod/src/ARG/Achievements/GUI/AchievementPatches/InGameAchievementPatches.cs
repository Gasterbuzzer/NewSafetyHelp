using System.Reflection;
using NewSafetyHelp.CustomCampaignSystem;
using UnityEngine;

namespace NewSafetyHelp.ARG.Achievements.GUI.AchievementPatches
{
    public static class InGameAchievementPatches
    {
        /// <summary>
        /// When the last time it was that the hold time was pressed.
        /// </summary>
        private static float holdTime = Time.time;

        private static float submitTime = Time.time;

        private static readonly FieldInfo CallerAudioSource =
            typeof(CallerController).GetField("callerAudioSource",
                BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);

        /// <summary>
        /// Checks if any caller achievements should be unlocked.
        /// </summary>
        public static void CheckARGAchievementsOnHoldDynamicCaller()
        {
            if (CustomCampaignGlobal.InCustomCampaign
                && ARGHelper.IsInARG)
            {
                holdTime = Time.time;
            }
        }

        /// <summary>
        /// Checks if any caller achievements should be unlocked.
        /// </summary>
        public static void CheckARGAchievementsOnHoldWithEntry()
        {
            if (CustomCampaignGlobal.InCustomCampaign
                && ARGHelper.IsInARG)
            {
                holdTime = Time.time;

                if (!ARGAchievementSave.GoAway.AchievementPreference.Value)
                {
                    AudioSource callerAudioSource =
                        (AudioSource)CallerAudioSource.GetValue(GlobalVariables.callerControllerScript);

                    if (callerAudioSource.isPlaying)
                    {
                        ARGAchievementHelper.UnlockGoAwayAchievement();
                    }
                }

                ARGAchievementHelper.UnlockCallerAchievement(GlobalVariables.callerControllerScript.currentCallerID);
            }
        }

        /// <summary>
        /// Checks if there are any achievements to be unlocked or events that are supposed to happen on submit.
        /// </summary>
        public static void CheckARGAchievementsSubmit()
        {
            if (CustomCampaignGlobal.InCustomCampaign
                && ARGHelper.IsInARG)
            {
                submitTime = Time.time;

                ARGAchievementHelper.UnlockIKnowThisOneAchievement(holdTime, submitTime);
            }
        }

        /// <summary>
        /// Returns the time since the caller was set to hold.
        /// </summary>
        /// <returns></returns>
        public static float GetTimeSinceHold()
        {
            return submitTime - holdTime;
        }
    }
}