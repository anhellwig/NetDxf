using netDxf;

DxfDocument dxf = DxfDocument.Load("Hatch2.dxf");
dxf.Save("HatchTest.dxf");
