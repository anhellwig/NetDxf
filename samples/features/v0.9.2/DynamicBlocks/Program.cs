using netDxf;
using netDxf.Blocks;
using netDxf.Collections;
using netDxf.Entities;

// netDxf can read dynamic blocks but you will loose the information related with the parameters, actions and constrains
// for every insert AutoCad creates a new block definition with the name *U#, where # is a positive integer
// except in the case where the dynamic block parameters are not modified, in this case the original block will be used instead

DxfDocument drawing;
drawing = DxfDocument.Load("..//samples//DynamicBlock.dxf");

// let's take a look at the block associated with the inserts
// the dynamic parameter of this insert was modified so the block name will be called *U#
Insert insert = drawing.Entities.Inserts.ElementAt(0);
Block block = insert.Block;
// this is the block name
string name = block.Name;
// the list of entities contained in the block are the ones defined in the original block definition modified by the dynamic parameter
EntityCollection entities = block.Entities;

// to access the original dynamic block we need to get first the extended data associated with the BlockRecord,
// the application registry for this extended data always has the name "AcDbBlockRepBTag"
XData xdata = block.Record.XData["AcDbBlockRepBTag"];
string? handle = null;
// the original dynamic block record handle is stored in the extended data
foreach (XDataRecord data in xdata.XDataRecord)
{
    if (data.Code == XDataCode.DatabaseHandle)
    {
        handle = (string)data.Value;
    }
}

// now we can get the original dynamic block record
BlockRecord originalDynamicBlockRecord = (BlockRecord)drawing.GetObjectByHandle(handle);
string dynamicBlockName = originalDynamicBlockRecord.Name;
// if we need the original block instead of just the record, we can get it from the list of block since we know now its name
Block originalBlock = drawing.Blocks[dynamicBlockName];

// the dynamic parameter of this insert was NOT modified so the block will be the original
insert = drawing.Entities.Inserts.ElementAt(1);
block = insert.Block;
// this is the block name
name = block.Name;
// the list of entities contained in the block are the ones defined in the original
entities = block.Entities;

// remember all dynamic parameters information will be lost
drawing.Save("Saved sample.dxf");
