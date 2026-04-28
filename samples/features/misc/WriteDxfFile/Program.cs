using netDxf;
using netDxf.Blocks;
using netDxf.Entities;
using netDxf.Header;
using netDxf.Tables;

DxfDocument dxf = new();

//arc
Arc arc = new(new Vector3(10, 10, 0), 10, 45, 135)
{
    Layer = new Layer("arc")
};
arc.Layer.Color.Index = 1;
dxf.Entities.Add(arc);

//xData sample
XData xdata = new(new ApplicationRegistry("netDxf"));
xdata.XDataRecord.Add(new XDataRecord(XDataCode.String, "extended data with netDxf"));
xdata.XDataRecord.Add(XDataRecord.OpenControlString);
xdata.XDataRecord.Add(new XDataRecord(XDataCode.WorldSpacePositionX, 0));
xdata.XDataRecord.Add(new XDataRecord(XDataCode.WorldSpacePositionY, 0));
xdata.XDataRecord.Add(new XDataRecord(XDataCode.WorldSpacePositionZ, 0));
xdata.XDataRecord.Add(XDataRecord.CloseControlString);

XData xdata2 = new(new ApplicationRegistry("other application"));
xdata2.XDataRecord.Add(new XDataRecord(XDataCode.String, "extended data with netDxf"));
xdata2.XDataRecord.Add(XDataRecord.OpenControlString);
xdata2.XDataRecord.Add(new XDataRecord(XDataCode.String, "string record"));
xdata2.XDataRecord.Add(new XDataRecord(XDataCode.Real, 15.5));
xdata2.XDataRecord.Add(new XDataRecord(XDataCode.Int32, 350));
xdata2.XDataRecord.Add(XDataRecord.CloseControlString);

//circle
Vector3 extrusion = new(1, 1, 1);
Vector3 centerWCS = new(1, 1, 1);
Vector3 centerOCS = MathHelper.Transform(centerWCS,
    extrusion,
    CoordinateSystem.World,
    CoordinateSystem.Object);

Circle circle = new(centerOCS, 5)
{
    Layer = new Layer("circle with spaces")
    {
        Color = AciColor.Yellow
    },
    Linetype = Linetype.Dashed,
    Normal = extrusion
};
circle.XData.Add(xdata);
circle.XData.Add(xdata2);

dxf.Entities.Add(circle);

//points
Point point1 = new(new Vector3(-3, -3, 0))
{
    Layer = new Layer("point"),
    Color = new AciColor(30)
};
Point point2 = new(new Vector3(1, 1, 1))
{
    Layer = point1.Layer
};
point2.Layer.Color.Index = 9;
point2.Normal = new Vector3(1, 1, 1);
dxf.Entities.Add(point1);
dxf.Entities.Add(point2);

//3dface
Face3D face3D = new(new Vector3(-5, -5, 5),
    new Vector3(5, -5, 5),
    new Vector3(5, 5, 5),
    new Vector3(-5, 5, 5))
{
    Layer = new Layer("3dface")
};
face3D.Layer.Color.Index = 3;
dxf.Entities.Add(face3D);

//polyline
Polyline2DVertex polyVertex;
List<Polyline2DVertex> polyVertexes = [];
polyVertex = new Polyline2DVertex(new Vector2(-50, -50))
{
    StartWidth = 2
};
polyVertexes.Add(polyVertex);
polyVertex = new Polyline2DVertex(new Vector2(50, -50))
{
    StartWidth = 1
};
polyVertexes.Add(polyVertex);
polyVertex = new Polyline2DVertex(new Vector2(50, 50))
{
    Bulge = 1
};
polyVertexes.Add(polyVertex);
polyVertex = new Polyline2DVertex(new Vector2(-50, 50));
polyVertexes.Add(polyVertex);
Polyline2D polyline2d = new(polyVertexes, true)
{
    Layer = new Layer("polyline2D")
};
polyline2d.Layer.Color.Index = 5;
polyline2d.Normal = new Vector3(1, 1, 1);
polyline2d.Elevation = 100.0f;
dxf.Entities.Add(polyline2d);

