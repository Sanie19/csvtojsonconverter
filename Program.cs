using System.Text.Json;

class Program
{
    static void Main(string[] args)
    {
        if (args.Length == 0)
        {
            Console.WriteLine("Usage - dotnet run and the path of the file csv");
            return;
        }

        string csvPath = args[0];

        if (!File.Exists(csvPath))
        {
            Console.WriteLine("CSV file not found.");
            return;
        }

        try
        {
            var jsonData = ConvertCsvToJson(csvPath);

            string jsonPath = Path.Combine(
                Path.GetDirectoryName(csvPath)!,
                Path.GetFileNameWithoutExtension(csvPath) + ".json"
            );

            File.WriteAllText(jsonPath, jsonData);

            Console.WriteLine("JSON created at:");
            Console.WriteLine(jsonPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }

    static string ConvertCsvToJson(string path)
    {
        var lines = File.ReadAllLines(path);

        if (lines.Length == 0)
            throw new Exception("Empty CSV file.");

        var headers = lines[0].Split(',');

        var records = new List<Dictionary<string, string>>();

        for (int i = 1; i < lines.Length; i++)
        {
            var values = lines[i].Split(',');

            var obj = new Dictionary<string, string>();

            for (int j = 0; j < headers.Length; j++)
            {
                string value = j < values.Length ? values[j] : "";
                obj[headers[j]] = value;
            }

            records.Add(obj);
        }

        var options = new JsonSerializerOptions
        {
            WriteIndented = true
        };

        return JsonSerializer.Serialize(records, options);
    }
}
