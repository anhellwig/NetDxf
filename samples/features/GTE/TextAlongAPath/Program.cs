using netDxf;
using netDxf.Entities;
using netDxf.GTE;

string sampleText = "How to distribute a text along a path?";
short degree = 3;
Vector3[] controls =
[
    new(0,0,0),
    new(10,40,0),
    new(20,0,0),
    new(30,-10,0),
    new(40,20,0),
    new(50,-10,0),
    new(60,0,0),
    new(70,40,0),
    new(80,0,0)
];

BasisFunctionInput input = new(controls.Length, degree);
BSplineCurve curve = new(input, controls);

Vector3[] positions = curve.SubdivideByLength(sampleText.Length, out double[] tParameters);
Vector3[] tangents = new Vector3[positions.Length];

for (int i = 0; i < tParameters.Length; i++)
{
    tangents[i] = curve.GetTangent(tParameters[i]);
}

Spline spline = new(controls, null, degree) { Color = AciColor.Blue };

DxfDocument doc = new();
doc.Entities.Add(spline);

for (int i = 0; i < sampleText.Length; i++)
{
    Text character = new(sampleText[i].ToString())
    {
        Position = positions[i],
        Rotation = MathHelper.RadToDeg * Vector2.Angle(new Vector2(tangents[i].X, tangents[i].Y)),
        Height = 2.0,
        Alignment = TextAlignment.BaselineCenter,
        Color = AciColor.Yellow
    };
    doc.Entities.Add(character);
}

doc.Save("test.dxf");
