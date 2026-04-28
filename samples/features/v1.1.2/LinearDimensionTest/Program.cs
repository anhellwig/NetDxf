using netDxf;
using netDxf.Entities;
using netDxf.Tables;

DxfDocument doc = new()
{
    BuildDimensionBlocks = true
};

Vector3 p1 = new(-5, 5, 0);
Vector3 p2 = new(5, -5, 0);

//Vector3 p1 = new Vector3(-5, -5, 0);
//Vector3 p2 = new Vector3(5, 5, 0);

Line line1 = new(p1, p2)
{
    Layer = new Layer("Reference line")
    {
        Color = AciColor.Green
    }
};
doc.Entities.Add(line1);

double offset = 6;
LinearDimension dimX1 = new(line1, offset, 0);
dimX1.SetDimensionLinePosition(new Vector2(6, 6));
dimX1.UserText = "My Value: <>\\XSecondLine";
LinearDimension dimY1 = new(line1, offset, 90);
LinearDimension dim5 = new(line1, offset, 180);
LinearDimension dim6 = new(line1, offset, 270);

doc.Entities.Add(dimX1);
doc.Entities.Add(dimY1);
doc.Entities.Add(dim5);
doc.Entities.Add(dim6);
doc.Save("test.dxf");

doc = DxfDocument.Load("test.dxf");
foreach (Dimension d in doc.Entities.Dimensions)
{
    d.Update();
}
doc.Entities.Add((EntityObject)dimX1.Clone());
doc.Entities.Add((EntityObject)dimY1.Clone());
doc.Entities.Add((EntityObject)dim5.Clone());
doc.Entities.Add((EntityObject)dim6.Clone());
doc.Save("test.dxf");
