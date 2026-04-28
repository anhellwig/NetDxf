using netDxf;
using netDxf.Entities;

DxfDocument dxf = new();

Face3D face3D = new()
{
    FirstVertex = new Vector3(0, 0, 0),
    SecondVertex = new Vector3(1, 0, 0),
    ThirdVertex = new Vector3(1, 1, 0),
    FourthVertex = new Vector3(0, 1, 0)
};
dxf.Entities.Add(face3D);

dxf.Save("face.dxf");
dxf = DxfDocument.Load("face.dxf");
dxf.Save("face return.dxf");
