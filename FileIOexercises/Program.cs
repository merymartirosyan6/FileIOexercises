using System;
using System.Collections.Generic;
using System.Text;

namespace FileIOexercises
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DailyReportArchiver.Run();
            InboxScanner.Run();
            PartialBinaryDownloader.Run();
            UTF8LogProcessor.Run();
        }
    }
}