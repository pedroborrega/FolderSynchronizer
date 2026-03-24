using System;
using System.IO;
using System.Security.Cryptography;
using System.Threading;

class SyncService
{
	private readonly string sourceDirectory;
	private readonly string replicaDirectory;
	private readonly int syncIntervalSeconds;
	private readonly Logger logger;

	public SyncService(string sourceDirectory, string replicaDirectory, int syncIntervalSeconds, Logger logger)
	{
		this.sourceDirectory = sourceDirectory;
		this.replicaDirectory = replicaDirectory;
		this.syncIntervalSeconds = syncIntervalSeconds;
		this.logger = logger;
	}

	public void Start()
	{
		while (true)
		{
			Synchronize();
			Thread.Sleep(TimeSpan.FromSeconds(syncIntervalSeconds));
		}
	}

	public void Synchronize()
	{
		FileSystemService.EnsureDirectoryExists(replicaDirectory);
		SyncDirectory(sourceDirectory, replicaDirectory);
	}

	private void SyncDirectory(string currentSourceDirectory, string currentReplicaDirectory)
	{
		foreach (string sourceSubDirectory in Directory.GetDirectories(currentSourceDirectory))
		{
			string directoryName = Path.GetFileName(sourceSubDirectory);
			string replicaSubDirectory = Path.Combine(currentReplicaDirectory, directoryName);

			if (!Directory.Exists(replicaSubDirectory))
			{
				FileSystemService.EnsureDirectoryExists(replicaSubDirectory);
				logger.Log($"Created directory: {replicaSubDirectory}");
			}

			SyncDirectory(sourceSubDirectory, replicaSubDirectory);
		}

		foreach (string sourceFilePath in Directory.GetFiles(currentSourceDirectory))
		{
			string fileName = Path.GetFileName(sourceFilePath);
			string replicaFilePath = Path.Combine(currentReplicaDirectory, fileName);

			if (!File.Exists(replicaFilePath))
			{
				FileSystemService.CopyFile(sourceFilePath, replicaFilePath);
				logger.Log($"Copied file: {sourceFilePath} -> {replicaFilePath}");
				continue;
			}

			if (FilesAreDifferent(sourceFilePath, replicaFilePath))
			{
				FileSystemService.CopyFile(sourceFilePath, replicaFilePath);
				logger.Log($"Updated file: {sourceFilePath} -> {replicaFilePath}");
			}
		}

		RemoveExtraReplicaEntries(currentSourceDirectory, currentReplicaDirectory);
	}

	private void RemoveExtraReplicaEntries(string currentSourceDirectory, string currentReplicaDirectory)
	{
		foreach (string replicaFilePath in Directory.GetFiles(currentReplicaDirectory))
		{
			string fileName = Path.GetFileName(replicaFilePath);
			string sourceFilePath = Path.Combine(currentSourceDirectory, fileName);

			if (!File.Exists(sourceFilePath))
			{
				FileSystemService.DeleteFile(replicaFilePath);
				logger.Log($"Deleted file: {replicaFilePath}");
			}
		}

		foreach (string replicaSubDirectory in Directory.GetDirectories(currentReplicaDirectory))
		{
			string directoryName = Path.GetFileName(replicaSubDirectory);
			string sourceSubDirectory = Path.Combine(currentSourceDirectory, directoryName);

			if (!Directory.Exists(sourceSubDirectory))
			{
				FileSystemService.DeleteDirectory(replicaSubDirectory);
				logger.Log($"Deleted directory: {replicaSubDirectory}");
			}
		}
	}

	private bool FilesAreDifferent(string sourceFilePath, string replicaFilePath)
	{
		FileInfo sourceFileInfo = new FileInfo(sourceFilePath);
		FileInfo replicaFileInfo = new FileInfo(replicaFilePath);

		if (sourceFileInfo.Length != replicaFileInfo.Length)
			return true;

		return !ComputeFileHash(sourceFilePath).Equals(ComputeFileHash(replicaFilePath), StringComparison.OrdinalIgnoreCase);
	}

	private string ComputeFileHash(string filePath)
	{
		using FileStream fileStream = File.OpenRead(filePath);
		using SHA256 sha256 = SHA256.Create();

		byte[] hashBytes = sha256.ComputeHash(fileStream);
		return Convert.ToHexString(hashBytes);
	}
}
