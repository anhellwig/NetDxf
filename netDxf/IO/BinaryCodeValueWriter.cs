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
using System.Diagnostics;
using System.IO;

namespace netDxf.IO;

internal class BinaryCodeValueWriter :
    ICodeValueWriter
{
    private readonly BinaryWriter writer;

    public BinaryCodeValueWriter(BinaryWriter writer)
    {
        this.writer = writer;

        // binary DXF file begins with a 22-byte sentinel consisting of the following
        // AutoCAD Binary DXF<CR><LF><SUB><NULL>
        //char[] sentinel = {'A', 'u', 't', 'o', 'C', 'A', 'D', ' ', 'B', 'i', 'n', 'a', 'r', 'y', ' ', 'D', 'X', 'F', '\r', '\n', (char)26, '\0'};
        byte[] sentinel =
        [
            65, 117, 116, 111, 67, 65, 68, 32, 66, 105, 110, 97, 114, 121, 32, 68, 88, 70, 13, 10, 26, 0
        ];
        this.writer.Write(sentinel);

        Code = 0;
        Value = null;
    }

    public short Code { get; private set; }

    public object Value { get; private set; }

    public long CurrentPosition => writer.BaseStream.Position;

    public void Write(short code, object value)
    {
        Code = code;
        writer.Write(code);

        if (code is >= 0 and <= 9) // string
        {
            Debug.Assert(value is string, "Incorrect value type.");
            WriteString((string)value);
        }
        else if (code is >= 10 and <= 39) // double precision 3D point value
        {
            Debug.Assert(value is double, "Incorrect value type.");
            WriteDouble((double)value);
        }
        else if (code is >= 40 and <= 59) // double precision floating point value
        {
            Debug.Assert(value is double, "Incorrect value type.");
            WriteDouble((double)value);
        }
        else if (code is >= 60 and <= 79) // 16-bit integer value
        {
            Debug.Assert(value is short, "Incorrect value type.");
            WriteShort((short)value);
        }
        else if (code is >= 90 and <= 99) // 32-bit integer value
        {
            Debug.Assert(value is int, "Incorrect value type.");
            WriteInt((int)value);
        }
        else if (code == 100) // string (255-character maximum; less for Unicode strings)
        {
            Debug.Assert(value is string, "Incorrect value type.");
            WriteString((string)value);
        }
        else if (code == 101) // string (255-character maximum; less for Unicode strings). This code is undocumented and seems to affect only the AcdsData in dxf version 2013
        {
            Debug.Assert(value is string, "Incorrect value type.");
            WriteString((string)value);
        }
        else if (code == 102) // string (255-character maximum; less for Unicode strings)
        {
            Debug.Assert(value is string, "Incorrect value type.");
            WriteString((string)value);
        }
        else if (code == 105) // string representing hexadecimal (hex) handle value
        {
            Debug.Assert(value is string, "Incorrect value type.");
            WriteString((string)value);
        }
        else if (code is >= 110 and <= 119) // double precision floating point value
        {
            Debug.Assert(value is double, "Incorrect value type.");
            WriteDouble((double)value);
        }
        else if (code is >= 120 and <= 129) // double precision floating point value
        {
            Debug.Assert(value is double, "Incorrect value type.");
            WriteDouble((double)value);
        }
        else if (code is >= 130 and <= 139) // double precision floating point value
        {
            Debug.Assert(value is double, "Incorrect value type.");
            WriteDouble((double)value);
        }
        else if (code is >= 140 and <= 149) // double precision scalar floating-point value
        {
            Debug.Assert(value is double, "Incorrect value type.");
            WriteDouble((double)value);
        }
        else if (code is >= 160 and <= 169) // 64-bit integer value
        {
            Debug.Assert(value is long, "Incorrect value type.");
            WriteLong((long)value);
        }
        else if (code is >= 170 and <= 179) // 16-bit integer value
        {
            Debug.Assert(value is short, "Incorrect value type.");
            WriteShort((short)value);
        }
        else if (code is >= 210 and <= 239) // double precision scalar floating-point value
        {
            Debug.Assert(value is double, "Incorrect value type.");
            WriteDouble((double)value);
        }
        else if (code is >= 270 and <= 279) // 16-bit integer value
        {
            Debug.Assert(value is short, "Incorrect value type.");
            WriteShort((short)value);
        }
        else if (code is >= 280 and <= 289) // 16-bit integer value
        {
            Debug.Assert(value is short, "Incorrect value type.");
            WriteShort((short)value);
        }
        else if (code is >= 290 and <= 299) // byte (boolean flag value)
        {
            Debug.Assert(value is bool, "Incorrect value type.");
            WriteBool((bool)value);
        }
        else if (code is >= 300 and <= 309) // arbitrary text string
        {
            Debug.Assert(value is string, "Incorrect value type.");
            WriteString((string)value);
        }
        else if (code is >= 310 and <= 319) // string representing hex value of binary chunk
        {
            Debug.Assert(value is byte[], "Incorrect value type.");
            WriteBytes((byte[])value);
        }
        else if (code is >= 320 and <= 329) // string representing hex handle value
        {
            Debug.Assert(value is string, "Incorrect value type.");
            WriteString((string)value);
        }
        else if (code is >= 330 and <= 369) // string representing hex object IDs
        {
            Debug.Assert(value is string, "Incorrect value type.");
            WriteString((string)value);
        }
        else if (code is >= 370 and <= 379) // 16-bit integer value
        {
            Debug.Assert(value is short, "Incorrect value type.");
            WriteShort((short)value);
        }
        else if (code is >= 380 and <= 389) // 16-bit integer value
        {
            Debug.Assert(value is short, "Incorrect value type.");
            WriteShort((short)value);
        }
        else if (code is >= 390 and <= 399) // string representing hex handle value
        {
            Debug.Assert(value is string, "Incorrect value type.");
            WriteString((string)value);
        }
        else if (code is >= 400 and <= 409) // 16-bit integer value
        {
            Debug.Assert(value is short, "Incorrect value type.");
            WriteShort((short)value);
        }
        else if (code is >= 410 and <= 419) // string
        {
            Debug.Assert(value is string, "Incorrect value type.");
            WriteString((string)value);
        }
        else if (code is >= 420 and <= 429) // 32-bit integer value
        {
            Debug.Assert(value is int, "Incorrect value type.");
            WriteInt((int)value);
        }
        else if (code is >= 430 and <= 439) // string
        {
            Debug.Assert(value is string, "Incorrect value type.");
            WriteString((string)value);
        }
        else if (code is >= 440 and <= 449) // 32-bit integer value
        {
            Debug.Assert(value is int, "Incorrect value type.");
            WriteInt((int)value);
        }
        else if (code is >= 450 and <= 459) // 32-bit integer value
        {
            Debug.Assert(value is int, "Incorrect value type.");
            WriteInt((int)value);
        }
        else if (code is >= 460 and <= 469) // double-precision floating-point value
        {
            Debug.Assert(value is double, "Incorrect value type.");
            WriteDouble((double)value);
        }
        else if (code is >= 470 and <= 479) // string
        {
            Debug.Assert(value is string, "Incorrect value type.");
            WriteString((string)value);
        }
        else if (code is >= 480 and <= 481) // string representing hex handle value
        {
            Debug.Assert(value is string, "Incorrect value type.");
            WriteString((string)value);
        }
        else if (code == 999) // comment (string)
        {
            throw new Exception(
                $"The comment group, 999, is not used in binary DXF files at byte address {writer.BaseStream.Position}");
        }
        else if (code is >= 1010 and <= 1059) // double-precision floating-point value
        {
            Debug.Assert(value is double, "Incorrect value type.");
            WriteDouble((double)value);
        }
        else if (code is >= 1000 and <= 1003) // string (same limits as indicated with 0-9 code range)
        {
            Debug.Assert(value is string, "Incorrect value type.");
            WriteString((string)value);
        }
        else if (code == 1004) // string representing hex value of binary chunk
        {
            Debug.Assert(value is byte[], "Incorrect value type.");
            WriteBytes((byte[])value);
        }
        else if (code is >= 1005 and <= 1009) // string (same limits as indicated with 0-9 code range)
        {
            Debug.Assert(value is string, "Incorrect value type.");
            WriteString((string)value);
        }
        else if (code is >= 1060 and <= 1070) // 16-bit integer value
        {
            Debug.Assert(value is short, "Incorrect value type.");
            WriteShort((short)value);
        }
        else if (code == 1071) // 32-bit integer value
        {
            Debug.Assert(value is int, "Incorrect value type.");
            WriteInt((int)value);
        }
        else
        {
            throw new Exception($"Code {Code} not valid at byte address {writer.BaseStream.Position}");
        }

        Value = value;
    }

    public void WriteByte(byte value)
    {
        writer.Write(value);
    }

    public void WriteBytes(byte[] value)
    {
        writer.Write((byte)value.Length);
        writer.Write(value);
    }

    public void WriteShort(short value)
    {
        writer.Write(value);
    }

    public void WriteInt(int value)
    {
        writer.Write(value);
    }

    public void WriteLong(long value)
    {
        writer.Write(value);
    }

    public void WriteBool(bool value)
    {
        if (value)
        {
            writer.Write((byte)1);
        }
        else
        {
            writer.Write((byte)0);
        }
    }

    public void WriteDouble(double value)
    {
        writer.Write(value);
    }

    public void WriteString(string value)
    {
        writer.Write(value.ToCharArray());
        writer.Write('\0'); // strings always end with a 0 byte (char NULL)
    }

    public void Flush()
    {
        writer.Flush();
    }

    public override string ToString()
    {
        return $"{Code}:{Value}";
    }
}
