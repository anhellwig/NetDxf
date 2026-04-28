using netDxf;
using netDxf.Entities;

DxfDocument doc = DxfDocument.Load("BlockSample.dxf");
doc.DrawingVariables.MirrText = true;
Insert insert = doc.Entities.Inserts.ElementAt(0);

Insert copy = (Insert)insert.Clone();
Matrix3 trans = Matrix3.Identity;
trans[1, 1] = -1;
copy.TransformBy(trans, Vector3.Zero);
//doc.Entities.Add(copy);
doc.Entities.Add(copy.Explode());
doc.Save("test.dxf");
