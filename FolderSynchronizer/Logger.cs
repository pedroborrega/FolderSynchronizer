using System;
using System.IO;

class Logger
{
	public string LogFilePath { get; }

	public Logger(string logFilePath)
	{
		LogFilePath = logFilePath;
	}

	public void Log(string message)
	{
		string logEntry = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} - {message}";

		Console.WriteLine(logEntry);
		File.AppendAllText(LogFilePath, logEntry + Environment.NewLine);
	}
}
