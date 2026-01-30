// utils.cs - CMaj programming language
// ver 1.0 - copyright vividquack 2026

using System;

namespace CMaj.Utils
{
    public static class Utils
    {
        public static void Print(params object[] messages)
        {
            foreach (var message in messages)
            {
                Console.Write(message + " ");
            }
            Console.WriteLine();
        }
        public static string Read(string filePath)
        {
            return System.IO.File.ReadAllText(filePath);
        }
        public static void Write(string filePath, string content)
        {
            System.IO.File.WriteAllText(filePath, content);
        }
        public static void Delete(string filePath)
        {
            System.IO.File.Delete(filePath);
        }
        public static bool Exists(string filePath)
        {
            return System.IO.File.Exists(filePath);
        }
        public static void Move(string sourcePath, string destinationPath)
        {
            System.IO.File.Move(sourcePath, destinationPath);
        }
    }
}