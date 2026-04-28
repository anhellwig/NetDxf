using netDxf;
using netDxf.Entities;

MText text1 = new(new Vector2(50, 20), 10);
text1.Write("Sample text");
text1.EndParagraph();
text1.Write("Sample text");

//text1.IsBackward = true;
//text1.Rotation = 30;
//text1.ObliqueAngle = 10;

MText text2 = (MText)text1.Clone();
text2.Color = AciColor.Yellow;

//Matrix3 trans = Matrix3.Identity;
//trans[0, 0] = -1;
//text2.TransformBy(trans, Vector3.Zero);

//Matrix3 trans = Matrix3.RotationZ(210 * MathHelper.DegToRad);
//text2.TransformBy(trans, Vector3.Zero);


DxfDocument doc = new();
doc.DrawingVariables.MirrText = true;
doc.Entities.Add(text1);
doc.Entities.Add(text2);

Matrix3 trans = Matrix3.Identity;
trans[0, 0] = -1;
//trans = Matrix3.RotationZ(30 * MathHelper.DegToRad) * trans;

text2.TransformBy(trans, Vector3.Zero);

doc.Save("test.dxf");
