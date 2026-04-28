using netDxf;
using netDxf.Entities;

DxfDocument dxf = new()
{
    BuildDimensionBlocks = true
};
Vector2 center = new(1, 2);
double radius = 3;
Circle circle = new(center, radius);

DiametricDimension dim1 = new(circle, 0);
//dim1.TextReferencePoint = new Vector2(2, 4);
//dim1.SetDimensionLinePosition(new Vector2(1, 2));
//dim1.Update();

DiametricDimension dim1p = (DiametricDimension)dim1.Clone();
//dim1p.Update();
DiametricDimension dim2 = new(circle, 45);
DiametricDimension dim3 = new(circle, 90);
DiametricDimension dim4 = new(circle, 120);
DiametricDimension dim5 = new(circle, 180);
DiametricDimension dim6 = new(circle, 220);
DiametricDimension dim7 = new(circle, 270);
DiametricDimension dim8 = new(circle, 330);

dxf.Entities.Add(circle);
dxf.Entities.Add(dim1);
dxf.Entities.Add(dim1p);
dxf.Entities.Add(dim2);
dxf.Entities.Add(dim3);
dxf.Entities.Add(dim4);
dxf.Entities.Add(dim5);
dxf.Entities.Add(dim6);
dxf.Entities.Add(dim7);
dxf.Entities.Add(dim8);
dxf.Save("test1.dxf");

dxf = DxfDocument.Load("test1.dxf");
dxf.BuildDimensionBlocks = true;
foreach (Dimension d in dxf.Entities.Dimensions)
{
    d.Update();
}
dxf.Entities.Add((EntityObject)dim1.Clone());
dxf.Entities.Add((EntityObject)dim2.Clone());
dxf.Entities.Add((EntityObject)dim3.Clone());
dxf.Entities.Add((EntityObject)dim4.Clone());
dxf.Entities.Add((EntityObject)dim5.Clone());
dxf.Entities.Add((EntityObject)dim6.Clone());
dxf.Entities.Add((EntityObject)dim7.Clone());
dxf.Entities.Add((EntityObject)dim8.Clone());

dxf.Save("test2.dxf");
