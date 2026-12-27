namespace QRCoder;

public static partial class PayloadGenerator
{
    /// <summary>
    /// Generates a calendar entry/event payload.
    /// </summary>
    public class CalendarEvent : Payload
    {
        private readonly string _subject, _start, _end;
        private readonly string? _description, _location;
        private readonly EventEncoding _encoding;
        private readonly bool _allDayEvent;
        private readonly string? _uid, _dtStamp;

        /// <summary>
        /// Gets the ECI mode. Complete iCalendar streams use UTF-8.
        /// </summary>
        public override QRCodeGenerator.EciMode EciMode
            => _encoding == EventEncoding.iCalComplete ? QRCodeGenerator.EciMode.Utf8 : base.EciMode;

        /// <summary>
        /// Initializes a new instance of the <see cref="CalendarEvent"/> class.
        /// </summary>
        /// <param name="subject">Subject/title of the calendar event.</param>
        /// <param name="description">Description of the event.</param>
        /// <param name="location">Location (latitude:longitude or address) of the event.</param>
        /// <param name="start">Start time (including UTC offset) of the event. For a full day event, its date is used as given, without converting it to UTC.</param>
        /// <param name="end">End time (including UTC offset) of the event. For a full day event, its date is used as given, without converting it to UTC.</param>
        /// <param name="allDayEvent">Indicates if it is a full day event.</param>
        /// <param name="encoding">Type of encoding (universal or iCal).</param>
        public CalendarEvent(string subject, string? description, string? location, DateTimeOffset start, DateTimeOffset end, bool allDayEvent, EventEncoding encoding = EventEncoding.Universal) : this(subject, description, location, allDayEvent ? start.DateTime : start.UtcDateTime, allDayEvent ? end.DateTime : end.UtcDateTime, allDayEvent, encoding)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CalendarEvent"/> class.
        /// </summary>
        /// <param name="subject">Subject/title of the calendar event.</param>
        /// <param name="description">Description of the event.</param>
        /// <param name="location">Location (latitude:longitude or address) of the event.</param>
        /// <param name="start">Start time of the event.</param>
        /// <param name="end">End time of the event.</param>
        /// <param name="allDayEvent">Indicates if it is a full day event.</param>
        /// <param name="encoding">Type of encoding (universal or iCal).</param>
        public CalendarEvent(string subject, string? description, string? location, DateTime start, DateTime end, bool allDayEvent, EventEncoding encoding = EventEncoding.Universal)
        {
            _subject = EscapeText(subject ?? string.Empty);
            _description = description == null ? null : EscapeText(description);
            _location = location == null ? null : EscapeText(location);
            _encoding = encoding;
            _allDayEvent = allDayEvent;
            if (encoding == EventEncoding.iCalComplete)
            {
                _uid = Guid.NewGuid().ToString();
                _dtStamp = DateTime.UtcNow.ToString("yyyyMMddTHHmmssZ", CultureInfo.InvariantCulture);
            }
            string dtFormatStart = "yyyyMMdd", dtFormatEnd = "yyyyMMdd";
            if (!allDayEvent)
            {
                if ((start.Kind == DateTimeKind.Utc) != (end.Kind == DateTimeKind.Utc))
                    throw new ArgumentException("The event start and end must both use UTC or both use floating time.", nameof(end));

                dtFormatStart = dtFormatEnd = "yyyyMMddTHHmmss";
                if (start.Kind == DateTimeKind.Utc)
                    dtFormatStart = "yyyyMMddTHHmmssZ";
                if (end.Kind == DateTimeKind.Utc)
                    dtFormatEnd = "yyyyMMddTHHmmssZ";
            }
            if ((allDayEvent ? end.Date : end) < (allDayEvent ? start.Date : start))
                throw new ArgumentException("The event end cannot precede the start.", nameof(end));

            _start = start.ToString(dtFormatStart, CultureInfo.InvariantCulture);
            _end = end.ToString(dtFormatEnd, CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// Escapes a TEXT property value as required by RFC 5545, section 3.3.11:
        /// backslash, semicolon and comma are prefixed with a backslash, and line breaks are written as \n.
        /// </summary>
        /// <param name="value">The unescaped value.</param>
        /// <returns>The escaped value.</returns>
        private static string EscapeText(string value)
            => value
                .Replace("\\", "\\\\")
                .Replace(";", "\\;")
                .Replace(",", "\\,")
                .Replace("\r\n", "\\n")
                .Replace("\r", "\\n")
                .Replace("\n", "\\n");

        /// <summary>
        /// Returns a string representation of the calendar event payload.
        /// </summary>
        /// <returns>A string representation of the calendar event in the VEVENT format.</returns>
        public override string ToString()
        {
            string vEvent = "BEGIN:VEVENT\r\n";
            if (_encoding == EventEncoding.iCalComplete)
                vEvent += $"UID:{_uid}\r\nDTSTAMP:{_dtStamp}\r\n";
            vEvent += $"SUMMARY:{_subject}\r\n";
            vEvent += !string.IsNullOrEmpty(_description) ? $"DESCRIPTION:{_description}\r\n" : "";
            vEvent += !string.IsNullOrEmpty(_location) ? $"LOCATION:{_location}\r\n" : "";
            string dateValue = _allDayEvent ? ";VALUE=DATE" : string.Empty;
            vEvent += $"DTSTART{dateValue}:{_start}\r\n";
            if (_end != _start)
                vEvent += $"DTEND{dateValue}:{_end}\r\n";
            vEvent += "END:VEVENT";

            if (_encoding == EventEncoding.iCalComplete)
                vEvent = $"BEGIN:VCALENDAR\r\nVERSION:2.0\r\nPRODID:-//QRCoder//QRCoder//EN\r\n{vEvent}\r\nEND:VCALENDAR\r\n";

            return _encoding == EventEncoding.iCalComplete ? FoldContentLines(vEvent) : vEvent;
        }

        private static string FoldContentLines(string content)
        {
            const int maxLineOctets = 75;
            StringBuilder? folded = null;
            int segmentStart = 0;
            int lineOctets = 0;
            for (int index = 0; index < content.Length;)
            {
                char character = content[index];
                if (character == '\r' || character == '\n')
                {
                    lineOctets = 0;
                    index++;
                    continue;
                }

                bool surrogatePair = index + 1 < content.Length && char.IsSurrogatePair(content, index);
                int octets = surrogatePair ? 4 : character < '\u0080' ? 1 : character < '\u0800' ? 2 : 3;
                if (lineOctets + octets > maxLineOctets)
                {
                    folded ??= new StringBuilder(content.Length);
                    folded.Append(content, segmentStart, index - segmentStart).Append("\r\n ");
                    segmentStart = index;
                    lineOctets = 1; // The continuation space occupies one octet.
                }

                lineOctets += octets;
                index += surrogatePair ? 2 : 1;
            }

            return folded == null ? content : folded.Append(content, segmentStart, content.Length - segmentStart).ToString();
        }

        /// <summary>
        /// Specifies the encoding type for the calendar event.
        /// </summary>
        public enum EventEncoding
        {
            /// <summary>
            /// iCalendar complete encoding.
            /// </summary>
            iCalComplete,

            /// <summary>
            /// Universal encoding.
            /// </summary>
            Universal
        }
    }
}
