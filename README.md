# FolderSynchronizer

Small C# console application that keeps a replica folder synchronized with a source folder.

Synchronization is one-way:
- new and updated files are copied from source to replica
- files and directories missing from source are removed from replica
- operations are logged both to the console and to a log file

## Run

```bash
dotnet run -- <source_dir> <replica_dir> <sync_interval_seconds> <log_file_path>
```

Example:

```bash
dotnet run -- ./source ./replica 10 ./logs/sync.log
```

## Arguments

- `source_dir`: existing source directory
- `replica_dir`: replica directory to create/update
- `sync_interval_seconds`: synchronization interval in seconds
- `log_file_path`: path to the log file

## Notes

- the source directory must already exist
- the replica directory and log file are created automatically if missing
- file changes are detected using file size and SHA-256 hash comparison
