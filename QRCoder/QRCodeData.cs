using System.Diagnostics;
using System.IO.Compression;

namespace QRCoder;

/// <summary>
/// Represents the data structure of a QR code.
/// </summary>
public class QRCodeData : IDisposable
{
    /// <summary>
    /// Gets or sets the module matrix of the QR code.
    /// </summary>
    public List<BitArray> ModuleMatrix { get; set; }

    /// <summary>
    /// Initializes a new instance of the <see cref="QRCodeData"/> class with the specified version.
    /// </summary>
    /// <param name="version">The version of the QR code.</param>
    public QRCodeData(int version)
    {
        Version = version;
        int size = ModulesPerSideFromVersion(version);
        ModuleMatrix = new List<BitArray>(size);
        for (int i = 0; i < size; i++)
            ModuleMatrix.Add(new BitArray(size));
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="QRCodeData"/> class with the specified version and padding option.
    /// </summary>
    /// <param name="version">The version of the QR code.</param>
    /// <param name="addPadding">Indicates whether padding should be added to the QR code.</param>
    public QRCodeData(int version, bool addPadding)
    {
        Version = version;
        int size = ModulesPerSideFromVersion(version) + (addPadding ? 8 : 0);
        ModuleMatrix = new List<BitArray>(size);
        for (int i = 0; i < size; i++)
            ModuleMatrix.Add(new BitArray(size));
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="QRCodeData"/> class with raw data from a specified path and compression mode.
    /// </summary>
    /// <param name="pathToRawData">The path to the raw data file.</param>
    /// <param name="compressMode">The compression mode used for the raw data.</param>
    public QRCodeData(string pathToRawData, Compression compressMode) : this(File.ReadAllBytes(pathToRawData), compressMode)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="QRCodeData"/> class with raw data and compression mode.
    /// </summary>
    /// <param name="rawData">The raw data of the QR code.</param>
    /// <param name="compressMode">The compression mode used for the raw data.</param>
    public QRCodeData(byte[] rawData, Compression compressMode)
    {
        // Decompress
        if (compressMode == Compression.Deflate)
        {
            using var input = new MemoryStream(rawData);
            using var output = new MemoryStream();
            using (var dstream = new DeflateStream(input, CompressionMode.Decompress))
            {
                dstream.CopyTo(output);
            }
            rawData = output.ToArray();
        }
        else if (compressMode == Compression.GZip)
        {
            using var input = new MemoryStream(rawData);
            using var output = new MemoryStream();
            using (var dstream = new GZipStream(input, CompressionMode.Decompress))
            {
                dstream.CopyTo(output);
            }
            rawData = output.ToArray();
        }

        const int HeaderLength = 5; // 4 bytes signature + 1 byte side length

        if (rawData.Length < HeaderLength)
            throw new InvalidDataException("Invalid raw data file. File too short.");

        if (rawData[0] != 0x51 || rawData[1] != 0x52 || rawData[2] != 0x52 || rawData[3] != 0)
            throw new InvalidDataException("Invalid raw data file. Filetype doesn't match \"QRR\".");

        // Set QR code version from side length (includes 8-module quiet zone)
        int sideLen = rawData[4];
        if (sideLen < 29) // Micro QR: sideLen = 19 + 2*(m-1), m in [1..4] -> versions -1..-4
        {
            if (sideLen < 19 || sideLen > 25 || (sideLen & 1) == 0)
                throw new InvalidDataException("Invalid raw data file. Side length not valid for Micro QR.");

            Version = -((sideLen - 17) >>> 1);
        }
        else // Standard QR: sideLen = 29 + 4*(v-1), v in [1..40]
        {
            if (sideLen > 185 || (sideLen & 3) != 1)
                throw new InvalidDataException("Invalid raw data file. Side length not valid for QR.");

            Version = (sideLen - 25) >>> 2;
        }

        int byteLength = (sideLen * sideLen + 7) >>> 3;
        if (rawData.Length < 5 + byteLength)
        {
            throw new InvalidDataException("Invalid raw data file. Not enough data.");
        }

        // Build module matrix
        ModuleMatrix = new List<BitArray>(sideLen);
        int bitIndex = HeaderLength * 8; // Skip header bytes

        for (int y = 0; y < sideLen; y++)
        {
            var row = new BitArray(sideLen);
            ModuleMatrix.Add(row);

            for (int x = 0; x < sideLen; x++)
            {
                int byteIndex = bitIndex >>> 3;
                int mask = 1 << (~bitIndex & 7);
                row[x] = (rawData[byteIndex] & mask) != 0;

                bitIndex++;
            }
        }
    }

    /// <summary>
    /// Gets the raw data of the QR code with the specified compression mode.
    /// </summary>
    /// <param name="compressMode">The compression mode used for the raw data.</param>
    /// <returns>Returns the raw data of the QR code as a byte array.</returns>
    public byte[] GetRawData(Compression compressMode)
    {
        using var output = new MemoryStream();

        WriteRawData(output, compressMode);

        return output.ToArray();
    }

    /// <summary>
    /// Saves the raw data of the QR code to a specified file with the specified compression mode.
    /// </summary>
    /// <param name="filePath">The path to the file where the raw data will be saved.</param>
    /// <param name="compressMode">The compression mode used for the raw data.</param>
    public void SaveRawData(string filePath, Compression compressMode)
    {
        using var output = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.Read);
        WriteRawData(output, compressMode);
    }

    /// <summary>
    /// Writes the raw data of the QR code to a stream with the specified compression mode.
    /// </summary>
    /// <param name="stream">The stream to which the raw data will be written. The stream is left open.</param>
    /// <param name="compressMode">The compression mode used for the raw data.</param>
    /// <exception cref="ArgumentNullException"><paramref name="stream"/> is null.</exception>
    public void SaveRawData(Stream stream, Compression compressMode)
    {
        if (stream == null)
            throw new ArgumentNullException(nameof(stream));

        WriteRawData(stream, compressMode);
    }

    /// <summary>
    /// Creates a new instance of the <see cref="QRCodeData"/> class with raw data read from a stream.
    /// </summary>
    /// <param name="stream">The stream containing the raw data. It is read from its current position to its end, and is left open.</param>
    /// <param name="compressMode">The compression mode used for the raw data.</param>
    /// <returns>Returns the QR code data read from the stream.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="stream"/> is null.</exception>
    /// <exception cref="InvalidDataException">The stream does not contain valid raw data.</exception>
    public static QRCodeData LoadRawData(Stream stream, Compression compressMode)
    {
        if (stream == null)
            throw new ArgumentNullException(nameof(stream));

        using var buffer = new MemoryStream();
        stream.CopyTo(buffer);
        return new QRCodeData(buffer.ToArray(), compressMode);
    }

#if !NET35 && !NET40 // Stream has no async methods in these frameworks
    /// <summary>
    /// Asynchronously writes the raw data of the QR code to a stream with the specified compression mode.
    /// </summary>
    /// <param name="stream">The stream to which the raw data will be written. The stream is left open.</param>
    /// <param name="compressMode">The compression mode used for the raw data.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>Returns a task that represents the asynchronous write operation.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="stream"/> is null.</exception>
    public async Task SaveRawDataAsync(Stream stream, Compression compressMode, CancellationToken cancellationToken = default)
    {
        if (stream == null)
            throw new ArgumentNullException(nameof(stream));

        // The compression streams may write synchronously when disposed, so compress in memory first
        byte[] rawData = GetRawData(compressMode);
#if HAS_SPAN
        await stream.WriteAsync(rawData, cancellationToken).ConfigureAwait(false);
#else
        await stream.WriteAsync(rawData, 0, rawData.Length, cancellationToken).ConfigureAwait(false);
#endif
    }

    /// <summary>
    /// Asynchronously creates a new instance of the <see cref="QRCodeData"/> class with raw data read from a stream.
    /// </summary>
    /// <param name="stream">The stream containing the raw data. It is read from its current position to its end, and is left open.</param>
    /// <param name="compressMode">The compression mode used for the raw data.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>Returns a task whose result is the QR code data read from the stream.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="stream"/> is null.</exception>
    /// <exception cref="InvalidDataException">The stream does not contain valid raw data.</exception>
    public static async Task<QRCodeData> LoadRawDataAsync(Stream stream, Compression compressMode, CancellationToken cancellationToken = default)
    {
        if (stream == null)
            throw new ArgumentNullException(nameof(stream));

        const int BufferSize = 4096;
        using var buffer = new MemoryStream();
        await stream.CopyToAsync(buffer, BufferSize, cancellationToken).ConfigureAwait(false);
        return new QRCodeData(buffer.ToArray(), compressMode);
    }
#endif

    private void WriteRawData(Stream output, Compression compressMode)
    {
        Stream targetStream = output;
        DeflateStream? deflateStream = null;
        GZipStream? gzipStream = null;

        // Set up compression stream if needed
        if (compressMode == Compression.Deflate)
        {
            deflateStream = new DeflateStream(output, CompressionMode.Compress, true);
            targetStream = deflateStream;
        }
        else if (compressMode == Compression.GZip)
        {
            gzipStream = new GZipStream(output, CompressionMode.Compress, true);
            targetStream = gzipStream;
        }

        try
        {
            // Add header - signature ("QRR")
#if HAS_SPAN
            targetStream.Write([0x51, 0x52, 0x52, 0x00]);
#else
            targetStream.Write([0x51, 0x52, 0x52, 0x00], 0, 4);
#endif

            // Add header - rowsize
            targetStream.WriteByte((byte)ModuleMatrix.Count);

#if HAS_SPAN
            using var writer = new StackBufferedByteWriter(targetStream, stackalloc byte[256]);
#else
            Stream writer = targetStream;
#endif
            int data = 0;
            int bits = 0;

            foreach (BitArray row in ModuleMatrix)
            {
                for (int i = 0; i < row.Length; i++)
                {
                    data <<= 1;

                    if (row[i])
                    {
                        data += 1;
                    }

                    bits++;

                    if (bits == 8)
                    {
                        writer.WriteByte((byte)data);
                        data = 0;
                        bits = 0;
                    }
                }
            }

            if (bits > 0)
            {
                Debug.Assert(bits < 8);

                data <<= 8 - bits;

                writer.WriteByte((byte)data);
            }
        }
        finally
        {
            // Close compression streams to flush data
            deflateStream?.Dispose();
            gzipStream?.Dispose();
        }

    }

    /// <summary>
    /// Gets the version of the QR code.
    /// </summary>
    public int Version { get; private set; }

    /// <summary>
    /// Gets the number of modules per side from the specified version.
    /// </summary>
    /// <param name="version">The version of the QR code (1 to 40, or -1 to -4 for Micro QR codes).</param>
    /// <returns>Returns the number of modules per side.</returns>
    private static int ModulesPerSideFromVersion(int version)
        => version > 0
            ? 21 + (version - 1) * 4
            : 11 + (-version - 1) * 2;

    /// <summary>
    /// Releases all resources used by the <see cref="QRCodeData"/>.
    /// </summary>
    public virtual void Dispose()
    {
        ModuleMatrix = null!;
        Version = 0;
        GC.SuppressFinalize(this);
    }

    /// <summary>
    /// Specifies the compression mode used for the raw data.
    /// </summary>
    public enum Compression
    {
        /// <summary>
        /// No compression.
        /// </summary>
        Uncompressed,
        /// <summary>
        /// Deflate compression.
        /// </summary>
        Deflate,
        /// <summary>
        /// GZip compression.
        /// </summary>
        GZip
    }
}
