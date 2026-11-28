using System;
using System.IO;

namespace rumiApi
{
    public static class Logger
    {
        private static readonly string logFilePath = "events-log.txt";

        public static void Log(string operationName, string result, string errorMessage = "")
        {
            string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm");

            string logEntry = string.IsNullOrEmpty(errorMessage)
                ? $"{timestamp} | {operationName} | {result}"
                : $"{timestamp} | {operationName} | {result}: {errorMessage}";

            File.AppendAllText(logFilePath, logEntry + Environment.NewLine);
        }
    }
}