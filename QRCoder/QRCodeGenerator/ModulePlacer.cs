using System.Diagnostics;

namespace QRCoder;

public partial class QRCodeGenerator
{
    private static partial class ModulePlacer
    {
        /// <summary>
        /// Places the version information on the QR code matrix for versions 7 and higher. Version information
        /// is encoded into two small rectangular areas near the bottom left and top right corners outside the timing patterns.
        /// </summary>
        /// <param name="qrCode">The QR code data structure to modify.</param>
        /// <param name="versionStr">The bit array containing the version information.</param>
        /// <param name="offset">Indicates whether an offset should be applied to the version information placement.</param>
        public static void PlaceVersion(QRCodeData qrCode, BitArray versionStr, bool offset)
        {
            int offsetValue = offset ? 4 : 0;
            int size = qrCode.ModuleMatrix.Count - offsetValue - offsetValue;

            // Loop through each module position intended for version information, placed adjacent to the separators.
            for (int x = 0; x < 6; x++)
            {
                for (int y = 0; y < 3; y++)
                {
                    // Apply the version bits to the corresponding modules on the matrix, mapping the bits from the versionStr array.
                    qrCode.ModuleMatrix[y + size - 11 + offsetValue][x + offsetValue] = versionStr[17 - (x * 3 + y)];
                    qrCode.ModuleMatrix[x + offsetValue][y + size - 11 + offsetValue] = versionStr[17 - (x * 3 + y)];
                }
            }
        }

        public static void PlaceVersion(ModuleMatrix qrCode, BitArray versionStr)
        {
            int size = qrCode.Size;

            // Loop through each module position intended for version information, placed adjacent to the separators.
            for (int x = 0; x < 6; x++)
            {
                for (int y = 0; y < 3; y++)
                {
                    // Apply the version bits to the corresponding modules on the matrix, mapping the bits from the versionStr array.
                    qrCode[y + size - 11, x] = qrCode[x, y + size - 11] = versionStr[17 - (x * 3 + y)];
                }
            }
        }

        /// <summary>
        /// Places the format information on the QR code, encoding the error correction level and mask pattern used.
        /// </summary>
        /// <param name="qrCode">The QR code data structure to modify.</param>
        /// <param name="formatStr">The bit array containing the format information.</param>
        public static void PlaceFormat(QRCodeData qrCode, BitArray formatStr)
        {
            const int offsetValue = 4;

            // Standard QR Code Format Positions:
            //
            //    { x1, y1, x2, y2 }          i
            //    ===============================
            //    { 8, 0, size - 1, 8 },   // 0
            //    { 8, 1, size - 2, 8 },   // 1
            //    { 8, 2, size - 3, 8 },   // 2
            //    { 8, 3, size - 4, 8 },   // 3
            //    { 8, 4, size - 5, 8 },   // 4
            //    { 8, 5, size - 6, 8 },   // 5
            //    { 8, 7, size - 7, 8 },   // 6
            //    { 8, 8, size - 8, 8 },   // 7
            //    { 7, 8, 8, size - 7 },   // 8
            //    { 5, 8, 8, size - 6 },   // 9
            //    { 4, 8, 8, size - 5 },   // 10
            //    { 3, 8, 8, size - 4 },   // 11
            //    { 2, 8, 8, size - 3 },   // 12
            //    { 1, 8, 8, size - 2 },   // 13
            //    { 0, 8, 8, size - 1 } }; // 14

            // Micro QR Code Format Positions:
            //
            //     i    { x1, y1 }
            //     ===============
            //     0    { 8, 1 }
            //     1    { 8, 2 }
            //     2    { 8, 3 }
            //     3    { 8, 4 }
            //     4    { 8, 5 }
            //     5    { 8, 6 }
            //     6    { 8, 7 }
            //     7    { 8, 8 }
            //     8    { 7, 8 }
            //     9    { 6, 8 }
            //     10   { 5, 8 }
            //     11   { 4, 8 }
            //     12   { 3, 8 }
            //     13   { 2, 8 }
            //     14   { 1, 8 }

            // The bit pattern is considered an entire 'word' and LSB goes in position 0
            // So, we need to reverse the order of the generated bit pattern, hence the (14 - i) below

            // Negative versions indicate Micro QR codes.
            if (qrCode.Version < 0)
            {
                for (int i = 0; i < 15; i++)
                {
                    // Micro QR format positions
                    int x1 = i < 8 ? 8 : 14 - i + 1;
                    int y1 = i < 8 ? i + 1 : 8;

                    // Micro QR only uses one set of format positions, no duplication.
                    qrCode.ModuleMatrix[y1 + offsetValue][x1 + offsetValue] = formatStr[14 - i];
                }
            }
            else
            {
                int size = qrCode.ModuleMatrix.Count - 2 * offsetValue;

                for (int i = 0; i < 15; i++)
                {
                    // Standard QR format positions
                    int x1 = i < 8 ? 8 : i == 8 ? 7 : 14 - i;
                    int y1 = i < 6 ? i : i < 7 ? i + 1 : 8;
                    int x2 = i < 8 ? size - 1 - i : 8;
                    int y2 = i < 8 ? 8 : size - (15 - i);

                    qrCode.ModuleMatrix[y1 + offsetValue][x1 + offsetValue] =
                    qrCode.ModuleMatrix[y2 + offsetValue][x2 + offsetValue] = formatStr[14 - i];
                }
            }
        }

