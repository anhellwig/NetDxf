using netDxf;
using netDxf.Entities;
using netDxf.Tables;

DxfDocument dxf = new();
//polyline
Polyline2DVertex polyVertex;
List<Polyline2DVertex> polyVertexes = [];
polyVertex = new Polyline2DVertex(new Vector2(-50, -23.5))
{
    Bulge = 1.33
};
polyVertexes.Add(polyVertex);
polyVertex = new Polyline2DVertex(new Vector2(34.8, -42.7));
polyVertexes.Add(polyVertex);
polyVertex = new Polyline2DVertex(new Vector2(65.3, 54.7))
{
    Bulge = -0.47
};
polyVertexes.Add(polyVertex);
polyVertex = new Polyline2DVertex(new Vector2(-48.2, 42.5));
polyVertexes.Add(polyVertex);
Polyline2D polyline2d = new(polyVertexes, false)
{
    Layer = new Layer("polyline2d")
};
polyline2d.Layer.Color.Index = 5;
polyline2d.Normal = new Vector3(1, 1, 1);
polyline2d.Elevation = 100.0f;

dxf.Entities.Add(polyline2d);
dxf.Entities.Add(polyline2d.Explode());

dxf.Save("explode.dxf");
