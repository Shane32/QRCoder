#if HAS_SPAN
using System.Buffers;
using System.Buffers.Binary;
#endif

using System.Diagnostics;

namespace QRCoder;

public partial class QRCodeGenerator
{
    private sealed class ModuleMatrix : IDisposable
    {
        public byte[] Bytes { get; }
        public int Size { get; }
        public int Stride { get; }
        private int ByteLength { get; }
        private bool Disposed { get; set; }

#if !HAS_SPAN
#if NET40_OR_GREATER
        private static readonly System.Collections.Concurrent.ConcurrentStack<byte[]> _pool = new();
#else
        private static byte[]? _pooledBytes;
#endif
#endif

        public ModuleMatrix(int size)
        {
            Debug.Assert(size > 0);

            Size = size;

            // Round up to number of bytes required per row and add one byte per row.
            // The one byte extra will allow us to copy bit arrays with 4 bits of padding on each side in CopyFrom(QRCodeData data).
            Stride = (size + 15) >> 3;

            ByteLength = Size * Stride;

#if HAS_SPAN
            Bytes = ArrayPool<byte>.Shared.Rent(ByteLength);
            Bytes.AsSpan(0, ByteLength).Clear();
#elif NET40_OR_GREATER
            while (_pool.TryPop(out byte[]? bytes))
            {
                // Test whether the array is large enough.
                // If not, discard it and don't return it to the pool. When this instance is disposed, a larger array will be returned to the pool.
                // Over time, the pool will tend to be filled with enough arrays that are large enough for the workload.
                if (bytes.Length >= ByteLength)
                {
                    Array.Clear(bytes, 0, ByteLength);
                    Bytes = bytes;
                    return;
                }
            }

            Bytes = new byte[ByteLength];
#else
            byte[]? bytes = Interlocked.Exchange(ref _pooledBytes, null);
            if (bytes != null)
            {
                if (bytes.Length >= ByteLength)
                {
                    Array.Clear(bytes, 0, ByteLength);
                    Bytes = bytes;
                    return;
                }
                else
                {
                    Interlocked.Exchange(ref _pooledBytes, bytes);
                }
            }

            Bytes = new byte[ByteLength];
#endif
        }

        public bool this[int y, int x]
        {
            get
            {
                Debug.Assert((uint)y < (uint)Size);
                Debug.Assert((uint)x < (uint)Size);

                return (GetByteRef(y, x) & (1 << (x & 7))) != 0;
            }
            set
            {
                Debug.Assert(!Disposed);
                Debug.Assert((uint)y < (uint)Size);
                Debug.Assert((uint)x < (uint)Size);

                int mask = 1 << (x & 7);

                ref byte target = ref GetByteRef(y, x);

                if (value)
                {
                    target |= (byte)mask;
                }
                else
                {
                    target &= (byte)~mask;
                }
            }
        }

        private ref byte GetByteRef(int y, int x) => ref Bytes[y * Stride + (x >> 3)];

        public void CopyFrom(QRCodeData data)
        {
            Debug.Assert(!Disposed);
            Debug.Assert(Size == data.ModuleMatrix.Count - 8);

            List<BitArray> source = data.ModuleMatrix;
            byte[] target = Bytes;

#if NETSTANDARD1_3
            Array.Clear(target, 0, target.Length);
#endif

            for (int y = 0; y < Size; y++)
            {
                BitArray bitArray = source[y + 4];

#if NETSTANDARD1_3
                int startIndex = y * Stride;

                for (int x = 0; x < bitArray.Length - 8; x++)
                {
                    if (bitArray[x + 4])
                    {
                        target[startIndex + (x >> 3)] |= (byte)(1 << (x & 7));
                    }
                }
#else
                bitArray.CopyTo(target, y * Stride);
#endif
            }

#if !NETSTANDARD1_3
            // Move all modules 4 places to the left
#if HAS_SPAN
            if (BitConverter.IsLittleEndian)
            {
                Span<byte> span = target.AsSpan(0, ByteLength);

                if (Environment.Is64BitProcess)
                {
                    while (span.Length >= 8 + 1)
                    {
                        BinaryPrimitives.WriteUInt64LittleEndian(span, (BinaryPrimitives.ReadUInt64LittleEndian(span) >>> 4) | (((ulong)span[8]) << (64 - 4)));
                        span = span[8..];
                    }
                }
                else
                {
                    while (span.Length >= 4 + 1)
                    {
                        BinaryPrimitives.WriteUInt32LittleEndian(span, (BinaryPrimitives.ReadUInt32LittleEndian(span) >>> 4) | (((uint)span[4]) << (32 - 4)));
                        span = span[4..];
                    }
                }

                while (span.Length >= 2)
                {
                    span[0] = (byte)((span[0] >> 4) | ((span[1] & 15) << (8 - 4)));
                    span = span[1..];
                }

                return;
            }
#endif
            for (int i = 1; i < ByteLength; i++)
            {
                target[i - 1] = (byte)((target[i - 1] >>> 4) | ((target[i] & 15) << (8 - 4)));
            }
#endif
        }

