namespace QRCoder;

public partial class QRCodeGenerator
{
    /// <summary>
    /// Provides QR error correction parameters and derives payload capacities from the available data bits.
    /// </summary>
    private static class CapacityTables
    {
        // Each line is one standard QR version with four six-value entries in enum order (L, M, Q, H).
        // Each entry gives total data codewords, ECC codewords per block, then the block count and
        // data codewords per block for each group. An absent second group is stored as (0, 0).
#if HAS_SPAN
        private static ReadOnlySpan<ushort> _eccTable =>
#else
        private static readonly ushort[] _eccTable =
#endif
        [
            19, 7, 1, 19, 0, 0,  16, 10, 1, 16, 0, 0,  13, 13, 1, 13, 0, 0,  9, 17, 1, 9, 0, 0, // v1
            34, 10, 1, 34, 0, 0,  28, 16, 1, 28, 0, 0,  22, 22, 1, 22, 0, 0,  16, 28, 1, 16, 0, 0, // v2
            55, 15, 1, 55, 0, 0,  44, 26, 1, 44, 0, 0,  34, 18, 2, 17, 0, 0,  26, 22, 2, 13, 0, 0, // v3
            80, 20, 1, 80, 0, 0,  64, 18, 2, 32, 0, 0,  48, 26, 2, 24, 0, 0,  36, 16, 4, 9, 0, 0, // v4
            108, 26, 1, 108, 0, 0,  86, 24, 2, 43, 0, 0,  62, 18, 2, 15, 2, 16,  46, 22, 2, 11, 2, 12, // v5
            136, 18, 2, 68, 0, 0,  108, 16, 4, 27, 0, 0,  76, 24, 4, 19, 0, 0,  60, 28, 4, 15, 0, 0, // v6
            156, 20, 2, 78, 0, 0,  124, 18, 4, 31, 0, 0,  88, 18, 2, 14, 4, 15,  66, 26, 4, 13, 1, 14, // v7
            194, 24, 2, 97, 0, 0,  154, 22, 2, 38, 2, 39,  110, 22, 4, 18, 2, 19,  86, 26, 4, 14, 2, 15, // v8
            232, 30, 2, 116, 0, 0,  182, 22, 3, 36, 2, 37,  132, 20, 4, 16, 4, 17,  100, 24, 4, 12, 4, 13, // v9
            274, 18, 2, 68, 2, 69,  216, 26, 4, 43, 1, 44,  154, 24, 6, 19, 2, 20,  122, 28, 6, 15, 2, 16, // v10
            324, 20, 4, 81, 0, 0,  254, 30, 1, 50, 4, 51,  180, 28, 4, 22, 4, 23,  140, 24, 3, 12, 8, 13, // v11
            370, 24, 2, 92, 2, 93,  290, 22, 6, 36, 2, 37,  206, 26, 4, 20, 6, 21,  158, 28, 7, 14, 4, 15, // v12
            428, 26, 4, 107, 0, 0,  334, 22, 8, 37, 1, 38,  244, 24, 8, 20, 4, 21,  180, 22, 12, 11, 4, 12, // v13
            461, 30, 3, 115, 1, 116,  365, 24, 4, 40, 5, 41,  261, 20, 11, 16, 5, 17,  197, 24, 11, 12, 5, 13, // v14
            523, 22, 5, 87, 1, 88,  415, 24, 5, 41, 5, 42,  295, 30, 5, 24, 7, 25,  223, 24, 11, 12, 7, 13, // v15
            589, 24, 5, 98, 1, 99,  453, 28, 7, 45, 3, 46,  325, 24, 15, 19, 2, 20,  253, 30, 3, 15, 13, 16, // v16
            647, 28, 1, 107, 5, 108,  507, 28, 10, 46, 1, 47,  367, 28, 1, 22, 15, 23,  283, 28, 2, 14, 17, 15, // v17
            721, 30, 5, 120, 1, 121,  563, 26, 9, 43, 4, 44,  397, 28, 17, 22, 1, 23,  313, 28, 2, 14, 19, 15, // v18
            795, 28, 3, 113, 4, 114,  627, 26, 3, 44, 11, 45,  445, 26, 17, 21, 4, 22,  341, 26, 9, 13, 16, 14, // v19
            861, 28, 3, 107, 5, 108,  669, 26, 3, 41, 13, 42,  485, 30, 15, 24, 5, 25,  385, 28, 15, 15, 10, 16, // v20
            932, 28, 4, 116, 4, 117,  714, 26, 17, 42, 0, 0,  512, 28, 17, 22, 6, 23,  406, 30, 19, 16, 6, 17, // v21
            1006, 28, 2, 111, 7, 112,  782, 28, 17, 46, 0, 0,  568, 30, 7, 24, 16, 25,  442, 24, 34, 13, 0, 0, // v22
            1094, 30, 4, 121, 5, 122,  860, 28, 4, 47, 14, 48,  614, 30, 11, 24, 14, 25,  464, 30, 16, 15, 14, 16, // v23
            1174, 30, 6, 117, 4, 118,  914, 28, 6, 45, 14, 46,  664, 30, 11, 24, 16, 25,  514, 30, 30, 16, 2, 17, // v24
            1276, 26, 8, 106, 4, 107,  1000, 28, 8, 47, 13, 48,  718, 30, 7, 24, 22, 25,  538, 30, 22, 15, 13, 16, // v25
            1370, 28, 10, 114, 2, 115,  1062, 28, 19, 46, 4, 47,  754, 28, 28, 22, 6, 23,  596, 30, 33, 16, 4, 17, // v26
            1468, 30, 8, 122, 4, 123,  1128, 28, 22, 45, 3, 46,  808, 30, 8, 23, 26, 24,  628, 30, 12, 15, 28, 16, // v27
            1531, 30, 3, 117, 10, 118,  1193, 28, 3, 45, 23, 46,  871, 30, 4, 24, 31, 25,  661, 30, 11, 15, 31, 16, // v28
            1631, 30, 7, 116, 7, 117,  1267, 28, 21, 45, 7, 46,  911, 30, 1, 23, 37, 24,  701, 30, 19, 15, 26, 16, // v29
            1735, 30, 5, 115, 10, 116,  1373, 28, 19, 47, 10, 48,  985, 30, 15, 24, 25, 25,  745, 30, 23, 15, 25, 16, // v30
            1843, 30, 13, 115, 3, 116,  1455, 28, 2, 46, 29, 47,  1033, 30, 42, 24, 1, 25,  793, 30, 23, 15, 28, 16, // v31
            1955, 30, 17, 115, 0, 0,  1541, 28, 10, 46, 23, 47,  1115, 30, 10, 24, 35, 25,  845, 30, 19, 15, 35, 16, // v32
            2071, 30, 17, 115, 1, 116,  1631, 28, 14, 46, 21, 47,  1171, 30, 29, 24, 19, 25,  901, 30, 11, 15, 46, 16, // v33
            2191, 30, 13, 115, 6, 116,  1725, 28, 14, 46, 23, 47,  1231, 30, 44, 24, 7, 25,  961, 30, 59, 16, 1, 17, // v34
            2306, 30, 12, 121, 7, 122,  1812, 28, 12, 47, 26, 48,  1286, 30, 39, 24, 14, 25,  986, 30, 22, 15, 41, 16, // v35
            2434, 30, 6, 121, 14, 122,  1914, 28, 6, 47, 34, 48,  1354, 30, 46, 24, 10, 25,  1054, 30, 2, 15, 64, 16, // v36
            2566, 30, 17, 122, 4, 123,  1992, 28, 29, 46, 14, 47,  1426, 30, 49, 24, 10, 25,  1096, 30, 24, 15, 46, 16, // v37
            2702, 30, 4, 122, 18, 123,  2102, 28, 13, 46, 32, 47,  1502, 30, 48, 24, 14, 25,  1142, 30, 42, 15, 32, 16, // v38
            2812, 30, 20, 117, 4, 118,  2216, 28, 40, 47, 7, 48,  1582, 30, 43, 24, 22, 25,  1222, 30, 10, 15, 67, 16, // v39
            2956, 30, 19, 118, 6, 119,  2334, 28, 18, 47, 31, 48,  1666, 30, 34, 24, 34, 25,  1276, 30, 20, 15, 61, 16, // v40
        ];

