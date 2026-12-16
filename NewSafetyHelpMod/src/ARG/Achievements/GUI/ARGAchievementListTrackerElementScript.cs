using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace NewSafetyHelp.ARG.Achievements.GUI
{
    public class ARGAchievementListTrackerElementScript : MonoBehaviour
    {
        private TextMeshProUGUI descriptionTextMeshPro;
        private TextMeshProUGUI titleTextMeshPro;
        private Image innerBackground;
        private Image cornerBackground;
        private Image achievementIcon;

        private CustomAchievement customAchievementToCheck;

        private static readonly Color GreyColor = new Color(90f / 255f, 90f / 255f, 90f / 255f);

        private static readonly Color BrighterText = new Color(163f / 255f, 163f / 255f, 163f / 255f);

        /// <summary>
        /// Initializes the ARG Achievements variables.
        /// </summary>
        /// <param name="customAchievement">Custom Achievement that this element is associated with.</param>
        public void Initialize(CustomAchievement customAchievement)
        {
            customAchievementToCheck = customAchievement;
        }

        /// <summary>
        /// Find all necessary GameObjects.
        /// </summary>
        private void Awake()
        {
            if (customAchievementToCheck.AchievementIcon != null)
            {
                Transform descriptionPartTransform = gameObject.transform.Find("descriptionPart");

                if (descriptionPartTransform != null)
                {
                    descriptionTextMeshPro = descriptionPartTransform.gameObject.GetComponent<TextMeshProUGUI>();
                }

                Transform titlePartTransform = gameObject.transform.Find("titlePart");

                if (titlePartTransform != null)
                {
                    titleTextMeshPro = titlePartTransform.gameObject.GetComponent<TextMeshProUGUI>();
                }

                Transform achievementIconTransform = gameObject.transform.Find("achievementIcon");

                if (achievementIconTransform != null)
                {
                    achievementIcon = achievementIconTransform.gameObject.GetComponent<Image>();
                }
            }
            else
            {
                Transform descriptionPartTransform =
                    gameObject.transform.Find("achievementBoxContent").Find("descriptionPart");

                if (descriptionPartTransform != null)
                {
                    descriptionTextMeshPro = descriptionPartTransform.gameObject.GetComponent<TextMeshProUGUI>();
                }

                Transform titlePartTransform = gameObject.transform.Find("achievementBoxContent").Find("titlePart");

                if (titlePartTransform != null)
                {
                    titleTextMeshPro = titlePartTransform.gameObject.GetComponent<TextMeshProUGUI>();
                }

                Transform achievementIconTransform = gameObject.transform.Find("achievementIcon");

                if (achievementIconTransform != null)
                {
                    achievementIcon = achievementIconTransform.gameObject.GetComponent<Image>();
                }
            }

            // Backgrounds
            Transform backgroundCornerTransform = gameObject.transform.Find("backgroundCorner");
            if (backgroundCornerTransform != null)
            {
                cornerBackground = backgroundCornerTransform.gameObject.GetComponent<Image>();
            }

            Transform innerBackgroundTransform =
                gameObject.transform.Find("backgroundCorner").Find("innerBackgroundImage");
            if (innerBackgroundTransform != null)
            {
                innerBackground = innerBackgroundTransform.gameObject.GetComponent<Image>();
            }
        }

        /// <summary>
        /// On each enable / opening of the achievement window.
        /// </summary>
        private void OnEnable()
        {
            // Description
            if (descriptionTextMeshPro != null)
            {
                if (!customAchievementToCheck.AchievementHidden
                    || customAchievementToCheck.AchievementPreference.Value)
                {
                    descriptionTextMeshPro.text = customAchievementToCheck.AchievementDescription;
                }
                else
                {
                    descriptionTextMeshPro.text = "???";
                }

                if (!customAchievementToCheck.AchievementPreference.Value)
                {
                    descriptionTextMeshPro.color = BrighterText;
                }
                else
                {
                    descriptionTextMeshPro.color = Color.black;
                }

                if (customAchievementToCheck.AchievementIcon != null)
                {
                    descriptionTextMeshPro.ForceMeshUpdate(true);

                    if (descriptionTextMeshPro.textInfo.lineCount <= 1)
                    {
                        descriptionTextMeshPro.verticalAlignment = VerticalAlignmentOptions.Baseline;
                    }
                    else
                    {
                        descriptionTextMeshPro.verticalAlignment = VerticalAlignmentOptions.Top;
                    }
                }
            }

            // Title
            if (titleTextMeshPro != null)
            {
                if (customAchievementToCheck.AchievementHidden && !customAchievementToCheck.AchievementPreference.Value)
                {
                    titleTextMeshPro.text = "???";
                }
                else if (!customAchievementToCheck.AchievementPreference.Value)
                {
                    titleTextMeshPro.text = "???";
                }
                else
                {
                    titleTextMeshPro.text = customAchievementToCheck.AchievementName;
                }
            }

            // Background Color
            if (!customAchievementToCheck.AchievementPreference.Value)
            {
                if (innerBackground != null)
                {
                    innerBackground.color =
                        GreyColor * GlobalVariables.colorPaletteController.colorPalette.colorSwatch[3];
                }

                if (cornerBackground != null)
                {
                    cornerBackground.color =
                        GreyColor * GlobalVariables.colorPaletteController.colorPalette.colorSwatch[2];
                }

                if (cornerBackground != null)
                {
                    cornerBackground.color =
                        GreyColor * GlobalVariables.colorPaletteController.colorPalette.colorSwatch[2];
                }

                if (achievementIcon != null)
                {
                    achievementIcon.color = GreyColor;
                }
            }
            else
            {
                if (innerBackground != null)
                {
                    innerBackground.color = GlobalVariables.colorPaletteController.colorPalette.colorSwatch[3];
                }

                if (cornerBackground != null)
                {
                    cornerBackground.color = GlobalVariables.colorPaletteController.colorPalette.colorSwatch[2];
                }

                if (achievementIcon != null)
                {
                    achievementIcon.color = Color.white;
                }
            }
        }
    }
}