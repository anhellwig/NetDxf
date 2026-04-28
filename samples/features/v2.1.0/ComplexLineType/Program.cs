using netDxf;
using netDxf.Entities;
using netDxf.Tables;

// complex line types might contain segments with shapes and/or text
// when shape segments are used we need to deal with the same problem as the Shape entity,
// we need a way to find the SHP file equivalent to the SHX file (see Shape() method)
// in this case, for simplicity, the LIN file and the SHP file that contains the definitions for the shapes referenced by the line types 

// create two linetypes from their definitions in the LIN file
// this line type contains a text segment
Linetype lt1 = Linetype.Load("./Support/acadiso.lin", "GAS_LINE");
// this line type contains two shape segments
Linetype lt2 = Linetype.Load("./Support/acad.lin", "BATTING");

Line line1 = new(Vector2.Zero, new Vector2(10, 10))
{
    Linetype = lt1,
    LinetypeScale = 0.1
};

Line line2 = new(new Vector2(5, 0), new Vector2(15, 10))
{
    Linetype = lt2,
    LinetypeScale = 1.5
};

// create a DxfDocument specifying the support folders where we the SHP file is present.
// the line type definitions in the LIN file that contains shape segments stores the name in it,
// but the dxf requires to save the number associated with that shape, and it needs to be found in the SHP file 
DxfDocument doc = new(["./Support"]);
doc.Entities.Add(line1);
doc.Entities.Add(line2);
doc.Save("sample complex linetypes.dxf");

// more functionality has been added for the linetypes
// similar methods are also present in the Linetype class, the big difference is that, since the linetype list belongs to a document,
// the DxfDocument support folders will be used to find the specified LIN file 
// add an individual linetype from a file, it gives you the option to redefine the actual definition in case another with the same name already exists
doc.Linetypes.AddFromFile("acad.lin", "DIVIDE", true);
// add the all linetypes contained in the specified LIN file to the document list, 
// it gives you the option to redefine the actual definition in case another with the same name already exists
doc.Linetypes.AddFromFile("acad.lin", false);
// save all linetypes defined in the DxfDocument to a file
doc.Linetypes.Save("MyLinetypes.lin", true);
// gets the list of linetype names contained in a LIN file
List<string> names = doc.Linetypes.NamesFromFile("acadiso.lin");

// again same problem when loading the SHP files need to be found in one of the support folders
DxfDocument loaded = DxfDocument.Load("sample complex linetypes.dxf", ["./Support"]);
