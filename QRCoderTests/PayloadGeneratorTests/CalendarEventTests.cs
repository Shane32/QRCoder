namespace QRCoderTests.PayloadGeneratorTests;

public class CalendarEventTests
{
    [Fact]
    public void calendarevent_should_build_universal()
    {
        string subject = "Release party";
        string description = "A small party for the new QRCoder. Bring some beer!";
        string location = "Programmer's paradise, Beachtown, Paradise";
        bool alldayEvent = false;
        var begin = new DateTime(2016, 01, 03, 12, 00, 00);
        var end = new DateTime(2016, 01, 03, 14, 30, 00);
        PayloadGenerator.CalendarEvent.EventEncoding encoding = PayloadGenerator.CalendarEvent.EventEncoding.Universal;

        var generator = new PayloadGenerator.CalendarEvent(subject, description, location, begin, end, alldayEvent, encoding);

        generator.ToString().ShouldBe($"BEGIN:VEVENT{Environment.NewLine}SUMMARY:Release party{Environment.NewLine}DESCRIPTION:A small party for the new QRCoder. Bring some beer!{Environment.NewLine}LOCATION:Programmer's paradise\\, Beachtown\\, Paradise{Environment.NewLine}DTSTART:20160103T120000{Environment.NewLine}DTEND:20160103T143000{Environment.NewLine}END:VEVENT");
    }


    [Fact]
    public void calendarevent_should_build_ical()
    {
        string subject = "Release party";
        string description = "A small party for the new QRCoder. Bring some beer!";
        string location = "Programmer's paradise, Beachtown, Paradise";
        bool alldayEvent = false;
        var begin = new DateTime(2016, 01, 03, 12, 00, 00);
        var end = new DateTime(2016, 01, 03, 14, 30, 0);
        PayloadGenerator.CalendarEvent.EventEncoding encoding = PayloadGenerator.CalendarEvent.EventEncoding.iCalComplete;

        var generator = new PayloadGenerator.CalendarEvent(subject, description, location, begin, end, alldayEvent, encoding);

        string payload = generator.ToString();
        payload.ShouldStartWith($"BEGIN:VCALENDAR{Environment.NewLine}VERSION:2.0{Environment.NewLine}PRODID:-//QRCoder//QRCoder//EN{Environment.NewLine}BEGIN:VEVENT{Environment.NewLine}");
        payload.ShouldMatch(@"UID:[0-9a-f-]{36}(?:\r?\n)DTSTAMP:[0-9]{8}T[0-9]{6}Z(?:\r?\n)");
        payload.ShouldEndWith($"SUMMARY:Release party{Environment.NewLine}DESCRIPTION:A small party for the new QRCoder. Bring some beer!{Environment.NewLine}LOCATION:Programmer's paradise\\, Beachtown\\, Paradise{Environment.NewLine}DTSTART:20160103T120000{Environment.NewLine}DTEND:20160103T143000{Environment.NewLine}END:VEVENT{Environment.NewLine}END:VCALENDAR");
        generator.ToString().ShouldBe(payload);
    }


    [Fact]
    public void calendarevent_should_build_with_utc_datetime()
    {
        string subject = "Release party";
        string description = "A small party for the new QRCoder. Bring some beer!";
        string location = "Programmer's paradise, Beachtown, Paradise";
        bool alldayEvent = false;
        var begin = new DateTime(2016, 01, 03, 12, 00, 00, DateTimeKind.Utc);
        var end = new DateTime(2016, 01, 03, 14, 30, 00, DateTimeKind.Utc);
        PayloadGenerator.CalendarEvent.EventEncoding encoding = PayloadGenerator.CalendarEvent.EventEncoding.Universal;

        var generator = new PayloadGenerator.CalendarEvent(subject, description, location, begin, end, alldayEvent, encoding);

        generator.ToString().ShouldBe($"BEGIN:VEVENT{Environment.NewLine}SUMMARY:Release party{Environment.NewLine}DESCRIPTION:A small party for the new QRCoder. Bring some beer!{Environment.NewLine}LOCATION:Programmer's paradise\\, Beachtown\\, Paradise{Environment.NewLine}DTSTART:20160103T120000Z{Environment.NewLine}DTEND:20160103T143000Z{Environment.NewLine}END:VEVENT");
    }


