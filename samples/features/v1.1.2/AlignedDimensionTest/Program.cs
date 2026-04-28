using netDxf;
using netDxf.Entities;

DxfDocument doc = new()
{
    BuildDimensionBlocks = true
};

double offset = 1;
Line line = new(new Vector3(10, 6, 0), new Vector3(1, 3, 0));
AlignedDimension dim = new(line, -offset);

Line line1 = new(new Vector3(0, 0, 0), new Vector3(10, 0, 0));
AlignedDimension dim1 = new(line1, offset);
dim1.SetDimensionLinePosition(new Vector2(20, -2));

Line line2 = new(new Vector3(0, 10, 0), new Vector3(0, 0, 0));
AlignedDimension dim2 = new(line2, offset);

Line line3 = new(new Vector3(0, 0, 0), new Vector3(0, 0, 10));
AlignedDimension dim3 = new(line3, offset, Vector3.UnitY)
{
    Elevation = 1
};

doc.Entities.Add([line, dim, line1, dim1, line2, dim2, line3, dim3]);

doc.Save("test1.dxf");

doc = DxfDocument.Load("test1.dxf");
foreach (Dimension d in doc.Entities.Dimensions)
{
    d.Update();
}
doc.Entities.Add((EntityObject)dim.Clone());
doc.Entities.Add((EntityObject)dim1.Clone());
doc.Entities.Add((EntityObject)dim2.Clone());
doc.Entities.Add((EntityObject)dim3.Clone());
doc.Save("test2.dxf");
