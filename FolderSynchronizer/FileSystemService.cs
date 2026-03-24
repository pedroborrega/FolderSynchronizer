using System;
using System.IO;

class FileSystemService
{
	public static void EnsureDirectoryExists(string directoryPath)
	{
		if (!Directory.Exists(directoryPath))
			Directory.CreateDirectory(directoryPath);
	}

	public static void EnsureFileExists(string FilePath)
	{
		string? Directory = Path.GetDirectoryName(FilePath);

		if (!string.IsNullOrWhiteSpace(Directory))
			EnsureDirectoryExists(Directory);

		if (!File.Exists(FilePath))
		{
			using var FileStream = File.Create(FilePath);
		}
	}

	public static bool IsValidDirectoryPath(string path)
	{
		if (string.IsNullOrWhiteSpace(path))
			return false;

		try
		{
			Path.GetFullPath(path);
			return true;
		}
		catch (Exception)
		{
			return false;
		}
	}

	public static bool IsValidFilePath(string FilePath)
	{
		if (string.IsNullOrWhiteSpace(FilePath))
			return false;

		try
		{
			Path.GetFullPath(FilePath);
			return true;
		}
		catch (Exception)
		{
			return false;
		}
	}

	public static void CopyFile(string sourceFilePath, string replicaFilePath, bool overwrite = true)
	{
		string? parentDirectory = Path.GetDirectoryName(replicaFilePath);

		if (!string.IsNullOrWhiteSpace(parentDirectory))
			EnsureDirectoryExists(parentDirectory);

		File.Copy(sourceFilePath, replicaFilePath, overwrite);
	}

	public static void DeleteFile(string filePath)
	{
		if (File.Exists(filePath))
			File.Delete(filePath);
	}

	public static void DeleteDirectory(string directoryPath)
	{
		if (Directory.Exists(directoryPath))
			Directory.Delete(directoryPath, true);
	}

	public static void CleanDirectory(string directoryPath)
	{
		if (!Directory.Exists(directoryPath))
			return;

		foreach (string filePath in Directory.GetFiles(directoryPath))
		{
			File.Delete(filePath);
		}

		foreach (string childDirectoryPath in Directory.GetDirectories(directoryPath))
		{
			Directory.Delete(childDirectoryPath, true);
		}
	}
}
