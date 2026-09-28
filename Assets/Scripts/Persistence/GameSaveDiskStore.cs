using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

/// The same disk path used by the game and isolated fuzz fixtures. No campaign RNG.
public sealed class GameSaveDiskStore
{
    const string IntegrityMarker = ",\n\"_diskChecksum\":\"";
    readonly string directory;
    public string PrimaryPath => Path.Combine(directory, "infinite_gacha_save.json");
    public string BackupPath => Path.Combine(directory, "infinite_gacha_save.backup.json");
    public string LastReadIssue { get; private set; }

    public GameSaveDiskStore(string directory)
    {
        if (string.IsNullOrWhiteSpace(directory)) throw new ArgumentException("Save directory required");
        this.directory = Path.GetFullPath(directory);
    }

    public GameSaveData Read(string path)
    {
        LastReadIssue = null;
        if (!File.Exists(path)) return null;
        try
        {
            string json = File.ReadAllText(path);
            int marker = json.LastIndexOf(IntegrityMarker, StringComparison.Ordinal);
            if (marker >= 0)
            {
                string original = json.Substring(0, marker) + "}";
                string trailer = json.Substring(marker + IntegrityMarker.Length);
                if (trailer.Length != 67 || trailer.Substring(64) != "\"\n}" ||
                    !string.Equals(Hash(original), trailer.Substring(0, 64), StringComparison.Ordinal))
                    throw new InvalidDataException("Checksum do save não confere.");
                json = original;
            }
            // JsonUtility accepts {} and unrelated JSON; those must NOT hide a valid backup.
            string trimmed = json.Trim();
            if (!trimmed.StartsWith("{", StringComparison.Ordinal) || !trimmed.EndsWith("}", StringComparison.Ordinal) ||
                json.IndexOf("\"saveVersion\"", StringComparison.Ordinal) < 0 ||
                json.IndexOf("\"heroes\"", StringComparison.Ordinal) < 0)
                throw new InvalidDataException("Documento não contém uma campanha reconhecível.");
            var data = JsonUtility.FromJson<GameSaveData>(json);
            if (data == null || data.saveVersion < 1 || data.heroes == null || data.gold < 0 || data.gems < 0)
                throw new InvalidDataException("Campos essenciais da campanha inválidos.");
            return data; // Legacy v18-v41 without checksum remains readable; Upgrade is the caller's responsibility.
        }
        catch (Exception error)
        {
            LastReadIssue = error.Message;
            return null;
        }
    }

    public void Write(GameSaveData data, bool preserveRecoveredBackup = false)
    {
        if (data == null) throw new ArgumentNullException(nameof(data));
        Directory.CreateDirectory(directory);
        string temporary = PrimaryPath + ".tmp";
        string json = JsonUtility.ToJson(data, true);
        byte[] bytes = Encoding.UTF8.GetBytes(json.Substring(0, json.Length - 1) + IntegrityMarker + Hash(json) + "\"\n}");
        try
        {
            using (var stream = new FileStream(temporary, FileMode.Create, FileAccess.Write, FileShare.None))
            { stream.Write(bytes, 0, bytes.Length); stream.Flush(true); }
            // Never replace the only known good backup with a corrupt primary after recovery.
            if (preserveRecoveredBackup)
            {
                if (File.Exists(BackupPath)) File.Copy(BackupPath, RecoveryPath("recovered"), false);
                if (File.Exists(PrimaryPath)) File.Move(PrimaryPath, RecoveryPath("corrupt"));
            }
            if (File.Exists(PrimaryPath))
            {
                try { File.Replace(temporary, PrimaryPath, BackupPath); }
                catch (PlatformNotSupportedException) { FallbackReplace(temporary); }
                catch (IOException) { FallbackReplace(temporary); }
            }
            else
            {
                File.Move(temporary, PrimaryPath);
                if (!File.Exists(BackupPath)) File.Copy(PrimaryPath, BackupPath, false);
            }
        }
        finally { if (File.Exists(temporary)) File.Delete(temporary); }
    }

    string RecoveryPath(string kind) => Path.Combine(directory, "infinite_gacha_save." + kind + "." + Guid.NewGuid().ToString("N") + ".json");
    void FallbackReplace(string temporary)
    {
        // Keep a recoverable old generation on platforms without File.Replace.
        File.Copy(PrimaryPath, BackupPath, true);
        File.Delete(PrimaryPath);
        File.Move(temporary, PrimaryPath);
    }
    public static string Hash(string text)
    {
        using (var sha = SHA256.Create()) return BitConverter.ToString(sha.ComputeHash(Encoding.UTF8.GetBytes(text))).Replace("-", "");
    }
}
