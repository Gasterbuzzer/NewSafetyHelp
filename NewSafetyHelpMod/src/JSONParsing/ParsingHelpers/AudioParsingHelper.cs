using System;
using System.Collections.Generic;
using System.IO;
using MelonLoader;
using NewSafetyHelp.Audio;
using NewSafetyHelp.CustomCampaignSystem.Modifier.Data;
using NewSafetyHelp.LoggingSystem;
using Newtonsoft.Json.Linq;

namespace NewSafetyHelp.JSONParsing.ParsingHelpers
{
    public static class AudioParsingHelper
    {
        /// <summary>
        /// Attempts to update the audio at a given location to a given audio variable via coroutines.
        /// </summary>
        /// <param name="jObjectParsed">JSON Object where the key is located at.</param>
        /// <param name="audioLocation">Location of the audio to read</param>
        /// <param name="setAudioClip">Function to set the rich audio clip by the function caller.</param>
        /// <param name="jsonFolderPath">Folder path to the JSON.</param>
        /// <param name="compressAudio">If to compress the audio.</param>
        /// <param name="key">Key for the audio. (Key is merely decorative, will not be used, just checked here)</param>
        // ReSharper disable once RedundantAssignment
        public static void UpdateAudioAtLocation(JObject jObjectParsed, string audioLocation,
            Action<RichAudioClip> setAudioClip, string jsonFolderPath, bool compressAudio,
            string key = "audio_clip_location")
        {
            if (setAudioClip == null)
            {
                LoggingHelper.ErrorLog("Provided lambda function was not set. Unable of updating the audio.");
                return;
            }

            if (jObjectParsed.ContainsKey(key))
            {
                if (string.IsNullOrEmpty(audioLocation))
                {
                    LoggingHelper.WarningLog(
                        $"No valid audio file given for file in '{jsonFolderPath}' ('{audioLocation}').");
                }
                // Check if location is valid now, since we are storing it now.
                else if (!File.Exists(audioLocation))
                {
                    LoggingHelper.ErrorLog($"Location '{jsonFolderPath}' does not contain '{audioLocation}'. " +
                                           "Unable of adding the audio.");
                }
                else // Valid location, so we load in the value.
                {
                    MelonCoroutines.Start(AudioImport.UpdateAudioClip
                        (
                            myReturnValue =>
                            {
                                if (myReturnValue != null)
                                {
                                    // Add the audio
                                    setAudioClip(AudioImport.CreateRichAudioClip(myReturnValue, audioLocation));
                                }
                                else
                                {
                                    LoggingHelper.ErrorLog($"Failed to load audio clip '{audioLocation}' " +
                                                           $"('{jsonFolderPath}').");
                                }
                            },
                            audioLocation, compressAudio)
                    );
                }
            }
        }

        /// <summary>
        /// Attempts to update the audio at a given location to a given audio variable via coroutines.
        /// (Checks if the path was even provided)
        /// </summary>
        /// <param name="jObjectParsed">JSON Object where the key is located at.</param>
        /// <param name="audioLocation">Location of the audio to read</param>
        /// <param name="setAudioClip">Function to set the rich audio clip by the function caller.</param>
        /// <param name="jsonFolderPath">Folder path to the JSON.</param>
        /// <param name="compressAudio">If to compress the audio.</param>
        /// <param name="key">Key for the audio. (Key is merely decorative, will not be used, just checked here)</param>
        // ReSharper disable once RedundantAssignment
        public static void UpdateAudioAtLocation(JObject jObjectParsed, VariableChanged<string> audioLocation,
            Action<RichAudioClip> setAudioClip, string jsonFolderPath, bool compressAudio,
            string key = "audio_clip_location")
        {
            if (!audioLocation.HasChanged)
            {
                return;
            }

            // Call original with the data.
            UpdateAudioAtLocation(jObjectParsed, audioLocation.Data, setAudioClip, jsonFolderPath, compressAudio, key);
        }

