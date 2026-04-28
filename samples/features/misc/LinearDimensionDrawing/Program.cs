using netDxf;
using netDxf.Entities;
using netDxf.Tables;

DxfDocument dxf = new()
{
    BuildDimensionBlocks = true
};

Vector3 p1 = new(0, 0, 0);
Vector3 p2 = new(5, 5, 0);
Line line = new(p2, p1);

dxf.Entities.Add(line);

DimensionStyle myStyle = new("MyStyle")
{
    DimSuffix = "mm",
    LengthPrecision = 2
};
double offset = 7;
LinearDimension dimX = new(line, offset, 0.0, Vector3.UnitZ, myStyle);
dimX.Rotation += 30.0;
dimX.Update();
LinearDimension dimY = new(line, offset, 90.0, Vector3.UnitZ, myStyle);
dimY.Rotation += 30.0;
dimY.Update();

XData xdata = new(new ApplicationRegistry("other application"));
xdata.XDataRecord.Add(new XDataRecord(XDataCode.String, "extended data with netDxf"));
xdata.XDataRecord.Add(XDataRecord.OpenControlString);
xdata.XDataRecord.Add(new XDataRecord(XDataCode.String, "Linear Dimension"));
xdata.XDataRecord.Add(new XDataRecord(XDataCode.Real, 15.5));
xdata.XDataRecord.Add(new XDataRecord(XDataCode.Int32, 350));
xdata.XDataRecord.Add(XDataRecord.CloseControlString);
dimX.XData.Add(xdata);
dimY.XData.Add(xdata);
dxf.Entities.Add(dimX);
dxf.Entities.Add(dimY);
dxf.Save("linear dimension.dxf");
// dxf = DxfDocument.Load("linear dimension.dxf");
