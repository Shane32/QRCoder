namespace QRCoder;

public static partial class PayloadGenerator
{
    /// <summary>
    /// Generates a vCard or meCard contact dataset.
    /// </summary>
    public class ContactData : Payload
    {
        private static readonly char[] _lineBreakChars = { '\r', '\n' };
        private readonly string _firstname;
        private readonly string _lastname;
        private readonly string? _nickname;
        private readonly string? _org;
        private readonly string? _orgTitle;
        private readonly string? _phone;
        private readonly string? _mobilePhone;
        private readonly string? _workPhone;
        private readonly string? _email;
        private readonly DateTime? _birthday;
        private readonly string? _website;
        private readonly string? _street;
        private readonly string? _houseNumber;
        private readonly string? _city;
        private readonly string? _zipCode;
        private readonly string? _stateRegion;
        private readonly string? _country;
        private readonly string? _note;
        private readonly ContactOutputType _outputType;
        private readonly AddressOrder _addressOrder;
        private readonly AddressType _addressType;

        /// <summary>
        /// Gets the ECI mode for the contact payload. vCard 3.0 and 4.0 use UTF-8.
        /// </summary>
        public override QRCodeGenerator.EciMode EciMode
            => _outputType is ContactOutputType.VCard3 or ContactOutputType.VCard4
                ? QRCodeGenerator.EciMode.Utf8
                : base.EciMode;

        /// <summary>
        /// Initializes a new instance of the <see cref="ContactData"/> class.
        /// </summary>
        /// <param name="outputType">Payload output type.</param>
        /// <param name="firstname">The first name.</param>
        /// <param name="lastname">The last name.</param>
        /// <param name="nickname">The display name.</param>
        /// <param name="phone">Normal phone number.</param>
        /// <param name="mobilePhone">Mobile phone.</param>
        /// <param name="workPhone">Office phone number.</param>
        /// <param name="email">E-Mail address.</param>
        /// <param name="birthday">Birthday.</param>
        /// <param name="website">Website / Homepage.</param>
        /// <param name="street">Street.</param>
        /// <param name="houseNumber">House number.</param>
        /// <param name="city">City.</param>
        /// <param name="stateRegion">State or Region.</param>
        /// <param name="zipCode">Zip code.</param>
        /// <param name="country">Country.</param>
        /// <param name="addressOrder">The address order format to use.</param>
        /// <param name="note">Memo text / notes.</param>
        /// <param name="org">Organization/Company.</param>
        /// <param name="orgTitle">Organization/company title. MeCard writes this as an extension that some readers ignore.</param>
        /// <exception cref="ArgumentException">A phone number or website contains a line break, or, for MeCard output, a field other than the note or address contains a line break.</exception>
        public ContactData(ContactOutputType outputType, string firstname, string lastname, string? nickname = null, string? phone = null, string? mobilePhone = null, string? workPhone = null, string? email = null, DateTime? birthday = null, string? website = null, string? street = null, string? houseNumber = null, string? city = null, string? zipCode = null, string? country = null, string? note = null, string? stateRegion = null, AddressOrder addressOrder = AddressOrder.Default, string? org = null, string? orgTitle = null)
            : this(outputType, firstname, lastname, nickname, phone, mobilePhone, workPhone, email, birthday, website, street, houseNumber, city, zipCode, country, note, stateRegion, addressOrder, org, orgTitle, AddressType.HomePreferred)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ContactData"/> class with address type support.
        /// </summary>
        /// <param name="outputType">Payload output type.</param>
        /// <param name="firstname">The first name.</param>
        /// <param name="lastname">The last name.</param>
        /// <param name="nickname">The display name.</param>
        /// <param name="phone">Normal phone number.</param>
        /// <param name="mobilePhone">Mobile phone.</param>
        /// <param name="workPhone">Office phone number.</param>
        /// <param name="email">E-Mail address.</param>
        /// <param name="birthday">Birthday.</param>
        /// <param name="website">Website / Homepage.</param>
        /// <param name="street">Street.</param>
        /// <param name="houseNumber">House number.</param>
        /// <param name="city">City.</param>
        /// <param name="stateRegion">State or Region.</param>
        /// <param name="zipCode">Zip code.</param>
        /// <param name="country">Country.</param>
        /// <param name="addressOrder">The address order format to use.</param>
        /// <param name="note">Memo text / notes.</param>
        /// <param name="org">Organization/Company.</param>
        /// <param name="orgTitle">Organization/company title. MeCard writes this as an extension that some readers ignore.</param>
        /// <param name="addressType">The address type (Home, Work, HomePreferred, or WorkPreferred).</param>
        /// <exception cref="ArgumentException">A phone number or website contains a line break, or, for MeCard output, a field other than the note or address contains a line break.</exception>
        public ContactData(ContactOutputType outputType, string firstname, string lastname, string? nickname, string? phone, string? mobilePhone, string? workPhone, string? email, DateTime? birthday, string? website, string? street, string? houseNumber, string? city, string? zipCode, string? country, string? note, string? stateRegion, AddressOrder addressOrder, string? org, string? orgTitle, AddressType addressType)
        {
            void RejectLineBreaks(string? value, string paramName)
            {
                if (value != null && value.IndexOfAny(_lineBreakChars) >= 0)
                {
                    string message = outputType == ContactOutputType.MeCard
                        ? "MeCard only allows line breaks in notes and addresses."
                        : "vCard phone numbers and websites must be on a single line.";
                    throw new ArgumentException(message, paramName);
                }
            }

            if (outputType == ContactOutputType.MeCard)
            {
                if (string.IsNullOrWhiteSpace(firstname) && string.IsNullOrWhiteSpace(lastname))
                    throw new ArgumentException("MeCard requires a first name or a last name.", nameof(firstname));

                RejectLineBreaks(firstname, nameof(firstname));
                RejectLineBreaks(lastname, nameof(lastname));
                RejectLineBreaks(nickname, nameof(nickname));
            }
            RejectLineBreaks(phone, nameof(phone));
            RejectLineBreaks(mobilePhone, nameof(mobilePhone));
            RejectLineBreaks(workPhone, nameof(workPhone));
            if (outputType == ContactOutputType.MeCard)
                RejectLineBreaks(email, nameof(email));
            RejectLineBreaks(website, nameof(website));
            if (outputType == ContactOutputType.MeCard)
            {
                RejectLineBreaks(org, nameof(org));
                RejectLineBreaks(orgTitle, nameof(orgTitle));
            }

            _firstname = firstname;
            _lastname = lastname;
            _nickname = nickname;
            _org = org;
            _orgTitle = orgTitle;
            _phone = phone;
            _mobilePhone = mobilePhone;
            _workPhone = workPhone;
            _email = email;
            _birthday = birthday;
            _website = website;
            _street = street;
            _houseNumber = houseNumber;
            _city = city;
            _stateRegion = stateRegion;
            _zipCode = zipCode;
            _country = country;
            _addressOrder = addressOrder;
            _note = note;
            _outputType = outputType;
            _addressType = addressType;
        }

