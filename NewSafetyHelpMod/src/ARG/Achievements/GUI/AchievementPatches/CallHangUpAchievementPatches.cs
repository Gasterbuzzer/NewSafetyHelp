using System.Reflection;
using NewSafetyHelp.CustomCampaignSystem;
using UnityEngine;

namespace NewSafetyHelp.ARG.Achievements.GUI.AchievementPatches
{
    public static class CallHangUpAchievementPatches
    {
        private static readonly FieldInfo CallerAudioSource =
            typeof(CallerController).GetField("callerAudioSource",
                BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);

        public static void CheckARGAchievements()
        {
            if (CustomCampaignGlobal.InCustomCampaign
                && ARGHelper.IsInARG)
            {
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
    }
}