        // Version selection takes the first fit, so the entries must stay in M1 through M4 order.
        // M1 and M3 end in a four-bit data codeword, so their bit counts exclude the unused half.
        private static readonly ECCInfo[] _microEccTable =
        [
            new ECCInfo(-1, ECCLevel.Default, 3, 20, 2), // M1 uses its parity codewords for error detection only.
            new ECCInfo(-2, ECCLevel.L, 5, 40, 5),
            new ECCInfo(-2, ECCLevel.M, 4, 32, 6),
            new ECCInfo(-3, ECCLevel.L, 11, 84, 6),
            new ECCInfo(-3, ECCLevel.M, 9, 68, 8),
            new ECCInfo(-4, ECCLevel.L, 16, 128, 8),
            new ECCInfo(-4, ECCLevel.M, 14, 112, 10),
            new ECCInfo(-4, ECCLevel.Q, 10, 80, 14),
        ];

#if HAS_SPAN
        private static ReadOnlySpan<byte> _remainderBits =>
#else
        private static readonly byte[] _remainderBits =
#endif
        [
            0, 7, 7, 7, 7, 7, 0, 0, 0, 0,
            0, 0, 0, 3, 3, 3, 3, 3, 3, 3,
            4, 4, 4, 4, 4, 4, 4, 3, 3, 3,
            3, 3, 3, 3, 0, 0, 0, 0, 0, 0,
        ];