        /// <summary>
        /// Returns a string representation of the contact data payload.
        /// </summary>
        /// <returns>A string representation of the contact data in the specified format.</returns>
        public override string ToString()
        {
            if (_outputType == ContactOutputType.MeCard)
                return ToMeCardString();

            var payload = new StringBuilder();
            string version = _outputType.ToString().Substring(5);
            if (version.Length > 1)
                version = version.Insert(1, ".");
            else
                version += ".0";

            payload.Append("BEGIN:VCARD\r\n");
            payload.AppendInvariant($"VERSION:{version}\r\n");

            AppendVCardTextProperty(payload, "N", $"{EscapeComponent(_lastname)};{EscapeComponent(_firstname)};;;");
            AppendVCardTextProperty(payload, "FN", $"{(!string.IsNullOrEmpty(_firstname) ? $"{EscapeText(_firstname)} " : "")}{EscapeText(_lastname)}");
            if (!string.IsNullOrEmpty(_org))
                AppendVCardTextProperty(payload, "ORG", EscapeComponent(_org));
            if (!string.IsNullOrEmpty(_orgTitle))
                AppendVCardTextProperty(payload, "TITLE", EscapeText(_orgTitle));
            if (!string.IsNullOrEmpty(_phone))
            {
                payload.Append("TEL;");
                if (_outputType == ContactOutputType.VCard21)
                    payload.AppendInvariant($"HOME;VOICE:{_phone}");
                else if (_outputType == ContactOutputType.VCard3)
                    payload.AppendInvariant($"TYPE=HOME,VOICE:{_phone}");
                else
                    payload.AppendInvariant($"TYPE=home,voice{GetVCard4TelephoneValue(_phone!)}");
                payload.Append("\r\n");
            }

            if (!string.IsNullOrEmpty(_mobilePhone))
            {
                payload.Append("TEL;");
                if (_outputType == ContactOutputType.VCard21)
                    payload.AppendInvariant($"HOME;CELL:{_mobilePhone}");
                else if (_outputType == ContactOutputType.VCard3)
                    payload.AppendInvariant($"TYPE=HOME,CELL:{_mobilePhone}");
                else
                    payload.AppendInvariant($"TYPE=home,cell{GetVCard4TelephoneValue(_mobilePhone!)}");
                payload.Append("\r\n");
            }

            if (!string.IsNullOrEmpty(_workPhone))
            {
                payload.Append("TEL;");
                if (_outputType == ContactOutputType.VCard21)
                    payload.AppendInvariant($"WORK;VOICE:{_workPhone}");
                else if (_outputType == ContactOutputType.VCard3)
                    payload.AppendInvariant($"TYPE=WORK,VOICE:{_workPhone}");
                else
                    payload.AppendInvariant($"TYPE=work,voice{GetVCard4TelephoneValue(_workPhone!)}");
                payload.Append("\r\n");
            }

            // RFC 2426 Section 3.2.1: ADR format is PO Box; Extended Address; Street; Locality (City); Region; Postal Code; Country
            string addressProperty = _outputType switch
            {
                ContactOutputType.VCard21 => $"ADR;{GetAddressTypeString21()}",
                ContactOutputType.VCard3 => $"ADR;TYPE={GetAddressTypeString3()}",
                _ => $"ADR;TYPE={GetAddressTypeString4()}"
            };
            string? firstStreetPart = _addressOrder == AddressOrder.Default ? _street : _houseNumber;
            string? secondStreetPart = _addressOrder == AddressOrder.Default ? _houseNumber : _street;
            string street = string.IsNullOrEmpty(firstStreetPart)
                ? EscapeComponent(secondStreetPart)
                : $"{EscapeComponent(firstStreetPart)} {EscapeComponent(secondStreetPart)}";
            AppendVCardTextProperty(payload, addressProperty, $";;{street};{EscapeComponent(_city)};{EscapeComponent(_stateRegion)};{EscapeComponent(_zipCode)};{EscapeComponent(_country)}");

            if (_birthday != null)
                payload.AppendInvariant($"BDAY:{_birthday:yyyyMMdd}\r\n");
            if (!string.IsNullOrEmpty(_website))
                payload.AppendInvariant($"URL:{_website}\r\n");
            if (!string.IsNullOrEmpty(_email))
                AppendVCardTextProperty(payload, "EMAIL", EscapeText(_email));
            if (!string.IsNullOrEmpty(_note))
                AppendVCardTextProperty(payload, "NOTE", EscapeText(_note));
            if (_outputType != ContactOutputType.VCard21 && !string.IsNullOrEmpty(_nickname))
                AppendVCardTextProperty(payload, "NICKNAME", EscapeText(_nickname));

            payload.Append("END:VCARD\r\n");
            string content = payload.ToString();
            return _outputType == ContactOutputType.VCard21 ? content : FoldVCardLines(content);
        }

