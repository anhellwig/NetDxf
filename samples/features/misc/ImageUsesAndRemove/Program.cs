using netDxf;
using netDxf.Blocks;
using netDxf.Entities;
using netDxf.Objects;
using netDxf.Units;

string imgFile1 = "img/image01.jpg";
System.Drawing.Image img1 = System.Drawing.Image.FromFile(imgFile1);
ImageDefinition imageDef1 = new("MyImage", imgFile1, img1.Width, img1.HorizontalResolution, img1.Height, img1.VerticalResolution, ImageResolutionUnits.Inches);
Image image1 = new(imageDef1, Vector3.Zero, 10, 10);

string imgFile2 = "img/image02.jpg";
System.Drawing.Image img2 = System.Drawing.Image.FromFile(imgFile2);
ImageDefinition imageDef2 = new("MyImage", imgFile2, img2.Width, img2.HorizontalResolution, img2.Height, img2.VerticalResolution, ImageResolutionUnits.Inches);

Image image2 = new(imageDef2, new Vector3(0, 220, 0), 10, 10);
Image image3 = new(imageDef2, image2.Position + new Vector3(280, 0, 0), 10, 10);

Block block = new("MyImageBlock");
block.Entities.Add(image1);

Insert insert = new(block);

DxfDocument dxf = new();
dxf.Entities.Add(insert);
dxf.Entities.Add(image2);
dxf.Entities.Add(image3);
dxf.Save("test netDxf.dxf");


dxf.Entities.Remove(insert);
dxf.Blocks.Remove(insert.Block.Name);
// imageDef1 has no references in the document
List<DxfObjectReference> uses = dxf.ImageDefinitions.GetReferences(imageDef1);
dxf.Save("test netDxf with unreferenced imageDef.dxf");
dxf = DxfDocument.Load("test netDxf with unreferenced imageDef.dxf");

// once we have removed the insert and then the block that contained image1 we don't have more references to imageDef1
dxf.ImageDefinitions.Remove(imageDef1.Name);
dxf.Save("test netDxf with deleted imageDef.dxf");
