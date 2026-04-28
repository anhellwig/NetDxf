using netDxf;
using netDxf.Entities;
using netDxf.Tables;

DxfDocument dxf = new();

Line line1 = new(new Vector3(-10, -10, 0), new Vector3(10, -10, 0));
Line line2 = new(new Vector3(10, -10, 0), new Vector3(10, 10, 0));
Line line3 = new(new Vector3(10, 10, 0), new Vector3(-10, 10, 0));
Line line4 = new(new Vector3(-10, 10, 0), new Vector3(-10, -10, 0));

List<HatchBoundaryPath> boundary =
[
    new HatchBoundaryPath([line1, line2, line3, line4])
];

Hatch hatch = new(HatchPattern.Line, boundary, true)
{
    Layer = new Layer("hatch")
    {
        Color = AciColor.Red,
        Linetype = Linetype.Dashed
    },
    Elevation = 52
};
hatch.Pattern.Angle = 45;
hatch.Pattern.Scale = 10;
hatch.Normal = new Vector3(1, 1, 1);

XData xdata = new(new ApplicationRegistry("netDxf"));
xdata.XDataRecord.Add(new XDataRecord(XDataCode.String, "extended data with netDxf"));
xdata.XDataRecord.Add(XDataRecord.OpenControlString);
xdata.XDataRecord.Add(new XDataRecord(XDataCode.String, "netDxf hatch"));
xdata.XDataRecord.Add(new XDataRecord(XDataCode.Distance, hatch.Pattern.Scale));
xdata.XDataRecord.Add(new XDataRecord(XDataCode.Real, hatch.Pattern.Angle));
xdata.XDataRecord.Add(XDataRecord.CloseControlString);

hatch.XData.Add(xdata);

//dxf.Entities.Add(line1);
//dxf.Entities.Add(line2);
//dxf.Entities.Add(line3);
//dxf.Entities.Add(line4);
dxf.Entities.Add(hatch);
dxf.Entities.Add(hatch.CreateBoundary(true));

dxf.Save("hatchTest.dxf");
