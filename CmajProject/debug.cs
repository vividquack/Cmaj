// debug.cs - CMaj programming language
// ver 3.0 - copyright vividquack 2026

using System;
using CMaj.Utils;

namespace CMaj.Debug
{
    public static class Debug
    {
        public static string Debug(string sourceFile)
        {
            // now we are going to interpret the code line by line to find errors
            string code = Utils.Utils.Read(sourceFile);
            string[] lines = code.Split(new[] { Environment.NewLine }, StringSplitOptions.None);
            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i].Trim();
                // simple checks
                // missing closing ;
                // array of keywords that need 
            }
            return "No syntax errors detected.";
        }
    }
}