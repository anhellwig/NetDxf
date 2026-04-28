using netDxf;
using netDxf.Entities;
using netDxf.Header;

// Binary dxf files preserve the accuracy of the drawing while text dxf files are saved with 17 decimals.
// Binary dxf files are 4-5 times faster to write, while reading is just a little faster.
// Binary dxf files take about 20% less file space.

DxfDocument dxf = new()
{
    // optionally you can give a name to de document
    Name = "Binary dxf"
};
Line line = new(Vector3.Zero, new Vector3(10));
dxf.Entities.Add(line);


// To save a document as a binary dxf just set the isBinary parameter to true, by default it will always be saved as a text based dxf 
// you can use the document name as tha file name, or just give another one.
string file = dxf.Name + ".dxf";

// Handling with error checking of the saving process
bool ok = dxf.Save(file, true);
if (ok)
{
    Console.WriteLine("The file \"{0}\" has been correctly saved.", file);
}
else
{
    Console.WriteLine("Fatal error while saving \"{0}\".", file); 
}

Console.WriteLine();

// Handling with error checking of the loading process

// check if the file exists
if (!File.Exists(file))
{
    Console.WriteLine("The file \"{0}\" does not exists.", file);
}
else
{
    bool isBinary;
    DxfVersion version = DxfDocument.CheckDxfFileVersion(file, out isBinary);

    // netDxf only supports AutoCad2000 and above.
    if (version >= DxfVersion.AutoCad2000)
    {
        // To load a binary dxf nothing needs to be done, the reader will detect the correct type.
        DxfDocument load = DxfDocument.Load(file);
        if (load == null)
        {
            Console.WriteLine("Fatal error while loading \"{0}\".", file);
        }
        else
        {
            //when a document is loaded the file name without extension is used as the document name
            Console.WriteLine("The file \"{0}\" version {1} has been correctly loaded.\n\tBinary? {2}", file, version, isBinary);
        }
    }
    else
    {
        if (version == DxfVersion.Unknown)
        {
            Console.WriteLine("The file \"{0}\" is not a dxf.", file);
        }
        else
        {
            Console.WriteLine("Dxf file \"{0}\" version {1} is not supported, only AutoCad2000 and above.", file, version);
        }
    }
}
