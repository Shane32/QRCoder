namespace QRCoder;

/// <summary>
/// Contains classes and methods for generating payloads for QR codes.
/// </summary>
public static partial class PayloadGenerator
{
    /// <summary>
    /// Represents the base class for all QR code payloads.
    /// </summary>
    public abstract class Payload
    {
        /// <summary>
        /// Gets the version of the QR code payload.
        /// </summary>
        public virtual int Version => -1;

        /// <summary>
        /// Gets the error correction level of the QR code payload.
        /// </summary>
        public virtual QRCodeGenerator.ECCLevel EccLevel => QRCodeGenerator.ECCLevel.Default;

        /// <summary>
        /// Gets the ECI mode of the QR code payload.
        /// </summary>
        public virtual QRCodeGenerator.EciMode EciMode => QRCodeGenerator.EciMode.Default;

        /// <summary>
        /// Gets the character encoding for the QR code payload, or <see langword="null"/> to let the generator choose it.
        /// </summary>
        /// <remarks>
        /// Providing an encoding forces the entire payload into a single byte-mode segment, even for numeric or alphanumeric text.
        /// Override <see cref="EciMode"/> to specify how the QR code signals this encoding.
        /// </remarks>
        public virtual Encoding? TextEncoding => null;

        /// <summary>
        /// Returns a string representation of the QR code payload.
        /// </summary>
        /// <returns>A string representation of the QR code payload.</returns>
        public abstract override string ToString();
    }
}