        public void SetModules(Rectangle rectangle)
        {
            Debug.Assert(!Disposed);
            Debug.Assert((uint)rectangle.X < (uint)Size && (uint)rectangle.Y < (uint)Size);
            Debug.Assert((uint)(rectangle.X + rectangle.Width) <= (uint)Size && (uint)(rectangle.Y + rectangle.Height) <= Size);

            for (int x = 0; x < rectangle.Width; x++)
            {
                Column column = GetColumn(rectangle.X + x);
                for (int y = 0; y < rectangle.Height; y++)
                {
                    column[rectangle.Y + y] = true;
                }
            }
        }

        public bool HasModulesSet(Rectangle rectangle)
        {
            Debug.Assert((uint)rectangle.X < (uint)Size && (uint)rectangle.Y < (uint)Size);
            Debug.Assert((uint)(rectangle.X + rectangle.Width) <= (uint)Size && (uint)(rectangle.Y + rectangle.Height) <= Size);

            for (int x = 0; x < rectangle.Width; x++)
            {
                Column column = GetColumn(rectangle.X + x);
                for (int y = 0; y < rectangle.Height; y++)
                {
                    if (column[rectangle.Y + y])
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        /// <summary>
        /// Calculates a penalty score for a Micro QR code to evaluate the effectiveness of a mask pattern.
        /// A lower score indicates a QR code that is easier for decoders to read accurately.
        /// </summary>
        /// <returns>The total penalty score of the QR code.</returns>
        public int ScoreMicro()
        {
            int size = Size;
            int sum1 = 0;
            int sum2 = 0;
            for (int i = 1; i < size; i++)
            {
                if (this[size - 1, i])
                    sum1++;
                if (this[i, size - 1])
                    sum2++;
            }
            int total = sum1 < sum2 ? sum1 * 16 + sum2 : sum2 * 16 + sum1;
            return -total; // negate so that lower is better
        }

        /// <summary>
        /// Calculates a penalty score for a QR code to evaluate the effectiveness of a mask pattern.
        /// A lower score indicates a QR code that is easier for decoders to read accurately.
        /// The score is the sum of four penalty rules applied to the QR code.
        /// </summary>
        /// <param name="columnState">Scratch buffer of at least <see cref="Size"/> elements, used to track the state of each column.</param>
        /// <returns>The total penalty score of the QR code.</returns>
#if HAS_SPAN
        public int Score(Span<int> columnState)
#else
        public int Score(int[] columnState)
#endif
        {
            Debug.Assert(columnState.Length >= Size);

            int score = 0;
            int blackModules = 0;
            int size = Size;
            int stride = Stride;
            byte[] bytes = Bytes;
            byte[] linePenalties = _linePenalties;

            for (int x = 0; x < size; x++)
                columnState[x] = 1;

            for (int y = 0; y < size; y++)
            {
                int rowStart = y * stride;
                int rowWindow = 1;
                int previousColumnBits = 1; // A mixed pair cannot form a uniform square at the left edge.
                int columnPrefix = y >= 10 ? FULL_WINDOW : 0;

                for (int x = 0; x < size; x++)
                {
                    int current = (bytes[rowStart + (x >> 3)] >> (x & 7)) & 1;
                    blackModules += current;

                    rowWindow = ((rowWindow << 1) | current) & (FULL_WINDOW - 1);
                    int columnWindow = ((columnState[x] << 1) | current) & (FULL_WINDOW - 1);
                    columnState[x] = columnWindow;

                    score += linePenalties[rowWindow | (x >= 10 ? FULL_WINDOW : 0)];
                    score += linePenalties[columnWindow | columnPrefix];

                    // Rule 2 charges 3 for a uniform 2x2 square ending at this module.
                    int columnBits = columnWindow & 3;
                    if (y > 0 && columnBits == previousColumnBits && (columnBits == 0 || columnBits == 3))
                        score += 3;
                    previousColumnBits = columnBits;
                }
            }

            // Penalty 4: Penalty for having more than 50% black modules or more than 50% white modules
            int percentDiv5 = blackModules * 20 / (size * size);
            int prevMultipleOf5 = Math.Abs(percentDiv5 - 10);
            int nextMultipleOf5 = Math.Abs(percentDiv5 - 9);
            score += Math.Min(prevMultipleOf5, nextMultipleOf5) * 10;

            return score;
        }

        // Each lookup covers the last eleven modules in one row or column. A leading 1
        // marks the start of shorter windows so missing modules never count towards a penalty.
        private const int FULL_WINDOW = 1 << 11;
        private static readonly byte[] _linePenalties = BuildLinePenalties();

        private static byte[] BuildLinePenalties()
        {
            byte[] penalties = new byte[FULL_WINDOW * 2];
            for (int window = 1; window < penalties.Length; window++)
            {
                // Rule 1 charges 3 when a run reaches five modules and 1 for each additional module.
                int lastFive = window & 0b11111;
                if (window >= 1 << 5 && (lastFive == 0 || lastFive == 0b11111))
                {
                    int lastSix = window & 0b111111;
                    bool extendsRun = window >= 1 << 6 && (lastSix == 0 || lastSix == 0b111111);
                    penalties[window] = (byte)(extendsRun ? 1 : 3);
                }
            }

            // Rule 3 charges 40 for each finder-like pattern, including overlapping occurrences.
            penalties[FULL_WINDOW | 0b10111010000] += 40;
            penalties[FULL_WINDOW | 0b00001011101] += 40;
            return penalties;
        }

        public void Dispose()
        {
            Debug.Assert(!Disposed);
            Disposed = true;

#if HAS_SPAN
            // Avoid leaking QR code data into the pool
            Bytes.AsSpan(0, ByteLength).Clear();
            ArrayPool<byte>.Shared.Return(Bytes);
#elif NET40_OR_GREATER
            _pool.Push(Bytes);
#else
            Interlocked.Exchange(ref _pooledBytes, Bytes);
#endif
        }

        public Column GetColumn(int x) => new Column(this, x);

        public readonly struct Column
        {
            private readonly ModuleMatrix _moduleMatrix;
            private readonly int _byteIndex;
            private readonly byte _byteMask;

            public Column(ModuleMatrix moduleMatrix, int x)
            {
                Debug.Assert((uint)x < (uint)moduleMatrix.Size);
                _moduleMatrix = moduleMatrix;
                _byteIndex = x >> 3;
                _byteMask = (byte)(1 << (x & 7));
            }

            public bool this[int y]
            {
                get
                {
                    Debug.Assert((uint)y < (uint)_moduleMatrix.Size);

                    return (_moduleMatrix.Bytes[y * _moduleMatrix.Stride + _byteIndex] & _byteMask) != 0;
                }
                set
                {
                    Debug.Assert(!_moduleMatrix.Disposed);
                    Debug.Assert((uint)y < (uint)_moduleMatrix.Size);

                    ref byte target = ref _moduleMatrix.Bytes[y * _moduleMatrix.Stride + _byteIndex];

                    if (value)
                    {
                        target |= _byteMask;
                    }
                    else
                    {
                        target &= (byte)~_byteMask;
                    }
                }
            }
        }
    }
}
