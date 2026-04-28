using netDxf;
using netDxf.Header;

DxfDocument dxf;
dxf = DxfDocument.Load("tests//EncodeDecodeProcess (cad 2010).dxf");
dxf.DrawingVariables.AcadVer = DxfVersion.AutoCad2000;
dxf.Save("EncodeDecodeProcess (netDxf 2000).dxf");

dxf = DxfDocument.Load("tests//EncodeDecodeProcess (cad 2000).dxf");
dxf.DrawingVariables.AcadVer = DxfVersion.AutoCad2010;
dxf.Save("EncodeDecodeProcess (netDxf 2010).dxf");