        /// <summary>
        /// Attempts to update the audio at a given location to a given audio variable via coroutines.
        /// </summary>
        /// <param name="audioLocation">Location of the audio to read</param>
        /// <param name="setAudioClip">Function to set the rich audio clip by the function caller.</param>
        /// <param name="jsonFolderPath">Folder path to the JSON.</param>
        /// <param name="compressAudio">If to compress the audio.</param>
        public static void UpdateAudioAtLocationNoKey(string audioLocation, Action<RichAudioClip> setAudioClip,
            string jsonFolderPath, bool compressAudio)
        {
            if (setAudioClip == null)
            {
                LoggingHelper.ErrorLog("Provided lambda function was not set. Unable of updating the audio.");
                return;
            }

            if (string.IsNullOrEmpty(audioLocation))
            {
                LoggingHelper.WarningLog($"No valid audio file given for file in '{jsonFolderPath}'.");
            }
            // Check if location is valid now, since we are storing it now.
            else if (!File.Exists(audioLocation))
            {
                LoggingHelper.ErrorLog($"Location {jsonFolderPath} does not contain '{audioLocation}'. " +
                                       "Unable of adding the audio.");
            }
            else // Valid location, so we load in the value.
            {
                MelonCoroutines.Start(AudioImport.UpdateAudioClip
                    (
                        myReturnValue =>
                        {
                            if (myReturnValue != null)
                            {
                                // Add the audio
                                setAudioClip(AudioImport.CreateRichAudioClip(myReturnValue, audioLocation));
                            }
                            else
                            {
                                LoggingHelper.ErrorLog($"Failed to load audio clip '{audioLocation}'.");
                            }
                        },
                        audioLocation, compressAudio)
                );
            }
        }

        /// <summary>
        /// Attempts to assign the audio file path to the target string. But only if the audio file exists.
        /// </summary>
        /// <param name="jObjectParsed">JSON Object where the key is found.</param>
        /// <param name="key">Key to be found.</param>
        /// <param name="target">Target to write the value to.</param>
        /// <param name="jsonFolderPath">Path to where the JSON is located.</param>
        /// <param name="usermodFolderPath">Path to the parent usermod folder.</param>
        /// <param name="nameOfTarget">(Optional) Provide the name of the target (For example for a custom caller).
        /// Used to display errors.</param>
        public static void TryAssignAudioPath(JObject jObjectParsed, string key, ref string target,
            string jsonFolderPath, string usermodFolderPath, string nameOfTarget = null)
        {
            if (!jObjectParsed.TryGetValue(key, out var token))
            {
                return;
            }

            string audioPath = token.Value<string>();

            if (File.Exists(audioPath))
            {
                target = audioPath;
                return;
            }

            if (!File.Exists(jsonFolderPath + "\\" + audioPath))
            {
                if (!File.Exists(usermodFolderPath + "\\" + audioPath))
                {
                    LoggingHelper.WarningLog($"Could not find provided audio file for key '{key}' at " +
                                             $"'{jsonFolderPath}' or '{usermodFolderPath}' (For audio '{audioPath}').");

                    if (nameOfTarget != null)
                    {
                        LoggingHelper.WarningLog($"For '{nameOfTarget}'.");
                    }
                }
                else
                {
                    target = usermodFolderPath + "\\" + audioPath;
                }
            }
            else
            {
                target = jsonFolderPath + "\\" + audioPath;
            }
        }

