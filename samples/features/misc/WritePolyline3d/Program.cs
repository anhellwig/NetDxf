using netDxf;
using netDxf.Entities;
using netDxf.Tables;

DxfDocument dxf = new();

List<Vector3> vertexes =
[
    new Vector3(0, 0, 0),
    new Vector3(10, 0, 10),
    new Vector3(10, 10, 20),
    new Vector3(0, 10, 30)
];

Polyline3D poly = new(vertexes, true);

XData xdata = new(new ApplicationRegistry("netDxf"));
xdata.XDataRecord.Add(new XDataRecord(XDataCode.String, "extended data with netDxf"));
xdata.XDataRecord.Add(XDataRecord.OpenControlString);
xdata.XDataRecord.Add(new XDataRecord(XDataCode.String, "netDxf polyline3d"));
xdata.XDataRecord.Add(new XDataRecord(XDataCode.Int16, poly.Vertexes.Count));
xdata.XDataRecord.Add(XDataRecord.CloseControlString);

poly.XData.Add(xdata);

dxf.Entities.Add(poly);

dxf.Save("polyline.dxf");
