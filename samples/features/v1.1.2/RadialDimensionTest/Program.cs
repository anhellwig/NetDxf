using netDxf;
using netDxf.Entities;

DxfDocument dxf = new()
{
    BuildDimensionBlocks = true
};
Vector3 center = new(1, 2, 0);
double radius = 3;
Circle circle = new(center, radius);

RadialDimension dim1 = new(circle, 0);
//dim1.SetDimensionLinePosition(new Vector2(5, 2));

RadialDimension dim2 = new(circle, 45);
RadialDimension dim3 = new(circle, 90);
RadialDimension dim4 = new(circle, 120);
RadialDimension dim5 = new(circle, 180);
RadialDimension dim6 = new(circle, 220);
RadialDimension dim7 = new(circle, 270);
RadialDimension dim8 = new(circle, 330);

dxf.Entities.Add(circle);
dxf.Entities.Add(dim1);
//dxf.Entities.Add(dim2);
//dxf.Entities.Add(dim3);
//dxf.Entities.Add(dim4);
//dxf.Entities.Add(dim5);
//dxf.Entities.Add(dim6);
//dxf.Entities.Add(dim7);
//dxf.Entities.Add(dim8);
dxf.Save("test1.dxf");

dxf = DxfDocument.Load("test1.dxf");
dxf.BuildDimensionBlocks = true;
foreach (var d in dxf.Entities.Dimensions)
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
