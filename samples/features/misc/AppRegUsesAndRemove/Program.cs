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

XData xdata1 = new(new ApplicationRegistry("netDxf"));
xdata1.XDataRecord.Add(new XDataRecord(XDataCode.String, "extended data with netDxf"));

poly.XData.Add(xdata1);

dxf.Entities.Add(poly);

Line line = new(new Vector2(10, 5), new Vector2(-10, -5));

ApplicationRegistry myAppReg = new("MyAppReg");
XData xdata2 = new(myAppReg);
xdata2.XDataRecord.Add(new XDataRecord(XDataCode.Distance, Vector3.Distance(line.StartPoint, line.EndPoint)));
line.XData.Add(xdata2);

dxf.Entities.Add(line);

Circle circle = new(Vector3.Zero, 15);
XData xdata3 = new(myAppReg);
xdata3.XDataRecord.Add(new XDataRecord(XDataCode.Real, circle.Radius));
circle.XData.Add(xdata3);

dxf.Entities.Add(circle);

dxf.Save("appreg.dxf");

DxfDocument dxf2 = DxfDocument.Load("appreg.dxf");

// will return false the "MyAppReg" is in use
bool ok;
ok = dxf.ApplicationRegistries.Remove(myAppReg.Name);
dxf.Entities.Remove(line);
dxf.Entities.Remove(circle);
// "MyAppReg" is not used anymore
List<DxfObjectReference> uses = dxf.ApplicationRegistries.GetReferences(myAppReg.Name);
// it is safe to delete it
ok = dxf.ApplicationRegistries.Remove(myAppReg.Name);

// we can even make a full cleanup
dxf.ApplicationRegistries.Clear();

dxf.Save("appreg2.dxf");
