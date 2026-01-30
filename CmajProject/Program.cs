// main.cs - CMaj programming language
// ver 1.0 - copyright vividquack 2026

using System;
using CMaj.Exporter;
using CMaj.Runner;
using CMaj.Utils;

namespace CMaj
{
    class Program
    {
        static void Main(string[] args)
        {
            // Check for args
            if (args.Length == 0)
            {
                Print("Usage: cmaj <args> <source-file>");
                Print("Args:");
                Print("  -export  Export the source file to an executable");
                Print("  -run      Execute the source file");
                Print("  -help     Show this help message");
                return;
            }
            else if (args[0] == "-help")
            {
                Print("CMaj Programming Language");
                Print("Usage: cmaj <args> <source-file>");
                Print("Args:");
                Print("  -export  Export the source file to an executable");
                Print("  -help     Show this help message");
                return;
            }
            else if (args[0] == "-export")
            {
                if (args.Length < 2)
                {
                    Print("Error: No source file specified for export.");
                    return;
                }
                string sourceFile = args[1];
                Print("Exporting", sourceFile, "to executable...");
                Exporter.Exporter.Export(sourceFile);
            }
            else
            {
                Print("Error: Unknown argument", args[0]);
            }
        }

        static void Print(params object[] messages)
        {
            Utils.Utils.Print(messages);
        }
    }
}

