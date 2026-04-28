using netDxf;
using netDxf.Entities;

// Now it should be possible to hold multiple documents in the same stream.
// The only thing we need to keep track its the start position of the documents in the stream

// first document
DxfDocument dxf1 = new();
dxf1.Entities.Add(new Line(new Vector3(0, 0, 0), new Vector3(100, 100, 0)));

// second document
DxfDocument dxf2 = new();
dxf2.Entities.Add(new Line(new Vector3(0, 100, 0), new Vector3(100, 0, 0)));

// both documents will be stored in the same memory stream
// saving to memory stream always use the default constructor, a fixed size stream will not work.
MemoryStream memoryStream = new();

// save first document and its start position
long dxf1StartPosition = memoryStream.Position;
if (!dxf1.Save(memoryStream))
{
    throw new Exception("Error saving to memory stream.");
}

// save second document and its start position
long dxf2StartPosition = memoryStream.Position;
if (!dxf2.Save(memoryStream))
{
    throw new Exception("Error saving to memory stream.");
}

// testing reading each document from the memory stream and saving them in external dxf files
// we must correctly set the stream position to the beginning of each document

// set the start position of the first document and read
memoryStream.Position = dxf1StartPosition;
DxfDocument doc1 = DxfDocument.Load(memoryStream);
doc1.Save("doc1.dxf");

// set the start position of the second document and read
memoryStream.Position = dxf2StartPosition;
DxfDocument doc2 = DxfDocument.Load(memoryStream);
doc2.Save("doc2.dxf");