        /// <summary>
        /// Computes the starting index of a standard QR entry in the packed error correction table.
        /// </summary>
        /// <param name="version">The standard QR version, from 1 to 40.</param>
        /// <param name="level">The error correction level (L, M, Q, or H).</param>
        /// <returns>The index of the entry's total data codeword count.</returns>
        private static int GetEccOffset(int version, ECCLevel level) => ((version - 1) * 4 + (int)level) * 6;

        /// <summary>
        /// Retrieves the error correction information for a specific QR code version and error correction level.
        /// </summary>
        /// <param name="version">The version of the QR code (1 to 40, or -1 to -4 for M1 to M4).</param>
        /// <param name="eccLevel">The desired error correction level (L, M, Q, or H). Use <see cref="ECCLevel.Default"/> for M1.</param>
        /// <returns>
        /// An <see cref="ECCInfo"/> object containing the total number of data codewords, ECC per block,
        /// block group details, and other parameters required for encoding error correction data.
        /// </returns>
        /// <exception cref="InvalidOperationException">The version is out of range or the Micro QR version has no entry for the specified level.</exception>
        public static ECCInfo GetEccInfo(int version, ECCLevel eccLevel)
        {
            if (version is >= 1 and <= 40)
            {
                int i = GetEccOffset(version, eccLevel);
                return new ECCInfo(version, eccLevel, _eccTable[i], _eccTable[i + 1], _eccTable[i + 2], _eccTable[i + 3], _eccTable[i + 4], _eccTable[i + 5]);
            }

            foreach (ECCInfo info in _microEccTable)
            {
                if (info.Version == version && info.ErrorCorrectionLevel == eccLevel)
                    return info;
            }

            throw new InvalidOperationException($"Version {version} has no error correction parameters for level {eccLevel}.");
        }

        /// <summary>
        /// Retrieves the number of remainder bits required for a specific QR code version.
        /// Remainder bits fill the modules left after placing the data and error correction codewords.
        /// </summary>
        /// <param name="version">The version of the QR code (1 to 40, or -1 to -4 for M1 to M4).</param>
        /// <returns>
        /// The number of remainder bits (0 to 7) that must be appended to the encoded bit stream.
        /// </returns>
        public static int GetRemainderBits(int version)
            => version < 0 ? 0 : _remainderBits[version - 1];

        /// <summary>
        /// Determines the minimum standard QR code version required to encode a given amount of data with a specific encoding mode and error correction level.
        /// If no suitable version is found, it throws an exception indicating that the data length exceeds the maximum capacity for the given settings.
        /// </summary>
        /// <param name="length">The number of encoded bytes in byte mode, or the number of characters in other modes.</param>
        /// <param name="encMode">The encoding mode (e.g., Numeric, Alphanumeric, Byte).</param>
        /// <param name="eccLevel">The error correction level (e.g., Low, Medium, Quartile, High).</param>
        /// <returns>The minimum version of the QR code that can accommodate the given data and settings.</returns>
        /// <exception cref="QRCoder.Exceptions.DataTooLongException">
        /// Thrown when the data length exceeds the maximum capacity for the specified encoding mode and error correction level.
        /// </exception>
        public static int CalculateMinimumVersion(int length, EncodingMode encMode, ECCLevel eccLevel)
        {
            int capacity = 0;
            for (int version = 1; version <= 40; version++)
            {
                capacity = GetCharacterCapacity(GetEccInfo(version, eccLevel), encMode);
                if (length <= capacity)
                    return version;
            }
            throw new Exceptions.DataTooLongException(eccLevel.ToString(), encMode.ToString(), capacity);
        }

