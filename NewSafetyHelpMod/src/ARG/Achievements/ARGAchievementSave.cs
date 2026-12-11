using System;
using MelonLoader;
using NewSafetyHelp.LoggingSystem;

namespace NewSafetyHelp.ARG.Achievements
{
    public static class ARGAchievementSave
    {
        private static MelonPreferences_Category ARGAchievementCategory;

        public static CustomAchievement TheStart;
        public static CustomAchievement TheReturn;
        public static CustomAchievement TheRespite;
        public static CustomAchievement TheChorus;
        public static CustomAchievement TheClimax;

        public static CustomAchievement TheEndOfEverything;
        public static CustomAchievement TheDeathOfDave; // -

        public static CustomAchievement TheGoldStandard;
        public static CustomAchievement TheWorstOfTheWorst;
        public static CustomAchievement TheBestOfTheBest;

        public static CustomAchievement Critter101;
        public static CustomAchievement ClockedIn;
        public static CustomAchievement DrSafety;

        public static CustomAchievement EmployeeOfTheMonth;

        public static CustomAchievement FMinus;
        public static CustomAchievement GoAway;
        public static CustomAchievement GoodRiddance;

        public static CustomAchievement WaitIKnowThisOne; // -

        public static CustomAchievement TWFuIG9uIHRoZSBTY3JlZW4;
        public static CustomAchievement ArcanaMachinae; // -

        public static CustomAchievement EmployeeOfTheCentury;

        public static void InitializeARGAchievements()
        {
            LoggingHelper.DebugLog("Initializing ARG Achievements...");

            ARGAchievementCategory = MelonPreferences.CreateCategory("ARG_ACHIEVEMENTS");

            /*
             * Initialize all achievements.
             */

            // Days
            TheStart = new CustomAchievement("The Start", "Complete Monday.",
                ARGLoadedFiles.ARGAchievementIconTheStart, ARGAchievementCategory);

            TheReturn = new CustomAchievement("The Return", "Complete Tuesday.",
                ARGLoadedFiles.ARGAchievementIconTheReturn, ARGAchievementCategory);

            TheRespite = new CustomAchievement("The Respite", "Complete Wednesday.",
                ARGLoadedFiles.ARGAchievementIconTheRespite, ARGAchievementCategory);

            TheChorus = new CustomAchievement("The Chorus", "Complete Thursday.",
                ARGLoadedFiles.ARGAchievementIconTheChorus, ARGAchievementCategory);

            TheClimax = new CustomAchievement("The Climax", "Complete Friday.",
                ARGLoadedFiles.ARGAchievementIconTheClimax, ARGAchievementCategory);

            // Endings
            TheEndOfEverything = new CustomAchievement("The End Of Everything",
                "Get the bad ending for Summer Support.",
                ARGLoadedFiles.ARGAchievementIconTheEndOfEverything, ARGAchievementCategory);

            TheDeathOfDave = new CustomAchievement("The Death Of Dave",
                "Get the good ending for Summer Support.",
                ARGLoadedFiles.ARGAchievementIconTheDeathOfDave, ARGAchievementCategory);

            // Performance in the Game
            TheGoldStandard = new CustomAchievement("The Gold Standard",
                "Earn a gold star of safety.", ARGLoadedFiles.ARGAchievementIconTheGoldStandard,
                ARGAchievementCategory);

            TheWorstOfTheWorst = new CustomAchievement("The Worst Of The Worst", "Die.",
                ARGLoadedFiles.ARGAchievementIconTheWorstOfTheWorst, ARGAchievementCategory);

            TheBestOfTheBest = new CustomAchievement("The Best Of The Best",
                "Complete Summer Support with flawless accuracy.",
                ARGLoadedFiles.ARGAchievementIconTheBestOfTheBest, ARGAchievementCategory);

            // Arcade Calls
            Critter101 = new CustomAchievement("Critter 101", "Complete 10 calls in Call Training",
                ARGLoadedFiles.ARGAchievementIconCritter101, ARGAchievementCategory);

            ClockedIn = new CustomAchievement("Clocked In", "Complete 20 calls in Call Training.",
                ARGLoadedFiles.ARGAchievementIconClockedIn, ARGAchievementCategory);

            DrSafety = new CustomAchievement("Dr. Safety", "Complete 30 calls in Call Training.",
                ARGLoadedFiles.ARGAchievementIconDrSafety, ARGAchievementCategory);

            // Completionist
            EmployeeOfTheMonth = new CustomAchievement("Employee Of The Month",
                "Unlock every standard achievement.",
                ARGLoadedFiles.ARGAchievementIconEmployeeOfTheMonth, ARGAchievementCategory);

            // In game events
            FMinus = new CustomAchievement("F-", "Upset Detective Horus.",
                ARGLoadedFiles.ARGAchievementIconFMinus, ARGAchievementCategory, true);

            GoAway = new CustomAchievement("Go Away", "Hang up on Supervisor Dave.",
                ARGLoadedFiles.ARGAchievementIconGoAway, ARGAchievementCategory, true);

            GoodRiddance = new CustomAchievement("Good Riddance", "Get David Baldina killed.",
                ARGLoadedFiles.ARGAchievementIconGoodRiddance, ARGAchievementCategory, true);

            // Floof. I blame you for this.
            WaitIKnowThisOne = new CustomAchievement("\"WAIT, I KNOW THIS ONE!\"",
                "Answer a call within 5 seconds of receiving it.",
                ARGLoadedFiles.ARGAchievementIconWaitIKnowThisOne, ARGAchievementCategory, true,
                true);

            // ARG
            TWFuIG9uIHRoZSBTY3JlZW4 = new CustomAchievement("TWFuIG9uIHRoZSBTY3JlZW4",
                "SGVhciB0aGUgY2FsbCBvZiBhIGdvZA==",
                ARGLoadedFiles.ARGAchievementIconTWFuIG9uIHRoZSBTY3JlZW4, ARGAchievementCategory, true);

            ArcanaMachinae = new CustomAchievement("Arcana Machinae",
                "Gain entry to the ADMIN console.", ARGLoadedFiles.ARGAchievementIconArcanaMachinae,
                ARGAchievementCategory, true);

            // All achievements
            EmployeeOfTheCentury = new CustomAchievement("Employee Of The Century",
                "Unlock every achievement.", ARGLoadedFiles.ARGAchievementIconEmployeeOfTheCentury,
                ARGAchievementCategory);
        }

