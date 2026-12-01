using System.Buffers.Binary;
using System.Security.Cryptography;
using System.Text.Json;

namespace Ampero.Prst;

internal sealed record Section(int Tag, int HeaderOffset, int BodyOffset, int Length);
internal sealed record Change(int Tag, int RelativeOffset, int? BeforeOffset, int? AfterOffset, string BeforeHex, string AfterHex);

internal sealed class Preset
{
    private const int SlotCount = 12;
    private const int SceneCount = 5;
    private const int ParameterCount = 25;
    private const int ParameterStart = 252;
    private readonly byte[] image;
    private readonly Section[] sections;

    private Preset(byte[] image)
    {
        this.image = image;
        int routingLength = image.Length switch
        {
            7605 => 170,
            7701 => 266,
            _ => throw new InvalidDataException($"Layout PRST desconhecido ({image.Length} bytes).")
        };
        int[] lengths = [10, 101, 6, 15, 72, 6439, 540, routingLength, 91, 81];
        sections = new Section[lengths.Length];
        int offset = 0;
        for (int tag = 0; tag < lengths.Length; tag++)
        {
            if (ReadUInt32(offset) != tag || ReadUInt32(offset + 4) != lengths[tag])
                throw new InvalidDataException($"Cabeçalho PRST inválido no offset {offset}.");
            sections[tag] = new Section(tag, offset, offset + 8, lengths[tag]);
            offset += 8 + lengths[tag];
        }
        if (!image[172..184].Order().SequenceEqual(Enumerable.Range(0, SlotCount).Select(i => (byte)i)))
            throw new InvalidDataException("A ordem dos slots precisa ser uma permutação de 0 a 11.");
    }

    public static Preset Read(Stream input)
    {
        using var reader = new StreamReader(input);
        var json = Convert.FromBase64String(reader.ReadToEnd().Trim());
        using var envelope = JsonDocument.Parse(json);
        if (envelope.RootElement.ValueKind != JsonValueKind.Array)
            throw new InvalidDataException("O envelope PRST deve conter um array de bytes.");
        var compressed = new byte[envelope.RootElement.GetArrayLength()];
        int index = 0;
        foreach (var value in envelope.RootElement.EnumerateArray())
        {
            if (value.ValueKind != JsonValueKind.Number || !value.TryGetByte(out compressed[index]))
                throw new InvalidDataException("Byte inválido no envelope PRST.");
            index++;
        }
        return new Preset(new Lzo1x(compressed, 7701).Decode());
    }

    public byte[] Export(IReadOnlyList<ParameterEdit> edits)
    {
        if (edits.Count == 0)
            throw new InvalidDataException("Informe pelo menos um ajuste.");
        var modified = (byte[])image.Clone();
        var editedOffsets = new HashSet<int>();
        foreach (var edit in edits)
        {
            if (edit.Scene is < 0 or >= SceneCount || edit.Slot is < 0 or >= SlotCount
                || edit.Parameter is < 0 or >= ParameterCount || !float.IsFinite(edit.Value))
                throw new InvalidDataException("Cena, slot, parâmetro ou valor inválido.");
            if (ModelCode(edit.Slot) is not string code ||
                !string.Equals(code, edit.ModelCode, StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException($"O código do modelo não corresponde ao slot {edit.Slot}.");
            int offset = ParameterOffset(edit.Scene, edit.Slot, edit.Parameter);
            if (!editedOffsets.Add(offset))
                throw new InvalidDataException($"Ajuste duplicado no offset {offset}.");
            BinaryPrimitives.WriteSingleLittleEndian(modified.AsSpan(offset), edit.Value);
        }

        var compressed = Lzo1x.Encode(modified);
        // System.Text.Json emits byte[] as Base64, so explicitly write a numeric array.
        var json = JsonSerializer.SerializeToUtf8Bytes(compressed.Select(value => (int)value));
        var export = System.Text.Encoding.ASCII.GetBytes(Convert.ToBase64String(json));
        using var verification = new MemoryStream(export, writable: false);
        if (!modified.AsSpan().SequenceEqual(Read(verification).image))
            throw new InvalidDataException("A releitura divergiu da imagem editada.");
        return export;
    }

    private static int ParameterOffset(int scene, int slot, int parameter) =>
        ParameterStart + ((scene * SlotCount + slot) * ParameterCount + parameter) * 4;

    public object Describe(bool includeParameters = true) => new
    {
        Name = ReadText(30, 17),
        DecodedSize = image.Length,
        Sha256Decoded = Convert.ToHexStringLower(SHA256.HashData(image)),
        Sections = sections,
        Order = Integers(172, SlotCount),
        CategoryIndices = Integers(184, SlotCount),
        ModelCodes = Enumerable.Range(0, SlotCount).Select(slot => ModelCode(slot)).ToArray(),
        SceneNames = Enumerable.Range(0, SceneCount).Select(scene => ReadText(6651 + scene * 8, 8)).ToArray(),
        SceneTempos = Enumerable.Range(0, SceneCount).Select(scene =>
            BinaryPrimitives.ReadUInt16LittleEndian(image.AsSpan(6322 + scene * 2))).ToArray(),
        SceneFlags = Enumerable.Range(0, SceneCount).Select(scene => Integers(6252 + scene * SlotCount, SlotCount)).ToArray(),
        Parameters = includeParameters ? ReadParameters() : null
    };

    public IEnumerable<Change> Compare(Preset after)
    {
        foreach (var (left, right) in sections.Zip(after.sections))
        {
            int limit = Math.Max(left.Length, right.Length);
            int index = 0;
            while (index < limit)
            {
                if (!Different(index))
                {
                    index++;
                    continue;
                }
                int start = index++;
                while (index < limit && Different(index))
                    index++;

                yield return new Change(left.Tag, start,
                    start < left.Length ? left.BodyOffset + start : null,
                    start < right.Length ? right.BodyOffset + start : null,
                    Hex(left, image, start, index), Hex(right, after.image, start, index));
            }

            bool Different(int offset) => offset >= left.Length || offset >= right.Length
                || image[left.BodyOffset + offset] != after.image[right.BodyOffset + offset];
        }
    }

    private static string Hex(Section section, byte[] bytes, int start, int end) =>
        start >= section.Length ? "" : BitConverter.ToString(bytes, section.BodyOffset + start,
            Math.Min(end, section.Length) - start).Replace('-', ' ').ToLowerInvariant();

    private uint ReadUInt32(int offset) => BinaryPrimitives.ReadUInt32LittleEndian(image.AsSpan(offset));
    private int[] Integers(int offset, int count) => image.AsSpan(offset, count).ToArray().Select(value => (int)value).ToArray();

    private string ReadText(int offset, int count)
    {
        ReadOnlySpan<byte> field = image.AsSpan(offset, count);
        int terminator = field.IndexOf((byte)0);
        if (terminator >= 0)
            field = field[..terminator];
        return string.Concat(field.ToArray().Select(value => value < 128 ? (char)value : '\uFFFD'));
    }

    private string? ModelCode(int slot)
    {
        uint code = ReadUInt32(196 + slot * 4);
        return code == uint.MaxValue ? null : $"0x{code:X8}";
    }

    private float[][][] ReadParameters() => Enumerable.Range(0, SceneCount)
        .Select(scene => Enumerable.Range(0, SlotCount)
            .Select(slot => Enumerable.Range(0, ParameterCount)
                .Select(parameter => BinaryPrimitives.ReadSingleLittleEndian(image.AsSpan(
                    ParameterOffset(scene, slot, parameter))))
                .ToArray()).ToArray()).ToArray();
}
