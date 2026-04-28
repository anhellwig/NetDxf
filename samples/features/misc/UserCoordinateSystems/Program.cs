using netDxf;
using netDxf.Tables;

DxfDocument dxf = new();
UCS ucs1 = new("user1", Vector3.Zero, Vector3.UnitX, Vector3.UnitZ);
UCS ucs2 = UCS.FromXAxisAndPointOnXYplane("user2", Vector3.Zero, new Vector3(1, 1, 0), new Vector3(1, 1, 1));
UCS ucs3 = UCS.FromNormal("user3", Vector3.Zero, new Vector3(1, 1, 1));
dxf.UCSs.Add(ucs1);
dxf.UCSs.Add(ucs2);
dxf.UCSs.Add(ucs3);

dxf.Save("ucs.dxf");

dxf = DxfDocument.Load("ucs.dxf");
