using netDxf;
using netDxf.Entities;

// create an arc length dimension to measure an arc entity
Arc arc = new(new Vector2(0, 0), 4, 30, 120) { Color = AciColor.Blue };
ArcLengthDimension dim1 = new(arc, 1);

// create an arc length dimension to measure a arc segment of a polyline 2D entity
Polyline2DVertex[] vertexes =
[
    new(new Vector2(10, 0)),
    new(new Vector2(10, 8), 1.0),
    new(new Vector2(8, 10)),
    new(new Vector2(0, 10))
];

Polyline2D polyline = new(vertexes) { Color = AciColor.Red };
ArcLengthDimension dim2 = new(polyline.Vertexes[1], polyline.Vertexes[2], 1);

DxfDocument doc = new();

doc.Entities.Add(arc);
doc.Entities.Add(dim1);

doc.Entities.Add(polyline);
doc.Entities.Add(dim2);

doc.Save("test.dxf");
