namespace QRCoderTests;

public class ModuleMatrixScoreTests
{
    private const int MATRIX_SIZE = 57;

    [Theory]
    [InlineData(4, 0, 0)]
    [InlineData(5, 0, 3)]
    [InlineData(6, 0, 4)]
    [InlineData(4, 1, 0)]
    [InlineData(5, 1, 3)]
    [InlineData(6, 1, 4)]
    [InlineData(6, 33, 4)]
    [InlineData(40, 0, 38)]
    public void ScoresMonochromeRuns(int runLength, int offset, int expectedScore)
    {
        AssertLineScore(new string('0', runLength), offset, expectedScore);
        AssertLineScore(new string('1', runLength), offset, expectedScore);
    }

    [Theory]
    [InlineData("1011101", 0, 0)]
    [InlineData("1011101", MATRIX_SIZE - 7, 0)]
    [InlineData("00001011101", 0, 40)]
    [InlineData("10111010000", 0, 40)]
    [InlineData("000010111010000", 0, 80)]
    [InlineData("000010111010000", 33, 80)]
    public void ScoresFinderLikePatterns(string pattern, int offset, int expectedScore)
    {
        AssertLineScore(pattern, offset, expectedScore);
    }

    private static void AssertLineScore(string pattern, int offset, int expectedScore)
    {
        bool[] line = new bool[MATRIX_SIZE];
        for (int i = 0; i < pattern.Length; i++)
            line[offset + i] = pattern[i] == '1';

        // Alternate around the pattern to keep adjoining modules from extending a run.
        for (int i = offset - 1; i >= 0; i--)
            line[i] = !line[i + 1];
        for (int i = offset + pattern.Length; i < line.Length; i++)
            line[i] = !line[i - 1];

        // In a checkerboard with one patterned line, only that line can incur a penalty.
        using var horizontal = new QRCodeGenerator.ModuleMatrix(MATRIX_SIZE);
        using var vertical = new QRCodeGenerator.ModuleMatrix(MATRIX_SIZE);
        for (int y = 0; y < MATRIX_SIZE; y++)
        {
            for (int x = 0; x < MATRIX_SIZE; x++)
            {
                bool module = y == 0 ? line[x] : ((x + y) & 1) != 0;
                horizontal[y, x] = module;
                vertical[x, y] = module;
            }
        }

        int[] columnState = new int[MATRIX_SIZE];
        horizontal.Score(columnState).ShouldBe(expectedScore, $"Horizontal pattern {pattern} at offset {offset}");
        vertical.Score(columnState).ShouldBe(expectedScore, $"Vertical pattern {pattern} at offset {offset}");
    }
}
