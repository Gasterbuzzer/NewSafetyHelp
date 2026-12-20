using System.Collections.Generic;
using JetBrains.Annotations;
using NewSafetyHelp.CustomCampaignSystem.Abstract;
using UnityEngine;

namespace NewSafetyHelp.CustomCampaignSystem.Modifier.Data
{
    public class CustomModifier : CustomCampaignElementBase
    {
        /*
         * Conditions of Modifier Section
         */

        // Days the modifier appears in, if set to null, it will apply every day.
        // If a single day was added only, then we only have single day added.
        [CanBeNull] public List<int> UnlockDays = null;

        // If the modifier should only work if the game was finished.
        public bool OnlyIfGameFinished = false;

        // Similar to the above, just that this one ignores save resets.
        public bool OnlyIfGameIsFinishedIgnoringReset = false;

        /*
         * Username Section (Desktop username)
         */
        public VariableChanged<string> UsernameText = new VariableChanged<string>
        {
            Data = string.Empty
        };

        /*
         * Date Section
         */

        public VariableChanged<string> DateLabelOverwritten = new VariableChanged<string>
        {
            Data = "NO_DATE_SET"
        };

        /*
         * Desktop Background Section
         */
        public List<Sprite> DesktopBackgrounds = new List<Sprite>();

        // URLs to each animated background.
        public List<string> AnimatedDesktopBackgrounds = new List<string>();
        public bool BlackBackgroundOnAnimatedBackground = false;

        public VariableChanged<bool> AnimatedDesktopBackgroundShouldLoop = new VariableChanged<bool>
        {
            Data = true
        };

        // If to disable the color the background green (or custom) the same as the main game does.
        public bool DisableColorBackground = false;

        // Color for background. If null, it means not set.
        public Color? DesktopBackgroundColor = null;

        public VariableChanged<Sprite> GameFinishedBackground = new VariableChanged<Sprite>();

        /*
         * Desktop Logo Section
         */

        // Disables the desktop logo "Home Safety Hotline" from the background (Also disables custom ones)
        public VariableChanged<bool> DisableDesktopLogo = new VariableChanged<bool>
        {
            Data = false
        };

        // Logo to show in desktop (if not disabled)
        public VariableChanged<Sprite> CustomBackgroundLogo = new VariableChanged<Sprite>();

        public VariableChanged<float> BackgroundLogoTransparency = new VariableChanged<float>
        {
            Data = 0.2627f
        };

        /*
         * Programs on Desktop Section
         */

        // Video Player
        public VariableChanged<bool> VideoPlayerDesktopIsWideMode = new VariableChanged<bool>
        {
            Data = false
        };

        // Main Game Desktop Program
        public VariableChanged<string> RenameMainGameDesktopIcon = new VariableChanged<string>
        {
            Data = string.Empty
        };

        public VariableChanged<Sprite> MainGameDesktopIcon = new VariableChanged<Sprite>();

        // Mailbox Icon on Desktop
        public VariableChanged<Sprite> MailboxIcon = new VariableChanged<Sprite>();
        public VariableChanged<Sprite> ApplicationMailboxIcon = new VariableChanged<Sprite>();
        public VariableChanged<string> MailboxRename = new VariableChanged<string>();
        public VariableChanged<string> ApplicationMailboxTitle = new VariableChanged<string>();

        public VariableChanged<bool> DisplayMailboxOnDesktop = new VariableChanged<bool>
        {
            Data = false
        };

        // Entry Browser Icon on Desktop
        public VariableChanged<Sprite> EntryBrowserIcon = new VariableChanged<Sprite>();
        public VariableChanged<Sprite> ApplicationEntryBrowserIcon = new VariableChanged<Sprite>();
        public VariableChanged<string> EntryBrowserRename = new VariableChanged<string>();
        public VariableChanged<string> ApplicationEntryBrowserTitle = new VariableChanged<string>();

        public VariableChanged<bool> DisplayEntryBrowserOnDesktop = new VariableChanged<bool>
        {
            Data = false
        };

