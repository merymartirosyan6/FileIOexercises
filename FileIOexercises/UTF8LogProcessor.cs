using System;
using System.Collections.Generic;
using System.Text;

namespace FileIOexercises
{
    public static class UTF8LogProcessor
    {
        public static void Run()
        {
            string log = "app.log";
            Encoding explicitUtf8 = Encoding.UTF8;
            using(StreamWriter writer = new StreamWriter(log, append: false, encoding: explicitUtf8))
            {
                writer.AutoFlush = true;
                writer.WriteLine("[INFO] Engine initialized successfully.");
                writer.WriteLine("[ERROR] Connection timed out on database pool.");
                writer.WriteLine("[INFO] Attempting reconnection routine...");
                writer.WriteLine("[ERROR] Критическая ошибка: Не удалось подключиться.");
                writer.WriteLine("[INFO] Idle status monitored.");
            }
            int errorCount = 0;
            using(StreamReader reader = new StreamReader(log, explicitUtf8))
            {
                string? currentLine;
                while((currentLine = reader.ReadLine()) != null)
                {
                    if(currentLine.Contains("ERROR"))
                    {
                        errorCount++;
                    }
                }
            }
            Console.WriteLine($"{errorCount} errors.");
        }
    }
}
