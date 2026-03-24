using System;
class Program
{
	public static void Main(string[] args)
	{
		ArgChecker.Check(args);

		string sourceDirectory = args[0];
		string replicaDirectory = args[1];
		int syncIntervalSeconds = int.Parse(args[2]);
		string logFilePath = args[3];

		Logger logger = new Logger(args[3]);
		SyncService syncService = new SyncService(sourceDirectory, replicaDirectory, syncIntervalSeconds, logger);

		logger.Log("Folder synchronization service started.");
		syncService.Start();
	}
}