        /// <summary>
        /// Attempts to determine the minimum QR code version required to encode a data segment with a specific error correction level.
        /// This method accounts for version-dependent count indicator widths and mode-switching thresholds when calculating the total bit length.
        /// </summary>
        /// <param name="segment">The data segment to be encoded, which may contain multiple encoding modes.</param>
        /// <param name="eccLevel">The error correction level (e.g., Low, Medium, Quartile, High).</param>
        /// <param name="version">When this method returns, contains the minimum version number (1-40) that can accommodate the data segment if a suitable version was found; otherwise, 0.</param>
        /// <returns><see langword="true"/> if a suitable QR code version was found; otherwise, <see langword="false"/>.</returns>
        public static bool TryCalculateMinimumVersion(DataSegment segment, ECCLevel eccLevel, out int version)
        {
            int segmentBits = 0;
            for (version = 1; version <= 40; version++)
            {
                // Count indicator widths and mode-switching thresholds are fixed within each QR version group.
                if (version is 1 or 10 or 27)
                    segmentBits = segment.GetBitLength(version);
                int dataCodewords = _eccTable[GetEccOffset(version, eccLevel)];
                if (segmentBits <= dataCodewords * 8)
                    return true;
            }
            version = 0;
            return false;
        }

        /// <summary>
        /// Determines the minimum Micro QR code version required to encode a given amount of data with a specific encoding mode and error correction level.
        /// </summary>
        /// <param name="length">The number of encoded bytes in byte mode, or the number of characters in other modes.</param>
        /// <param name="encMode">The encoding mode (e.g., Numeric, Alphanumeric, Byte).</param>
        /// <param name="eccLevel">The error correction level. <see cref="ECCLevel.Default"/> considers M1 and level L for M2 through M4.</param>
        /// <returns>The minimum version of the QR code (-1 to -4) that can accommodate the given data and settings.</returns>
        /// <exception cref="QRCoder.Exceptions.DataTooLongException">
        /// Thrown when no Micro QR version can accommodate the specified length, encoding mode, and error correction level.
        /// </exception>
        public static int CalculateMinimumMicroVersion(int length, EncodingMode encMode, ECCLevel eccLevel)
        {
            int capacity = 0;
            foreach (ECCInfo info in _microEccTable)
            {
                if (info.ErrorCorrectionLevel == eccLevel || (eccLevel == ECCLevel.Default && info.ErrorCorrectionLevel == ECCLevel.L))
                {
                    capacity = GetCharacterCapacity(info, encMode);
                    if (length <= capacity)
                        return info.Version;
                }
            }
            throw new Exceptions.DataTooLongException(eccLevel.ToString(), encMode.ToString(), capacity);
        }

        /// <summary>
        /// Gets the maximum payload length for a single segment in the specified symbol.
        /// </summary>
        /// <param name="version">The symbol version, 1 to 40 for standard QR or -1 to -4 for Micro QR.</param>
        /// <param name="level">The error correction level. For M2 through M4, <see cref="ECCLevel.Default"/> resolves to level L.</param>
        /// <param name="mode">The encoding mode of the segment.</param>
        /// <returns>
        /// The maximum number of encoded bytes in byte mode or characters in other modes, or -1 for an unsupported mode.
        /// </returns>
        /// <exception cref="ArgumentOutOfRangeException">The version is out of range.</exception>
        /// <exception cref="InvalidOperationException">The Micro QR version does not support the error correction level.</exception>
        public static int GetCharacterCapacity(int version, ECCLevel level, EncodingMode mode)
        {
            if (version is < -4 or 0 or > 40)
                throw new ArgumentOutOfRangeException(nameof(version), version, "The QR code version is outside the supported range.");
            if (version < -1 && level == ECCLevel.Default)
                level = ECCLevel.L;
            return GetCharacterCapacity(GetEccInfo(version, level), mode);
        }

        /// <summary>
        /// Converts the data bits available after the segment header into a single-segment capacity.
        /// </summary>
        /// <param name="info">The symbol version and total data bits at the chosen error correction level.</param>
        /// <param name="mode">The encoding mode of the segment.</param>
        /// <returns>
        /// The maximum number of encoded bytes in byte mode or characters in other modes, or -1 for an unsupported mode.
        /// </returns>
        private static int GetCharacterCapacity(ECCInfo info, EncodingMode mode)
        {
            int version = info.Version;
            if ((version == -1 && mode != EncodingMode.Numeric) ||
                (version == -2 && mode is not (EncodingMode.Numeric or EncodingMode.Alphanumeric)))
                return -1;

            int modeBits = version > 0 ? 4 : -version - 1;
            // The terminator can be truncated to fit the space left after the payload.
            int bits = info.TotalDataBits - modeBits - GetCountIndicatorLength(version, mode);
            // Integer division also accounts for partial groups. One or two trailing digits need 4 or 7 bits,
            // and a trailing alphanumeric character needs 6 bits.
            return mode switch
            {
                EncodingMode.Numeric => bits * 3 / 10,
                EncodingMode.Alphanumeric => bits * 2 / 11,
                EncodingMode.Byte => bits / 8,
                EncodingMode.Kanji => bits / 13,
                _ => throw new ArgumentOutOfRangeException(nameof(mode)),
            };
        }
    }
}