        public static void PlaceFormat(ModuleMatrix qrCode, int version, BitArray formatStr)
        {
            // Negative versions indicate Micro QR codes.
            if (version < 0)
            {
                for (int i = 0; i < 15; i++)
                {
                    // Micro QR format positions
                    int x1 = i < 8 ? 8 : 14 - i + 1;
                    int y1 = i < 8 ? i + 1 : 8;

                    // Micro QR only uses one set of format positions, no duplication.
                    qrCode[y1, x1] = formatStr[14 - i];
                }
            }
            else
            {
                int size = qrCode.Size;

                for (int i = 0; i < 15; i++)
                {
                    // Standard QR format positions
                    int x1 = i < 8 ? 8 : i == 8 ? 7 : 14 - i;
                    int y1 = i < 6 ? i : i < 7 ? i + 1 : 8;
                    int x2 = i < 8 ? size - 1 - i : 8;
                    int y2 = i < 8 ? 8 : size - (15 - i);

                    qrCode[y1, x1] = qrCode[y2, x2] = formatStr[14 - i];
                }
            }
        }

        /// <summary>
        /// Selects the most effective mask pattern based on minimizing the penalty score,
        /// which evaluates how well the pattern will work for QR scanners.
        /// </summary>
        /// <param name="qrCode">The QR code data structure to evaluate.</param>
        /// <param name="version">The version of the QR code, which determines the size and complexity.</param>
        /// <param name="blockedModules">List of rectangles representing areas that must not be overwritten.</param>
        /// <param name="eccLevel">The error correction level of the QR code, which affects format string values.</param>
        /// <returns>The index of the selected mask pattern.</returns>
        private static int SelectMask(QRCodeData qrCode, int version, ModuleMatrix blockedModules, ECCLevel eccLevel)
        {
            int selectedPattern = -1;        // no pattern selected yet
            int patternScore = int.MaxValue; // lower score is better

            int size = qrCode.ModuleMatrix.Count - 8;

            BitArray? versionString = null;
            if (version >= 7)
            {
                versionString = new BitArray(18);
                GetVersionString(versionString, version);
            }

            // Temporary QRCodeData object to test different mask patterns without altering the original.
            using var copy = new ModuleMatrix(qrCode.ModuleMatrix.Count - 8);

#if HAS_SPAN
            Debug.Assert(size <= 177, "Standard QR codes have at most 177 columns.");
            Span<int> columnState = ((Span<int>)stackalloc int[177]).Slice(0, size);
#else
            var columnState = new int[size];
#endif

            var formatStr = new BitArray(15);
            for (int maskPattern = 0; maskPattern < 8; maskPattern++)
            {
                // Reset the temporary QR code to the current state of the actual QR code.
                copy.CopyFrom(qrCode);

                // Place format information using the current mask pattern.
                GetFormatString(formatStr, version, eccLevel, maskPattern);
                PlaceFormat(copy, version, formatStr);

                // Place version information if applicable.
                if (versionString != null) // aka if (version >= 7)
                {
                    PlaceVersion(copy, versionString);
                }

                // Apply the mask pattern and calculate the score.
                MaskPattern pattern = MaskPattern.Patterns[maskPattern];
                pattern.Apply(copy, blockedModules);

                int score = copy.Score(columnState);

                // Select the pattern with the lowest score, indicating better QR code readability.
                if (patternScore > score)
                {
                    selectedPattern = maskPattern;
                    patternScore = score;
                }
            }

            return selectedPattern;
        }

