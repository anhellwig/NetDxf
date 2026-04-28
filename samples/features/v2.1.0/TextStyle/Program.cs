using netDxf;
using netDxf.Entities;
using netDxf.Tables;

// now we can work with text style without specifying the associated file.
// this is applicable only for true type fonts that are installed in the system font folder
// when text styles are created this way the font information, in the DXF, is stored in the extended data of the style
TextStyle style = new("MyStyle", "Helvetica", FontStyle.Italic | FontStyle.Bold);

// create a new text with the new style
MText text = new("This is a sample text")
{
    Position = new Vector3(5.0, 5.0, 0.0),
    Height = 5.0,
    Style = style
};

DxfDocument doc = new();
doc.Entities.Add(text);
doc.Save("TextStyle.dxf");

DxfDocument loaded = DxfDocument.Load("TextStyle.dxf");
