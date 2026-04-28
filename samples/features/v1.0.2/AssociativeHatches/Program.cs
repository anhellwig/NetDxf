using netDxf;
using netDxf.Entities;
using netDxf.Header;

DxfDocument dxf = new(DxfVersion.AutoCad2010);

Polyline2D poly = new();
poly.Vertexes.Add(new Polyline2DVertex(-10, -10));
poly.Vertexes.Add(new Polyline2DVertex(10, -10));
poly.Vertexes.Add(new Polyline2DVertex(10, 10));
poly.Vertexes.Add(new Polyline2DVertex(-10, 10));
// optionally you can the normal of the polyline, by default it is the UnitZ vector
//poly.Normal = new Vector3(1.0);
poly.IsClosed = true;


HatchBoundaryPath boundary = new(new List<EntityObject> { poly });
HatchPattern pattern = HatchPattern.Line;
pattern.Scale = 10;
pattern.Angle = 45;

// the hatch boundary can be set in the hatch constructor or it can be added later
//Hatch hatch = new Hatch(pattern, new[]{boundary}, true);

Hatch hatch = new(pattern, true);
// you will need to manually set the hatch normal to the boundary normal if it is not the UnitZ,
// to work properly all boundary entities must belong to the same plane
//hatch.Normal = poly.Normal;

// the hatch boundary can be set in the hatch constructor or it can be added later, remember hatches with no boundaries will not be saved
hatch.BoundaryPaths.Add(boundary);
Circle circle = new(Vector2.Zero, 5);
// all boundary entities should have the same normal, by default it is the UnitZ
// the hatch will not handle the normals of the different boundary path, you will have to make sure they all lay on the same plane
//circle.Normal = poly.Normal;

hatch.BoundaryPaths.Add(new HatchBoundaryPath(new List<EntityObject> { circle }));
// when an associative hatch is added to a document the referenced boundary entities will be added too
dxf.Entities.Add(hatch);
dxf.Save("Hatch.dxf");


DxfDocument dxf2 = DxfDocument.Load("Hatch.dxf");
// you can remove boundaries from a hatch
dxf2.Entities.Hatches.ElementAt(0).BoundaryPaths.Remove(dxf2.Entities.Hatches.ElementAt(0).BoundaryPaths[1]);
// and add new ones
Polyline2D p = new();
p.Vertexes.Add(new Polyline2DVertex(-20, -20));
p.Vertexes.Add(new Polyline2DVertex(20, -20));
p.Vertexes.Add(new Polyline2DVertex(20, 20));
p.Vertexes.Add(new Polyline2DVertex(-20, 20));
p.IsClosed = true;
dxf2.Entities.Hatches.ElementAt(0).BoundaryPaths.Add(new HatchBoundaryPath(new List<EntityObject> { p }));
dxf2.Save("Hatch add and remove boundaries.dxf");


DxfDocument dxf3 = DxfDocument.Load("Hatch.dxf");
// unlinking the boundary entities from a hatch will not automatically remove them from the document, you can use the returned list to delete them
// unlinking the boundary will make the hatch non-associative 
List<EntityObject> oldBoundary = dxf3.Entities.Hatches.ElementAt(0).UnLinkBoundary();
dxf3.Entities.Remove(oldBoundary);

// we can recreate the hatch boundary and optionally linking it, thus making it associative,
// if the hatch is associative and belongs to a document the new entities will also be automatically added to the same document
List<EntityObject> newBoundary = dxf3.Entities.Hatches.ElementAt(0).CreateBoundary(true);

dxf3.Save("Hatch new contour.dxf");

DxfDocument dxf4 = DxfDocument.Load("Hatch.dxf");
// if the hatch is associative, it is possible to modify the entities that make the boundary
// for non-associative the list of entities will contain zero items
if (dxf4.Entities.Hatches.ElementAt(0).Associative)
{
    // this will only work for associative hatches
    HatchBoundaryPath path = dxf4.Entities.Hatches.ElementAt(0).BoundaryPaths[0];
    Polyline2D entity = (Polyline2D)path.Entities[0];
    entity.Vertexes[2].Position = new Vector2(15, 15);
    // after modifying the boundary entities, it is necessary to rebuild the edges
    path.Update();
    dxf4.Save("Hatch change boundary.dxf");
}
