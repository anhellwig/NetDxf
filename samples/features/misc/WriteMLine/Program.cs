using netDxf;
using netDxf.Entities;
using netDxf.Header;
using netDxf.Objects;

DxfDocument dxf = new();
//MLineStyle style = MLineStyle.Default;
//dxf.AddMLineStyle(style);

List<Vector2> vertexes =
[
    new Vector2(0, 0),
    new Vector2(0, 150),
    new Vector2(150, 150),
    new Vector2(150, 0)
];

MLine mline = new(vertexes)
{
    Scale = 20,
    Justification = MLineJustification.Zero
};
//mline.IsClosed = true;

MLineStyle style = new("MyStyle", "Personalized style.");
style.Elements.Add(new MLineStyleElement(0.25));
style.Elements.Add(new MLineStyleElement(-0.25));
// if we add new elements directly to the list we need to sort the list,
style.Elements.Sort();
style.Flags = MLineStyleFlags.EndInnerArcsCap | MLineStyleFlags.EndRoundCap | MLineStyleFlags.StartInnerArcsCap | MLineStyleFlags.StartRoundCap;
//style.StartAngle = 25.0;
//style.EndAngle = 160.0;
// AutoCad2000 dxf version does not support true colors for MLineStyle elements
style.Elements[0].Color = new AciColor(180, 230, 147);
mline.Style = style;
// we have modified the multiline after setting its vertexes so we need to manually call this method.
// also when manually editing the vertex distances
mline.Update();

// we can manually create cuts or gaps in the individual elements that made the multiline.
// the cuts are defined as distances from the start point of the element along its direction.
mline.Vertexes[0].Distances[0].Add(50);
mline.Vertexes[0].Distances[0].Add(100);
mline.Vertexes[0].Distances[mline.Style.Elements.Count - 1].Add(50);
mline.Vertexes[0].Distances[mline.Style.Elements.Count - 1].Add(100);

dxf.Entities.Add(mline);

dxf.DrawingVariables.AcadVer = DxfVersion.AutoCad2004;
dxf.Save("MLine.dxf");

//dxf = DxfDocument.Load("Drawing1.dxf");
//dxf.Save("Drawing1 copy.dxf");

//dxf = DxfDocument.Load("Drawing3.dxf");
//dxf.Save("Drawing3 copy.dxf");

//dxf = DxfDocument.Load("Drawing2.dxf");
//dxf.Save("Drawing2 copy.dxf");

// empty mline
//List<Vector2> vertexes2 = new List<Vector2>
//                             {
//                                 new Vector2(0, 0),
//                                 new Vector2(100, 100),
//                                 new Vector2(100, 100),
//                                 new Vector2(200, 0)
//                             };

//MLine mline2 = new MLine(vertexes2){Scale = 20};
//mline2.CalculateVertexesInfo();

//DxfDocument dxf2 = new DxfDocument();
//dxf2.Entities.Add(mline2);
////dxf2.Save("void mline.dxf");

//MLine mline3 = new MLine();
//dxf2.Entities.Add(mline3);
////dxf2.Save("void mline.dxf");

//Polyline3D pol = new Polyline3D();
//Polyline2D lwPol = new Polyline2D();
//dxf2.Entities.Add(pol);
//dxf2.Entities.Add(lwPol);
//dxf2.Save("void mline.dxf");
//dxf2 = DxfDocument.Load("void mline.dxf");
