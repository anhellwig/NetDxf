using netDxf;
using netDxf.Header;

DxfDocument doc = new();

HeaderVariable headerVariable;

// The ExtMin and ExtMax header variables cannot be directly accessed, now they will be added as custom header variables if the DXF has them
// they have been deleted since netDxf does not calculate them
Vector3 extMin;
if (doc.DrawingVariables.TryGetCustomVariable("$EXTMIN", out headerVariable))
{
    extMin = (Vector3)headerVariable.Value;
}
Vector3 extMax;
if (doc.DrawingVariables.TryGetCustomVariable("$EXTMAX", out headerVariable))
{
    extMax = (Vector3)headerVariable.Value;
}

// you can try to get a header variable and modify it or create a new one if it does not exists
if (doc.DrawingVariables.TryGetCustomVariable("$SPLINESEGS", out headerVariable))
{
    headerVariable.Value = (short)5; // make sure you pass the correct value type, the code group 70 corresponds to a short
}
else
{
    doc.DrawingVariables.AddCustomVariable(new HeaderVariable("$SPLINESEGS", 70, (short)5));
}

// or you can remove a header variable, even if it does not exist and add a new one
doc.DrawingVariables.RemoveCustomVariable("$MEASUREMENT");
doc.DrawingVariables.AddCustomVariable(new HeaderVariable("$MEASUREMENT", 70, (short)0));

doc.Save("test.dxf");
