using System;

class ArgChecker
{
	public static bool Check(string[] args)
	{
		if (args.Length != 4)
		{
			ExitWithError("Args: <src_dir> <dest_dir> <sync_interval_seconds> <log_filepath>");
		}

		string sourceDirectory = args[0];
		string replicaDirectory = args[1];
		string syncInterval = args[2];
		string logFilePath = args[3];

		if (!FileSystemService.IsValidDirectoryPath(sourceDirectory) || !Directory.Exists(sourceDirectory))
			ExitWithError("Invalid source directory path.");
		
		if (!Directory.Exists(sourceDirectory))
			ExitWithError("Source Directory does not Exist");

		if (!FileSystemService.IsValidDirectoryPath(replicaDirectory))
			ExitWithError("Invalid replica directory path.");

		if (!int.TryParse(syncInterval, out int parsedInterval) || parsedInterval <= 0)
			ExitWithError("Synchronization interval must be a positive integer.");

		if (!FileSystemService.IsValidFilePath(logFilePath))
		{
			ExitWithError("Invalid log file path.");
		}

		//create replica dir and logfile if they do not exist
		FileSystemService.EnsureDirectoryExists(replicaDirectory);
		FileSystemService.EnsureFileExists(logFilePath);

		return true;
	}

	private static void ExitWithError(string message)
	{
		Console.WriteLine(message);
		Environment.Exit(1);
	}
}
