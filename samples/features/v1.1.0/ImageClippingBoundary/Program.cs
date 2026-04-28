using netDxf;
using netDxf.Entities;
using netDxf.Objects;
using netDxf.Units;

string imgFile = "./image.jpg";
System.Drawing.Image img = System.Drawing.Image.FromFile(imgFile);
ImageDefinition imageDef = new("MyImage", imgFile, img.Width, img.HorizontalResolution,
    img.Height, img.VerticalResolution, ImageResolutionUnits.Inches)
{
    ResolutionUnits = ImageResolutionUnits.Centimeters
};
double width = imageDef.Width / imageDef.HorizontalResolution;
double height = imageDef.Height / imageDef.VerticalResolution;
Image image = new(imageDef, new Vector2(0, 0), width, height)
{
    Rotation = 30
};


// The coordinates of the clipping boundary are relative to the image with its actual dimensions
// and not to the width and height of its definition.
// This clipping boundary will only show the middle center of the image.
double x = width / 4;
double y = height / 4;
ClippingBoundary clip = new(x, y, 2 * x, 2 * y);
image.ClippingBoundary = clip;

DxfDocument doc = new();
doc.Entities.Add(image);
doc.Save("image.dxf");

DxfDocument test = DxfDocument.Load("image.dxf");
test.Save("test.dxf");
