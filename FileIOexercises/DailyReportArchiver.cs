using System;
using System.Collections.Generic;
using System.Text;

namespace FileIOexercises
{
    public static class DailyReportArchiver
    {
        public static void Run()
        {
            string folder = "reports";
            string path = Path.Combine(folder, "daily_report.txt");
            Directory.CreateDirectory(folder);
            string content = $"Report Date: {DateTime.Now:yyyy-MM-dd}\n" +
                               "Status: All systems operational.\n" +
                               "Summary: Code compilation completed without critical errors.";
            File.WriteAllText(path, content);
            string loadedContent=File.ReadAllText(path);
            if(string.Equals(content, loadedContent, StringComparison.Ordinal))
            {
                Console.WriteLine("Saved OK");
            }
            else
            {
                Console.WriteLine("Content mismatch detected");
            }
        }
    }
}
