using netDxf;
using netDxf.Entities;
using netDxf.Header;
using netDxf.Objects;

UnderlayDgnDefinition underlayDef1 = new("DgnUnderlay.dgn");
Underlay underlay1 = new(underlayDef1)
{
    Normal = new Vector3(1, 0, 0),
    Position = new Vector3(0, 1, 0),
    Scale = new Vector2(0.001)
};

UnderlayDwfDefinition underlayDef2 = new("DwfUnderlay.dwf");
Underlay underlay2 = new(underlayDef2)
{
    Rotation = 45,
    Scale = new Vector2(0.01)
};

UnderlayPdfDefinition underlayDef3 = new("PdfUnderlay.pdf")
{
    Page = "3"
};
Underlay underlay3 = new(underlayDef3);

DxfDocument doc = new(DxfVersion.AutoCad2013);
doc.Entities.Add(underlay1);
doc.Entities.Add(underlay2);
doc.Entities.Add(underlay3);
doc.Save("UnderlayEntity.dxf");

DxfDocument load = DxfDocument.Load("UnderlayEntity.dxf");
load.Save("UnderlayEntity2.dxf");
