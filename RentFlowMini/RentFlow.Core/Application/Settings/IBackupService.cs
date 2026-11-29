namespace RentFlowApp.Application.Settings;

public interface IBackupService
{
    string BackupFolder { get; }

    DateTime? LastBackupTime { get; }

    string BackUpNow();

    void RestoreFrom(string backupFilePath);
}
