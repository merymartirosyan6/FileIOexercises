using System;
using System.Collections.Generic;
using System.Text;

namespace FileIOexercises
{
    public static class InboxScanner
    {
        public static void Run()
        {
            string folder = "inbox";
            Directory.CreateDirectory(folder);
            int cnt = 0;
            foreach(string file in  Directory.EnumerateFiles(folder))
            {
                string fileName=Path.GetFileName(file);
                long fileSize=new FileInfo(file).Length;
                Console.WriteLine($"File: {fileName} - {fileSize} bytes");
                cnt++;
            }
            Console.WriteLine($"Total files: {cnt}");   
        }
    }
}