        /// <summary>
        /// Attempts to assign the audio file path to the target string. But only if the audio file exists.
        /// This version also handles changed variables.
        /// </summary>
        /// <param name="jObjectParsed">JSON Object where the key is found.</param>
        /// <param name="key">Key to be found.</param>
        /// <param name="target">Target to write the value to.</param>
        /// <param name="jsonFolderPath">Path to where the JSON is located.</param>
        /// <param name="usermodFolderPath">Path to the parent usermod folder.</param>
        /// <param name="nameOfTarget">(Optional) Provide the name of the target (For example for a custom caller).
        /// Used to display errors.</param>
        public static void TryAssignAudioPathWithChangedBool(JObject jObjectParsed, string key,
            ref VariableChanged<string> target, string jsonFolderPath, string usermodFolderPath,
            string nameOfTarget = null)
        {
            if (!jObjectParsed.TryGetValue(key, out var token))
            {
                return;
            }

            string audioPath = token.Value<string>();

            if (File.Exists(audioPath))
            {
                target.Data = audioPath;
                target.HasChanged = true;
                return;
            }

            if (!File.Exists(jsonFolderPath + "\\" + audioPath))
            {
                if (!File.Exists(usermodFolderPath + "\\" + audioPath))
                {
                    LoggingHelper.WarningLog($"Could not find provided audio file for key '{key}' at " +
                                             $"'{jsonFolderPath}' or '{usermodFolderPath}' (For audio '{audioPath}').");
                    if (nameOfTarget != null)
                    {
                        LoggingHelper.WarningLog($"For '{nameOfTarget}'.");
                    }
                }
                else
                {
                    target.Data = usermodFolderPath + "\\" + audioPath;
                    target.HasChanged = true;
                }
            }
            else
            {
                target.Data = jsonFolderPath + "\\" + audioPath;
                target.HasChanged = true;
            }
        }

        /// <summary>
        /// Attempts to assign the audio file path to the target string. But only if the audio file exists.
        /// This version also handles changed variables.
        /// </summary>
        /// <param name="jObjectParsed">JSON Object where the key is found.</param>
        /// <param name="key">Key to be found.</param>
        /// <param name="target">Target to write the value to.</param>
        /// <param name="jsonFolderPath">Path to where the JSON is located.</param>
        /// <param name="usermodFolderPath">Path to the parent usermod folder.</param>
        /// <param name="nameOfTarget">(Optional) Provide the name of the target (For example for a custom caller).
        /// Used to display errors.</param>
        public static void TryAssignAudioPathsListWithChangedBool(JObject jObjectParsed, string key,
            ref VariableChanged<List<string>> target, string jsonFolderPath, string usermodFolderPath,
            string nameOfTarget = null)
        {
            VariableChanged<List<string>> audioPaths = new VariableChanged<List<string>>
            {
                Data = new List<string>()
            };

            ParsingHelper.TryAssignListOrSingleElementVariableChanged(jObjectParsed, key, ref audioPaths);

            if (!audioPaths.HasChanged || audioPaths.Data.Count <= 0)
            {
                return;
            }

            for (int i = audioPaths.Data.Count - 1; i >= 0; i--)
            {
                if (!File.Exists(audioPaths.Data[i]))
                {
                    if (!File.Exists(jsonFolderPath + "\\" + audioPaths.Data[i]))
                    {
                        if (!File.Exists(usermodFolderPath + "\\" + audioPaths.Data[i]))
                        {
                            LoggingHelper.WarningLog($"Could not find provided audio file for key '{key}' at " +
                                                     $"'{jsonFolderPath}' or '{usermodFolderPath}' (For audio '{audioPaths.Data[i]}').");
                            if (nameOfTarget != null)
                            {
                                LoggingHelper.WarningLog($"For '{nameOfTarget}'.");
                            }

                            audioPaths.Data.RemoveAt(i);
                        }
                        else
                        {
                            audioPaths.Data[i] = usermodFolderPath + "\\" + audioPaths.Data[i];
                        }
                    }
                    else
                    {
                        audioPaths.Data[i] = jsonFolderPath + "\\" + audioPaths.Data[i];
                    }
                }
            }

            if (audioPaths.Data.Count > 0)
            {
                target.HasChanged = true;
                target.Data = audioPaths.Data;
            }
        }
    }
}