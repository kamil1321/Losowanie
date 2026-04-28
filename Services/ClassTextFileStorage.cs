using System.Text;
using SystemLosowaniaOsob.Models;

namespace SystemLosowaniaOsob.Services;

public class ClassTextFileStorage
{
    private readonly string _filePath;

    public ClassTextFileStorage(string? filePath = null)
    {
        _filePath = filePath ?? BuildDefaultFilePath();
    }

    public string FilePath => _filePath;

    public async Task<List<SchoolClass>> LoadAsync()
    {
        List<SchoolClass> classes = new();

        if (!File.Exists(_filePath))
            return classes;

        string[] lines = await File.ReadAllLinesAsync(_filePath);

        SchoolClass? currentClass = null;

        foreach (var rawLine in lines)
        {
            var line = rawLine.Trim();

            if (line.Length == 0)
                continue;

            if (line.StartsWith("#"))
                continue;

            if (line.StartsWith("[") && line.EndsWith("]") && line.Length >= 3)
            {
                string className = line.Substring(1, line.Length - 2).Trim();
                if (className.Length == 0)
                {
                    currentClass = null;
                    continue;
                }

                currentClass = classes.FirstOrDefault(c => c.Name == className);
                if (currentClass is null)
                {
                    currentClass = new SchoolClass { Name = className };
                    classes.Add(currentClass);
                }

                continue;
            }

            if (currentClass is null)
                continue;

            currentClass.Students.Add(line);
        }

        return classes;
    }

    public async Task SaveAsync(List<SchoolClass> classes)
    {
        string? directory = Path.GetDirectoryName(_filePath);
        if (!string.IsNullOrWhiteSpace(directory))
            Directory.CreateDirectory(directory);

        List<string> lines = new()
        {
            "# Dane aplikacji",
            "# Format: [Klasa] i kolejne linie uczniow",
            string.Empty
        };

        foreach (var schoolClass in classes.OrderBy(c => c.Name))
        {
            var className = (schoolClass.Name ?? string.Empty).Trim();
            if (className.Length == 0)
                continue;

            lines.Add($"[{className}]");

            foreach (var student in schoolClass.Students)
            {
                if (string.IsNullOrWhiteSpace(student))
                    continue;

                lines.Add(student.Trim());
            }

            lines.Add(string.Empty);
        }

        await File.WriteAllLinesAsync(_filePath, lines);
    }

    private static string BuildDefaultFilePath()
    {
        var projectDirectory = TryFindProjectDirectory();
        var classesDirectory = projectDirectory is null
            ? Path.Combine(FileSystem.AppDataDirectory, "classes")
            : Path.Combine(projectDirectory, "classes");

        Directory.CreateDirectory(classesDirectory);
        return Path.Combine(classesDirectory, "classes.txt");
    }

    private static string? TryFindProjectDirectory()
    {
        var currentDirectory = new DirectoryInfo(AppContext.BaseDirectory);
        while (currentDirectory is not null)
        {
            if (currentDirectory.GetFiles("*.csproj").Length > 0)
            {
                return currentDirectory.FullName;
            }

            currentDirectory = currentDirectory.Parent;
        }

        return null;
    }
}
