using System;
using System.Collections.Generic;
using System.Text;

namespace FileIOexercises
{
    public static class PartialBinaryDownloader
    {
        public static void Run()
        {
            string file = "download.bin";
            byte[] blockA = { 1, 2, 3, 4, 5 };
            byte[] blockB = { 99, 98, 97, 96, 95 };
            using (FileStream fsWrite = new FileStream(file, FileMode.OpenOrCreate, FileAccess.Write, FileShare.None))
            {
                fsWrite.Seek(0, SeekOrigin.Begin);
                fsWrite.Write(blockA, 0, blockA.Length);
                fsWrite.Seek(1024, SeekOrigin.Begin);
                fsWrite.Write(blockB, 0, blockB.Length);
                fsWrite.Flush();
            }
            byte[] readBufferA = new byte[blockA.Length];
            byte[] readBufferB = new byte[blockB.Length];
            using (FileStream fsRead=new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                fsRead.Seek(0, SeekOrigin.Begin);
                int bytesReadA = 0;
                while (bytesReadA < readBufferA.Length)
                {
                    int read = fsRead.Read(readBufferA, bytesReadA, readBufferA.Length - bytesReadA);
                    if (read == 0) break;
                    bytesReadA+= read;
                }

                fsRead.Seek(1024, SeekOrigin.Begin);
                int bytesReadB = 0;
                while (bytesReadB < readBufferB.Length)
                {
                    int read = fsRead.Read(readBufferB, bytesReadB, readBufferB.Length - bytesReadB);
                    if (read == 0) break;
                    bytesReadB += read;
                }
            }
            if (BuffersMatch(blockA, readBufferA) && BuffersMatch(blockB, readBufferB))
            {
                Console.WriteLine("Both blocks are placed correctly.");
            }
            else
            {
                Console.WriteLine("Verification error.");
            }
        }

        private static bool BuffersMatch(byte[] original, byte[] result)
        {
            if(original.Length!=result.Length) return false;
            for (int i=0; i<original.Length; i++)
            {
                if (original[i]!=result[i]) return false;
            }
            return true;
        }
    }
}
