using System;
using System.IO;
using System.Text.Json;
using LoanApp.Exceptions;
using LoanApp.Models;

namespace LoanApp.Services;

public static class JsonStorage
{
    private static readonly JsonSerializerOptions Options;

    static JsonStorage()
    {
        Options = new JsonSerializerOptions();
        Options.WriteIndented = true;
    }

    public static void Save(string path, LoanProject project)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                throw new ArgumentException("Pusta ścieżka zapisu.", nameof(path));
            }

            string json = JsonSerializer.Serialize(project, Options);
            File.WriteAllText(path, json);
        }
        catch (Exception ex)
        {
            throw new StorageException("Nie udało się zapisać projektu do pliku JSON.", ex);
        }
    }

    public static LoanProject Load(string path)
    {
        try
        {
            if (!File.Exists(path))
            {
                throw new FileNotFoundException("Nie znaleziono pliku JSON.", path);
            }

            string json = File.ReadAllText(path);
            LoanProject? project = JsonSerializer.Deserialize<LoanProject>(json, Options);

            if (project == null)
            {
                throw new InvalidOperationException("Nie udało się zdeserializować projektu.");
            }

            return project;
        }
        catch (Exception ex)
        {
            throw new StorageException("Nie udało się wczytać projektu z pliku JSON.", ex);
        }
    }
}