        // Options Icon on Desktop
        public VariableChanged<Sprite> OptionsIcon = new VariableChanged<Sprite>();
        public VariableChanged<Sprite> ApplicationOptionsIcon = new VariableChanged<Sprite>();
        public VariableChanged<string> OptionsRename = new VariableChanged<string>();
        public VariableChanged<string> ApplicationOptionsTitle = new VariableChanged<string>();

        // Artbook Icon on Desktop
        public VariableChanged<Sprite> ArtbookIcon = new VariableChanged<Sprite>();
        public VariableChanged<Sprite> ApplicationArtbookIcon = new VariableChanged<Sprite>();
        public VariableChanged<string> ArtbookRename = new VariableChanged<string>();
        public VariableChanged<string> ApplicationArtbookTitle = new VariableChanged<string>();
        public List<ArtbookPage> ArtbookPages = new List<ArtbookPage>();

        public VariableChanged<bool> DisplayArtbookOnDesktop = new VariableChanged<bool>
        {
            Data = false
        };

        // Arcade Icon on Desktop
        public VariableChanged<Sprite> ArcadeIcon = new VariableChanged<Sprite>();
        public VariableChanged<string> ArcadeRename = new VariableChanged<string>();

        public VariableChanged<bool> DisplayArcadeOnDesktop = new VariableChanged<bool>
        {
            Data = false
        };

        // The same as proving arcade music through a single file, but this makes it easier with less control.
        // This will simply be added to the end of the "chances" list.

        public bool CompressModifierArcadeMusic = true;

        public VariableChanged<List<string>> CustomArcadeMusicPaths = new VariableChanged<List<string>>
        {
            Data = new List<string>()
        };

        public VariableChanged<List<RichAudioClip>> CustomArcadeMusic = new VariableChanged<List<RichAudioClip>>
        {
            Data = new List<RichAudioClip>()
        };

        public VariableChanged<bool> EnableIntermissionMusicInArcadeMode = new VariableChanged<bool>
        {
            Data = false
        };

        public VariableChanged<List<string>> CustomArcadeIntermissionMusicPaths = new VariableChanged<List<string>>
        {
            Data = new List<string>()
        };

        public VariableChanged<List<RichAudioClip>> CustomArcadeIntermissionMusic =
            new VariableChanged<List<RichAudioClip>>
            {
                Data = new List<RichAudioClip>()
            };

        public VariableChanged<bool> ArcadeAlwaysEnableSkipCallWaitButton = new VariableChanged<bool>
        {
            Data = false
        };

        public VariableChanged<bool> ArcadeEnableCallTimeOut = new VariableChanged<bool>
        {
            Data = false
        };

        public VariableChanged<float> ArcadeCallTimeOutTime = new VariableChanged<float>
        {
            Data = 3.0f
        };

        public VariableChanged<float> ArcadeCallTimeTextUpdateRate = new VariableChanged<float>
        {
            Data = 1.0f
        };

        public VariableChanged<bool> ArcadeSubmitAnswerAreLockedIn = new VariableChanged<bool>
        {
            Data = false
        };

        public VariableChanged<List<string>> ArcadeRandomStartTexts = new VariableChanged<List<string>>
        {
            Data = new List<string>()
        };

        public VariableChanged<List<string>> ArcadeRandomEndTexts = new VariableChanged<List<string>>
        {
            Data = new List<string>()
        };

        public VariableChanged<bool> ArcadeEnableQuickSubmitBonusPoints = new VariableChanged<bool>
        {
            Data = false
        };

        public VariableChanged<float> ArcadeQuickSubmitBonusPoints = new VariableChanged<float>
        {
            Data = 20f
        };

        public VariableChanged<float> ArcadeQuickSubmitSecondsPassed = new VariableChanged<float>
        {
            Data = 10f
        };

