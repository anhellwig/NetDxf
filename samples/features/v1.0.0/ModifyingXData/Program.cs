using netDxf;
using netDxf.Entities;
using netDxf.Tables;
using System.Diagnostics;

Line line = new(Vector2.Zero, Vector2.UnitX);

ApplicationRegistry appReg = new("netDxf");
XData xdata = new(appReg);
xdata.XDataRecord.Add(new XDataRecord(XDataCode.String, "Length"));
line.XData.Add(xdata);

DxfDocument doc = new();
doc.Entities.Add(line);

// modifying existing extended data
line.XData[appReg.Name].XDataRecord.Add(new XDataRecord(XDataCode.Real, Vector3.Distance(line.StartPoint, line.EndPoint)));

// adding new extended data entry to an existing entity
ApplicationRegistry appReg2 = new("newXData");
XData xdata2 = new(appReg2);
xdata2.XDataRecord.Add(new XDataRecord(XDataCode.String, "XData entries"));
line.XData.Add(xdata2);

Debug.Assert(ReferenceEquals(line.XData[appReg2.Name].ApplicationRegistry, doc.ApplicationRegistries[appReg2.Name]));

// deleting existing extended data
line.XData.Remove(appReg.Name);

// we can also change the name of the application registry name
doc.ApplicationRegistries["newXData"].Name = "netDxfRenamed";

doc.RasterVariables.XData.Add(xdata);
doc.Save("xData.dxf");

doc = DxfDocument.Load("xData.dxf");
