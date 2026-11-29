using System;
using System.IO;
using System.Security.Cryptography;
using MelonLoader.Utils;
using NewSafetyHelp.LoggingSystem;

namespace NewSafetyHelp.VersionChecker
{
    public static class ChecksumChecker
    {
        /// <summary>
        /// Gets the checksum as a string of the mod.
        /// From: https://stackoverflow.com/questions/10520048/calculate-md5-checksum-for-a-file
        /// </summary>
        /// <returns>(String) Checksum of the mod DLL.</returns>
        private static string GetChecksumOfModFile()
        {
            using (var md5 = MD5.Create())
            {
                using (FileStream stream =
                       File.OpenRead(Path.Combine(MelonEnvironment.ModsDirectory, "NewSafetyHelp.dll")))
                {
                    byte[] hash = md5.ComputeHash(stream);
                    return BitConverter.ToString(hash).Replace("-", "").ToLowerInvariant().Trim();
                }
            }
        }

        /// <summary>
        /// Prints the mod checksum. This is used for debugging.
        /// </summary>
        public static void PrintModChecksum()
        {
            string modChecksum = GetChecksumOfModFile();

            if (string.IsNullOrEmpty(modChecksum))
            {
                LoggingHelper.WarningLog("Unable to get checksum of mod DLL.");
            }
            else
            {
                LoggingHelper.InfoLog($"Loaded Mod DLL: '{modChecksum}'.", consoleColor: ConsoleColor.Green);
            }
        }
    }
}