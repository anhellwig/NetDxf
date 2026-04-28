using netDxf;
using netDxf.Entities;
using netDxf.Header;

// They will return true or false if the operation has been carried out successfully or not.
// The Save(string file, DxfVersion dxfVersion) and Load(string file) methods will still raise an exception if they are unable to create the FileStream.
// In Debug mode they will raise any exception that might occur during the whole process.

Line line = new(new Vector3(0, 0, 0), new Vector3(100, 100, 0));

DxfDocument dxf = new();
dxf.Entities.Add(line);
dxf.Save("test.dxf");

// saving to memory stream always use the default constructor, a fixed size stream will not work.
MemoryStream memoryStream = new();
if (!dxf.Save(memoryStream))
{
    throw new Exception("Error saving to memory stream.");
}
// after the save method we need to rewind the stream to its start position
memoryStream.Position = 0;

bool isBinary;
DxfVersion version1 = DxfDocument.CheckDxfFileVersion(memoryStream, out isBinary);
// DxfDocument.CheckDxfFileVersion is a read operation therefore we will need to rewind the stream to its start position
memoryStream.Position = 0;

// loading from memory stream
DxfDocument dxf2 = DxfDocument.Load(memoryStream);
// DxfDocument.CheckDxfFileVersion is a read operation therefore we will need to rewind the stream to its start position
memoryStream.Position = 0;

DxfVersion version2 = DxfDocument.CheckDxfFileVersion(memoryStream, out isBinary);

memoryStream.Close(); // once the stream is not need anymore we need to close the stream

// saving to file stream
FileStream fileStream = new("test fileStream.dxf", FileMode.Create);
if (!dxf2.Save(fileStream, true))
{
    throw new Exception("Error saving to file stream.");
}

fileStream.Close(); // you will need to close the stream manually to avoid file already open conflicts

FileStream fileStreamLoad = new("test fileStream.dxf", FileMode.Open, FileAccess.Read);
DxfDocument dxf3 = DxfDocument.Load(fileStreamLoad);
fileStreamLoad.Close();

DxfDocument dxf4 = DxfDocument.Load("test fileStream.dxf");
