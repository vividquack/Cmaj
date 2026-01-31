// runner.cs - CMaj programming language
// ver 3.0 - copyright vividquack 2026

using System;
using CMaj.Utils;

namespace CMaj.Runner
{
    public static class Runner
    {
        public static string Run(string sourceFile)
        {
            Utils.Utils.Print("Compiling", sourceFile, "...");

            // read the contents of the source file
            string code = Utils.Utils.Read(sourceFile);

            // syntax rules
            var syntax = new System.Collections.Generic.Dictionary<string, string>()
            {
                { "set", @"set\s+(.*?)\s*=\s*(.*?);" },
                { "if", @"if\s*\((.*?)\)\s*\{(.*?)\}" },
                { "while", @"while\s*\((.*?)\)\s*\{(.*?)\}" },
                { "ret", @"ret\s+(.*?);" },
                { "stop", @"stop;" },
                { "cont", @"cont;" },
                { "require", @"require\s*\((.*?)\);" },
                { "define", @"define\s+(.*?)\s*\{(.*?)\}" },
                { "entry", @"entry\s+(.*?);" },
                { "err", @"err\s*\((.*?)\);" },
                { "stat", @"\bstat\b" },
                { "int", @"\bint\b" },
                { "str", @"\bstr\b" },
                { "bool", @"\bbool\b" },
                { "float", @"\bfloat\b" },
                { "pub", @"\bpub\b" },
                { "priv", @"\bpriv\b" },
                { "void", @"\bvoid\b" },
                { "for", @"for\s*\((.*?)\)\s*\{(.*?)\}" },
                { "each", @"each\s*\((.*?)\s+in\s+(.*?)\)\s*\{(.*?)\}" },
                { "in", @"in\s+(.*?);" },
                { "instanceof", @"instanceof\s+(.*?)\s+(.*?);" },
                { "new", @"new\s+(.*?)\((.*?)\);" },
                { "typeof", @"typeof\s+(.*?);" },
                { "this", @"this(.*?);" },
                { "super", @"super(.*?);" },
                { "try", @"try\s*\{(.*?)\}" },
                { "catch", @"catch\s*\{(.*?)\}" },
                { "finally", @"finally\s*\{(.*?)\}" },
                { "csource", @"csource\s+(.*?);" }
            };

            // convert CMaj → C#
            foreach (var entry in syntax)
            {
                var regex = new System.Text.RegularExpressions.Regex(entry.Value, System.Text.RegularExpressions.RegexOptions.Singleline);
                code = regex.Replace(code, match =>
                {
                    switch (entry.Key)
                    {
                        case "csource":
                            return $"using {match.Groups[1].Value};";
                        case "set":
                            return $"var {match.Groups[1].Value} = {match.Groups[2].Value};";
                        case "if":
                            return $"if ({match.Groups[1].Value}) {{{match.Groups[2].Value}}}";
                        case "while":
                            return $"while ({match.Groups[1].Value}) {{{match.Groups[2].Value}}}";
                        case "ret":
                            return $"return {match.Groups[1].Value};";
                        case "stop":
                            return "break;";
                        case "cont":
                            return "continue;";
                        case "require":
                            string requiredFile = match.Groups[1].Value.Replace(".cmaj", ".cs");
                            return $"using {requiredFile};";
                        case "define":
                            return $"class {match.Groups[1].Value} {{{match.Groups[2].Value}}}";
                        case "entry":
                            return $"namespace {match.Groups[1].Value}";
                        case "err":
                            return $"throw new Exception({match.Groups[1].Value});";
                        case "stat":
                            return "static";
                        case "int":
                            return "int";
                        case "str":
                            return "string";
                        case "bool":
                            return "bool";
                        case "float":
                            return "float";
                        case "pub":
                            return "public";
                        case "priv":
                            return "private";
                        case "void":
                            return "void";
                        case "for":
                            return $"for ({match.Groups[1].Value}) {{{match.Groups[2].Value}}}";
                        case "each":
                            return $"foreach ({match.Groups[1].Value} in {match.Groups[2].Value}) {{{match.Groups[3].Value}}}";
                        case "in":
                            return $"in {match.Groups[1].Value};";
                        case "instanceof":
                            return $"{match.Groups[2].Value} is {match.Groups[1].Value};";
                        case "new":
                            return $"new {match.Groups[1].Value}({match.Groups[2].Value});";
                        case "typeof":
                            return $"{match.Groups[1].Value}.GetType();";
                        case "this":
                            return $"this{match.Groups[1].Value};";
                        case "super":
                            return $"base{match.Groups[1].Value};";
                        case "try":
                            return $"try {{{match.Groups[1].Value}}}";
                        case "catch":
                            return $"catch {{{match.Groups[1].Value}}}";
                        case "finally":
                            return $"finally {{{match.Groups[1].Value}}}";
                        default:
                            return match.Value;
                    }
                });
            }

            // handle require files
            var requireRegex = new System.Text.RegularExpressions.Regex(@"using (.*?);");
            var requires = requireRegex.Matches(code);
            foreach (System.Text.RegularExpressions.Match match in requires)
            {
                if (!match.Groups[1].Value.EndsWith(".cs")) continue;
                string requiredFile = match.Groups[1].Value.Replace(".cs", ".cmaj");
                string sourceDir = System.IO.Path.GetDirectoryName(sourceFile);
                string requiredFilePath = System.IO.Path.Combine(sourceDir, requiredFile);
                string requiredCode = Run(requiredFilePath);
                string requiredCsFile = System.IO.Path.Combine(sourceDir, requiredFile.Replace(".cmaj", ".cs"));
                Utils.Utils.Write(requiredCsFile, requiredCode);
            }

            // runtime checks
            string codeNoSpaces = System.Text.RegularExpressions.Regex.Replace(code, @"\s+", "");
            var divisionByZeroRegex = new System.Text.RegularExpressions.Regex(@"/0([^0-9])");
            if (divisionByZeroRegex.IsMatch(codeNoSpaces))
                throw new Exception("Runtime Error: Division by zero detected in code");

            var tryRegex = new System.Text.RegularExpressions.Regex(@"try\s*\{(.*?)\}(\s*catch\s*\{(.*?)\}|\s*finally\s*\{(.*?)\})?");
            var tryMatches = tryRegex.Matches(code);
            foreach (System.Text.RegularExpressions.Match match in tryMatches)
                if (string.IsNullOrEmpty(match.Groups[2].Value))
                    throw new Exception("Runtime Error: 'try' block without 'catch' or 'finally' detected in code");

            var catchFinallyRegex = new System.Text.RegularExpressions.Regex(@"(catch|finally)\s*\{(.*?)\}");
            var catchFinallyMatches = catchFinallyRegex.Matches(code);
            foreach (System.Text.RegularExpressions.Match match in catchFinallyMatches)
            {
                int index = match.Index;
                string codeBefore = code.Substring(0, index);
                if (!codeBefore.Contains("try"))
                    throw new Exception("Runtime Error: 'catch' or 'finally' block without preceding 'try' detected in code");
            }

            // fix missing semicolons on function calls
            string[] lines = code.Split(new[] { Environment.NewLine }, StringSplitOptions.None);
            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i].Trim();
                if (line.EndsWith(")") && !line.EndsWith(";") && !line.EndsWith("{"))
                    lines[i] = lines[i] + ";";
            }
            code = string.Join(Environment.NewLine, lines);

            // clean up using statements
            lines = code.Split(new[] { Environment.NewLine }, StringSplitOptions.None);
            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i].Trim();
                if (line.StartsWith("using ") && line.EndsWith(".cs;"))
                {
                    if (line.IndexOf('"') != -1 && line.IndexOf(".cs;") > line.IndexOf('"')) continue;
                    lines[i] = line.Replace(".cs;", ";");
                }
            }

            return string.Join(Environment.NewLine, lines);
        }
    }
}
