using netDxf;
using netDxf.Entities;
using netDxf.Tables;
using System.Diagnostics;
using System.Text;

Line line = new(Vector2.Zero, Vector2.UnitX);

ApplicationRegistry appId = new("TestBinaryChunk");

// the extended data binary data (code 1004) is stored in a different way depending if the dxf file is text or binary.
// in text based files as a string of hexadecimal digits, two per binary byte,
// while in binary files the data is stored in chunks of 127 bytes, preceding a byte that defines the number of bytes in the chunk
byte[] data = new byte[325];

// fill up the array with some random data
Random rnd = new();
rnd.NextBytes(data);

XData xdata = new(appId);

// the XDataRecord will store the binary data as a byte array and not as a string as it use to be
xdata.XDataRecord.Add(new XDataRecord(XDataCode.BinaryData, data));
line.XData.Add(xdata);

DxfDocument dxf = new();
dxf.Entities.Add(line);

dxf.Save("BinaryChunkXData.dxf");
dxf.Save("BinaryChunkXData binary.dxf", true);

// some testing
DxfDocument test = DxfDocument.Load("BinaryChunkXData binary.dxf");
Line lineTest = test.Entities.Lines.ElementAt(0);
XDataRecord recordTest = lineTest.XData[appId.Name].XDataRecord[0];
Debug.Assert(recordTest.Code == XDataCode.BinaryData);
byte[] dataText = (byte[])recordTest.Value;

byte[] compare = new byte[127];
Array.Copy(data, compare, 127);

for (int i = 0; i < 127; i++)
{
    Console.WriteLine(dataText[i] == compare[i]);
}

// this is the string as it is saved in text based dxf files
StringBuilder sb = new();
for (int i = 0; i < dataText.Length; i++)
{
    sb.Append(string.Format("{0:X2}", data[i]));
}

Console.WriteLine(sb.ToString());