        /// <summary>
        /// Applies the most effective mask pattern to the QR code based on minimizing the penalty score,
        /// which evaluates how well the pattern will work for QR scanners.
        /// </summary>
        /// <param name="qrCode">The QR code data structure where the mask will be applied.</param>
        /// <param name="version">The version of the QR code, which determines the size and complexity.</param>
        /// <param name="blockedModules">List of rectangles representing areas that must not be overwritten.</param>
        /// <param name="eccLevel">The error correction level of the QR code, which affects format string values.</param>
        /// <returns>The index of the selected mask pattern.</returns>
        public static int MaskCode(QRCodeData qrCode, int version, ModuleMatrix blockedModules, ECCLevel eccLevel)
        {
            int selectedPattern = version < 0 ? SelectMicroMask(qrCode) : SelectMask(qrCode, version, blockedModules, eccLevel);
            int size = blockedModules.Size;

            // Apply the best mask pattern to the actual QR code.
            Func<int, int, bool> selectedPatternFunc = MaskPattern.Patterns[selectedPattern].Generator;
            for (int x = 0; x < size; x++)
            {
                for (int y = 0; y < x; y++)
                {
                    Debug.Assert(blockedModules[y, x] == blockedModules[x, y]);
                    if (!blockedModules[x, y])
                    {
                        qrCode.ModuleMatrix[y + 4][x + 4] ^= selectedPatternFunc(x, y);
                        qrCode.ModuleMatrix[x + 4][y + 4] ^= selectedPatternFunc(y, x);
                    }
                }

                if (!blockedModules[x, x])
                {
                    qrCode.ModuleMatrix[x + 4][x + 4] ^= selectedPatternFunc(x, x);
                }
            }

            return selectedPattern;
        }

        private static readonly int[] _microMasks = [1, 4, 6, 7];

        private static int SelectMicroMask(QRCodeData qrCode)
        {
            // Only the bottom row and right column count. Outside the timing patterns at
            // coordinate zero, every module on these two edges is eligible for masking.
            int edge = qrCode.ModuleMatrix.Count - 8 - 1;
            BitArray bottomRow = qrCode.ModuleMatrix[edge + 4];
            int bestMask = 0;
            int bestScore = -1;
            foreach (int mask in _microMasks)
            {
                var pattern = MaskPattern.Patterns[mask].Generator;
                int bottom = 0;
                int right = 0;
                for (int i = 1; i <= edge; i++)
                {
                    if (bottomRow[i + 4] ^ pattern(i, edge))
                        bottom++;
                    if (qrCode.ModuleMatrix[i + 4][edge + 4] ^ pattern(edge, i))
                        right++;
                }
                int score = Math.Min(bottom, right) * 16 + Math.Max(bottom, right);
                if (score > bestScore)
                {
                    bestMask = mask;
                    bestScore = score;
                }
            }
            return bestMask;
        }

