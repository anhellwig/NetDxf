using netDxf;
using netDxf.Entities;
using netDxf.Tables;

DxfDocument dxf = new();
// add a new application registry to the document (optional), if not present it will be added when the entity is passed to the document
ApplicationRegistry newAppReg = dxf.ApplicationRegistries.Add(new ApplicationRegistry("NewAppReg"));

Line line = new(Vector2.Zero, 100 * Vector2.UnitX);
XData xdata = new(newAppReg);
xdata.XDataRecord.Add(new XDataRecord(XDataCode.String, "string of the new application registry"));
line.XData.Add(xdata);

dxf.Entities.Add(line);
dxf.Save("ApplicationRegistryTest.dxf");

// gets the complete application registries present in the document
ICollection<ApplicationRegistry> appRegs = dxf.ApplicationRegistries.Items;

// get an application registry by name
//ApplicationRegistry netDxfAppReg = dxf.ApplicationRegistries[appRegs[dxf.ApplicationRegistries.Count - 1].Name];
