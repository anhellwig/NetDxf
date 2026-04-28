using netDxf;
using netDxf.Entities;
using netDxf.Header;
using netDxf.Tables;

TextStyle textStyle = new("MyTextStyle", "Arial.ttf");
DxfDocument dxf = new();
dxf.DrawingVariables.LastSavedBy = "ЉЊЋЌЍжзицрлЯ";
//Text text = new Text("ÁÉÍÓÚ áéíóú Ññ àèìòù âêîôû", Vector2.Zero,10);
Text text = new("ЉЊЋЌЍжзицрлЯ", Vector2.Zero, 10, textStyle);
MText mtext = new("ЉЊЋЌЍжзицрлЯ", new Vector2(0, 50), 10, 0, textStyle);

dxf.Entities.Add(text);
dxf.Entities.Add(mtext);
foreach (Text t in dxf.Entities.Texts)
{
    Console.WriteLine(t.Value);
}
foreach (MText t in dxf.Entities.MTexts)
{
    Console.WriteLine(t.Value);
}
Console.WriteLine("Press a key to continue...");
Console.ReadLine();
dxf.Save("text1.dxf");

dxf = DxfDocument.Load("text1.dxf");
dxf.DrawingVariables.AcadVer = DxfVersion.AutoCad2004;
dxf.Save("text2.dxf");
dxf.DrawingVariables.AcadVer = DxfVersion.AutoCad2007;
dxf.Save("text3.dxf");
dxf.DrawingVariables.AcadVer = DxfVersion.AutoCad2010;
dxf.Save("text4.dxf");