        /// <summary>
        /// Places data bits into the QR code's module matrix following a specific pattern that navigates around blocked modules.
        /// </summary>
        /// <param name="qrCode">The QR code data structure where the data bits are to be placed.</param>
        /// <param name="data">The data bits to be placed within the QR code matrix.</param>
        /// <param name="blockedModules">A list of rectangles representing areas within the QR code matrix that should not be modified because they contain other necessary information like format and version info.</param>
        public static void PlaceDataWords(QRCodeData qrCode, BitArray data, ModuleMatrix blockedModules)
        {
            int size = qrCode.ModuleMatrix.Count - 8; // Get the size of the QR code matrix.
            bool up = true; // A boolean flag used to alternate the direction of filling data: up or down.
            int index = 0; // Index to track the current bit position in the data BitArray.
            int count = data.Length; // Total number of data bits to place.

            // Loop from the rightmost column to the leftmost column, skipping one column each time.
            for (int x = size - 1; x >= 0; x -= 2)
            {
                // Skip the timing pattern column at position 6 (for normal QR codes only, not Micro QR codes).
                if (qrCode.Version > 0 && x == 6)
                    x = 5;

                // Loop through each row in the current column set.
                for (int yMod = 1; yMod <= size; yMod++)
                {
                    // Determine the actual y position based on the current fill direction.
                    int y = up ? size - yMod : yMod - 1;

                    // Place data if within data length and current position is not blocked.
                    if (index < count && !blockedModules[x, y])
                        qrCode.ModuleMatrix[y + 4][x + 4] = data[index++];
                    if (index < count && x > 0 && !blockedModules[x - 1, y])
                        qrCode.ModuleMatrix[y + 4][x - 1 + 4] = data[index++];
                }

                // Switch the fill direction after completing each column set.
                up = !up;
            }
        }

        /// <summary>
        /// Reserves separator areas around the positioning patterns of a QR code to ensure that these crucial areas remain unmodified during data placement.
        /// </summary>
        /// <param name="version">The version of the QR code, which determines the number of finder patterns.</param>
        /// <param name="size">The size of the QR code matrix.</param>
        /// <param name="blockedModules">A list of rectangles representing areas that must not be overwritten.</param>
        public static void ReserveSeparatorAreas(int version, int size, ModuleMatrix blockedModules)
        {
            // Block areas around the top-left finder pattern
            blockedModules.SetModules(new Rectangle(7, 0, 1, 8));        // Vertical block near the top left finder pattern
            blockedModules.SetModules(new Rectangle(0, 7, 7, 1));        // Horizontal block near the top left finder pattern

            if (version > 0) // Non-micro QR codes have 3 finder patterns
            {
                // Block areas around the bottom-left finder pattern
                blockedModules.SetModules(new Rectangle(0, size - 8, 8, 1)); // Horizontal block near the bottom left finder pattern
                blockedModules.SetModules(new Rectangle(7, size - 7, 1, 7)); // Vertical block near the bottom left finder pattern
                // Block areas around the top-right finder pattern
                blockedModules.SetModules(new Rectangle(size - 8, 0, 1, 8)); // Vertical block near the top right finder pattern
                blockedModules.SetModules(new Rectangle(size - 7, 7, 7, 1)); // Horizontal block near the top right finder pattern
            }
        }

        /// <summary>
        /// Reserves areas for version information on QR codes that are version 7 or higher. Also reserves space for format information.
        /// </summary>
        /// <param name="size">The size of the QR code matrix.</param>
        /// <param name="version">The version number of the QR code, which determines the placement of version information.</param>
        /// <param name="blockedModules">A list of rectangles representing areas that must not be overwritten.</param>
        public static void ReserveVersionAreas(int size, int version, ModuleMatrix blockedModules)
        {
            if (version < 0) // Micro QR codes
            {
                blockedModules.SetModules(new Rectangle(0, 8, 9, 1));
                blockedModules.SetModules(new Rectangle(8, 0, 1, 8));
                return;
            }

            // Reserve areas near the timing patterns for version and format information.
            blockedModules.SetModules(new Rectangle(8, 0, 1, 6));        // Near the top timing pattern
            blockedModules.SetModules(new Rectangle(8, 7, 1, 1));        // Small square near the top left finder pattern
            blockedModules.SetModules(new Rectangle(0, 8, 6, 1));        // Near the left timing pattern
            blockedModules.SetModules(new Rectangle(7, 8, 2, 1));        // Extension of the above block
            blockedModules.SetModules(new Rectangle(size - 8, 8, 8, 1)); // Near the right timing pattern
            blockedModules.SetModules(new Rectangle(8, size - 7, 1, 7)); // Near the bottom timing pattern

            // If the version is 7 or higher, additional blocks for version information are added.
            if (version >= 7)
            {
                blockedModules.SetModules(new Rectangle(size - 11, 0, 3, 6)); // Top right version information block
                blockedModules.SetModules(new Rectangle(0, size - 11, 6, 3)); // Bottom left version information block
            }
        }

