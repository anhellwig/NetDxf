using netDxf;
using netDxf.Entities;
using netDxf.Tables;
using netDxf.Units;
using System.Drawing;

DxfDocument dxf = new();
dxf.Layers.Add(new Layer("Layer1") { Color = new AciColor(Color.SkyBlue) });
MText text = new()
{
    Color = AciColor.Yellow,
    RectangleWidth = 45
};
MTextFormattingOptions opText = new();
MTextParagraphOptions opPara = new();

// when no instance of MTextParagraphOptions, the current paragraph and it will inherit the previous ones
text.StartParagraph();
text.Write("Text line with the default formatting options", opText);
text.EndParagraph();

text.StartParagraph();
opText.FontName = "Tahoma";
text.Write("Sample text with a fraction ", opText);
text.WriteFraction("12.54", "abc", FractionFormatType.Diagonal, opText);
text.EndParagraph();

opPara.Alignment = MTextParagraphAlignment.Right;
opPara.VerticalAlignment = MTextParagraphVerticalAlignment.Bottom;
text.StartParagraph(opPara);
opText.FontName = "Times New Roman";
opText.Color = AciColor.Red;
text.Write("New", opText);
opText.HeightFactor = 1.5;
opText.WidthFactor = 1.5;
text.Write(" line ", opText);
opText.HeightFactor = 1.0;
opText.WidthFactor = 1.0;
text.Write("of text, with right paragraph alignment.", opText);

text.EndParagraph();

opPara.Alignment = MTextParagraphAlignment.Center;
opPara.VerticalAlignment = MTextParagraphVerticalAlignment.Center;
text.StartParagraph(opPara);
opText.Color = AciColor.ByLayer;
text.Write("Another line of text, x", opText);
opText.Superscript = true;
text.Write("12", opText);
opText.Superscript = false;
text.Write(" y", opText);
opText.Subscript = true;
text.Write("34", opText);
opText.Subscript = false;
text.Write(". Paragraph aligned to center.", opText);
text.EndParagraph();

text.StartParagraph(new MTextParagraphOptions());
opText = new MTextFormattingOptions
{
    FontName = "Times New Roman",
    Bold = true,
    Color = new AciColor(Color.SkyBlue),
    Italic = true,
    Underline = true,
    HeightFactor = 1.6
};
text.Write("Text line with the default paragraph options", opText);
text.EndParagraph();

dxf.Entities.Add(text);

string data = text.PlainText();
Console.Write(data);
Console.ReadLine();
dxf.Save("test2.dxf");
