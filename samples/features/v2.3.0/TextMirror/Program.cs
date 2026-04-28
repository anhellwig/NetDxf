using netDxf;
using netDxf.Entities;

Text.DefaultMirrText = true;

Text text1 = new("Sample text", new Vector2(30, 10), 10)
{
    Alignment = TextAlignment.BaselineLeft,
    Width = 200,

    //text1.IsBackward = true;
    //text1.Rotation = 30;
    ObliqueAngle = 10
};

Text text2 = (Text)text1.Clone();
text2.Color = AciColor.Yellow;
Matrix3 trans = Matrix3.Identity;
trans[1, 1] = -1;
text2.TransformBy(trans, Vector3.Zero);

//Matrix3 trans = Matrix3.RotationZ(210 * MathHelper.DegToRad);
//Text text2 = (Text)text1.Clone();
//text2.TransformBy(trans, Vector3.Zero);

DxfDocument doc = new();
//doc.DrawingVariables.MirrText = true;

doc.Entities.Add(text1);
doc.Entities.Add(text2);


doc.Save("test.dxf");

DxfDocument dxf = DxfDocument.Load("test.dxf");