        /// <summary>
        /// Places a dark module on the QR code matrix as per QR code specification, which requires a dark module at a specific position for all QR codes.
        /// </summary>
        /// <param name="qrCode">The QR code data structure where the dark module is to be placed.</param>
        /// <param name="version">The version number of the QR code, which determines the specific location of the dark module.</param>
        /// <param name="blockedModules">A list of rectangles representing areas that must not be overwritten, updated to include the dark module.</param>
        public static void PlaceDarkModule(QRCodeData qrCode, int version, ModuleMatrix blockedModules)
        {
            // Micro QR codes do not have a dark module
            if (version < 0)
                return;
            // Place the dark module, which is always required to be black.
            qrCode.ModuleMatrix[4 * version + 9 + 4][8 + 4] = true;
            // Block the dark module area to prevent overwriting during further QR code generation steps.
            blockedModules[4 * version + 9, 8] = true;
        }

        /// <summary>
        /// Places finder patterns on the QR code. Finder patterns are critical for QR code scanners to correctly orient and recognize the QR code.
        /// </summary>
        /// <param name="qrCode">The QR code data structure where the finder patterns will be placed.</param>
        /// <param name="blockedModules">A list of rectangles representing areas that must not be overwritten. This is updated with the areas occupied by the finder patterns.</param>
        public static void PlaceFinderPatterns(QRCodeData qrCode, ModuleMatrix blockedModules)
        {
            int size = qrCode.ModuleMatrix.Count - 8;

            // Loop to place three finder patterns in the top-left, top-right, and bottom-left corners of the QR code.
            int count = qrCode.Version < 0 ? 1 : 3; // Micro QR codes have only one finder pattern.
            for (int i = 0; i < count; i++)
            {
                // Calculate the x and y starting positions for each finder pattern based on the index.
                int locationX = i == 1 ? size - 7 : 0; // Place at top-right if i is 1, otherwise at left side (top or bottom).
                int locationY = i == 2 ? size - 7 : 0; // Place at bottom-left if i is 2, otherwise at top (left or right).

                // Nested loops to draw the 7x7 finder pattern at the calculated location.
                for (int x = 0; x < 7; x++)
                {
                    for (int y = 0; y < 7; y++)
                    {
                        // Condition to form the characteristic 5x5 black/white border of the finder pattern.
                        // The center 3x3 area is filled, bordered by a line of white modules, enclosed by a 7x7 black border.
                        if (!(((x == 1 || x == 5) && y > 0 && y < 6) || (x > 0 && x < 6 && (y == 1 || y == 5))))
                        {
                            qrCode.ModuleMatrix[y + locationY + 4][x + locationX + 4] = true;
                        }
                    }
                }

                // Add the area covered by the current finder pattern to the list of blocked modules, preventing any data from being placed there.
                blockedModules.SetModules(new Rectangle(locationX, locationY, 7, 7));
            }
        }

