using netDxf;
using netDxf.Entities;
using netDxf.Header;
using netDxf.Tables;

// use a font that has support for Chinese characters
TextStyle textStyle = new("Chinese text", "simsun.ttf");

// for dxf database version 2007 and later you can use directly the characters,
DxfDocument dxf1 = new(DxfVersion.AutoCad2010);
Text text1 = new("这是中国文字", Vector2.Zero, 10, textStyle);
MText mtext1 = new("这是中国文字", new Vector2(0, 30), 10, 0, textStyle);
Text text2 = new("àèìòùáéíóúü", new Vector2(0, 60), 10);
dxf1.Entities.Add(text1);
dxf1.Entities.Add(mtext1);
dxf1.Entities.Add(text2);
dxf1.Save("textCad2010.dxf");
dxf1.DrawingVariables.AcadVer = DxfVersion.AutoCad2000;
dxf1.Save("textCad2000.dxf");

foreach (Text text in dxf1.Entities.Texts)
{
    Console.WriteLine(text.Value);
}
foreach (MText text in dxf1.Entities.MTexts)
{
    Console.WriteLine(text.Value);
}

Console.WriteLine("Press a key to continue...");
Console.ReadLine();

DxfDocument loadDxf = DxfDocument.Load("textCad2010.dxf");

// for previous version (this method will also work for later ones) you will need to supply the unicode value (U+value),
// you can get this value with the Windows Character Map application
DxfDocument dxf2 = new(DxfVersion.AutoCad2010);
Text text3 = new("\\U+8FD9\\U+662F\\U+4E2D\\U+56FD\\U+6587\\U+5B57", Vector2.Zero, 10, textStyle);
MText mtext3 = new("\\U+8FD9\\U+662F\\U+4E2D\\U+56FD\\U+6587\\U+5B57", new Vector2(0, 30), 10, 0, textStyle);
dxf2.Entities.Add(text3);
dxf2.Entities.Add(mtext3);
//dxf2.Save("textCad2000.dxf");
