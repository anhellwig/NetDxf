using netDxf;
using netDxf.Blocks;
using netDxf.Entities;
using netDxf.Header;

double offset = 7.5;

Line line1 = new(new Vector2(1, 2), new Vector2(6, 0));
Line line2 = new(new Vector2(2, 1), new Vector2(4, 5));

Angular2LineDimension dim = new(line1, line2, offset);

DxfDocument dxf = new();
//dxf.Entities.Add(line1);
//dxf.Entities.Add(line2);
//dxf.Entities.Add(dim);

Block block = new("DimensionBlock");
block.Entities.Add(line1);
block.Entities.Add(line2);
block.Entities.Add(dim);
Insert insert = new(block);

dxf.Entities.Add(insert);

dxf.Save("angular 2 line dimension.dxf");
dxf = DxfDocument.Load("angular 2 line dimension.dxf");
dxf.DrawingVariables.AcadVer = DxfVersion.AutoCad2010;
dxf.Save("angular 2 line dimension.dxf");
