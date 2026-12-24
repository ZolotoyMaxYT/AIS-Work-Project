using System;
using System.Collections.Generic;
using System.Text;

namespace Model
{
    public enum TypeVersion : byte
    {
        Alpha,
        Beta,
        Release
    }

    /// <summary>
    /// Utilities for TypeVersion
    /// </summary>
    public static class TypeVersionUtilities
    {
        /// <summary>
        /// Parse text to <see cref="TypeVersion"/>
        /// </summary>
        /// <param name="value">text</param>
        /// <returns><see cref="TypeVersion"/> value</returns>
        /// <exception cref="FormatException">If value is not converted to <see cref="TypeVersion"/></exception>
        public static TypeVersion Parse(string value)
        {
            if (value is null || value == string.Empty) 
                throw new ArgumentException($"value is null or empty string!");

            switch (value.ToLower())
            {
                case "a":
                case "alpha":
                    return TypeVersion.Alpha;
                case "b":
                case "beta":
                    return TypeVersion.Beta;
                case "r":
                case "release":
                    return TypeVersion.Release;
                default:
                    throw new FormatException($"\"{value}\" is not TypeVersion!");
            }
        }
        /// <summary>
        /// Try parse text to <see cref="TypeVersion"/>
        /// </summary>
        /// <param name="value">text</param>
        /// <param name="version">result, <see cref="TypeVersion"/> if converted, of null if don't</param>
        /// <returns>true if value is converted, false if don't</returns>
        public static bool TryParse(string value, out TypeVersion? version)
        {
            switch (value.ToLower())
            {
                case "a":
                case "alpha":
                    version = TypeVersion.Alpha;
                    return true;
                case "b":
                case "beta":
                    version = TypeVersion.Beta;
                    return true;
                case "r":
                case "release":
                    version = TypeVersion.Release;
                    return true;
                default:
                    version = null;
                    return false;
            }
        }
    }
}