        private static string FoldVCardLines(string content)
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

                bool surrogatePair = char.IsHighSurrogate(character) && index + 1 < content.Length && char.IsLowSurrogate(content[index + 1]);
                int octets = surrogatePair ? 4 : character < '\u0080' ? 1 : character < '\u0800' ? 2 : 3;
                if (lineOctets + octets > maxLineOctets)
                {
                    folded ??= new StringBuilder(content.Length);
                    folded.Append(content, segmentStart, index - segmentStart).Append("\r\n ");
                    segmentStart = index;
                    lineOctets = 1; // The continuation space counts as one octet.
                }

                lineOctets += octets;
                index += surrogatePair ? 2 : 1;
            }

            return folded == null ? content : folded.Append(content, segmentStart, content.Length - segmentStart).ToString();
        }

        private string GetVCard4TelephoneValue(string number)
        {
            string subscriber = number.Replace(" ", string.Empty);
            if (subscriber.StartsWith("tel:", StringComparison.OrdinalIgnoreCase))
                subscriber = subscriber.Substring(4);

            const string localNumberDigits = @"[().-]*[0-9A-Fa-f*#][0-9A-Fa-f*#().-]*";
            const string parameterValue = @"(?:[A-Za-z0-9\[\]/:&+$_.!~*'()-]|%[0-9A-Fa-f]{2})+";
            const string otherParameterName = "(?!" + PHONE_CONTEXT_NAME + @"(?=[=;]|\z))[A-Za-z0-9-]+";
            const string otherParameters = "(?:;" + otherParameterName + "(?:=" + parameterValue + ")?)*";
            const string telephoneSubscriber = @"\A(?:" + GLOBAL_PHONE_NUMBER_DIGITS + otherParameters
                + "|" + localNumberDigits + otherParameters + PHONE_CONTEXT_PARAMETER + otherParameters + @")\z";
            if (Regex.IsMatch(subscriber, telephoneSubscriber))
                return $";VALUE=uri:tel:{subscriber}";

            // A display number without enough context is valid as the default TEXT value.
            return $":{EscapeText(number)}";
        }

        private void AppendVCardTextProperty(StringBuilder payload, string property, string value)
        {
            payload.Append(property);
            if (_outputType != ContactOutputType.VCard21 ||
                (value.IndexOfAny(_lineBreakChars) < 0 && !value.Any(character => character > '\u007F')))
            {
                payload.Append(':').Append(value).Append("\r\n");
                return;
            }

            const string parameters = ";CHARSET=UTF-8;ENCODING=QUOTED-PRINTABLE:";
            payload.Append(parameters);
            int lineLength = property.Length + parameters.Length;
            foreach (byte octet in Encoding.UTF8.GetBytes(NormalizeLineBreaks(value)))
            {
                // Preserve whitespace at line ends and keep colons out of continuation lines.
                bool escape = octet < '!' || octet > '~' || octet == '=' || octet == ':';
                int length = escape ? 3 : 1;
                if (lineLength + length > 75)
                {
                    // Leave one column for the quoted-printable soft line break.
                    payload.Append("=\r\n");
                    lineLength = 0;
                }
                if (escape)
                    payload.Append('=').Append(octet.ToString("X2", CultureInfo.InvariantCulture));
                else
                    payload.Append((char)octet);
                lineLength += length;
            }
            payload.Append("\r\n");
        }

        /// <summary>
        /// Returns the contact data in the NTT DoCoMo MeCard format: "MECARD:" followed by
        /// "key:value;" fields and a closing semicolon.
        /// </summary>
        private string ToMeCardString()
        {
            var payload = new StringBuilder("MECARD:");
            if (!string.IsNullOrEmpty(_firstname) && !string.IsNullOrEmpty(_lastname))
                payload.AppendInvariant($"N:{EscapeInput(_lastname)},{EscapeInput(_firstname)};");
            else
                AppendMeCardField(payload, "N", _firstname + _lastname);
            AppendMeCardField(payload, "ORG", _org);
            AppendMeCardField(payload, "TITLE", _orgTitle);
            AppendMeCardField(payload, "TEL", _phone);
            AppendMeCardField(payload, "TEL", _mobilePhone);
            AppendMeCardField(payload, "TEL", _workPhone);
            AppendMeCardField(payload, "EMAIL", _email);
            AppendMeCardField(payload, "NOTE", _note == null ? null : NormalizeLineBreaks(_note));
            if (_birthday != null)
                payload.AppendInvariant($"BDAY:{_birthday:yyyyMMdd};");

            string separator = string.IsNullOrEmpty(_street) || string.IsNullOrEmpty(_houseNumber) ? "" : " ";
            string street = _addressOrder == AddressOrder.Default
                ? $"{_street}{separator}{_houseNumber}"
                : $"{_houseNumber}{separator}{_street}";
            // PO box, room number, house number, city, prefecture, zip code, country
            string address = $",,{EscapeInput(street)},{EscapeInput(_city ?? "")},{EscapeInput(_stateRegion ?? "")},{EscapeInput(_zipCode ?? "")},{EscapeInput(_country ?? "")}";
            if (address != ",,,,,,")
                payload.AppendInvariant($"ADR:{NormalizeLineBreaks(address)};");

            AppendMeCardField(payload, "URL", _website);
            AppendMeCardField(payload, "NICKNAME", _nickname);
            return payload.Append(';').ToString();
        }

        private static void AppendMeCardField(StringBuilder payload, string key, string? value)
        {
            if (!string.IsNullOrEmpty(value))
                payload.AppendInvariant($"{key}:{EscapeInput(value!)};");
        }

        private static string NormalizeLineBreaks(string value)
            => value.Replace("\r\n", "\n").Replace('\r', '\n').Replace("\n", "\r\n");

        /// <summary>
        /// Escapes a vCard text value or structured component.
        /// Use literal semicolons in vCard 4.0 plain text to match the grammar in RFC 6350, section 4.
        /// vCard 2.1 plain text is returned unchanged.
        /// </summary>
        private string EscapeText(string? value, bool isComponent = false)
        {
            if (value == null)
                return string.Empty;
            if (_outputType == ContactOutputType.VCard21)
                return value;

            value = value.Replace("\\", "\\\\");
            if (isComponent || _outputType == ContactOutputType.VCard3)
                value = value.Replace(";", "\\;");

            return value
                .Replace(",", "\\,")
                .Replace("\r\n", "\\n")
                .Replace("\r", "\\n")
                .Replace("\n", "\\n");
        }

        /// <summary>
        /// Escapes one component of a structured vCard value (N, ORG, ADR).
        /// Semicolons separate the components, so they have to be escaped in vCard 2.1 as well.
        /// </summary>
        private string EscapeComponent(string? value)
            => _outputType == ContactOutputType.VCard21
                ? (value ?? string.Empty).Replace(";", "\\;")
                : EscapeText(value, isComponent: true);

        /// <summary>
        /// Gets the address type string for vCard 2.1 format.
        /// </summary>
        private string GetAddressTypeString21()
        {
            return _addressType switch
            {
                AddressType.Home => "HOME",
                AddressType.Work => "WORK",
                AddressType.HomePreferred => "HOME;PREF",
                AddressType.WorkPreferred => "WORK;PREF",
                _ => "HOME;PREF"
            };
        }

        /// <summary>
        /// Gets the address type string for vCard 3.0 format.
        /// </summary>
        private string GetAddressTypeString3()
        {
            return _addressType switch
            {
                AddressType.Home => "HOME",
                AddressType.Work => "WORK",
                AddressType.HomePreferred => "HOME,PREF",
                AddressType.WorkPreferred => "WORK,PREF",
                _ => "HOME,PREF"
            };
        }

        /// <summary>
        /// Gets the address type string for vCard 4.0 format.
        /// </summary>
        private string GetAddressTypeString4()
        {
            return _addressType switch
            {
                AddressType.Home => "home",
                AddressType.Work => "work",
                AddressType.HomePreferred => "home;PREF=1",
                AddressType.WorkPreferred => "work;PREF=1",
                _ => "home;PREF=1"
            };
        }

        /// <summary>
        /// Defines the type of address (home or work).
        /// </summary>
        public enum AddressType
        {
            /// <summary>
            /// Home address.
            /// </summary>
            Home,

            /// <summary>
            /// Work address.
            /// </summary>
            Work,

            /// <summary>
            /// Home address marked as preferred (default for backwards compatibility).
            /// </summary>
            HomePreferred,

            /// <summary>
            /// Work address marked as preferred.
            /// </summary>
            WorkPreferred
        }

        /// <summary>
        /// Possible output types. Either vCard 2.1, vCard 3.0, vCard 4.0 or MeCard.
        /// </summary>
        public enum ContactOutputType
        {
            /// <summary>
            /// MeCard output type.
            /// </summary>
            MeCard,

            /// <summary>
            /// vCard 2.1 output type.
            /// </summary>
            VCard21,

            /// <summary>
            /// vCard 3.0 output type.
            /// </summary>
            VCard3,

            /// <summary>
            /// vCard 4.0 output type.
            /// </summary>
            VCard4
        }


        /// <summary>
        /// Define the address format.
        /// Default: European format, ([Street] [House Number] and [Postal Code] [City])
        /// Reversed: North American and others format ([House Number] [Street] and [City] [Postal Code])
        /// </summary>
        public enum AddressOrder
        {
            /// <summary>
            /// Default address order format (European format).
            /// </summary>
            Default,

            /// <summary>
            /// Reversed address order format (North American and others format).
            /// </summary>
            Reversed
        }
    }
}
