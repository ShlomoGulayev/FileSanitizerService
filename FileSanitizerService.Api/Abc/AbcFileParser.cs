namespace FileSanitizerService.Api.Abc;

internal static class AbcFileParser
{
    public static readonly byte[] Header = "123"u8.ToArray();
    public static readonly byte[] Footer = "789"u8.ToArray();

    public static bool TryParse(ReadOnlySpan<byte> content, out IReadOnlyList<byte> middleBytes)
    {
        middleBytes = Array.Empty<byte>();

        if (content.Length < Header.Length + Footer.Length)
        {
            return false;
        }

        if (!content[..Header.Length].SequenceEqual(Header))
        {
            return false;
        }

        if (!content[^Footer.Length..].SequenceEqual(Footer))
        {
            return false;
        }

        var payload = content[Header.Length..^Footer.Length];

        // Strict policy: payload must be complete 3-byte blocks (A*C). Partial trailing bytes are invalid.
        if (payload.Length % 3 != 0)
        {
            return false;
        }

        var parsedMiddleBytes = new List<byte>(payload.Length / 3);
        for (var i = 0; i < payload.Length; i += 3)
        {
            if (payload[i] != (byte)'A' || payload[i + 2] != (byte)'C')
            {
                return false;
            }

            parsedMiddleBytes.Add(payload[i + 1]);
        }

        middleBytes = parsedMiddleBytes;
        return true;
    }

    public static bool IsBenignMiddleByte(byte middleByte)
    {
        return middleByte is >= (byte)'1' and <= (byte)'9';
    }
}
