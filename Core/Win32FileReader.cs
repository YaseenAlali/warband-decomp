using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Runtime.InteropServices;

namespace Decomp.Core
{
    public class Win32FileReader
    {
        private char[] _buffer;
        private int _bufferPos;
        private int _bufferLength;

        // Latin1 maps bytes 1:1, so mixed UTF-8/Windows-1252 text survives unchanged
        private static string ReadBytes(string path)
        {
            var s = System.Text.Encoding.Latin1.GetString(File.ReadAllBytes(path));
            return s.StartsWith("\u00EF\u00BB\u00BF", StringComparison.Ordinal) ? s.Substring(3) : s;
        }

        private void ReadContentIntoBuffer(string fileName)
        {
            _buffer = ReadBytes(fileName.Replace('\\', '/')).ToCharArray();
            _bufferLength = _buffer.Length;
            _bufferPos = 0;
        }

        public Win32FileReader(string s) => ReadContentIntoBuffer(s);
        
        public int Read()
        {
            if (_bufferPos == _bufferLength) return -1;
            var c = _buffer[_bufferPos];
            _bufferPos++;
            return c;
        }

        public int Peek() => _bufferPos == _bufferLength ? -1 : _buffer[_bufferPos];

        public string ReadLine()
        {
            if (_bufferPos == _bufferLength) return null;
            
            int i = _bufferPos;
            do
            {
                var ch = _buffer[i];
                if (ch == '\r' || ch == '\n')
                {
                    var s = new string(_buffer, _bufferPos, i - _bufferPos);
                    _bufferPos = i + 1;
                    if (ch != '\r' || _bufferPos >= _bufferLength) return s;
                    if (_buffer[_bufferPos] == '\n') _bufferPos++;
                    return s;
                }
                i++;
            } while (i < _bufferLength);

            var t = new string(_buffer, _bufferPos, _bufferLength - _bufferPos);
            _bufferPos = _bufferLength;
            return t;
        }

        public void Close() //for compatibility with old code
        {
        }

        public static string[] ReadAllLines(string path)
        {
            var list = new List<string>();
            var f = new Win32FileReader(path);
            string item;
            while ((item = f.ReadLine()) != null) list.Add(item); 
            return list.ToArray();
        }
    }
}
