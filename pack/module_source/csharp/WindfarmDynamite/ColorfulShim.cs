// Minimal shim for the Colorful.Console NuGet package so the vendored
// FuzzySecurity sources compile against the pack tree alone (Empire-Compiler
// reads only *.cs under module_source and cannot resolve external NuGet
// assemblies). Colored output is dropped; the structural output is kept.

using System;
using System.Drawing;
using System.Text;

namespace Colorful
{
    public class Formatter
    {
        public object Target;
        public Color Color;

        public Formatter(object target, Color color)
        {
            Target = target;
            Color = color;
        }
    }

    public static class Console
    {
        public static Color ForegroundColor
        {
            get { return Color.White; }
            set { }
        }

        public static void WriteLine()
        {
            System.Console.WriteLine();
        }

        public static void WriteLine(string value)
        {
            System.Console.WriteLine(value);
        }

        public static void WriteLine(string value, Color color)
        {
            System.Console.WriteLine(value);
        }

        public static void Write(string value)
        {
            System.Console.Write(value);
        }

        public static void Write(string value, Color color)
        {
            System.Console.Write(value);
        }

        public static void WriteLineFormatted(string format, Color color, params Formatter[] formatters)
        {
            System.Console.WriteLine(Render(format, formatters));
        }

        public static void WriteLineFormatted(string format, Color color, System.Collections.Generic.IList<Formatter> formatters)
        {
            Formatter[] arr = new Formatter[formatters.Count];
            for (int i = 0; i < formatters.Count; i++)
            {
                arr[i] = formatters[i];
            }
            System.Console.WriteLine(Render(format, arr));
        }

        public static void ResetColor()
        {
            System.Console.ResetColor();
        }

        private static string Render(string format, Formatter[] formatters)
        {
            if (formatters == null || formatters.Length == 0)
            {
                return format;
            }
            StringBuilder sb = new StringBuilder(format);
            for (int i = 0; i < formatters.Length; i++)
            {
                string token = "{" + i + "}";
                string value = formatters[i] != null && formatters[i].Target != null
                    ? formatters[i].Target.ToString()
                    : string.Empty;
                sb.Replace(token, value);
            }
            return sb.ToString();
        }
    }
}
