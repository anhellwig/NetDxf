using netDxf;
using netDxf.Entities;
using netDxf.Tables;

// start and end point of a line expressed in local coordinates
Vector3 start = new(5, 2.5, 0);
Vector3 end = new(8, 6.5, 0);

// local UCS
//UCS ucs = new UCS("MyUCS", new Vector3(-2, -4, 1), Vector3.UnitX, Vector3.UnitZ);
UCS ucs = UCS.FromNormal("MyUCS", new Vector3(-2, -4, 1), new Vector3(1), 30 * MathHelper.DegToRad);

// but the Line entity is always expressed in world coordinates
List<Vector3> wcsPoints = ucs.Transform(new List<Vector3> { start, end }, CoordinateSystem.Object, CoordinateSystem.World);
Line line = new(wcsPoints[0], wcsPoints[1]);

DxfDocument doc = new();

// add the UCS to the document
doc.UCSs.Add(ucs);
// (optional) make ucs the current/active UCS of the drawing
doc.DrawingVariables.CurrentUCS = ucs;

// add the line to the document
doc.Entities.Add(line);

doc.Save("test.dxf");