        // Scorecard: Weekly Report Icon on Desktop
        public VariableChanged<Sprite> ScorecardIcon = new VariableChanged<Sprite>();
        public VariableChanged<Sprite> ApplicationScorecardIcon = new VariableChanged<Sprite>();
        public VariableChanged<string> ScorecardRename = new VariableChanged<string>();
        public VariableChanged<string> ApplicationScorecardTitle = new VariableChanged<string>();

        public VariableChanged<bool> DisplayScorecardOnDesktop = new VariableChanged<bool>
        {
            Data = false
        };

        // Credits
        public VariableChanged<string> DesktopCredits = new VariableChanged<string>
        {
            Data = null
        };

        public VariableChanged<Sprite> CreditsIcon = new VariableChanged<Sprite>();
        public VariableChanged<string> CreditsRename = new VariableChanged<string>();

        public VariableChanged<bool> HideDesktopCredits = new VariableChanged<bool>
        {
            Data = false
        };

        // For those who want more immersion. Should not be recommended.
        public VariableChanged<bool> HideDiscordProgram = new VariableChanged<bool>();

        /*
         * Special Desktop Options Section
         */

        // Strings shown at the beginning of each day.
        public List<string> DayTitleStrings = new List<string>();

        /*
         * Final Cutscene
         */

        // If the final cutscene should fade to black.
        public VariableChanged<bool> FinalCutsceneFadeToBlack = new VariableChanged<bool>
        {
            Data = true
        };

        public VariableChanged<bool> FinalCutsceneShake = new VariableChanged<bool>
        {
            Data = true
        };

        public VariableChanged<bool> FinalCutsceneGlitchSounds = new VariableChanged<bool>
        {
            Data = true
        };

        public VariableChanged<bool> FinalCutscenePreventClicks = new VariableChanged<bool>
        {
            Data = false
        };

        public VariableChanged<float> FinalCutsceneFadeDuration = new VariableChanged<float>
        {
            Data = 3f
        };

        public VariableChanged<float> FinalCutsceneFadePaddingDuration = new VariableChanged<float>
        {
            Data = 1f
        };

        public VariableChanged<bool> FinalCutsceneStopAudioAfterFade = new VariableChanged<bool>
        {
            Data = true
        };

        public bool FinalCutsceneCompressAudio = true;

        public VariableChanged<RichAudioClip> FinalCutsceneAudio = new VariableChanged<RichAudioClip>
        {
            Data = null
        };

        public VariableChanged<bool> FinalCutsceneReturnTo3DScreen = new VariableChanged<bool>
        {
            Data = false
        };

        public VariableChanged<bool> FinalCutsceneStayInCustomCampaign = new VariableChanged<bool>
        {
            Data = false
        };

        public VariableChanged<bool> FinalCutsceneDisableSkippingKeys = new VariableChanged<bool>
        {
            Data = false
        };

        public string FinalCutsceneAudioPath = null;

        /*
         * Caller Section
         */

        public VariableChanged<bool> DisablePhoneStatic = new VariableChanged<bool>
        {
            Data = false
        };

        public VariableChanged<bool> UseClockInsteadOfTimer = new VariableChanged<bool>
        {
            Data = false
        };

        public VariableChanged<float> DigitalClockTickRate = new VariableChanged<float>
        {
            Data = 1f
        };

        public VariableChanged<float> AnalogClockTickRate = new VariableChanged<float>
        {
            Data = 0.05f
        };

        public VariableChanged<string> TimedCallerDisconnectedMessage = new VariableChanged<string>
        {
            Data = "TIMES UP!\nCALL DISCONNECTED"
        };

        public bool TimedCallerCompressAudio = true;

        public VariableChanged<RichAudioClip> TimedCallerStartSound = new VariableChanged<RichAudioClip>
        {
            Data = null
        };

        public VariableChanged<string> TimedCallerStartSoundPath = new VariableChanged<string>
        {
            Data = null
        };

        public VariableChanged<RichAudioClip> TimedCallerHalfSound = new VariableChanged<RichAudioClip>
        {
            Data = null
        };

        public VariableChanged<string> TimedCallerHalfSoundPath = new VariableChanged<string>
        {
            Data = null
        };

