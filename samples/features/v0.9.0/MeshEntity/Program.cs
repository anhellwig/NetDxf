// construct a simple cube (see the AutoCad documentation for more information about creating meshes)

// the mesh data is always defined at level 0 (no subdivision)
// 8 vertexes
using netDxf;
using netDxf.Entities;
using netDxf.Tables;

List<Vector3> vertexes =
[
    new Vector3(-5, -5, -5),
    new Vector3(5, -5, -5),
    new Vector3(5, 5, -5),
    new Vector3(-5, 5, -5),
    new Vector3(-5, -5, 5),
    new Vector3(5, -5, 5),
    new Vector3(5, 5, 5),
    new Vector3(-5, 5, 5)
];

//6 faces
List<int[]> faces =
[
    [0, 3, 2, 1],
    [0, 1, 5, 4],
    [1, 2, 6, 5],
    [2, 3, 7, 6],
    [0, 4, 7, 3],
    [4, 5, 6, 7]
];


// the list of edges is optional and only really needed when applying creases values to them
// crease negative values will sharpen the edge independently of the subdivision level. Any negative crease value will be reseted as -1.
// by default edge creases are set to 0.0 (no edge sharpening)
List<MeshEdge> edges =
[
    new MeshEdge(0, 1),
    new MeshEdge(1, 2),
    new MeshEdge(2, 3),
    new MeshEdge(3, 0),
    new MeshEdge(4, 5, -1.0),
    new MeshEdge(5, 6, -1.0),
    new MeshEdge(6, 7, -1.0),
    new MeshEdge(7, 4, -1.0),
    new MeshEdge(0, 4),
    new MeshEdge(1, 5),
    new MeshEdge(2, 6),
    new MeshEdge(3, 7)
];
Mesh mesh = new(vertexes, faces, edges)
{
    SubdivisionLevel = 3
};

DxfDocument dxf = new();

ApplicationRegistry newAppReg = dxf.ApplicationRegistries.Add(new ApplicationRegistry("netDxf"));

XData xdata = new(newAppReg);
xdata.XDataRecord.Add(new XDataRecord(XDataCode.String, "xdata string sample"));
xdata.XDataRecord.Add(new XDataRecord(XDataCode.Int32, 50000));
mesh.XData.Add(xdata);

dxf.Entities.Add(mesh);

dxf.Save("mesh.dxf");

//dxf = DxfDocument.Load("mesh.dxf");

dxf = DxfDocument.Load(@"..\samples\RenderMode2.dxf");
//dxf.DrawingVariables.AcadVer = DxfVersion.AutoCad2004;
//dxf.Viewport.RenderMode = RenderMode.HiddenLine;
//dxf.Viewports[0].RenderMode = RenderMode.GouraudShadedWithWireframe;

dxf.Save("mesh2.dxf");
