using netDxf;
using netDxf.Entities;
using netDxf.Tables;

ShapeStyle style = new("MyShapeStyle", "shape.shx");
Shape shape1 = new("MyShape", style)
{
    ObliqueAngle = 20
};

Matrix3 trans = Matrix3.Identity;
//trans[0, 0] = -1;
trans[1, 1] = -1;
Shape shape2 = (Shape)shape1.Clone();
shape2.Color = AciColor.Yellow;
shape2.TransformBy(trans, Vector3.Zero);

DxfDocument doc = new();
doc.SupportFolders.Add("./Support");
doc.Entities.Add(shape1);
doc.Entities.Add(shape2);
doc.Save("test.dxf");