//lightweight polyline
List<Polyline2DVertex> lwVertexes = [];
polyVertex = new Polyline2DVertex(new Vector2(-25, -25))
{
    StartWidth = 2
};
lwVertexes.Add(polyVertex);
polyVertex = new Polyline2DVertex(new Vector2(25, -25))
{
    StartWidth = 1
};
lwVertexes.Add(polyVertex);
polyVertex = new Polyline2DVertex(new Vector2(25, 25))
{
    Bulge = 1
};
lwVertexes.Add(polyVertex);
polyVertex = new Polyline2DVertex(new Vector2(-25, 25));
lwVertexes.Add(polyVertex);
Polyline2D polyline2D = new(lwVertexes, true)
{
    Layer = new Layer("polyline2D")
};
polyline2D.Layer.Color.Index = 5;
polyline2D.Normal = new Vector3(1, 1, 1);
polyline2D.Elevation = 100.0f;
dxf.Entities.Add(polyline2D);

// polyfaceMesh
List<Vector3> meshVertexes =
[
    new Vector3(0, 0, 0),
    new Vector3(10, 0, 0),
    new Vector3(10, 10, 0),
    new Vector3(5, 15, 0),
    new Vector3(0, 10, 0)
];
List<short[]> faces =
[
    [1, 2, -3],
    [-1, 3, -4],
    [-1, 4, 5]
];

PolyfaceMesh mesh = new(meshVertexes, faces)
{
    Layer = new Layer("polyface mesh")
};
mesh.Layer.Color.Index = 104;
dxf.Entities.Add(mesh);

//line
Line line = new(new Vector3(0, 0, 0), new Vector3(10, 10, 10))
{
    Layer = new Layer("line")
};
line.Layer.Color.Index = 6;
dxf.Entities.Add(line);

//3d polyline
Vector3 vertex;
List<Vector3> vertexes = [];
vertex = new Vector3(-50, -50, 0);
vertexes.Add(vertex);
vertex = new Vector3(50, -50, 10);
vertexes.Add(vertex);
vertex = new Vector3(50, 50, 25);
vertexes.Add(vertex);
vertex = new Vector3(-50, 50, 50);
vertexes.Add(vertex);
Polyline3D polyline3D = new(vertexes, true)
{
    Layer = new Layer("polyline3D")
};
polyline3D.Layer.Color.Index = 24;
dxf.Entities.Add(polyline3D);

//block definition
Block block = new("TestBlock");
block.Entities.Add(new Line(new Vector3(-5, -5, 5), new Vector3(5, 5, 5)));
block.Entities.Add(new Line(new Vector3(5, -5, 5), new Vector3(-5, 5, 5)));

//insert
Insert insert = new(block, new Vector3(5, 5, 5))
{
    Layer = new Layer("insert")
};
insert.Layer.Color.Index = 4;
dxf.Entities.Add(insert);

//text
TextStyle style = new("True type font", "Arial.ttf");
Text text = new("Hello world!", Vector3.Zero, 10.0f, style)
{
    Layer = new Layer("text")
};
text.Layer.Color.Index = 8;
text.Alignment = TextAlignment.TopRight;
dxf.Entities.Add(text);

dxf.DrawingVariables.AcadVer = DxfVersion.AutoCad2010;
dxf.Save("AutoCad2010.dxf");
dxf.DrawingVariables.AcadVer = DxfVersion.AutoCad2007;
dxf.Save("AutoCad2007.dxf");
dxf.DrawingVariables.AcadVer = DxfVersion.AutoCad2004;
dxf.Save("AutoCad2004.dxf");
dxf.DrawingVariables.AcadVer = DxfVersion.AutoCad2000;
dxf.Save("AutoCad2000.dxf");
dxf = DxfDocument.Load("AutoCad2000.dxf");
dxf.Save("AutoCad2000 result.dxf");
