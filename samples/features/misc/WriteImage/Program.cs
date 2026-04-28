using netDxf;
using netDxf.Blocks;
using netDxf.Entities;
using netDxf.Header;
using netDxf.Objects;
using netDxf.Tables;
using netDxf.Units;

string imgFile1 = "img/image01.jpg";
System.Drawing.Image img1 = System.Drawing.Image.FromFile(imgFile1);
ImageDefinition imageDef1 = new("MyImage", imgFile1, img1.Width, img1.HorizontalResolution, img1.Height, img1.VerticalResolution, ImageResolutionUnits.Inches);
Image image = new(imageDef1, Vector3.Zero, 10, 10);

XData xdata1 = new(new ApplicationRegistry("netDxf"));
xdata1.XDataRecord.Add(new XDataRecord(XDataCode.String, "xData image position"));
xdata1.XDataRecord.Add(XDataRecord.OpenControlString);
xdata1.XDataRecord.Add(new XDataRecord(XDataCode.WorldSpacePositionX, image.Position.X));
xdata1.XDataRecord.Add(new XDataRecord(XDataCode.WorldSpacePositionY, image.Position.Y));
xdata1.XDataRecord.Add(new XDataRecord(XDataCode.WorldSpacePositionZ, image.Position.Z));
xdata1.XDataRecord.Add(XDataRecord.CloseControlString);
image.XData.Add(xdata1);

//image.Normal = new Vector3(1, 1, 1);
//image.Rotation = 30;

// you can pass a name that must be unique for the image definiton, by default it will use the file name without the extension
string imgFile2 = "img/image02.jpg";
System.Drawing.Image img2 = System.Drawing.Image.FromFile(imgFile2);
ImageDefinition imageDef2 = new("MyImage", imgFile2, img2.Width, img2.HorizontalResolution, img2.Height, img2.VerticalResolution, ImageResolutionUnits.Inches);

Image image2 = new(imageDef2, new Vector3(0, 150, 0), 10, 10);
Image image3 = new(imageDef2, new Vector3(150, 150, 0), 10, 10);

// clipping boundary definition in local coordinates
ClippingBoundary clip = new(100, 100, 500, 300);
image.ClippingBoundary = clip;
// set to null to restore the default clipping boundary (full image)
image.ClippingBoundary = null;

// images can be part of a block definition
Block block = new("ImageBlock");
block.Entities.Add(image2);
block.Entities.Add(image3);
Insert insert = new(block, new Vector3(0, 100, 0));

DxfDocument dxf = new();

dxf.Entities.Add(image);
//dxf.Entities.Add(image2);
//dxf.Entities.Add(image3);
dxf.Entities.Add(insert);

dxf.Save("image.dxf");
dxf = DxfDocument.Load("image.dxf");
dxf.DrawingVariables.AcadVer = DxfVersion.AutoCad2010;
dxf.Save("test.dxf");

//dxf.Entities.Remove(image2);
//dxf.Save("image2.dxf");
//dxf.Entities.Remove(image3);
//dxf.Entities.Remove(image);
//dxf.Save("image3.dxf");
