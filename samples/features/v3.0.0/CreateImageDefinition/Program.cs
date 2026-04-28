using netDxf;
using netDxf.Entities;
using netDxf.Objects;
using netDxf.Units;

// The Image entity constructors "public ImageDefinition(string file)" and "public ImageDefinition(string name, string file)"
// to avoid the use of the additional System.Drawing.Common.dll library.
// In this case the System.Drawing.Common.dll has been used, but you can opt for other of your choice.
// Load an external bitmap file to fill up the parameters required by the generic netDxf.Entities.Image constructor,
// Remember to use bitmap formats compatible with AutoCad.
string imgFile = "image.jpg";
System.Drawing.Image img = System.Drawing.Image.FromFile(imgFile);
ImageDefinition imageDefinition = new("MyImage", imgFile, img.Width, img.HorizontalResolution, img.Height, img.VerticalResolution, ImageResolutionUnits.Inches);
Image image = new(imageDefinition, Vector2.Zero, 100, 100);

// The old constructors for the ImageDefinition class will only be available when using the .NET Framework
//ImageDefinition imgDef = new ImageDefinition(imgFile);

DxfDocument test = new();
// All related shortcuts to the place where the entities are really stored are done through the Entities property of the DxfDocument
test.Entities.Add(image);

test.Save("test.dxf");
