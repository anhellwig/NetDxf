#region netDxf library licensed under the MIT License

//
//                       netDxf library
// Copyright (c) Daniel Carvajal (haplokuon@gmail.com)
//
// Permission is hereby granted, free of charge, to any person obtaining a copy
// of this software and associated documentation files (the "Software"), to deal
// in the Software without restriction, including without limitation the rights
// to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
// copies of the Software, and to permit persons to whom the Software is
// furnished to do so, subject to the following conditions:
//
// The above copyright notice and this permission notice shall be included in all
// copies or substantial portions of the Software.
//
// THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
// IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
// FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
// AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
// LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
// OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
// SOFTWARE.
//

#endregion

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text;

namespace netDxf.IO;

internal class BinaryCodeValueReader :
    ICodeValueReader
{
    private readonly BinaryReader reader;
    private readonly Encoding encoding;

    public BinaryCodeValueReader(BinaryReader reader, Encoding encoding)
    {
        this.reader = reader;
        this.encoding = encoding;
        byte[] sentinel = this.reader.ReadBytes(22);
        StringBuilder sb = new(18);
        for (int i = 0; i < 18; i++)
        {
            sb.Append((char)sentinel[i]);
        }

        if (sb.ToString() != "AutoCAD Binary DXF")
        {
            throw new ArgumentException("Not a valid binary DXF.");
        }

        Code = 0;
        Value = null;
    }

    public short Code { get; private set; }

    public object Value { get; private set; }

    public long CurrentPosition => reader.BaseStream.Position;

    public void Next()
    {
        Code = reader.ReadInt16();

        if (Code is >= 0 and <= 9) // string
        {
            Value = NullTerminatedString();
        }
        else if (Code is >= 10 and <= 39) // double precision 3D point value
        {
            Value = reader.ReadDouble();
        }
        else if (Code is >= 40 and <= 59) // double precision floating point value
        {
            Value = reader.ReadDouble();
        }
        else if (Code is >= 60 and <= 79) // 16-bit integer value
        {
            Value = reader.ReadInt16();
        }
        else if (Code is >= 90 and <= 99) // 32-bit integer value
        {
            Value = reader.ReadInt32();
        }
        else if (Code == 100) // string (255-character maximum; less for Unicode strings)
        {
            Value = NullTerminatedString();
        }
        else if (Code == 101) // string (255-character maximum; less for Unicode strings). This code is undocumented and seems to affect only the AcdsData in dxf version 2013
        {
            Value = NullTerminatedString();
        }
        else if (Code == 102) // string (255-character maximum; less for Unicode strings)
        {
            Value = NullTerminatedString();
        }
        else if (Code == 105) // string representing hexadecimal (hex) handle value
        {
            Value = ReadHex(NullTerminatedString());
        }
        else if (Code is >= 110 and <= 119) // double precision floating point value
        {
            Value = reader.ReadDouble();
        }
        else if (Code is >= 120 and <= 129) // double precision floating point value
        {
            Value = reader.ReadDouble();
        }
        else if (Code is >= 130 and <= 139) // double precision floating point value
        {
            Value = reader.ReadDouble();
        }
        else if (Code is >= 140 and <= 149) // double precision scalar floating-point value
        {
            Value = reader.ReadDouble();
        }
        else if (Code is >= 160 and <= 169) // 64-bit integer value
        {
            Value = reader.ReadInt64();
        }
        else if (Code is >= 170 and <= 179) // 16-bit integer value
        {
            Value = reader.ReadInt16();
        }
        else if (Code is >= 210 and <= 239) // double precision scalar floating-point value
        {
            Value = reader.ReadDouble();
        }
        else if (Code is >= 270 and <= 279) // 16-bit integer value
        {
            Value = reader.ReadInt16();
        }
        else if (Code is >= 280 and <= 289) // 16-bit integer value
        {
            Value = reader.ReadInt16();
        }
        else if (Code is >= 290 and <= 299) // byte (boolean flag value)
        {
            Value = reader.ReadByte() > 0;
        }
        else if (Code is >= 300 and <= 309) // arbitrary text string
        {
            Value = NullTerminatedString();
        }
        else if (Code is >= 310 and <= 319) // string representing hex value of binary chunk
        {
            Value = ReadBinaryData();
        }
        else if (Code is >= 320 and <= 329) // string representing hex handle value
        {
            Value = ReadHex(NullTerminatedString());
        }
        else if (Code is >= 330 and <= 369) // string representing hex object IDs
        {
            Value = ReadHex(NullTerminatedString());
        }
        else if (Code is >= 370 and <= 379) // 16-bit integer value
        {
            Value = reader.ReadInt16();
        }
        else if (Code is >= 380 and <= 389) // 16-bit integer value
        {
            Value = reader.ReadInt16();
        }
        else if (Code is >= 390 and <= 399) // string representing hex handle value
        {
            Value = ReadHex(NullTerminatedString());
        }
        else if (Code is >= 400 and <= 409) // 16-bit integer value
        {
            Value = reader.ReadInt16();
        }
        else if (Code is >= 410 and <= 419) // string
        {
            Value = NullTerminatedString();
        }
        else if (Code is >= 420 and <= 429) // 32-bit integer value
        {
            Value = reader.ReadInt32();
        }
        else if (Code is >= 430 and <= 439) // string
        {
            Value = NullTerminatedString();
        }
        else if (Code is >= 440 and <= 449) // 32-bit integer value
        {
            Value = reader.ReadInt32();
        }
        else if (Code is >= 450 and <= 459) // 32-bit integer value
        {
            Value = reader.ReadInt32();
        }
        else if (Code is >= 460 and <= 469) // double-precision floating-point value
        {
            Value = reader.ReadDouble();
        }
        else if (Code is >= 470 and <= 479) // string
        {
            Value = NullTerminatedString();
        }
        else if (Code is >= 480 and <= 481) // string representing hex handle value
        {
            Value = ReadHex(NullTerminatedString());
        }
        else if (Code == 999) // comment (string)
        {
            throw new Exception(
                $"The comment group, 999, is not used in binary DXF files at byte address {reader.BaseStream.Position}");
        }
        else if (Code is >= 1010 and <= 1059) // double-precision floating-point value
        {
            Value = reader.ReadDouble();
        }
        else if (Code is >= 1000 and <= 1003) // string (same limits as indicated with 0-9 code range)
        {
            Value = NullTerminatedString();
        }
        else if (Code == 1004) // string representing hex value of binary chunk
        {
            Value = ReadBinaryData();
        }
        else if (Code is >= 1005 and <= 1009) // string (same limits as indicated with 0-9 code range)
        {
            Value = NullTerminatedString();
        }
        else if (Code is >= 1060 and <= 1070) // 16-bit integer value
        {
            Value = reader.ReadInt16();
        }
        else if (Code == 1071) // 32-bit integer value
        {
            Value = reader.ReadInt32();
        }
        else
        {
            throw new Exception($"Code {Code} not valid at byte address {reader.BaseStream.Position}");
        }
    }

    public byte ReadByte()
    {
        return (byte)Value;
    }

    public byte[] ReadBytes()
    {
        return (byte[])Value;
    }

    public short ReadShort()
    {
        return (short)Value;
    }

    public int ReadInt()
    {
        return (int)Value;
    }

    public long ReadLong()
    {
        return (long)Value;
    }

    public bool ReadBool()
    {
        return (bool)Value;
    }

    public double ReadDouble()
    {
        return (double)Value;
    }

    public string ReadString()
    {
        return (string)Value;
    }

    public string ReadHex()
    {
        return (string)Value;
    }

    public override string ToString()
    {
        return $"{Code}:{Value}";
    }

    private byte[] ReadBinaryData()
    {
        byte length = reader.ReadByte();
        return reader.ReadBytes(length);
    }

    private string NullTerminatedString()
    {
        byte c = reader.ReadByte();
        List<byte> bytes = [];
        while (c != 0) // strings always end with a 0 byte (char NULL)
        {
            bytes.Add(c);
            c = reader.ReadByte();
        }

        return encoding.GetString(bytes.ToArray(), 0, bytes.Count);
    }

    private string ReadHex(string hex)
    {
        if (long.TryParse(hex, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out long result))
        {
            return result.ToString("X");
        }

        Debug.Assert(false, $"Value \"{hex}\" not valid at line {CurrentPosition}");

        return String.Empty;
    }
}
