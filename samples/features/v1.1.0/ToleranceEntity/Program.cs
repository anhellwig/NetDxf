using netDxf;
using netDxf.Entities;

ToleranceEntry entry = new()
{
    GeometricSymbol = ToleranceGeometricSymbol.Symmetry,
    Tolerance1 = new ToleranceValue(true, "12.5", ToleranceMaterialCondition.Maximum)
};
Tolerance tolerance = new()
{
    Entry1 = entry,
    Rotation = 30
};

DxfDocument doc = new();
doc.Entities.Add(tolerance);
doc.Save("Tolerance.dxf");

DxfDocument dxf = DxfDocument.Load("Tolerance.dxf");
dxf.Save("Test.dxf");
