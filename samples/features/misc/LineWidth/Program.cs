using netDxf;
using netDxf.Entities;

// the line thickness works as expected, according to the AutoCAD way of doing things
Line thickLine = new(new Vector3(0, 10, 0), new Vector3(10, 20, 0));

// when you assign a thickness to a line, the result is like a wall, it is like a 3d face whose vertexes are defined by the
// start and end points of the line and the thickness along the normal of the line.
thickLine.Thickness = 5;

// maybe what you are trying to do is create a line with a width (something that we can read it as a line with thickness), the only way to do this is to create a polyline
// the kind of result you will get if you give a width to a 2d polyline 
// you can only give a width to a vertex of a Polyline2D
Polyline2D widthLine = new();
Polyline2DVertex startVertex = new(new Vector2(0, 0));
Polyline2DVertex endVertex = new(new Vector2(10, 10));
widthLine.Vertexes.AddRange([startVertex, endVertex]);

// the easy way to give a constant width to a polyline, but you can also give a polyline width by vertex
// SetConstantWidth is a sort cut that will assign the given value to every start width and end width of every vertex of the polyline
widthLine.SetConstantWidth(0.5);

DxfDocument dxf = new();

// add the entities to the document (both of them to see the difference)
dxf.Entities.Add(thickLine);
dxf.Entities.Add(widthLine);

dxf.Save("line width.dxf");
