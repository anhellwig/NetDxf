using netDxf;
using netDxf.Entities;

// vertexes of the light weight polyline, they are defined in OCS (Object Coordinate System)
Polyline2DVertex v1 = new(1, -5);
Polyline2DVertex v2 = new(-3, 2);
Polyline2DVertex v3 = new(8, 15);

Polyline2D lwp = new(new List<Polyline2DVertex> { v1, v2, v3 }, false)
{
    // the normal will define the plane where the polyline is defined
    Normal = new Vector3(1, 1, 0),
    // the entity elevation defines the z vector of the vertexes along the entity normal
    Elevation = 2.5
};

DxfDocument dxf = new();
dxf.Entities.Add(lwp);
dxf.Save("OCStoWCS.dxf");

// if you want to convert the vertexes of the polyline to WCS (World Coordinate System), you can
Vector3 v1OCS = new(v1.Position.X, v1.Position.Y, lwp.Elevation);
Vector3 v2OCS = new(v2.Position.X, v2.Position.Y, lwp.Elevation);
Vector3 v3OCS = new(v3.Position.X, v3.Position.Y, lwp.Elevation);
List<Vector3> vertexesWCS = MathHelper.Transform(new List<Vector3> { v1OCS, v2OCS, v3OCS }, lwp.Normal, CoordinateSystem.Object, CoordinateSystem.World);
