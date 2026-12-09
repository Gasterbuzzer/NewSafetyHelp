using System.Reflection;
using NewSafetyHelp.CustomCampaignSystem;
using UnityEngine;

namespace NewSafetyHelp.ARG.Achievements.GUI.AchievementPatches
{
    public static class GoAwayPatches
    {
        private static readonly FieldInfo CallerAudioSource =
            typeof(CallerController).GetField("callerAudioSource",
                BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);

        public static void CheckDaveAchievement()
        {
            if (CustomCampaignGlobal.InCustomCampaign
                && ARGHelper.IsInARG)
            {
                AudioSource callerAudioSource =
                    (AudioSource)CallerAudioSource.GetValue(GlobalVariables.callerControllerScript);

                if (callerAudioSource.isPlaying)
                {
                    ARGAchievementHelper.UnlockGoAwayAchievement();
                }
            }
        }
    }
}