        /// <summary>
        /// Places alignment patterns on the QR code matrix. Alignment patterns help ensure the scanner can correctly interpret the QR code at various scales and orientations.
        /// </summary>
        /// <param name="qrCode">The QR code data structure where the alignment patterns will be placed.</param>
        /// <param name="alignmentPatternLocations">A list of points representing the centers of where alignment patterns should be placed.</param>
        /// <param name="blockedModules">A list of rectangles representing areas that must not be overwritten. Updated with the areas occupied by alignment patterns.</param>
        public static void PlaceAlignmentPatterns(QRCodeData qrCode, Point[] alignmentPatternLocations, ModuleMatrix blockedModules)
        {
            // Iterate through each specified location for alignment patterns.
            foreach (Point loc in alignmentPatternLocations)
            {
                // Define a 5x5 rectangle for the alignment pattern based on the center point provided.
                var alignmentPatternRect = new Rectangle(loc.X, loc.Y, 5, 5);

                // Check if the proposed alignment pattern rectangle intersects with any already blocked rectangles.
                if (blockedModules.HasModulesSet(alignmentPatternRect))
                {
                    // Skip the current location if it is blocked to prevent overwriting crucial information.
                    continue;
                }

                // Add the alignment pattern's area to the list of blocked modules to prevent future overwrites.
                blockedModules.SetModules(alignmentPatternRect);

                // Place the alignment pattern by setting modules within the 5x5 area.
                // The pattern consists of a 3x3 center block with a single module border.
                // Create the pattern: a 3x3 block surrounded by a border, with the very center module set.
                for (int y = 0; y < 5; y++)
                {
                    BitArray moduleRow = qrCode.ModuleMatrix[loc.Y + 4 + y];

                    switch (y)
                    {
                        case 0 or 4:
                            moduleRow[loc.X + 4 + 0] = true;
                            moduleRow[loc.X + 4 + 1] = true;
                            moduleRow[loc.X + 4 + 2] = true;
                            moduleRow[loc.X + 4 + 3] = true;
                            moduleRow[loc.X + 4 + 4] = true;
                            break;
                        case 1 or 3:
                            moduleRow[loc.X + 4 + 0] = true;
                            moduleRow[loc.X + 4 + 4] = true;
                            break;
                        case 2:
                            moduleRow[loc.X + 4 + 0] = true;
                            moduleRow[loc.X + 4 + 2] = true;
                            moduleRow[loc.X + 4 + 4] = true;
                            break;
                    }
                }
            }
        }

        /// <summary>
        /// Places timing patterns in the QR code. Timing patterns are alternating dark and light modules that help scanners determine the coordinates of modules within the QR code.
        /// </summary>
        /// <param name="qrCode">The QR code data structure where the timing patterns will be placed.</param>
        /// <param name="blockedModules">A list of rectangles representing areas that must not be overwritten. Updated with the areas occupied by timing patterns.</param>
        public static void PlaceTimingPatterns(QRCodeData qrCode, ModuleMatrix blockedModules)
        {
            // Get the size of the QR code matrix excluding padding.
            int size = qrCode.ModuleMatrix.Count - 8;

            if (qrCode.Version > 0)
            {
                // Place timing patterns starting from the 8th module to the size - 8 to avoid overlapping with finder patterns.
                for (int i = 8; i < size - 8; i++)
                {
                    if (i % 2 == 0) // Place a dark module every other module to create the alternating pattern.
                    {
                        qrCode.ModuleMatrix[6 + 4][i + 4] = true; // Horizontal timing pattern
                        qrCode.ModuleMatrix[i + 4][6 + 4] = true; // Vertical timing pattern
                    }
                }

                // Add the areas occupied by the timing patterns to the list of blocked modules.
                blockedModules.SetModules(new Rectangle(6, 8, 1, size - 16)); // Horizontal timing pattern area
                blockedModules.SetModules(new Rectangle(8, 6, size - 16, 1)); // Vertical timing pattern area
            }
            else // Micro QR codes
            {
                // Place timing patterns starting from the 8th module to avoid overlapping with finder patterns.
                for (int i = 8; i < size; i++)
                {
                    if (i % 2 == 0) // Place a dark module every other module to create the alternating pattern.
                    {
                        qrCode.ModuleMatrix[4][i + 4] = true; // Horizontal timing pattern
                        qrCode.ModuleMatrix[i + 4][4] = true; // Vertical timing pattern
                    }
                }

                // Add the areas occupied by the timing patterns to the list of blocked modules.
                blockedModules.SetModules(new Rectangle(0, 8, 1, size - 8)); // Horizontal timing pattern area
                blockedModules.SetModules(new Rectangle(8, 0, size - 8, 1)); // Vertical timing pattern area
            }
        }
    }
}
