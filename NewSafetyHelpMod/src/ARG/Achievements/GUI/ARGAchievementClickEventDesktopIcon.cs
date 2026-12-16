using NewSafetyHelp.ARG.Achievements.GUI.AchievementPopup;
using UnityEngine;

namespace NewSafetyHelp.ARG.Achievements.GUI
{
    public class ARGAchievementClickEventDesktopIcon : MonoBehaviour
    {
        private float lastClickTime;
        private const float DoubleClickThreshold = 0.3f;

        /// <summary>
        /// Click Event for opening the keypad popup.
        /// </summary>
        public void OpenAchievementPopup()
        {
            float timeSinceLastClick = Time.time - lastClickTime;

            if (timeSinceLastClick <= DoubleClickThreshold)
            {
                ARGAchievementPopupLogic.OpenAchievementPopup();
            }

            lastClickTime = Time.time;
        }
    }
}