// exporter.cs - CMaj programming language
// ver 3.0 - copyright vividquack 2026

using System;
using CMaj.Utils;
using CMaj.Runner;
using CMaj.Debug;
using System.Diagnostics.Contracts;

namespace CMaj.Exporter
{
    public static class Exporter
    {
        public static void Export(string sourceFile)
        {
            // Read source file
            string code = Utils.Utils.Read(sourceFile);
            // is dotnet installed?
            Utils.Utils.Print("Checking for .NET SDK...");
            var processInfo = new System.Diagnostics.ProcessStartInfo("dotnet", "--version")
            {
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true,
            };
            var process = System.Diagnostics.Process.Start(processInfo);
            process.WaitForExit();
            if (process.ExitCode != 0)
            {
                Utils.Utils.Print("Error: .NET SDK is not installed. Please install it from https://dotnet.microsoft.com/download");
                return;
            }
            string dotnetVersion = process.StandardOutput.ReadToEnd().Trim();
            Utils.Utils.Print(".NET SDK version", dotnetVersion, "found.");
            // copy builtins to project's directory itself
            string builtinsPath = System.IO.Path.Combine(AppContext.BaseDirectory, "builtins");
            string dir = System.IO.Path.GetDirectoryName(sourceFile);
            foreach (var file in System.IO.Directory.GetFiles(builtinsPath))
            {
                var destFile = System.IO.Path.Combine(dir, System.IO.Path.GetFileName(file));
                System.IO.File.Copy(file, destFile, true);
            }
            // Compile code
            string compiledCode = Runner.Runner.Run(sourceFile);
            // Create temporary directory
            string tempDir = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "cmaj_export_" + Guid.NewGuid().ToString());
            System.IO.Directory.CreateDirectory(tempDir);
            // Write compiled code to Program.cs
            string programCsPath = System.IO.Path.Combine(tempDir, "Program.cs");
            Utils.Utils.Write(programCsPath, compiledCode);
            // Create .csproj file
            string csprojContent = @"<Project Sdk=""Microsoft.NET.Sdk"">
  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net9.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>
</Project>";
            string csprojPath = System.IO.Path.Combine(tempDir, "CmajExport.csproj");
            Utils.Utils.Write(csprojPath, csprojContent);
            // Move generated files to temp directory
            // move all files from dir to tempDir
            foreach (var file in System.IO.Directory.GetFiles(dir))
            {
                var destFile = System.IO.Path.Combine(tempDir, System.IO.Path.GetFileName(file));
                System.IO.File.Copy(file, destFile, true);
            }
            // delete sourceFile from tempDir
            var tempSourceFile = System.IO.Path.Combine(tempDir, System.IO.Path.GetFileName(sourceFile));
            System.IO.File.Delete(tempSourceFile);
            // Build the project
            Utils.Utils.Print("Building executable...");
            var buildProcessInfo = new System.Diagnostics.ProcessStartInfo("dotnet", "build -c Release")
            {
                WorkingDirectory = tempDir,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true,
            };
            var buildProcess = System.Diagnostics.Process.Start(buildProcessInfo);
            buildProcess.WaitForExit();
            if (buildProcess.ExitCode != 0)
            {
                Utils.Utils.Print("Error: Build failed.");
                // delete builtins from project's directory
                foreach (var file in System.IO.Directory.GetFiles(dir))
                {
                    var fileName = System.IO.Path.GetFileName(file);
                    // replace .cs with .cmaj
                    fileName = fileName.Replace(".cs", ".cmaj");
                    if (System.IO.File.Exists(System.IO.Path.Combine(builtinsPath, fileName)))
                    {
                        System.IO.File.Delete(file);
                    }
                }
                
                // do debug
                string errorOutput = CMaj.Debug.Debug.Debug(sourceFile);
                Utils.Utils.Print(errorOutput);
                return;
            }
            else
            {
                Utils.Utils.Print("Build succeeded.");
                // move the exported bin foldder to the source file directory
                string buildOutputDir = System.IO.Path.Combine(tempDir, "bin", "Release", "net9.0");
                string exportDir = System.IO.Path.Combine(System.IO.Path.GetDirectoryName(sourceFile), System.IO.Path.GetFileNameWithoutExtension(sourceFile) + "_exported");
                System.IO.Directory.CreateDirectory(exportDir);
                foreach (var file in System.IO.Directory.GetFiles(buildOutputDir))
                {
                    var destFile = System.IO.Path.Combine(exportDir, System.IO.Path.GetFileName(file));
                    System.IO.File.Copy(file, destFile, true);
                }
                // delete the temp folder
                System.IO.Directory.Delete(tempDir, true);
                // delete builtins from project's directory
                foreach (var file in System.IO.Directory.GetFiles(dir))
                {
                    var fileName = System.IO.Path.GetFileName(file);
                    fileName = fileName.Replace(".cs", ".cmaj");
                    if (System.IO.File.Exists(System.IO.Path.Combine(builtinsPath, fileName)))
                    {
                        System.IO.File.Delete(file);
                    }
                }
                Utils.Utils.Print("Executable exported to", exportDir);
            }
        }
    }
}