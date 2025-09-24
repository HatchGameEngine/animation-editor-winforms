using System;
using System.Globalization;
using System.IO;

namespace HatchAnimEditor {
    public static class PathHelper {
        static CultureInfo cultureInfo = new CultureInfo("en-US");

        public static bool EndsWith(string path, string endsWith, bool ignoreCase) {
            if (path == "")
                return false;

            if (path.EndsWith(endsWith, ignoreCase, cultureInfo))
                return true;
            else if (path.EndsWith(endsWith + Path.DirectorySeparatorChar, ignoreCase, cultureInfo))
                return true;
            else if (path.EndsWith(endsWith + '\\', ignoreCase, cultureInfo))
                return true;

            return false;
        }

        public static bool EndsWith(string path, string endsWith) {
            return EndsWith(path, endsWith, false);
        }

        public static bool HasSeparator(string path) {
            if (path == "")
                return false;

            char lastChar = path[path.Length - 1];
            return (lastChar == Path.DirectorySeparatorChar || lastChar == '\\');
        }

        public static string GetSpritesFolder(string path) {
            if (path == "")
                return path;

            do {
                path = Directory.GetParent(path).FullName;
            }
            while (path.Length > 14 && !EndsWith(path, "Sprites", true));

            return path;
        }
    }
}
