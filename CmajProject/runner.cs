// runner.cs - CMaj programming language
// ver 1.0 - copyright vividquack 2026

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
            // compile the code into C# using regex
            // make a syntax array with each keyword and it's regex
            System.Collections.Generic.Dictionary<string, string> syntax = new System.Collections.Generic.Dictionary<string, string>()
            {
                { "set", @"set (.*?) = (.*?);" },
                { "if", @"if \((.*?)\) \{(.*?)\}" },
                { "while", @"while \((.*?)\) \{(.*?)\}" },
                { "return", @"return (.*?);" },
                { "break", @"break;" },
                { "continue", @"continue;" },
                { "require", @"require \((.*?)\);" },
                { "class", @"class (.*?) \{(.*?)\}"},
                { "package", @"package (.*?);"},
                {"err", @"err\((.*?)\);"},
                {"static", @"static (.*?);"},
                {"int", @"int (.*?);"},
                {"string", @"string (.*?);"},
                {"bool", @"bool (.*?);"},
                {"float", @"float (.*?);"},
                {"public", @"public (.*?);"},
                {"private", @"private (.*?);"},
                {"void", @"void (.*?);"},
                {"for", @"for \((.*?)\) \{(.*?)\}"},
                {"foreach", @"foreach \((.*?) in (.*?)\) \{(.*?)\}"},
                {"in", @"in (.*?);"},
                {"instanceof", @"instanceof (.*?) (.*?);"},
                {"new", @"new (.*?)\((.*?)\);"},
                {"typeof", @"typeof (.*?);"},
                {"this", @"this(.*?);"},
                {"super", @"super(.*?);"},
                {"try", @"try \{(.*?)\}"},
                {"catch", @"catch \{(.*?)\}"},
                {"finally", @"finally \{(.*?)\}"},
                {"csource", @"csource (.*?);"}, // imports modules from csharp
                //{"funccall", @"\b([a-zA-Z_][a-zA-Z0-9_]*)\s*\(.*?\)\s*;"}
            };
            // convert the code to C#
            foreach (var entry in syntax)
            {
                System.Text.RegularExpressions.Regex regex = new System.Text.RegularExpressions.Regex(entry.Value, System.Text.RegularExpressions.RegexOptions.Singleline);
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
                        case "return":
                            return $"return {match.Groups[1].Value};";
                        case "break":
                            return "break;";
                        case "continue":
                            return "continue;";
                        case "require":
                            // we will convert the file ext from .cmaj to .cs
                            string requiredFile = match.Groups[1].Value.Replace(".cmaj", ".cs");
                            return $"using {requiredFile};";
                        case "class":
                            return $"class {match.Groups[1].Value} {{{match.Groups[2].Value}}}";
                        case "package":
                            // don't add { for confusion with namespaces, user can add it by themself
                            return $"namespace {match.Groups[1].Value}";
                        case "err":
                            return $"throw new Exception({match.Groups[1].Value});";
                        case "static":
                            return $"static {match.Groups[1].Value};";
                        case "int":
                            return $"int {match.Groups[1].Value};";
                        case "string":
                            return $"string {match.Groups[1].Value};";
                        case "bool":
                            return $"bool {match.Groups[1].Value};";
                        case "float":
                            return $"float {match.Groups[1].Value};";
                        case "public":
                            return $"public {match.Groups[1].Value};";
                        case "private":
                            return $"private {match.Groups[1].Value};";
                        case "void":
                            return $"void {match.Groups[1].Value};";
                        case "for":
                            return $"for ({match.Groups[1].Value}) {{{match.Groups[2].Value}}}";
                        case "foreach":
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
                            // error handling
                            // is it an out of place symbol
                            System.Text.RegularExpressions.Regex outOfPlaceSymbolRegex = new System.Text.RegularExpressions.Regex(@"[!@#\$%\^&\*\(\)_\+\=\{\}\[\]:;""'<>,\.\?\/\\|`~]");
                            if (outOfPlaceSymbolRegex.IsMatch(match.Value))
                            {
                                throw new Exception("Syntax Error: Out of place symbol detected in code: " + match.Value);
                            }
                            // is it just a random out of place text
                            System.Text.RegularExpressions.Regex randomTextRegex = new System.Text.RegularExpressions.Regex(@"[a-zA-Z]+");
                            if (randomTextRegex.IsMatch(match.Value))
                            {
                                throw new Exception("Syntax Error: Unrecognized syntax in code: " + match.Value);
                            }
                            return match.Value;
                    }
                });
            }
            // compile the required files first
            // for each require statement, extract the file name
            System.Text.RegularExpressions.Regex requireRegex = new System.Text.RegularExpressions.Regex(@"using (.*?);");
            var requires = requireRegex.Matches(code);
            // rename the extension from .cs to .cmaj
            foreach (System.Text.RegularExpressions.Match match in requires)
            {
                // if the required file doesn't even have a file ext, then it probably was originally a csource keyword, ignore it if yes
                if (!match.Groups[1].Value.EndsWith(".cs"))
                {
                    continue;
                }
                string requiredFile = match.Groups[1].Value.Replace(".cs", ".cmaj");
                string requiredCode = Run(requiredFile);
                // save the compiled code to a .cs file
                string requiredCsFile = requiredFile.Replace(".cmaj", ".cs");
                Utils.Utils.Write(requiredCsFile, requiredCode);
            }
            // Now check for runtime based errors
            // search for division by zero
            // delete all spaces and newlines and tabs
            string codeNoSpaces = System.Text.RegularExpressions.Regex.Replace(code, @"\s+", "");
            // make sure the regex checks for /0 not part of another number like /05 or /01 and also the divison not inside a string
            System.Text.RegularExpressions.Regex divisionByZeroRegex = new System.Text.RegularExpressions.Regex(@"/0([^0-9])");
            if (divisionByZeroRegex.IsMatch(codeNoSpaces))
            {
                throw new Exception("Runtime Error: Division by zero detected in code");
            }
            // a try without a catch or finally
            System.Text.RegularExpressions.Regex tryRegex = new System.Text.RegularExpressions.Regex(@"try\s*\{(.*?)\}(\s*catch\s*\{(.*?)\}|\s*finally\s*\{(.*?)\})?");
            var tryMatches = tryRegex.Matches(code);
            foreach (System.Text.RegularExpressions.Match match in tryMatches)
            {
                if (string.IsNullOrEmpty(match.Groups[2].Value))
                {
                    throw new Exception("Runtime Error: 'try' block without 'catch' or 'finally' detected in code");
                }
            }
            // a catch or finally without try
            System.Text.RegularExpressions.Regex catchFinallyRegex = new System.Text.RegularExpressions.Regex(@"(catch|finally)\s*\{(.*?)\}"); ;
            var catchFinallyMatches = catchFinallyRegex.Matches(code);
            foreach (System.Text.RegularExpressions.Match match in catchFinallyMatches)
            {
                // check if there's a try block before this catch or finally
                int index = match.Index;
                string codeBefore = code.Substring(0, index);
                if (!codeBefore.Contains("try"))
                {
                    throw new Exception("Runtime Error: 'catch' or 'finally' block without preceding 'try' detected in code");
                }
            }
            // since there is a bug where function calls don't get their semicolons, fix them
            // i am NOT using regex, my brain is too fried for that
            string[] lines = code.Split(new[] { Environment.NewLine }, StringSplitOptions.None);
            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i].Trim();
                // if the line ends with ) and doesn't end with ; or {
                if (line.EndsWith(")") && !line.EndsWith(";") && !line.EndsWith("{"))
                {
                    lines[i] = lines[i] + ";";
                }
            }
            code = string.Join(Environment.NewLine, lines);
            return code;
        }
    }
}