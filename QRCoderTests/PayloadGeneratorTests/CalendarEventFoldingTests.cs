namespace QRCoderTests.PayloadGeneratorTests;

public class CalendarEventFoldingTests
{
    [Fact]
    public void complete_calendar_folds_long_lines_between_unicode_characters()
    {
        string prefix = new string('a', 66);
        string middle = "é" + new string('b', 71);
        string summary = prefix + middle + "😀";
        var start = new DateTime(2026, 3, 2, 10, 0, 0, DateTimeKind.Utc);
        var generator = new PayloadGenerator.CalendarEvent(summary, null, null, start, start.AddHours(1), false,
            PayloadGenerator.CalendarEvent.EventEncoding.iCalComplete);

        string payload = generator.ToString();
        payload.ShouldContain($"SUMMARY:{prefix}\r\n {middle}\r\n 😀");
        Regex.Split(payload, @"\r?\n").ShouldAllBe(line => Encoding.UTF8.GetByteCount(line) <= 75);
        payload.Replace("\r\n ", string.Empty).ShouldMatch($@"SUMMARY:{summary}\r?\n");
    }

    [Fact]
    public void universal_calendar_does_not_fold_long_content_lines()
    {
        string summary = new string('a', 80);
        var start = new DateTime(2026, 3, 2, 10, 0, 0, DateTimeKind.Utc);
        var generator = new PayloadGenerator.CalendarEvent(summary, null, null, start, start.AddHours(1), false);

        generator.ToString().ShouldContain($"SUMMARY:{summary}{Environment.NewLine}");
    }

    [Fact]
    public void complete_calendar_does_not_fold_a_75_octet_line()
    {
        string summary = new string('a', 65) + "é";
        var start = new DateTime(2026, 3, 2, 10, 0, 0, DateTimeKind.Utc);
        var generator = new PayloadGenerator.CalendarEvent(summary, null, null, start, start.AddHours(1), false,
            PayloadGenerator.CalendarEvent.EventEncoding.iCalComplete);

        generator.ToString().ShouldMatch($@"SUMMARY:{summary}\r?\n");
    }
}