    [Fact]
    public void calendarevent_should_build_with_utc_offset()
    {
        string subject = "Release party";
        string description = "A small party for the new QRCoder. Bring some beer!";
        string location = "Programmer's paradise, Beachtown, Paradise";
        bool alldayEvent = false;
        var begin = new DateTimeOffset(2016, 01, 03, 12, 00, 00, new TimeSpan(3, 0, 0));
        var end = new DateTimeOffset(2016, 01, 03, 14, 30, 00, new TimeSpan(3, 0, 0));
        PayloadGenerator.CalendarEvent.EventEncoding encoding = PayloadGenerator.CalendarEvent.EventEncoding.Universal;

        var generator = new PayloadGenerator.CalendarEvent(subject, description, location, begin, end, alldayEvent, encoding);

        generator.ToString().ShouldBe($"BEGIN:VEVENT{Environment.NewLine}SUMMARY:Release party{Environment.NewLine}DESCRIPTION:A small party for the new QRCoder. Bring some beer!{Environment.NewLine}LOCATION:Programmer's paradise\\, Beachtown\\, Paradise{Environment.NewLine}DTSTART:20160103T090000Z{Environment.NewLine}DTEND:20160103T113000Z{Environment.NewLine}END:VEVENT");
    }


    [Fact]
    public void calendarevent_should_build_allday()
    {
        string subject = "Release party";
        string description = "A small party for the new QRCoder. Bring some beer!";
        string location = "Programmer's paradise, Beachtown, Paradise";
        bool alldayEvent = true;
        var begin = new DateTime(2016, 01, 03);
        var end = new DateTime(2016, 01, 03);
        PayloadGenerator.CalendarEvent.EventEncoding encoding = PayloadGenerator.CalendarEvent.EventEncoding.Universal;

        var generator = new PayloadGenerator.CalendarEvent(subject, description, location, begin, end, alldayEvent, encoding);

        generator.ToString().ShouldBe($"BEGIN:VEVENT{Environment.NewLine}SUMMARY:Release party{Environment.NewLine}DESCRIPTION:A small party for the new QRCoder. Bring some beer!{Environment.NewLine}LOCATION:Programmer's paradise\\, Beachtown\\, Paradise{Environment.NewLine}DTSTART;VALUE=DATE:20160103{Environment.NewLine}END:VEVENT");
    }

    [Theory]
    [InlineData(3.5, 0)] // midnight is still the previous day in UTC
    [InlineData(-5, 20)] // the evening is already the next day in UTC
    [InlineData(0, 0)]
    public void calendarevent_should_keep_dates_of_allday_event_with_utc_offset(double offsetHours, int hour)
    {
        var offset = TimeSpan.FromHours(offsetHours);
        var begin = new DateTimeOffset(2016, 01, 03, hour, 00, 00, offset);
        var end = new DateTimeOffset(2016, 01, 04, hour, 00, 00, offset);

        var generator = new PayloadGenerator.CalendarEvent("Release party", null, null, begin, end, true);

        generator.ToString().ShouldBe($"BEGIN:VEVENT{Environment.NewLine}SUMMARY:Release party{Environment.NewLine}DTSTART;VALUE=DATE:20160103{Environment.NewLine}DTEND;VALUE=DATE:20160104{Environment.NewLine}END:VEVENT");
    }


    [Fact]
    public void calendarevent_should_care_empty_fields()
    {
        string subject = "Release party";
        string description = "";
        string location = string.Empty;
        bool alldayEvent = false;
        var begin = new DateTime(2016, 01, 03, 12, 00, 00);
        var end = new DateTime(2016, 01, 03, 14, 30, 0);
        PayloadGenerator.CalendarEvent.EventEncoding encoding = PayloadGenerator.CalendarEvent.EventEncoding.Universal;

        var generator = new PayloadGenerator.CalendarEvent(subject, description, location, begin, end, alldayEvent, encoding);

        generator.ToString().ShouldBe($"BEGIN:VEVENT{Environment.NewLine}SUMMARY:Release party{Environment.NewLine}DTSTART:20160103T120000{Environment.NewLine}DTEND:20160103T143000{Environment.NewLine}END:VEVENT");
    }


    [Fact]
    public void calendarevent_should_add_unused_params()
    {
        string subject = "Release party";
        string description = "A small party for the new QRCoder. Bring some beer!";
        string location = "Programmer's paradise, Beachtown, Paradise";
        bool alldayEvent = false;
        var begin = new DateTime(2016, 01, 03, 12, 00, 00);
        var end = new DateTime(2016, 01, 03, 14, 30, 0);

        var generator = new PayloadGenerator.CalendarEvent(subject, description, location, begin, end, alldayEvent);

        generator.ToString().ShouldBe($"BEGIN:VEVENT{Environment.NewLine}SUMMARY:Release party{Environment.NewLine}DESCRIPTION:A small party for the new QRCoder. Bring some beer!{Environment.NewLine}LOCATION:Programmer's paradise\\, Beachtown\\, Paradise{Environment.NewLine}DTSTART:20160103T120000{Environment.NewLine}DTEND:20160103T143000{Environment.NewLine}END:VEVENT");
    }

