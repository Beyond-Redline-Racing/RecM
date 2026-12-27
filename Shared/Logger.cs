using CitizenFX.Core;
using System.Collections.Generic;

#if CLIENT

using CitizenFX.Core.UI;
using CitizenFX.Core.Native;
using RecM.Client;
using System.Drawing;

#endif

#if SERVER

using System.Runtime.CompilerServices;
using RecM.Server;

#endif

namespace RecM
{
    internal static class Logger
    {
        #region Fields

#if CLIENT

        private static long _helpTextTimer = 0;

#endif

        #endregion

        #region Tools

#if CLIENT

        #region Log/success

        /// <summary>
        /// General logs.
        /// </summary>
        /// <param name="msg"></param>
        internal static void Log(this string msg, bool notify = false)
        {
            if (string.IsNullOrEmpty(msg)) return;

            if (Main.Instance.DebugMode)
            {
                // Extracted each string from each "row" which would be a string separated with the \n character
                List<string> rows = [.. msg.Split('\n')];

                // Interate through the rows and fix up the strings
                List<string> modifiedRows = [];
                foreach (var row in rows)
                {
                    List<string> currRow = [];
                    foreach (var word in row.Split())
                    {
                        var yes = word.Insert(0, "^2");
                        currRow.Add(yes);
                    }

                    modifiedRows.Add(string.Join(" ", currRow));
                }

                // Make a new line
                Debug.WriteLine();

                // Now let's print the rows
                foreach (var row in modifiedRows)
                    Debug.WriteLine($"[RecM Logs] [{new System.Diagnostics.StackFrame(1).GetMethod().Name}] " + row + "^7");

                // Make a new line
                Debug.WriteLine();
            }

        }

        #endregion

        #region Alert

        /// <summary>
        /// Warning logs.
        /// </summary>
        /// <param name="msg"></param>
        /// <param name="notify"></param>
        internal static void Alert(this string msg, bool notify = false)
        {
            if (string.IsNullOrEmpty(msg)) return;

            if (Main.Instance.DebugMode)
            {
                // Extracted each string from each "row" which would be a string separated with the \n character
                List<string> rows = [.. msg.Split('\n')];

                // Interate through the rows and fix up the strings
                List<string> modifiedRows = [];
                foreach (var row in rows)
                {
                    List<string> currRow = [];
                    foreach (var word in row.Split())
                    {
                        var yes = word.Insert(0, "^5");
                        currRow.Add(yes);
                    }

                    modifiedRows.Add(string.Join(" ", currRow));
                }

                // Make a new line
                Debug.WriteLine();

                // Now let's print the rows
                foreach (var row in modifiedRows)
                    Debug.WriteLine($"[RecM Alerts] [{new System.Diagnostics.StackFrame(1).GetMethod().Name}] " + row + "^7");

                // Make a new line
                Debug.WriteLine();
            }
        }

        #endregion

        #region Warning

        /// <summary>
        /// Warning logs.
        /// </summary>
        /// <param name="msg"></param>
        /// <param name="notify"></param>
        internal static void Warning(this string msg, bool notify = false)
        {
            if (string.IsNullOrEmpty(msg)) return;

            if (Main.Instance.DebugMode)
            {
                // Extracted each string from each "row" which would be a string separated with the \n character
                List<string> rows = [.. msg.Split('\n')];

                // Interate through the rows and fix up the strings
                List<string> modifiedRows = [];
                foreach (var row in rows)
                {
                    List<string> currRow = [];
                    foreach (var word in row.Split())
                    {
                        var yes = word.Insert(0, "^3");
                        currRow.Add(yes);
                    }

                    modifiedRows.Add(string.Join(" ", currRow));
                }

                // Make a new line
                Debug.WriteLine();

                // Now let's print the rows
                foreach (var row in modifiedRows)
                    Debug.WriteLine($"[Warnings] [{new System.Diagnostics.StackFrame(1).GetMethod().Name}] " + row + "^7");

                // Make a new line
                Debug.WriteLine();
            }
        }

        #endregion

        #region Error