        public VariableChanged<RichAudioClip> TimedCallerCriticalSound = new VariableChanged<RichAudioClip>
        {
            Data = null
        };

        public VariableChanged<string> TimedCallerCriticalSoundPath = new VariableChanged<string>
        {
            Data = null
        };

        public VariableChanged<Sprite> TimedCallerBaseClock = new VariableChanged<Sprite>
        {
            Data = null
        };

        public VariableChanged<Sprite> TimedCallerClockHand = new VariableChanged<Sprite>
        {
            Data = null
        };

        public VariableChanged<float> TimedCallerProfileClockSize = new VariableChanged<float>
        {
            Data = 57.5f
        };

        public VariableChanged<float> TimedCallerProfileClockSizeMultiplier = new VariableChanged<float>
        {
            Data = 1f
        };

        public VariableChanged<float> TimedCallerProfileClockPadX = new VariableChanged<float>
        {
            Data = 5f
        };

        public VariableChanged<float> TimedCallerProfileClockPadY = new VariableChanged<float>
        {
            Data = 5f
        };

        /*
         * In Game Modifications
         */

        public VariableChanged<Sprite> InGameProgramIcon = new VariableChanged<Sprite>
        {
            Data = null
        };

        public VariableChanged<bool> InGameProgramIconCenter = new VariableChanged<bool>
        {
            Data = false
        };

        public VariableChanged<Sprite> InGamePhoneIcon = new VariableChanged<Sprite>
        {
            Data = null
        };

        public VariableChanged<bool> InGamePhoneIconCenter = new VariableChanged<bool>
        {
            Data = false
        };

        public VariableChanged<string> IncomingCallTitle = new VariableChanged<string>
        {
            Data = null
        };

        public VariableChanged<string> IncomingCallLabel = new VariableChanged<string>
        {
            Data = null
        };

        public VariableChanged<string> IncomingCallAnswerButtonText = new VariableChanged<string>
        {
            Data = null
        };

        public VariableChanged<Sprite> IncomingCallAnswerButtonImage = new VariableChanged<Sprite>
        {
            Data = null
        };

        public bool ClockInAudiosCompressed = true;

        public VariableChanged<RichAudioClip> ClockDayStartedAudio = new VariableChanged<RichAudioClip>
        {
            Data = null
        };

        public VariableChanged<string> ClockDayStartedAudioPath = new VariableChanged<string>
        {
            Data = null
        };

        public VariableChanged<RichAudioClip> DayStartedAudio = new VariableChanged<RichAudioClip>
        {
            Data = null
        };

        public VariableChanged<string> DayStartedAudioPath = new VariableChanged<string>
        {
            Data = null
        };

        public VariableChanged<RichAudioClip> InGameLogoFadeInAudio = new VariableChanged<RichAudioClip>
        {
            Data = null
        };

        public VariableChanged<string> InGameLogoFadeInAudioPath = new VariableChanged<string>
        {
            Data = null
        };

        public VariableChanged<List<Sprite>> ClockInLogoAnimation = new VariableChanged<List<Sprite>>
        {
            Data = new List<Sprite>()
        };

        public VariableChanged<float> ClockInLogoAnimationScale = new VariableChanged<float>
        {
            Data = 1.0f
        };

        public VariableChanged<float> ClockInLogoAnimationFadeDuration = new VariableChanged<float>
        {
            Data = 1.82f
        };

        public VariableChanged<float> ClockInLogoAnimationHoldDuration = new VariableChanged<float>
        {
            Data = 1.42f
        };

        public VariableChanged<string> SubmitWindowTitle = new VariableChanged<string>
        {
            Data = null
        };

        public VariableChanged<string> SubmitWindowText = new VariableChanged<string>
        {
            Data = null
        };

        public VariableChanged<Sprite> SubmitWindowIcon = new VariableChanged<Sprite>
        {
            Data = null
        };

        public VariableChanged<List<Sprite>> ClockInAnimation = new VariableChanged<List<Sprite>>
        {
            Data = new List<Sprite>()
        };