    [Fact]
    public void calendarevent_should_escape_text_values()
    {
        string subject = "Release party; v2.0";
        string description = "Line one\r\nLine two, with a \\ backslash";
        string location = "Room 1; Building A, Beachtown";
        var begin = new DateTime(2016, 01, 03, 12, 00, 00);
        var end = new DateTime(2016, 01, 03, 14, 30, 00);

        var generator = new PayloadGenerator.CalendarEvent(subject, description, location, begin, end, false);

        generator.ToString().ShouldBe($"BEGIN:VEVENT{Environment.NewLine}SUMMARY:Release party\\; v2.0{Environment.NewLine}DESCRIPTION:Line one\\nLine two\\, with a \\\\ backslash{Environment.NewLine}LOCATION:Room 1\\; Building A\\, Beachtown{Environment.NewLine}DTSTART:20160103T120000{Environment.NewLine}DTEND:20160103T143000{Environment.NewLine}END:VEVENT");
    }

    [Fact]
    public void calendarevent_should_serialize_null_subject_as_empty_summary()
    {
        var begin = new DateTime(2016, 01, 03, 12, 00, 00);
        var end = new DateTime(2016, 01, 03, 14, 30, 00);

        var generator = new PayloadGenerator.CalendarEvent(null!, null, null, begin, end, false);

        generator.ToString().ShouldBe($"BEGIN:VEVENT{Environment.NewLine}SUMMARY:{Environment.NewLine}DTSTART:20160103T120000{Environment.NewLine}DTEND:20160103T143000{Environment.NewLine}END:VEVENT");
    }

    [Fact]
    public void complete_all_day_calendar_events_declare_date_values()
    {
        var start = new DateTime(2026, 3, 2);
        var generator = new PayloadGenerator.CalendarEvent("All day", null, null, start, start.AddDays(1), true,
            PayloadGenerator.CalendarEvent.EventEncoding.iCalComplete);

        string payload = generator.ToString();
        payload.ShouldContain("DTSTART;VALUE=DATE:20260302");
        payload.ShouldContain("DTEND;VALUE=DATE:20260303");
    }

    [Fact]
    public void complete_calendar_events_have_distinct_identifiers()
    {
        var start = new DateTime(2026, 3, 2, 10, 0, 0, DateTimeKind.Utc);
        DateTime end = start.AddHours(1);
        const PayloadGenerator.CalendarEvent.EventEncoding encoding = PayloadGenerator.CalendarEvent.EventEncoding.iCalComplete;
        var first = new PayloadGenerator.CalendarEvent("Meeting", null, null, start, end, false, encoding);
        var second = new PayloadGenerator.CalendarEvent("Meeting", null, null, start, end, false, encoding);

        Regex.Match(first.ToString(), @"UID:[^\r\n]+").Value.ShouldNotBe(Regex.Match(second.ToString(), @"UID:[^\r\n]+").Value);
    }

    [Fact]
    public void complete_calendar_qr_payload_uses_utf8()
    {
        var start = new DateTime(2026, 3, 2);
        var generator = new PayloadGenerator.CalendarEvent("Café", null, null, start, start.AddDays(1), true,
            PayloadGenerator.CalendarEvent.EventEncoding.iCalComplete);

        using QRCodeData qr = QRCodeGenerator.GenerateQrCode(generator);
        ZXing.Common.DecoderResult decoded = new ZXing.QrCode.Internal.Decoder().decode(HelperFunctions.GetQrSymbol(qr), null);

        decoded.Text.ShouldBe(generator.ToString());
        decoded.ByteSegments.ShouldHaveSingleItem().ShouldBe(Encoding.UTF8.GetBytes(generator.ToString()));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void calendar_events_reject_an_end_before_the_start(bool allDay)
    {
        var start = new DateTime(2026, 3, 2);
        ArgumentException error = Should.Throw<ArgumentException>(() =>
            new PayloadGenerator.CalendarEvent("Meeting", null, null, start, start.AddDays(-1), allDay));
        error.ParamName.ShouldBe("end");
    }

    [Fact]
    public void calendar_events_omit_an_end_at_the_same_serialized_time()
    {
        var start = new DateTime(2026, 3, 2, 10, 0, 0, DateTimeKind.Utc);
        var generator = new PayloadGenerator.CalendarEvent("Reminder", null, null, start, start.AddMilliseconds(100), false);
        generator.ToString().ShouldNotContain("DTEND");
    }
}