        /// <summary>
        /// Resets all achievements to false.
        /// Must be initialized for it to have any effects on the save file.
        /// </summary>
        public static void ResetAllAchievements()
        {
            LoggingHelper.InfoLog("All achievements were reset.",
                consoleColor: ConsoleColor.Green);

            // Days
            TheStart.DeleteAchievement();
            TheReturn.DeleteAchievement();
            TheRespite.DeleteAchievement();
            TheChorus.DeleteAchievement();
            TheClimax.DeleteAchievement();

            // Endings
            TheEndOfEverything.DeleteAchievement();
            TheDeathOfDave.DeleteAchievement();

            // Performance in the game
            TheGoldStandard.DeleteAchievement();
            TheWorstOfTheWorst.DeleteAchievement();
            TheBestOfTheBest.DeleteAchievement();

            // Arcade
            Critter101.DeleteAchievement();
            ClockedIn.DeleteAchievement();
            DrSafety.DeleteAchievement();

            // Base Game Achievements
            EmployeeOfTheMonth.DeleteAchievement();

            // In game Events
            FMinus.DeleteAchievement();
            GoAway.DeleteAchievement();
            GoodRiddance.DeleteAchievement();

            // Floof
            WaitIKnowThisOne.DeleteAchievement();

            // ARG
            TWFuIG9uIHRoZSBTY3JlZW4.DeleteAchievement();
            ArcanaMachinae.DeleteAchievement();

            // All Achievements Achievement
            EmployeeOfTheCentury.DeleteAchievement();
        }
    }
}