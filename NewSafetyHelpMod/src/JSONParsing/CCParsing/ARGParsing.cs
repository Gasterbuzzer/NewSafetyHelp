using System.IO;
using NewSafetyHelp.ARG;
using NewSafetyHelp.ImportFiles;
using NewSafetyHelp.LoggingSystem;
using UnityEngine;

namespace NewSafetyHelp.JSONParsing.CCParsing
{
    public static class ARGParsing
    {
        /// <summary>
        /// Gets all the ARG files from the usermod.
        /// </summary>
        /// <param name="usermodFolder">Folder with the correct ARG custom campaign.</param>
        public static void GetAllARGFiles(string usermodFolder)
        {
            // Video
            GetARGFile(usermodFolder, "gameoverplaceholder!.mp4", ref ARGLoadedFiles.ARGVideo);

            // Achievement Icons
            GetARGFile(usermodFolder, "thestart.png", ref ARGLoadedFiles.ARGAchievementIconTheStart);
            GetARGFile(usermodFolder, "thereturn.png", ref ARGLoadedFiles.ARGAchievementIconTheReturn);
            GetARGFile(usermodFolder, "therespite.png", ref ARGLoadedFiles.ARGAchievementIconTheRespite);
            GetARGFile(usermodFolder, "thechorus.png", ref ARGLoadedFiles.ARGAchievementIconTheChorus);
            GetARGFile(usermodFolder, "theclimax.png", ref ARGLoadedFiles.ARGAchievementIconTheClimax);

            GetARGFile(usermodFolder, "evilending.png", ref ARGLoadedFiles.ARGAchievementIconTheEndOfEverything);
            GetARGFile(usermodFolder, "deathofdave.png", ref ARGLoadedFiles.ARGAchievementIconTheDeathOfDave);

            GetARGFile(usermodFolder, "thegoldstandard.png", ref ARGLoadedFiles.ARGAchievementIconTheGoldStandard);
            GetARGFile(usermodFolder, "theworstoftheworst.png",
                ref ARGLoadedFiles.ARGAchievementIconTheWorstOfTheWorst);
            GetARGFile(usermodFolder, "bestofthebest.png", ref ARGLoadedFiles.ARGAchievementIconTheBestOfTheBest);

            GetARGFile(usermodFolder, "critter101.png", ref ARGLoadedFiles.ARGAchievementIconCritter101);
            GetARGFile(usermodFolder, "clockedin.png", ref ARGLoadedFiles.ARGAchievementIconClockedIn);
            GetARGFile(usermodFolder, "drsafety.png", ref ARGLoadedFiles.ARGAchievementIconDrSafety);

            GetARGFile(usermodFolder, "employeeofthemonth.png",
                ref ARGLoadedFiles.ARGAchievementIconEmployeeOfTheMonth);

            GetARGFile(usermodFolder, "F-.png", ref ARGLoadedFiles.ARGAchievementIconFMinus);
            GetARGFile(usermodFolder, "goaway.png", ref ARGLoadedFiles.ARGAchievementIconGoAway);
            GetARGFile(usermodFolder, "goodriddance.png", ref ARGLoadedFiles.ARGAchievementIconGoodRiddance);

            GetARGFile(usermodFolder, "iknowthisone.png", ref ARGLoadedFiles.ARGAchievementIconWaitIKnowThisOne);

            GetARGFile(usermodFolder, "jojosbizarreadventurepillarmanawaken.png",
                ref ARGLoadedFiles.ARGAchievementIconTWFuIG9uIHRoZSBTY3JlZW4);
            GetARGFile(usermodFolder, "arcanamachinae.png", ref ARGLoadedFiles.ARGAchievementIconArcanaMachinae);

            GetARGFile(usermodFolder, "employeeofthecentury.png",
                ref ARGLoadedFiles.ARGAchievementIconEmployeeOfTheCentury);
        }

        /// <summary>
        /// Gets the ARG File requested (String).
        /// </summary>
        /// <param name="usermodFolder">Folder with the correct ARG custom campaign.</param>
        /// <param name="argFilename">Filename of the ARG file.</param>
        /// <param name="targetLocation">Location to write to.</param>
        private static void GetARGFile(string usermodFolder, string argFilename, ref string targetLocation)
        {
            // Main Directory:
            if (File.Exists(Path.Combine(usermodFolder, argFilename)))
            {
                targetLocation = Path.Combine(usermodFolder, argFilename);
                LoggingHelper.DebugLog($"Loaded ARG file: '{targetLocation}'.");
            }

            // Subdirectories:
            string[] foldersDataPath = Directory.GetDirectories(usermodFolder);

            foreach (string folderName in foldersDataPath)
            {
                if (File.Exists(Path.Combine(folderName, argFilename)))
                {
                    targetLocation = Path.Combine(folderName, argFilename);
                    LoggingHelper.DebugLog($"Loaded ARG file: '{targetLocation}'.");
                }
            }
        }

        /// <summary>
        /// Gets the ARG File requested (String).
        /// </summary>
        /// <param name="usermodFolder">Folder with the correct ARG custom campaign.</param>
        /// <param name="argFilename">Filename of the ARG file.</param>
        /// <param name="targetLocation">Location to write to.</param>
        private static void GetARGFile(string usermodFolder, string argFilename, ref Sprite targetLocation)
        {
            // Main Directory:
            if (File.Exists(Path.Combine(usermodFolder, argFilename)))
            {
                string filePath = Path.Combine(usermodFolder, argFilename);

                targetLocation = ImageImport.LoadImage(filePath);

                LoggingHelper.DebugLog($"Loaded ARG Image file: '{filePath}'.");
            }

            // Subdirectories:
            string[] foldersDataPath = Directory.GetDirectories(usermodFolder);

            foreach (string folderName in foldersDataPath)
            {
                if (File.Exists(Path.Combine(folderName, argFilename)))
                {
                    string filePath = Path.Combine(folderName, argFilename);

                    targetLocation = ImageImport.LoadImage(filePath);

                    LoggingHelper.DebugLog($"Loaded ARG Image file: '{targetLocation}'.");
                }
            }
        }
    }
}