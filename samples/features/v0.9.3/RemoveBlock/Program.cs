using netDxf;
using netDxf.Blocks;
using netDxf.Entities;

DxfDocument dxf = new();
Block block = new("MyBlock");

Line line1 = new(new Vector3(-5, -5, 0), new Vector3(5, 5, 0));
Line line2 = new(new Vector3(5, -5, 0), new Vector3(-5, 5, 0));
block.Entities.Add(line1);
block.Entities.Add(line2);

Insert insert = new(block);

dxf.Entities.Add(insert);

bool ok;
// line1 is used by block and cannot be removed (ok = false)
ok = dxf.Entities.Remove(line1);
// block is used by insert and cannot be removed (ok = false)
ok = dxf.Blocks.Remove(block);
// it is safe to remove insert, it doesn't belong to anybody (ok = true)
ok = dxf.Entities.Remove(insert);
// it is safe to remove block, it doesn't belong to anybody (ok = true)
// at the same time, all entities that were part of the block have been also removed
ok = dxf.Blocks.Remove(block);
// obj is null the line1 does not exist in the document, the block was removed
DxfObject obj = dxf.GetObjectByHandle(line1.Handle);