        public VariableChanged<float> ClockInAnimationDuration = new VariableChanged<float>
        {
            Data = 2.25f
        };

        public VariableChanged<float> ClockInAnimationScale = new VariableChanged<float>
        {
            Data = 1f
        };

        // Hint
        public VariableChanged<bool> EnableDayStartHint = new VariableChanged<bool>
        {
            Data = false
        };

        public VariableChanged<List<string>> HintForTheDay = new VariableChanged<List<string>>
        {
            Data = new List<string>()
        };

        public VariableChanged<List<Sprite>> ImageHintForTheDay = new VariableChanged<List<Sprite>>
        {
            Data = new List<Sprite>()
        };

        public VariableChanged<float> ScaleImageHint = new VariableChanged<float>
        {
            Data = 1
        };

        public VariableChanged<List<string>> HintTitle = new VariableChanged<List<string>>
        {
            Data = new List<string>()
        };

        public VariableChanged<List<float>> HintChances = new VariableChanged<List<float>>
        {
            Data = new List<float>()
        };

        public VariableChanged<float> HintTitlePadX = new VariableChanged<float>
        {
            Data = 0
        };

        public VariableChanged<float> HintTitlePadY = new VariableChanged<float>
        {
            Data = 0
        };

        public VariableChanged<float> HintForDayPadX = new VariableChanged<float>
        {
            Data = 0
        };

        public VariableChanged<float> HintForDayPadY = new VariableChanged<float>
        {
            Data = 0
        };

        public VariableChanged<float> HintTitleFontSize = new VariableChanged<float>
        {
            Data = 20f
        };

        public VariableChanged<float> HintForTheDayFontSize = new VariableChanged<float>
        {
            Data = 20f
        };

        public VariableChanged<bool> HintIncreaseColor = new VariableChanged<bool>
        {
            Data = false
        };

        public VariableChanged<bool> EnableHintImageBorder = new VariableChanged<bool>
        {
            Data = false
        };

        public VariableChanged<Sprite> HintImageBorder = new VariableChanged<Sprite>
        {
            Data = null
        };

        public VariableChanged<bool> DisableHintsClockOutScreen = new VariableChanged<bool>
        {
            Data = false
        };

        public VariableChanged<List<Sprite>> AnimatedHintImage = new VariableChanged<List<Sprite>>
        {
            Data = new List<Sprite>()
        };

        public VariableChanged<float> AnimatedHintImageInverseTimeScale = new VariableChanged<float>
        {
            Data = 1.0f
        };

        public VariableChanged<bool> HintForTheDayAlignLeft = new VariableChanged<bool>
        {
            Data = false
        };

        public VariableChanged<bool> DisableHintImageBackground = new VariableChanged<bool>
        {
            Data = false
        };
        
        public VariableChanged<bool> HintAllowGoOffScreen = new VariableChanged<bool>
        {
            Data = false
        };

        /*
         * Entry
         */

        public VariableChanged<List<Sprite>> EntryPlaceholderImage = new VariableChanged<List<Sprite>>
        {
            Data = new List<Sprite>()
        };

        /*
         * Cheats / Settings Section
         */

        // If to show the accuracy UI text string from the base game.
        public VariableChanged<bool> ShowDefaultUIAccuracyText = new VariableChanged<bool>
        {
            Data = false
        };

        // If to disable the desktop loading.
        public bool DisableDesktopLoading = false;

        public VariableChanged<bool> SelectPreviouslySelectedEntryInSubmitWindow = new VariableChanged<bool>
        {
            Data = false
        };

        public VariableChanged<bool> SelectCurrentlyMainViewSelectedEntryInSubmitWindow = new VariableChanged<bool>
        {
            Data = false
        };

        /*
         * Removed/Unfinished Section
         */

        // The effort to add these are difficult.
        // So for now, we simply ignore it, unless someone needs it.
        //public List<List<string>> loadingTexts = new List<List<string>>();
    }
}