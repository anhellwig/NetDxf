using netDxf;
using netDxf.Blocks;
using netDxf.Entities;

Line line = new(new Vector3(0, 0, 0), new Vector3(100, 100, 0));
Line line2 = new(new Vector3(0, 100, 0), new Vector3(100, 0, 0));
// create the block definition
Block block = new("MyBlock");
// add the entities that you want in the block
block.Entities.Add(line);
block.Entities.Add(line2);


// create the document
DxfDocument dxf = new();
// add the block definition to the block table list (this is the function that was private in earlier versions, check the changelog.txt)
dxf.Blocks.Add(block);

// and save file, no visible entities will appear if you try to open the drawing but the block will be there
dxf.Save("Block definiton.dxf");
