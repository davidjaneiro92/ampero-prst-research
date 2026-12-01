namespace Ampero.Prst;

// Raw LZO1X streams have no decoded length. The caller supplies the PRST limit.
internal sealed class Lzo1x(byte[] source, int capacity)
{
    private readonly byte[] output = new byte[capacity];
    private int inputOffset;
    private int outputOffset;

    public static byte[] Encode(ReadOnlySpan<byte> image)
    {
        var matches = new List<(int Start, int Length, int Distance)>();
        var previous = new Dictionary<int, int>();
        int cursor = 0;
        while (cursor + 3 <= image.Length)
        {
            int key = image[cursor] | (image[cursor + 1] << 8) | (image[cursor + 2] << 16);
            bool found = previous.TryGetValue(key, out int start);
            previous[key] = cursor;
            if (!found || cursor - start > 16384)
            {
                cursor++;
                continue;
            }
            int length = 3;
            while (cursor + length < image.Length && image[start + length] == image[cursor + length])
                length++;
            matches.Add((cursor, length, cursor - start));
            cursor += length;
        }

        var encoded = new List<byte>(image.Length);
        int firstMatch = matches.Count == 0 ? image.Length : matches[0].Start;
        WriteLiterals(encoded, image[..firstMatch], initial: true);
        for (int i = 0; i < matches.Count; i++)
        {
            var match = matches[i];
            int end = match.Start + match.Length;
            int nextStart = i + 1 < matches.Count ? matches[i + 1].Start : image.Length;
            var literals = image[end..nextStart];
            int trailing = literals.Length <= 3 ? literals.Length : 0;
            if (match.Length <= 33)
                encoded.Add((byte)(32 | (match.Length - 2)));
            else
            {
                encoded.Add(32);
                WriteExtension(encoded, match.Length - 33);
            }
            int offset = ((match.Distance - 1) << 2) | trailing;
            encoded.Add((byte)offset);
            encoded.Add((byte)(offset >> 8));
            if (trailing != 0)
                encoded.AddRange(literals);
            else if (!literals.IsEmpty)
                WriteLiterals(encoded, literals, initial: false);
        }
        encoded.AddRange([17, 0, 0]);
        return encoded.ToArray();
    }

    private static void WriteLiterals(List<byte> encoded, ReadOnlySpan<byte> literals, bool initial)
    {
        if (initial && literals.Length <= 238)
            encoded.Add((byte)(17 + literals.Length));
        else if (literals.Length <= 18)
            encoded.Add((byte)(literals.Length - 3));
        else
        {
            encoded.Add(0);
            WriteExtension(encoded, literals.Length - 18);
        }
        encoded.AddRange(literals);
    }

    private static void WriteExtension(List<byte> encoded, int length)
    {
        while (length > 255)
        {
            encoded.Add(0);
            length -= 255;
        }
        encoded.Add((byte)length);
    }

    public byte[] Decode()
    {
        int opcode = Read();
        // A state of 4 marks a full literal run. States 1–3 mark trailing literals.
        int state = 0;
        if (opcode > 17)
        {
            int count = opcode - 17;
            CopyLiterals(count);
            state = Math.Min(count, 4);
            opcode = Read();
        }

        while (true)
        {
            int length, distance, trailing;
            if (opcode < 16 && state == 0)
            {
                CopyLiterals(ReadLength(opcode, 15) + 3);
                state = 4;
                opcode = Read();
                continue;
            }
            if (opcode < 16)
            {
                distance = 1 + (opcode >> 2) + (Read() << 2);
                length = 2;
                if (state == 4)
                {
                    distance += 2048;
                    length++;
                }
                trailing = opcode & 3;
            }
            else if (opcode >= 64)
            {
                length = (opcode >> 5) + 1;
                distance = 1 + ((opcode >> 2) & 7) + (Read() << 3);
                trailing = opcode & 3;
            }
            else if (opcode >= 32)
            {
                length = ReadLength(opcode & 31, 31) + 2;
                int offset = ReadOffset();
                distance = 1 + (offset >> 2);
                trailing = offset & 3;
            }
            else
            {
                length = ReadLength(opcode & 7, 7) + 2;
                int offset = ReadOffset();
                distance = ((opcode & 8) << 11) + (offset >> 2);
                if (distance == 0)
                {
                    if (length != 3 || inputOffset != source.Length)
                        throw new InvalidDataException("Marcador final LZO1X inválido.");
                    return output[..outputOffset];
                }
                distance += 16384;
                trailing = offset & 3;
            }

            if (distance > outputOffset || length > output.Length - outputOffset)
                throw new InvalidDataException("Referência LZO1X fora dos limites.");
            for (int i = 0; i < length; i++)
            {
                output[outputOffset] = output[outputOffset - distance];
                outputOffset++;
            }
            CopyLiterals(trailing);
            state = trailing;
            opcode = Read();
        }
    }

    private int Read()
    {
        if (inputOffset >= source.Length)
            throw new InvalidDataException("Fluxo LZO1X truncado.");
        return source[inputOffset++];
    }

    private int ReadOffset() => Read() | (Read() << 8);

    private int ReadLength(int length, int extensionBase)
    {
        if (length != 0)
            return length;
        int extension = extensionBase;
        int next;
        while ((next = Read()) == 0)
        {
            extension += 255;
            if (extension > output.Length)
                throw new InvalidDataException("Comprimento LZO1X fora dos limites.");
        }
        return extension + next;
    }

    private void CopyLiterals(int count)
    {
        if (count > source.Length - inputOffset || count > output.Length - outputOffset)
            throw new InvalidDataException("Sequência literal LZO1X fora dos limites.");
        source.AsSpan(inputOffset, count).CopyTo(output.AsSpan(outputOffset));
        inputOffset += count;
        outputOffset += count;
    }
}
