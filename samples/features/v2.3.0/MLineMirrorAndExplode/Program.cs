using netDxf;
using netDxf.Entities;
using netDxf.Header;
using netDxf.Objects;
using netDxf.Tables;

MLineStyle style = new("MyStyle", "Personalized style.");
style.Elements[0].Color = AciColor.Cyan;
style.Elements[1].Color = AciColor.Yellow;
style.Elements.Add(new MLineStyleElement(0.25) { Color = AciColor.Blue });
style.Elements.Add(new MLineStyleElement(0.15) { Color = AciColor.Blue });
style.Elements.Add(new MLineStyleElement(0.0) { Color = AciColor.Red });
style.Elements.Add(new MLineStyleElement(-0.15) { Color = AciColor.Green });
style.Elements.Add(new MLineStyleElement(-0.25) { Color = AciColor.Green });

style.Elements.Sort();
style.Flags = MLineStyleFlags.EndInnerArcsCap |
              MLineStyleFlags.EndRoundCap |
              MLineStyleFlags.StartInnerArcsCap |
              MLineStyleFlags.StartRoundCap |
              MLineStyleFlags.StartSquareCap |
              MLineStyleFlags.EndSquareCap |
              MLineStyleFlags.DisplayJoints;

//style.StartAngle = 120;
//style.EndAngle = 30;
List<Vector2> vertexes =
[
    new Vector2(50, 0),
    new Vector2(50, 150),
    new Vector2(200, 150),
    new Vector2(300, 250)
];

MLine mline1 = new(vertexes, style, 20)
{
    //NoStartCaps = true,
    //Normal = new Vector3(1),
    Layer = new Layer("Layer1") { Color = AciColor.Blue },
    Justification = MLineJustification.Bottom
};
mline1.Update();

MLine mline2 = (MLine)mline1.Clone();
//mline2.Color = AciColor.Yellow;

//Matrix3 trans = Matrix3.RotationZ(Math.PI);
//Matrix3 trans = Matrix3.Identity;
//trans[0, 0] = -1;
////trans[1, 1] = -1;

Matrix3 trans = Matrix3.RotationX(MathHelper.HalfPI);
mline2.TransformBy(trans, Vector3.Zero);

DxfDocument doc = new(DxfVersion.AutoCad2010);
doc.DrawingVariables.LtScale = 10;

doc.Entities.Add(mline1);
doc.Entities.Add(mline2);
//List<EntityObject> entities = mline2.Explode();
//doc.Entities.Add(entities);

doc.Save("test.dxf");
