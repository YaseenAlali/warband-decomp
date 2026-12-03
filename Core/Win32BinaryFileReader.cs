using System;
using System.IO;

namespace Decomp.Core
{
    public class Win32BinaryFileReader
    {
        private byte[] _buffer;
        public int Position { get; set; }

        private void ReadContentIntoBuffer(string fileName)
        {
            _buffer = File.ReadAllBytes(fileName.Replace('\\', '/'));
            Position = 0;
        }

        public Win32BinaryFileReader(string s) => ReadContentIntoBuffer(s);

        public sbyte ReadSingedByte() => (sbyte)_buffer[Position++];
        public byte ReadByte() => _buffer[Position++];

        public byte[] ReadBytes(int numBytes)
        {
            var bytes = new byte[numBytes];
            Array.Copy(_buffer, Position, bytes, 0, numBytes);
            Position += numBytes;
            return bytes;
        }

        public void SkipBytes(int numBytes) => Position += numBytes;

        public short ReadInt16()
        {
            var x = BitConverter.ToInt16(_buffer, Position);
            Position += sizeof(short);
            return x;
        }

        public ushort ReadUInt16()
        {
            var x = BitConverter.ToUInt16(_buffer, Position);
            Position += sizeof(ushort);
            return x;
        }

        public int ReadInt32()
        {
            var x = BitConverter.ToInt32(_buffer, Position);
            Position += sizeof(int);
            return x;
        }

        public uint ReadUInt32()
        {
            var x = BitConverter.ToUInt32(_buffer, Position);
            Position += sizeof(uint);
            return x;
        }

        public long ReadInt64()
        {
            var x = BitConverter.ToInt64(_buffer, Position);
            Position += sizeof(long);
            return x;
        }

        public ulong ReadUInt64()
        {
            var x = BitConverter.ToUInt64(_buffer, Position);
            Position += sizeof(ulong);
            return x;
        }

        public float ReadFloat()
        {
            var x = BitConverter.ToSingle(_buffer, Position);
            Position += sizeof(float);
            return x;
        }

        public double ReadDouble()
        {
            var x = BitConverter.ToDouble(_buffer, Position);
            Position += sizeof(double);
            return x;
        }

        public string ReadAsciiString() => System.Text.Encoding.Latin1.GetString(ReadBytes(ReadInt32()));

        public void Close() //for compatibility with old code
        {
        }
    }
}
