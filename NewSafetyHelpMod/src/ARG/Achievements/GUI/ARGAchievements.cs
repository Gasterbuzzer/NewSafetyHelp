using JetBrains.Annotations;
using NewSafetyHelp.ARG.Achievements.GUI.AchievementPopup;
using NewSafetyHelp.CustomCampaignSystem;
using NewSafetyHelp.CustomCampaignSystem.CustomCampaignModel;
using NewSafetyHelp.ImportFiles;
using NewSafetyHelp.LoggingSystem;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace NewSafetyHelp.ARG.Achievements.GUI
{
    public static class ARGAchievements
    {
        private const float AchievementBoxHeight = 80f;
        private const float AchievementBoxWidth = 345f;

        [CanBeNull] private static GameObject contentBox;

        public static void CreateAchievementsIcon()
        {
            GameObject mainMenuCanvas = GameObject.Find("MainMenuCanvas");

            /*
             * Add Achievement Box
             */

            GameObject leftHandSide = mainMenuCanvas.transform.Find("Desktop/Programs").gameObject;

            GameObject achievementProgram = Object.Instantiate(leftHandSide.transform.Find("HSH-Executable"),
                leftHandSide.transform).gameObject;

            achievementProgram.name = "AchievementProgram";

            Object.Destroy(achievementProgram.GetComponent<HSHExecutableBehavior>());

            // Change Executable name.
            achievementProgram.transform.GetChild(0).GetChild(0).GetComponent<TextMeshProUGUI>().text = "Achievement";

            // Change Icon.
            achievementProgram.transform.GetComponent<Image>().sprite = EmbedLoader.AdminIcon;

            ARGAchievementClickEventDesktopIcon argAchievementClickEventDesktopIconComponent =
                achievementProgram.AddComponent<ARGAchievementClickEventDesktopIcon>();

            Button doubleClickButton = achievementProgram.GetComponent<Button>();

            doubleClickButton.onClick.RemoveAllListeners(); // Remove all previous on click events.

            doubleClickButton.onClick.AddListener(argAchievementClickEventDesktopIconComponent.OpenAchievementPopup);

            achievementProgram.SetActive(true);

            /*
             * Create Achievement Window
             */

            GameObject achievementWindow = Object
                .Instantiate(mainMenuCanvas.transform.GetChild(4).gameObject, mainMenuCanvas.transform).gameObject;

            ARGAchievementPopupLogic.SetAchievementPopup(achievementWindow);

            // Rename Program
            achievementWindow.name = "AchievementWindow";

            GameObject programTitle = achievementWindow.transform.GetChild(0).GetChild(3).gameObject;

            programTitle.GetComponent<TextMeshProUGUI>().text = "ACHIEVEMENT TRACKER";

            GameObject programLogo = achievementWindow.transform.GetChild(0).GetChild(2).gameObject;

            programLogo.GetComponent<Image>().sprite = EmbedLoader.AdminIcon;

            // Resize the Window
            RectTransform achievementWindowRectTransform = achievementWindow.GetComponent<RectTransform>();

            achievementWindowRectTransform.offsetMax = new Vector2(200, 127.645f);
            achievementWindowRectTransform.offsetMin = new Vector2(-200, -159.165f);

            // Exit Button
            GameObject closeButton = achievementWindow.transform.GetChild(0).GetChild(0).gameObject;

            Button[] buttonComponents = closeButton.GetComponents<Button>();

            // Destroy first unused button
            Object.Destroy(buttonComponents[0]);

            buttonComponents[1].onClick.RemoveAllListeners();
            buttonComponents[1].onClick.AddListener(ARGAchievementPopupLogic.CloseAchievementPopup);

            // Resize the Window
            GameObject scrollView = achievementWindow.transform.GetChild(1).gameObject;

            RectTransform scrollViewRectTransform = scrollView.GetComponent<RectTransform>();

            scrollViewRectTransform.offsetMax = new Vector2(190, 104.965f);
            scrollViewRectTransform.offsetMin = new Vector2(-190.515f, -133.125f);

            // Prevent window from scrolling horizontally.
            ScrollRect scrollViewScrollRect = scrollView.GetComponent<ScrollRect>();

            scrollViewScrollRect.horizontal = false;
            scrollViewScrollRect.scrollSensitivity = 30;

            // Viewport

            GameObject viewPort = scrollView.transform.GetChild(0).gameObject;

            viewPort.GetComponent<Image>().color = new Color(0.5f, 0.5f, 0.5f, 0.2f);

            CustomCampaign customCampaign = CustomCampaignGlobal.GetActiveCustomCampaign();

            if (customCampaign.GameFinishedBackground == null)
            {
                // Replace background Image
                viewPort.GetComponent<Image>().sprite =
                    mainMenuCanvas.transform.GetChild(0).GetComponent<Image>().sprite;
            }
            else
            {
                viewPort.GetComponent<Image>().sprite = customCampaign.GameFinishedBackground;
            }

            // Add achievement parts

            // Remove text in content
            contentBox = viewPort.transform.GetChild(0).gameObject;

            Object.Destroy(contentBox.transform.GetChild(0).gameObject);

            VerticalLayoutGroup contentBoxVerticalLayoutGroup = contentBox.GetComponent<VerticalLayoutGroup>();
            contentBoxVerticalLayoutGroup.spacing = 10;

            contentBoxVerticalLayoutGroup.padding = new RectOffset(10, 10, 10, 10);
            contentBoxVerticalLayoutGroup.childControlHeight = true;
            contentBoxVerticalLayoutGroup.childForceExpandHeight = false;
        }

        /// <summary>
        /// Adds an achievement element to be rendered in the achievement list.
        /// </summary>
        /// <param name="achievement">Achievement to be added.</param>
        private static void CreateAchievementInAchievementList(CustomAchievement achievement)
        {
            if (contentBox == null)
            {
                LoggingHelper.ErrorLog(
                    "Attempted to add achievement element to achievement window while it is not created. " +
                    "Unable to add achievement.");
                return;
            }

            GameObject achievementBox = new GameObject(achievement.AchievementName, typeof(RectTransform));
            achievementBox.transform.SetParent(contentBox.transform, false);

            achievementBox.AddComponent<CanvasRenderer>();
            achievementBox.AddComponent<CanvasGroup>().blocksRaycasts = false;

            // Add for enable
            achievementBox.AddComponent<ARGAchievementListTrackerElementScript>().Initialize(achievement);

            RectTransform achievementBoxRectTransform = achievementBox.GetComponent<RectTransform>();
            achievementBoxRectTransform.sizeDelta = new Vector2(AchievementBoxWidth, AchievementBoxHeight);

            LayoutElement layoutElement = achievementBox.AddComponent<LayoutElement>();
            layoutElement.preferredWidth = AchievementBoxWidth;
            layoutElement.preferredHeight = AchievementBoxHeight;

            // Background
            GameObject backgroundCorner = new GameObject("backgroundCorner", typeof(RectTransform));
            backgroundCorner.transform.SetParent(achievementBox.transform, false);

            RectTransform backgroundCornerRectTransform = backgroundCorner.GetComponent<RectTransform>();
            backgroundCornerRectTransform.anchorMin = new Vector2(0, 0);
            backgroundCornerRectTransform.anchorMax = new Vector2(1, 1);
            backgroundCornerRectTransform.offsetMin = Vector2.zero;
            backgroundCornerRectTransform.offsetMax = Vector2.zero;

            Image backgroundCornerImage = backgroundCorner.AddComponent<Image>();
            backgroundCornerImage.color = new Color32(125, 125, 255, 255);
            backgroundCornerImage.sprite = null;

            // Inner Background
            GameObject innerBackground = new GameObject("innerBackgroundImage", typeof(RectTransform));
            innerBackground.transform.SetParent(backgroundCorner.transform, false);

            RectTransform innerBackgroundImageRectTransform = innerBackground.GetComponent<RectTransform>();
            innerBackgroundImageRectTransform.anchorMin = new Vector2(0.01f, 0.05f);
            innerBackgroundImageRectTransform.anchorMax = new Vector2(0.99f, 0.95f);
            innerBackgroundImageRectTransform.offsetMin = Vector2.zero;
            innerBackgroundImageRectTransform.offsetMax = Vector2.zero;

            Image innerBackgroundImage = innerBackground.AddComponent<Image>();
            innerBackgroundImage.color = new Color32(125, 125, 255, 255);
            innerBackgroundImage.sprite = null;

            // Title
            GameObject titlePart = new GameObject("titlePart", typeof(RectTransform));
            titlePart.transform.SetParent(achievementBox.transform, false);

            TextMeshProUGUI textPartTextMeshProUGUI = titlePart.AddComponent<TextMeshProUGUI>();
            textPartTextMeshProUGUI.color = Color.black;
            textPartTextMeshProUGUI.fontStyle = FontStyles.Bold;

            RectTransform textPartRectTransform = titlePart.GetComponent<RectTransform>();
            textPartRectTransform.anchorMin = new Vector2(0, 0);
            textPartRectTransform.anchorMax = new Vector2(1, 1);

            if (achievement.AchievementIcon == null)
            {
                GameObject achievementBoxContent = new GameObject("achievementBoxContent", typeof(RectTransform));
                achievementBoxContent.transform.SetParent(achievementBox.transform, false);
                achievementBoxContent.transform.SetAsLastSibling();

                RectTransform achievementBoxRect = achievementBoxContent.GetComponent<RectTransform>();
                achievementBoxRect.anchorMin = new Vector2(0, 0);
                achievementBoxRect.anchorMax = new Vector2(1, 1);
                achievementBoxRect.offsetMin = new Vector2(0, 0);
                achievementBoxRect.offsetMax = new Vector2(0, 0);

                HorizontalLayoutGroup layoutGroup = achievementBoxContent.AddComponent<HorizontalLayoutGroup>();
                layoutGroup.padding = new RectOffset(10, 10, 5, 5);
                layoutGroup.childAlignment = TextAnchor.MiddleLeft;
                layoutGroup.spacing = 30f;
                layoutGroup.childControlWidth = true;
                layoutGroup.childControlHeight = true;
                layoutGroup.childForceExpandWidth = false;
                layoutGroup.childForceExpandHeight = true;

                // Title part
                textPartRectTransform.SetParent(achievementBoxContent.transform, false);

                textPartTextMeshProUGUI.fontSize = 16;
                textPartTextMeshProUGUI.alignment = TextAlignmentOptions.MidlineLeft;
                textPartTextMeshProUGUI.overflowMode = TextOverflowModes.Truncate;
                textPartTextMeshProUGUI.enableWordWrapping = true;

                LayoutElement titleLayout = textPartRectTransform.gameObject.AddComponent<LayoutElement>();
                titleLayout.minWidth = 130f;
                titleLayout.preferredWidth = 130f;
                titleLayout.flexibleWidth = 0f;

                // Description Part
                GameObject descriptionPart = new GameObject("descriptionPart", typeof(RectTransform));
                descriptionPart.transform.SetParent(achievementBoxContent.transform, false);

                TextMeshProUGUI descriptionPartTextMeshProUGUI = descriptionPart.AddComponent<TextMeshProUGUI>();
                descriptionPartTextMeshProUGUI.color = Color.black;

                descriptionPartTextMeshProUGUI.fontSize = 13;
                descriptionPartTextMeshProUGUI.alignment = TextAlignmentOptions.MidlineLeft;

                descriptionPartTextMeshProUGUI.enableWordWrapping = true;
                descriptionPartTextMeshProUGUI.overflowMode = TextOverflowModes.Truncate;

                LayoutElement descLayout = descriptionPart.AddComponent<LayoutElement>();
                descLayout.minWidth = 0f;
                descLayout.preferredWidth = 0f;
                descLayout.flexibleWidth = 1f;
            }
            else
            {
                // Add Achievement Icon
                GameObject achievementIcon = new GameObject("achievementIcon", typeof(RectTransform));
                achievementIcon.transform.SetParent(achievementBox.transform, false);

                RectTransform achievementIconRectTransform = achievementIcon.GetComponent<RectTransform>();
                //achievementIconRectTransform.anchorMin = new Vector2(0, 0);
                //achievementIconRectTransform.anchorMax = new Vector2(1, 1);

                achievementIconRectTransform.offsetMin = Vector2.zero;
                achievementIconRectTransform.offsetMax = Vector2.zero;

                achievementIconRectTransform.anchorMin = new Vector2(0, 0.5f);
                achievementIconRectTransform.anchorMax = new Vector2(0, 0.5f);

                achievementIconRectTransform.sizeDelta = new Vector2(60, 60);

                achievementIconRectTransform.anchoredPosition = new Vector2(40, 0);

                Image achievementIconImage = achievementIcon.AddComponent<Image>();
                achievementIconImage.color = new Color32(255, 255, 255, 255);
                achievementIconImage.sprite = achievement.AchievementIcon;

                // Adjust the Title
                textPartRectTransform.offsetMin = new Vector2(80, 40);
                textPartRectTransform.offsetMax = new Vector2(-170, 0);

                textPartTextMeshProUGUI.fontSize = 18;
                textPartTextMeshProUGUI.alignment = TextAlignmentOptions.Center;
                textPartTextMeshProUGUI.horizontalAlignment = HorizontalAlignmentOptions.Left;

                // Adding Description
                GameObject descriptionPart = new GameObject("descriptionPart", typeof(RectTransform));
                descriptionPart.transform.SetParent(achievementBox.transform, false);

                TextMeshProUGUI descriptionPartTextMeshProUGUI = descriptionPart.AddComponent<TextMeshProUGUI>();
                descriptionPartTextMeshProUGUI.color = Color.black;

                descriptionPartTextMeshProUGUI.fontSize = 13;
                descriptionPartTextMeshProUGUI.alignment = TextAlignmentOptions.Left;

                descriptionPartTextMeshProUGUI.enableWordWrapping = true;
                descriptionPartTextMeshProUGUI.overflowMode = TextOverflowModes.Truncate;
                descriptionPartTextMeshProUGUI.verticalAlignment = VerticalAlignmentOptions.Top;

                RectTransform descriptionPartRectTransform = descriptionPart.GetComponent<RectTransform>();
                descriptionPartRectTransform.anchorMin = new Vector2(0, 0);
                descriptionPartRectTransform.anchorMax = new Vector2(1, 1);

                descriptionPartRectTransform.pivot = new Vector2(0, 1f);
                descriptionPartRectTransform.sizeDelta = new Vector2(-75, -25);
                descriptionPartRectTransform.anchoredPosition = new Vector2(77, -27);

                titlePart.transform.SetAsLastSibling();
            }
        }

        /// <summary>
        /// Adds all ARG achievements to the achievement list.
        /// </summary>
        public static void AddAllARGAchievements()
        {
            CreateAchievementInAchievementList(ARGAchievementSave.TheStart);
            CreateAchievementInAchievementList(ARGAchievementSave.TheReturn);
            CreateAchievementInAchievementList(ARGAchievementSave.TheRespite);
            CreateAchievementInAchievementList(ARGAchievementSave.TheChorus);
            CreateAchievementInAchievementList(ARGAchievementSave.TheClimax);

            CreateAchievementInAchievementList(ARGAchievementSave.TheEndOfEverything);
            CreateAchievementInAchievementList(ARGAchievementSave.TheDeathOfDave);

            CreateAchievementInAchievementList(ARGAchievementSave.TheGoldStandard);
            CreateAchievementInAchievementList(ARGAchievementSave.TheWorstOfTheWorst);
            CreateAchievementInAchievementList(ARGAchievementSave.TheBestOfTheBest);

            CreateAchievementInAchievementList(ARGAchievementSave.Critter101);
            CreateAchievementInAchievementList(ARGAchievementSave.ClockedIn);
            CreateAchievementInAchievementList(ARGAchievementSave.DrSafety);

            CreateAchievementInAchievementList(ARGAchievementSave.EmployeeOfTheMonth);

            CreateAchievementInAchievementList(ARGAchievementSave.FMinus);
            CreateAchievementInAchievementList(ARGAchievementSave.GoAway);
            CreateAchievementInAchievementList(ARGAchievementSave.GoodRiddance);

            CreateAchievementInAchievementList(ARGAchievementSave.WaitIKnowThisOne);

            CreateAchievementInAchievementList(ARGAchievementSave.TWFuIG9uIHRoZSBTY3JlZW4);
            CreateAchievementInAchievementList(ARGAchievementSave.ArcanaMachinae);

            CreateAchievementInAchievementList(ARGAchievementSave.EmployeeOfTheCentury);
        }
    }
}