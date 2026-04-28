using netDxf;
using netDxf.Blocks;
using netDxf.Entities;
using netDxf.Tables;

DxfDocument dxf = new();
double offset = -0.9;
Vector2 p1 = new(1, 2);
Vector2 p2 = new(2, 6);
Line line1 = new(p1, p2);

DimensionStyle myStyle = new("MyStyle")
{
    DimSuffix = "mm"
};
AlignedDimension dim1 = new(p1, p2, offset, myStyle);

Vector2 p3 = p1 + new Vector2(4, 0);
Vector2 p4 = p2 + new Vector2(4, 0);
Line line2 = new(p3, p4);
AlignedDimension dim2 = new(p3, p4, -offset, myStyle);


Vector2 perp = Vector2.Perpendicular(new Vector2(p2.X, p2.Y) - new Vector2(p1.X, p1.Y));
//dim.Normal = -new Vector3(perp.X, perp.Y, 0.0) ;

XData xdata = new(new ApplicationRegistry("other application"));
xdata.XDataRecord.Add(new XDataRecord(XDataCode.String, "extended data with netDxf"));
xdata.XDataRecord.Add(XDataRecord.OpenControlString);
xdata.XDataRecord.Add(new XDataRecord(XDataCode.String, "Aligned Dimension"));
xdata.XDataRecord.Add(new XDataRecord(XDataCode.Real, 15.5));
xdata.XDataRecord.Add(new XDataRecord(XDataCode.Int32, 350));
xdata.XDataRecord.Add(XDataRecord.CloseControlString);
dim1.XData.Add(xdata);

//dxf.Entities.Add(line1);
//dxf.Entities.Add(line2);
//dxf.Entities.Add(dim1);
//dxf.Entities.Add(dim2);


Block block = new("DimensionBlock");
block.Entities.Add(line1);
block.Entities.Add(line2);
block.Entities.Add(dim1);
block.Entities.Add(dim2);
Insert insert = new(block);
dxf.Entities.Add(insert);

dxf.Save("aligned dimension.dxf");

dxf = DxfDocument.Load("aligned dimension.dxf");
