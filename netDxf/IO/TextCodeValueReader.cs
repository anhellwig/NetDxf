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

namespace netDxf.IO;

internal class TextCodeValueReader :
    ICodeValueReader
{
    private readonly TextReader reader;
    private short code;

    public TextCodeValueReader(TextReader reader)
    {
        this.reader = reader;
        code = 0;
        Value = null;
        CurrentPosition = 0;
    }

    public short Code => code;

    public object Value { get; private set; }

    public long CurrentPosition { get; private set; }

    public void Next()
    {
        string readCode = reader.ReadLine();
        if (readCode == null)
        {
            code = 0;
            Value = DxfObjectCode.EndOfFile;
        }
        else
        {
            CurrentPosition += 1;
            if (!short.TryParse(readCode, NumberStyles.Integer, CultureInfo.InvariantCulture, out code))
            {
                throw new Exception($"Code {code} not valid at line {CurrentPosition}");
            }

            Value = ReadValue(reader.ReadLine());
            CurrentPosition += 1;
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
        return $"{code}:{Value}";
    }

    private object ReadValue(string valueString)
    {
        if (code is >= 0 and <= 9) // string
        {
            return ReadString(valueString);
        }

        if (code is >= 10 and <= 39) // double precision 3D point value
        {
            return ReadDouble(valueString);
        }

        if (code is >= 40 and <= 59) // double precision floating point value
        {
            return ReadDouble(valueString);
        }

        if (code is >= 60 and <= 79) // 16-bit integer value
        {
            return ReadShort(valueString);
        }

        if (code is >= 90 and <= 99) // 32-bit integer value
        {
            return ReadInt(valueString);
        }

        if (code == 100) // string (255-character maximum; less for Unicode strings)
        {
            return ReadString(valueString);
        }

        if (code == 101) // string (255-character maximum; less for Unicode strings). This code is undocumented and seems to affect only the AcdsData in dxf version 2013
        {
            return ReadString(valueString);
        }

        if (code == 102) // string (255-character maximum; less for Unicode strings)
        {
            return ReadString(valueString);
        }

        if (code == 105) // string representing hexadecimal (hex) handle value
        {
            return ReadHex(valueString);
        }

        if (code is >= 110 and <= 119) // double precision floating point value
        {
            return ReadDouble(valueString);
        }

        if (code is >= 120 and <= 129) // double precision floating point value
        {
            return ReadDouble(valueString);
        }

        if (code is >= 130 and <= 139) // double precision floating point value
        {
            return ReadDouble(valueString);
        }

        if (code is >= 140 and <= 149) // double precision scalar floating-point value
        {
            return ReadDouble(valueString);
        }

        if (code is >= 160 and <= 169) // 64-bit integer value
        {
            return ReadLong(valueString);
        }

        if (code is >= 170 and <= 179) // 16-bit integer value
        {
            return ReadShort(valueString);
        }

        if (code is >= 210 and <= 239) // double precision scalar floating-point value
        {
            return ReadDouble(valueString);
        }

        if (code is >= 270 and <= 279) // 16-bit integer value
        {
            return ReadShort(valueString);
        }

        if (code is >= 280 and <= 289) // 16-bit integer value
        {
            return ReadShort(valueString);
        }

        if (code is >= 290 and <= 299) // byte (boolean flag value)
        {
            return ReadBool(valueString);
        }

        if (code is >= 300 and <= 309) // arbitrary text string
        {
            return ReadString(valueString);
        }

        if (code is >= 310 and <= 319) // string representing hex value of binary chunk
        {
            return ReadBytes(valueString);
        }

        if (code is >= 320 and <= 329) // string representing hex handle value
        {
            return ReadHex(valueString);
        }

        if (code is >= 330 and <= 369) // string representing hex object IDs
        {
            return ReadHex(valueString);
        }

        if (code is >= 370 and <= 379) // 16-bit integer value
        {
            return ReadShort(valueString);
        }

        if (code is >= 380 and <= 389) // 16-bit integer value
        {
            return ReadShort(valueString);
        }

        if (code is >= 390 and <= 399) // string representing hex handle value
        {
            return ReadHex(valueString);
        }

        if (code is >= 400 and <= 409) // 16-bit integer value
        {
            return ReadShort(valueString);
        }

        if (code is >= 410 and <= 419) // string
        {
            return ReadString(valueString);
        }

        if (code is >= 420 and <= 429) // 32-bit integer value
        {
            return ReadInt(valueString);
        }

        if (code is >= 430 and <= 439) // string
        {
            return ReadString(valueString);
        }

        if (code is >= 440 and <= 449) // 32-bit integer value
        {
            return ReadInt(valueString);
        }

        if (code is >= 450 and <= 459) // 32-bit integer value
        {
            return ReadInt(valueString);
        }

        if (code is >= 460 and <= 469) // double-precision floating-point value
        {
            return ReadDouble(valueString);
        }

        if (code is >= 470 and <= 479) // string
        {
            return ReadString(valueString);
        }

        if (code is >= 480 and <= 481) // string representing hex handle value
        {
            return ReadHex(valueString);
        }

        if (code == 999) // comment (string)
        {
            return ReadString(valueString);
        }

        if (code is >= 1010 and <= 1059) // double-precision floating-point value
        {
            return ReadDouble(valueString);
        }

        if (code is >= 1000 and <= 1003) // string (same limits as indicated with 0-9 code range)
        {
            return ReadString(valueString);
        }

        if (code == 1004) // string representing hex value of binary chunk
        {
            return ReadBytes(valueString);
        }

        if (code is >= 1005 and <= 1009) // string (same limits as indicated with 0-9 code range)
        {
            return ReadString(valueString);
        }

        if (code is >= 1060 and <= 1070) // 16-bit integer value
        {
            return ReadShort(valueString);
        }

        if (code == 1071) // 32-bit integer value
        {
            return ReadInt(valueString);
        }

        throw new Exception($"Code \"{code}\" not valid at line {CurrentPosition}");
    }

    //private byte ReadByte(string valueString)
    //{
    //    if (byte.TryParse(valueString, NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite, CultureInfo.InvariantCulture, out byte result))
    //    {
    //        return result;
    //    }

    //    Debug.Assert(false, string.Format("Value \"{0}\" not valid at line {1}", valueString, this.currentPosition));

    //    return 0;
    //}

    private byte[] ReadBytes(string valueString)
    {
        List<byte> bytes = [];
        for (int i = 0; i < valueString.Length; i++)
        {
            string hex = string.Concat(valueString[i], valueString[++i]);
            if (byte.TryParse(hex,
                    NumberStyles.AllowHexSpecifier | NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite,
                    CultureInfo.InvariantCulture, out byte result))
            {
                bytes.Add(result);
            }
            else
            {
                Debug.Assert(false, $"Value \"{valueString}\" not valid at line {CurrentPosition}");

                return [];
            }
        }

        return bytes.ToArray();
    }

    private short ReadShort(string valueString)
    {
        if (short.TryParse(valueString, NumberStyles.Integer, CultureInfo.InvariantCulture, out short result))
        {
            return result;
        }

        Debug.Assert(false, $"Value \"{valueString}\" not valid at line {CurrentPosition}");

        return 0;
    }

    private int ReadInt(string valueString)
    {
        if (int.TryParse(valueString, NumberStyles.Integer, CultureInfo.InvariantCulture, out int result))
        {
            return result;
        }

        Debug.Assert(false, $"Value \"{valueString}\" not valid at line {CurrentPosition}");

        return 0;
    }

    private long ReadLong(string valueString)
    {
        if (long.TryParse(valueString, NumberStyles.Integer, CultureInfo.InvariantCulture, out long result))
        {
            return result;
        }

        Debug.Assert(false, $"Value \"{valueString}\" not valid at line {CurrentPosition}");

        return 0;
    }

    private bool ReadBool(string valueString)
    {
        if (byte.TryParse(valueString, NumberStyles.Integer, CultureInfo.InvariantCulture, out byte result))
        {
            return result > 0;
        }

        Debug.Assert(false, $"Value \"{valueString}\" not valid at line {CurrentPosition}");

        return false;
    }

    private double ReadDouble(string valueString)
    {
        if (double.TryParse(valueString, NumberStyles.Float, CultureInfo.InvariantCulture, out double result))
        {
            return result;
        }

        Debug.Assert(false, $"Value \"{valueString}\" not valid at line {CurrentPosition}");

        return 0.0;
    }

    private string ReadString(string valueString)
    {
        return valueString;
    }

    private string ReadHex(string valueString)
    {
        if (long.TryParse(valueString, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out long result))
        {
            return result.ToString("X");
        }

        Debug.Assert(false, $"Value \"{valueString}\" not valid at line {CurrentPosition}");

        return string.Empty;
    }
}
