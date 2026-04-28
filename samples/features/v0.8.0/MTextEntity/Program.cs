using netDxf;
using netDxf.Entities;
using netDxf.Header;
using netDxf.Tables;

TextStyle style = new("MyTextStyle", "Arial", FontStyle.Regular);

MText text1 = new(Vector2.Zero, 10, 0, style)
{
    // you can set manually the text value with all available formatting commands
    Value = "{\\C71;\\c10938556;Text} with true color\\P{\\C140;Text} with indexed color"
};

MText text2 = new(new Vector2(0, 30), 10, 0, style);
// or use the Write() method
MTextFormattingOptions op = new()
{
    Color = new AciColor(188, 232, 166) // using true color
};
text2.Write("Text", op);
op.Color = null; // set color to the default defined in text2.Style
text2.Write(" with true color");
text2.EndParagraph();
op.Color = new AciColor(140); // using index color
text2.Write("Text", op); // set color to the default defined in text2.Style
op.Color = null;
text2.Write(" with indexed color");

// both text1 and text2 should yield to the same result
DxfDocument dxf = new(DxfVersion.AutoCad2010);
dxf.Entities.Add(text1);
dxf.Entities.Add(text2);

dxf.Save("MText format.dxf");

// now you can retrieve the MText text value without any formatting codes, control characters like tab '\t' will be preserved in the result,
// the new paragraph command "\P" will be converted to new line feed '\r\n'.
Console.WriteLine(text1.PlainText());
Console.WriteLine();
Console.WriteLine(text2.PlainText());
Console.WriteLine();
