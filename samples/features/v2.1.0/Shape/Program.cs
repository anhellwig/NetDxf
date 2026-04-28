using netDxf;
using netDxf.Entities;
using netDxf.Tables;

// create the shape style from the file where the shape definitions are stored

ShapeStyle style = new("MyShapeStyle", "shape.shx");
// create the shape entity from the style where the same named "MyShape" is stored (name case is ignored)
Shape shape = new("MyShape", style);

DxfDocument doc = new();
// when a shape is added to a DxfDocument it will be checked that the style associated with the shape,
// actually contains a shape definition with the name specified in the shape constructor, in this case "MyShape"
// this is done reading the SHP file associated with the SHX (compiled SHP) file.
// this SHP must be present in the same folder as the SHX or in one of the support folder defined in the DxfDocument.
// in this case a sub-folder of the executable
doc.SupportFolders.Add("./Support");
doc.Entities.Add(shape);
doc.Save("sample shape.dxf");

// when loading a dxf file that contains shape entities, we need to deal with the same problem when adding a shape entity to the document.
// we need to specified the folder or folder where to look for the SHP file
DxfDocument loaded = DxfDocument.Load("sample shape.dxf", ["./Support"]);
