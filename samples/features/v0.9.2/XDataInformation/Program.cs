using netDxf;
using netDxf.Entities;
using netDxf.Tables;

Line line = new(Vector2.Zero, Vector2.UnitY);
XData xdata = new(new ApplicationRegistry("a"));
//xdata.XDataRecord.Add(XDataRecord.OpenControlString);
xdata.XDataRecord.Add(XDataRecord.CloseControlString);
//xdata.XDataRecord.Add(new XDataRecord(XDataCode.String, "a"));
//xdata.XDataRecord.Add(new XDataRecord(XDataCode.Int32, 1));
//xdata.XDataRecord.Add(new XDataRecord(XDataCode.Real, 1.1));
//xdata.XDataRecord.Add(new XDataRecord(XDataCode.WorldDirectionX, 1.2));
line.XData.Add(xdata);
DxfDocument dwg = new();
dwg.Entities.Add(line);
dwg.Save("Xdata.dxf");
