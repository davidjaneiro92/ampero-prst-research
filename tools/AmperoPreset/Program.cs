using Ampero.Prst;
using System.IO.Compression;
using System.Text.Json;
using System.Text.Json.Serialization;

const string usage = """
Uso:
  inspect <arquivo.prst>
  compare <antes.prst> <depois.prst>
  verify <presets.zip> <relatório-de-referência.json>
  export <base.prst> <ajustes.json> <novo.prst>
""";

if (args is [] or ["--help"] or ["-h"])
{
    Console.WriteLine(usage);
    return 0;
}

var options = new JsonSerializerOptions
{
    PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
    NumberHandling = JsonNumberHandling.AllowNamedFloatingPointLiterals,
    WriteIndented = true
};

try
{
    switch (args)
    {
        case ["inspect", var path]:
            Write(ReadFile(path).Describe());
            break;
        case ["compare", var beforePath, var afterPath]:
            var before = ReadFile(beforePath);
            var after = ReadFile(afterPath);
            Write(new { Before = before.Describe(false), After = after.Describe(false), SectionChanges = before.Compare(after) });
            break;
        case ["verify", var zipPath, var referencePath]:
            Verify(zipPath, referencePath);
            break;
        case ["export", var templatePath, var editsPath, var outputPath]:
            var edits = JsonSerializer.Deserialize<ParameterEdit[]>(File.ReadAllText(editsPath), options)
                ?? throw new InvalidDataException("Informe um array de ajustes.");
            if (!Path.GetExtension(outputPath).Equals(".prst", StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException("A saída deve ter extensão .prst.");
            var export = ReadFile(templatePath).Export(edits);
            using (var output = new FileStream(outputPath, FileMode.CreateNew, FileAccess.Write))
                output.Write(export);
            break;
        default:
            Console.Error.WriteLine(usage);
            return 2;
    }
    return 0;
}
catch (Exception error) when (error is IOException or InvalidDataException or UnauthorizedAccessException
    or JsonException or FormatException or ArgumentException)
{
    Console.Error.WriteLine(error.Message);
    return 1;
}

void Write(object value) => Console.WriteLine(JsonSerializer.Serialize(value, options));

static Preset ReadFile(string path)
{
    using var file = File.OpenRead(path);
    return Preset.Read(file);
}

void Verify(string zipPath, string referencePath)
{
    using var file = File.OpenRead(referencePath);
    using var document = JsonDocument.Parse(file);
    if (!document.RootElement.TryGetProperty("presets", out var presets) || presets.ValueKind != JsonValueKind.Array)
        throw new InvalidDataException("A referência precisa de um array 'presets'.");
    using var archive = ZipFile.OpenRead(zipPath);
    var entries = archive.Entries.Where(entry => entry.Name.EndsWith(".prst", StringComparison.OrdinalIgnoreCase))
        .ToLookup(entry => entry.Name, StringComparer.Ordinal);
    var seen = new HashSet<string>(StringComparer.Ordinal);
    foreach (var expected in presets.EnumerateArray())
    {
        var name = expected.TryGetProperty("file", out var field) && field.ValueKind == JsonValueKind.String
            ? field.GetString()! : throw new InvalidDataException("Referência sem nome de arquivo.");
        if (!seen.Add(name) || entries[name].Count() != 1)
            throw new InvalidDataException($"Preset ausente ou duplicado: {name}");
        using var stream = entries[name].Single().Open();
        var actual = JsonSerializer.SerializeToElement(Preset.Read(stream).Describe(), options);
        var fields = new (string Expected, string Actual)[]
        {
            ("sha256_decoded", "sha256_decoded"), ("name", "name"), ("order", "order"),
            ("model_codes", "model_codes"), ("parameters", "parameters"),
            ("powers", "scene_flags"), ("tempos", "scene_tempos"), ("scenes", "scene_names")
        };
        foreach (var (expectedKey, actualKey) in fields)
        {
            if (!expected.TryGetProperty(expectedKey, out var value) || !Equal(value, actual.GetProperty(actualKey)))
                throw new InvalidDataException($"{name}: divergência em {expectedKey}.");
        }
    }
    if (seen.Count == 0 || seen.Count != entries.Sum(group => group.Count()))
        throw new InvalidDataException("A referência deve cobrir todos os presets do ZIP.");
    Write(new { VerifiedPresets = seen.Count });
}

static bool Equal(JsonElement expected, JsonElement actual)
{
    if (expected.ValueKind == JsonValueKind.Number && actual.ValueKind == JsonValueKind.Number)
        return expected.GetSingle().Equals(actual.GetSingle());
    if (expected.ValueKind == JsonValueKind.Array && actual.ValueKind == JsonValueKind.Array)
        return expected.GetArrayLength() == actual.GetArrayLength()
            && expected.EnumerateArray().Zip(actual.EnumerateArray()).All(pair => Equal(pair.First, pair.Second));
    return JsonElement.DeepEquals(expected, actual);
}

internal sealed record ParameterEdit(
    [property: JsonRequired] int Scene,
    [property: JsonRequired] int Slot,
    [property: JsonRequired] int Parameter,
    [property: JsonRequired] string ModelCode,
    [property: JsonRequired] float Value);
