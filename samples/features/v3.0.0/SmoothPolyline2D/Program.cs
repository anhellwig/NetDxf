using netDxf;
using netDxf.Entities;

// polyline points
List<Vector2> points =
[
    new Vector2(0, 0),
    new Vector2(0,5),
    new Vector2(5,2.5),
    new Vector2(10, 5),
    new Vector2(10, 0),
];

// create the polyline
Polyline2D poly = new(points)
{
    // polyline smooth type
    // the resulting smoothed polyline is the same as a Spline of second (Quadratic) or third (Cubic) degree
    // it is recommended to use a Spline entity instead, if you are planning to smooth the polyline
    SmoothType = PolylineSmoothType.Cubic
};
poly.SetConstantWidth(0.5);
//poly.Elevation = 5;
//poly.Normal = new Vector3(0,1,0);

// closing the polyline will generate a closed periodic spline
poly.IsClosed = true;

DxfDocument doc = new();
doc.Entities.Add(poly);

// for testing purposes
// AutoCad uses the $SPLINESEGS header variable as a base number to generate the spline curve that represents the smoothed polyline
// I do not know how exactly this variable is applied, at the moment, when the DXF file is saved,
// the precision used to generate the vertexes that represent the smoothed polyline is
// for open polylines: Precision = $SPLINESEGS * (Number of Vertices - 1),
// for closed polylines: Precision = $SPLINESEGS * Number of Vertices.
Polyline2D testPoly = new(poly.PolygonalVertexes(doc.DrawingVariables.SplineSegs * poly.Vertexes.Count))
{
    IsClosed = poly.IsClosed,
    Color = AciColor.Yellow
};
//doc.Entities.Add(testPoly);

doc.Save("test.dxf");

DxfDocument dxf = DxfDocument.Load("test.dxf");
dxf.Save("test.dxf");
