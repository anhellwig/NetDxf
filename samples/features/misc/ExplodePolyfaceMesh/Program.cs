using netDxf;
using netDxf.Entities;

DxfDocument dxf = DxfDocument.Load("polyface mesh.dxf");
DxfDocument dxfOut = new(dxf.DrawingVariables);
foreach (PolyfaceMesh polyfaceMesh in dxf.Entities.PolyfaceMeshes)
{
    List<EntityObject> entities = polyfaceMesh.Explode();
    dxfOut.Entities.Add(entities);
}

dxfOut.Save("polyface mesh exploded.dxf");
