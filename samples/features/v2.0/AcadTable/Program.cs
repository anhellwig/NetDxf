using netDxf;
using netDxf.Blocks;
using netDxf.Entities;
using System.Diagnostics;

// netDxf does not support tables made of rows and columns
// they will be imported as an Insert entity
// AutoCad uses anonymous blocks, with name "*T#", to represent tables

DxfDocument doc = DxfDocument.Load(@"sample.dxf");
// these are the block definitions imported from table entities
List<Block> tableBlocks = [];
foreach (Block block in doc.Blocks)
{
    if (block.Name.StartsWith("*T"))
    {
        tableBlocks.Add(block);
    }
}

// these are the tables imported as Insert entities
List<Insert> tables = [];
foreach (Block block in tableBlocks)
{
    // this is the list of users of the block,
    // this list should only contain one entity, the Insert that represents the table
    List<DxfObjectReference> refs = doc.Blocks.GetReferences(block);
    Debug.Assert(refs.Count == 1);
    tables.Add((Insert)refs[0].Reference);
}

// Renaming and cloning anonymous blocks
DxfDocument test = new();
test.Entities.Add((EntityObject)tables[0].Clone());
Block blk = (Block)tableBlocks[0].Clone("table");
test.Entities.Add(new Insert(blk));
test.Save("test.dxf");
