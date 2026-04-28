// create a block with all the drawing objects in the ModelSpace of the sample.dxf file
using netDxf;
using netDxf.Blocks;
using netDxf.Entities;
using netDxf.Header;

Block block = Block.Load("sample.dxf", new List<string> { @".\Support" });
// create an Insert from that block
Insert insert = new(block)
{
    // some transformation
    Position = new Vector3(500, 250, 0),
    Scale = new Vector3(2),
    Rotation = 30,
    Normal = new Vector3(0, -1, 0)
};

// the above transformation also can be achieve using the TransformBy method
// keep in mind that the transformation uses the column major convention.
//insert.TransformBy(Matrix3.RotationX(MathHelper.HalfPI) * Matrix3.RotationZ(30 * MathHelper.DegToRad) * Matrix3.Scale(2), new Vector3(500,250,0));
// using row major convention is equivalent to (A*B)t = At*Bt, where t means transpose
//insert.TransformBy((Matrix3.Scale(2).Transpose() * Matrix3.RotationZ(30 * MathHelper.DegToRad).Transpose() * Matrix3.RotationX(MathHelper.HalfPI).Transpose()).Transpose(), new Vector3(500,250,0));

// explode the block, this will decompose the insert and apply the insert transformation
List<EntityObject> explode = insert.Explode();
// create a document
DxfDocument doc = new(DxfVersion.AutoCad2010, new List<string> { @".\Support" });
// add the insert to the document as reference
doc.Entities.Add(insert);
// add the entities from the exploded insert
doc.Entities.Add(explode);
// save
doc.Save("test.dxf");

DxfDocument loaded = DxfDocument.Load("test.dxf", new List<string> { @".\Support" });
loaded.Save("test compare.dxf");
