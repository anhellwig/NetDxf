using netDxf;
using netDxf.Entities;
using netDxf.Objects;
using netDxf.Units;

// a square bitmap
string imgFile = "image.jpg";
System.Drawing.Image img = System.Drawing.Image.FromFile(imgFile);
ImageDefinition imageDefinition = new("MyImage", imgFile, img.Width, img.HorizontalResolution, img.Height, img.VerticalResolution, ImageResolutionUnits.Inches);

// image with the same aspect ratio as the original bitmap
Image image1 = new(imageDefinition, Vector2.Zero, 360, 360 * (imageDefinition.Height / imageDefinition.Width));
// image stretched not the same aspect ratio as the original bitmap
Image image2 = new(imageDefinition, new Vector2(0, 500), 200, 100);
image2.ClippingBoundary = new ClippingBoundary(new Vector2(0, 0), new Vector2(image2.Definition.Width * 0.5, image2.Definition.Height * 0.5));
image2.Clipping = true;
// image copy of image1, later we will change its position and size
Image image3 = (Image)image1.Clone();
DxfDocument doc = new();
doc.Entities.Add(image1);
doc.Entities.Add(image2);
// change the position of image3
image3.Position = new Vector3(500, 0, 0);
// resize image3, double the size
image3.Width *= 2;
image3.Height *= 2;

// the image boundary vertexes are in local coordinates in pixels
Vector2[] wcsBoundary =
[
    new(image3.Definition.Width*0.5,0),
    new(image3.Definition.Width,image3.Definition.Height*0.5),
    new(image3.Definition.Width*0.5,image3.Definition.Height),
    new(0,image3.Definition.Height*0.5)
];

image3.ClippingBoundary = new ClippingBoundary(wcsBoundary);
image3.Clipping = true;
doc.Entities.Add(image3);

//Vector2[] woVertexes =
//{
//    new Vector2(180,0),
//    new Vector2(360,180),
//    new Vector2(180,360),
//    new Vector2(0,180)
//};
//Wipeout wipeout = new Wipeout(woVertexes);
Wipeout wipeout = new(0, 0, 180, 180);
doc.Entities.Add(wipeout);
doc.Save("test.dxf");