        /// <summary>
        /// Error logs.
        /// </summary>
        /// <param name="msg"></param>
        internal static void Error(this string msg, bool notify = false)
        {
            if (string.IsNullOrEmpty(msg)) return;

            if (Main.Instance.DebugMode)
            {
                // Extracted each string from each "row" which would be a string separated with the \n character
                List<string> rows = [.. msg.Split('\n')];

                // Interate through the rows and fix up the strings
                List<string> modifiedRows = [];
                foreach (var row in rows)
                {
                    List<string> currRow = [];
                    foreach (var word in row.Split())
                    {
                        var yes = word.Insert(0, "^1");
                        currRow.Add(yes);
                    }

                    modifiedRows.Add(string.Join(" ", currRow));
                }

                // Make a new line
                Debug.WriteLine();

                // Now let's print the rows
                foreach (var row in modifiedRows)
                    Debug.WriteLine($"[Errors] [{new System.Diagnostics.StackFrame(1).GetMethod().Name}] " + row + "^7");

                // Make a new line
                Debug.WriteLine();
            }
        }

        #endregion

        #region Help

        internal static void HelpThisFrame(this string msg)
        {
            // Notifications are disabled.
        }
        internal static void Help(this string msg) { }
        internal static void Help(this string msg, int duration) { }

        #endregion

        #region Subtitle

        /// <summary>
        /// Subtitles are disabled.
        /// </summary>
        internal static void Subtitle(this string msg) { }
        internal static void Subtitle(this string msg, Color colour) { }
        internal static void Subtitle(this string msg, int duration) { }
        internal static void Subtitle(this string msg, int duration, Color colour) { }

        #endregion

#endif

#if SERVER

        #region Log/success

        /// <summary>
        /// General logs.
        /// </summary>
        /// <param name="msg"></param>
        internal static void Log(this string msg, [CallerMemberName] string callerName = "")
        {
            if (string.IsNullOrEmpty(msg)) return;

            // Extracted each string from each "row" which would be a string separated with the \n character
            List<string> rows = [.. msg.Split('\n')];

            // Interate through the rows and fix up the strings
            List<string> modifiedRows = [];
            foreach (var row in rows)
            {
                List<string> currRow = [];
                foreach (var word in row.Split())
                {
                    var yes = word.Insert(0, "^2");
                    currRow.Add(yes);
                }

                modifiedRows.Add(string.Join(" ", currRow));
            }

            // Make a new line
            Debug.WriteLine();

            // Now let's print the rows
            foreach (var row in modifiedRows)
                Debug.WriteLine($"[RecM Logs] [{callerName}] " + row + "^7");

            // Make a new line
            Debug.WriteLine();
        }

        #endregion

        #region Warning

        /// <summary>
        /// Warning logs.
        /// </summary>
        /// <param name="msg"></param>
        internal static void Warning(this string msg, [CallerMemberName] string callerName = "")
        {
            if (string.IsNullOrEmpty(msg)) return;

            // Extracted each string from each "row" which would be a string separated with the \n character
            List<string> rows = [.. msg.Split('\n')];

            // Interate through the rows and fix up the strings
            List<string> modifiedRows = [];
            foreach (var row in rows)
            {
                List<string> currRow = [];
                foreach (var word in row.Split())
                {
                    var yes = word.Insert(0, "^3");
                    currRow.Add(yes);
                }

                modifiedRows.Add(string.Join(" ", currRow));
            }

            // Make a new line
            Debug.WriteLine();

            // Now let's print the rows
            foreach (var row in modifiedRows)
                Debug.WriteLine($"[RecM Warnings] [{callerName}] " + row + "^7");

            // Make a new line
            Debug.WriteLine();
        }

        #endregion

        #region Error

        /// <summary>
        /// Error logs.
        /// </summary>
        /// <param name="msg"></param>
        internal static void Error(this string msg, [CallerMemberName] string callerName = "")
        {
            if (string.IsNullOrEmpty(msg)) return;

            // Extracted each string from each "row" which would be a string separated with the \n character
            List<string> rows = [.. msg.Split('\n')];

            // Interate through the rows and fix up the strings
            List<string> modifiedRows = new List<string>();
            foreach (var row in rows)
            {
                List<string> currRow = new List<string>();
                foreach (var word in row.Split())
                {
                    var yes = word.Insert(0, "^1");
                    currRow.Add(yes);
                }

                modifiedRows.Add(string.Join(" ", currRow));
            }

            // Make a new line
            Debug.WriteLine();

            // Now let's print the rows
            foreach (var row in modifiedRows)
                Debug.WriteLine($"[RecM Errors] [{callerName}] " + row + "^7");

            // Make a new line
            Debug.WriteLine();
        }

        #endregion

#endif

        #endregion
    }
}