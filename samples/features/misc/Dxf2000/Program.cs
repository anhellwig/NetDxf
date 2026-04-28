using netDxf;
using netDxf.Entities;
using netDxf.Tables;

DxfDocument dxf = new();

Line line = new(new Vector3(0, 0, 0), new Vector3(5, 5, 5))
{
    Layer = new Layer("line")
};
line.Layer.Color.Index = 6;

dxf.Entities.Add(line);

dxf.Save("test2000.dxf");
