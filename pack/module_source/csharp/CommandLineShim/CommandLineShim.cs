// Minimal shim for CommandLineParser v1.9.x — covers only the API surface
// StandIn uses: [Option(null, "longName")] and CommandLineParser.Default.ParseArguments().
// MIT-licensed (matches CommandLineParser upstream).

using System;
using System.Reflection;

namespace CommandLine
{
    [AttributeUsage(AttributeTargets.Property)]
    public class OptionAttribute : Attribute
    {
        public string ShortName { get; private set; }
        public string LongName { get; private set; }

        public OptionAttribute(string shortName, string longName)
        {
            ShortName = shortName;
            LongName = longName;
        }
    }

    public class CommandLineParser
    {
        private static readonly CommandLineParser _default = new CommandLineParser();
        public static CommandLineParser Default { get { return _default; } }

        public bool ParseArguments(string[] args, object options)
        {
            var props = options.GetType().GetProperties(
                BindingFlags.Public | BindingFlags.Instance);

            for (int i = 0; i < args.Length; i++)
            {
                string arg = args[i];
                if (!arg.StartsWith("--"))
                    continue;

                string name = arg.Substring(2);

                foreach (var prop in props)
                {
                    var attr = (OptionAttribute)Attribute.GetCustomAttribute(
                        prop, typeof(OptionAttribute));
                    if (attr == null || !string.Equals(attr.LongName, name,
                        StringComparison.OrdinalIgnoreCase))
                        continue;

                    if (prop.PropertyType == typeof(bool) ||
                        prop.PropertyType == typeof(Boolean))
                    {
                        prop.SetValue(options, true, null);
                    }
                    else if (i + 1 < args.Length)
                    {
                        string val = args[++i];
                        if (prop.PropertyType == typeof(string) ||
                            prop.PropertyType == typeof(String))
                        {
                            prop.SetValue(options, val, null);
                        }
                        else if (prop.PropertyType == typeof(uint) ||
                                 prop.PropertyType == typeof(UInt32))
                        {
                            uint parsed;
                            if (uint.TryParse(val, out parsed))
                                prop.SetValue(options, parsed, null);
                        }
                        else if (prop.PropertyType == typeof(int) ||
                                 prop.PropertyType == typeof(Int32))
                        {
                            int parsed;
                            if (int.TryParse(val, out parsed))
                                prop.SetValue(options, parsed, null);
                        }
                    }
                    break;
                }
            }
            return true;
        }
    }
}
