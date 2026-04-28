using netDxf;
using netDxf.Entities;
using netDxf.Header;
using netDxf.Objects;
using netDxf.Tables;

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
// we have modified the mline after setting its vertexes so we need to manually call this method.
// also when manually editting the vertex distances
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

DxfDocument dxf2 = DxfDocument.Load("MLine.dxf");

// "MyStyle" is used only once
List<DxfObjectReference> uses;
uses = dxf.MlineStyles.GetReferences(mline.Style.Name);

// if we try to get the LinetypeUses, we will find out that "MyStyle" appears several times,
// this is due to that each MLineStyleElement of a MLineStyle has an associated Linetype
uses = dxf.Linetypes.GetReferences(Linetype.ByLayerName);

bool ok;
bool isUsed;

// you cannot remove items that are used by other objects
ok = dxf.MlineStyles.Remove(mline.Style.Name);
isUsed = dxf.MlineStyles.HasReferences(mline.Style.Name);

// first we need to remove the MLine that make use of the MLineStyle
ok = dxf.Entities.Remove(mline);

// "MyStyle" is not used its reference has been deleted
isUsed = dxf.MlineStyles.HasReferences(mline.Style.Name);
// we can safely remove it
ok = dxf.MlineStyles.Remove(mline.Style.Name);

dxf.Save("MLine2.dxf");

dxf.Layers.Clear();

dxf.Save("MLine2.dxf");
