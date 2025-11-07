using System;
using System.Reflection;

namespace KMIDataViewer
{
    /// <summary>
    /// General utility functions converted from Delphi GenUtils
    /// </summary>
    public static class GenUtils
    {
        /// <summary>
        /// Get application version string
        /// </summary>
        public static string GetExeVersion()
        {
            var assembly = Assembly.GetExecutingAssembly();
            var version = assembly.GetName().Version;
            return version != null ? $"v{version.Major}.{version.Minor}.{version.Build}" : "v1.0.0";
        }

        /// <summary>
        /// Extract token from string (like Delphi's GetToken)
        /// </summary>
        public static string GetToken(ref string source, char delimiter)
        {
            if (string.IsNullOrEmpty(source))
                return string.Empty;

            int index = source.IndexOf(delimiter);
            string result;

            if (index >= 0)
            {
                result = source.Substring(0, index);
                source = source.Substring(index + 1);
            }
            else
            {
                result = source;
                source = string.Empty;
            }

            return result.Trim();
        }

        /// <summary>
        /// Extract token from string with multiple delimiters
        /// </summary>
        public static string GetToken(ref string source, string delimiters)
        {
            if (string.IsNullOrEmpty(source))
                return string.Empty;

            int minIndex = -1;

            foreach (char delimiter in delimiters)
            {
                int index = source.IndexOf(delimiter);
                if (index >= 0 && (minIndex < 0 || index < minIndex))
                {
                    minIndex = index;
                }
            }

            string result;

            if (minIndex >= 0)
            {
                result = source.Substring(0, minIndex);
                source = source.Substring(minIndex + 1);
            }
            else
            {
                result = source;
                source = string.Empty;
            }

            return result.Trim();
        }

        /// <summary>
        /// Safe float parsing with default value
        /// </summary>
        public static double StrToFloatDef(string value, double defaultValue)
        {
            if (string.IsNullOrWhiteSpace(value))
                return defaultValue;

            // Try to parse with invariant culture first
            if (double.TryParse(value, System.Globalization.NumberStyles.Float, 
                System.Globalization.CultureInfo.InvariantCulture, out double result))
            {
                return result;
            }

            // Try with current culture
            if (double.TryParse(value, out result))
            {
                return result;
            }

            return defaultValue;
        }

        /// <summary>
        /// Safe integer parsing with default value
        /// </summary>
        public static int StrToIntDef(string value, int defaultValue)
        {
            if (string.IsNullOrWhiteSpace(value))
                return defaultValue;

            if (int.TryParse(value, out int result))
            {
                return result;
            }

            return defaultValue;
        }

        /// <summary>
        /// Format float with specified decimal places
        /// </summary>
        public static string FormatFloat(string format, double value)
        {
            // Convert Delphi format strings to C# format strings
            // "###,###,##0" -> "#,##0"
            // "0.##" -> "0.##"
            
            format = format.Replace("###,###,##0", "#,##0");
            
            return value.ToString(format);
        }

        /// <summary>
        /// Check if string contains substring (case-insensitive)
        /// </summary>
        public static bool ContainsIgnoreCase(string source, string value)
        {
            if (string.IsNullOrEmpty(source))
                return false;

            return source.IndexOf(value, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        /// <summary>
        /// Safe substring extraction
        /// </summary>
        public static string SafeSubstring(string source, int startIndex, int length)
        {
            if (string.IsNullOrEmpty(source))
                return string.Empty;

            if (startIndex < 0 || startIndex >= source.Length)
                return string.Empty;

            int actualLength = Math.Min(length, source.Length - startIndex);
            return source.Substring(startIndex, actualLength);
        }

        /// <summary>
        /// Trim string to maximum length
        /// </summary>
        public static string TrimToLength(string source, int maxLength)
        {
            if (string.IsNullOrEmpty(source) || source.Length <= maxLength)
                return source ?? string.Empty;

            return source.Substring(0, maxLength) + "...";
        }
    }
}
