using netDxf;
using netDxf.Entities;

MText text = new()
{
    RectangleWidth = 50
};

// The text formatting of an MText entity is done in two levels, at paragraph level and at character, word, line level.

// this class holds the properties of the text at character, word, line level
MTextFormattingOptions opText = new();

// this class holds the properties of the text at paragraph level
MTextParagraphOptions opPara = new()
{
    Alignment = MTextParagraphAlignment.Center,
    HeightFactor = 1.5,
    FirstLineIndent = 1.5,
    SpacingAfter = 3.0
};

// applies the paragraph options defined by the MTextParagraphOptions to the new paragraph
text.StartParagraph(opPara);
opText.FontName = "Tahoma";
text.Write("Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do eiusmod tempor incididunt ut labore et dolore magna aliqua." +
           " Ut enim ad minim veniam, quis nostrud exercitation ullamco laboris nisi ut aliquip ex ea commodo consequat." +
           " Duis aute irure dolor in reprehenderit in voluptate velit esse cillum dolore eu fugiat nulla pariatur." +
           " Excepteur sint occaecat cupidatat non proident, sunt in culpa qui officia deserunt mollit anim id est laborum.",
           opText);

opPara.Alignment = MTextParagraphAlignment.Center;
opPara.HeightFactor = 1.5;
opPara.FirstLineIndent = 1.5;
opPara.SpacingAfter = 3.0;
// adds the end paragraph code \P, that marks the end of the current paragraph
text.EndParagraph();

opPara.Alignment = MTextParagraphAlignment.Justified;
opPara.HeightFactor = 1.0;
opPara.FirstLineIndent = 0.0;
opPara.LeftIndent = 2.5;
opPara.RightIndent = 2.5;
opPara.SpacingBefore = 1.8;
opPara.SpacingAfter = 1.8;
opPara.LineSpacingStyle = MTextLineSpacingStyle.Exact;
opPara.LineSpacingFactor = 1.8;

text.StartParagraph(opPara);
opText.FontName = "Times New Roman";
text.Write("Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do eiusmod tempor incididunt ut labore et dolore magna aliqua." +
           " Ut enim ad minim veniam, quis nostrud exercitation ullamco laboris nisi ut aliquip ex ea commodo consequat." +
           " Duis aute irure dolor in reprehenderit in voluptate velit esse cillum dolore eu fugiat nulla pariatur." +
           " Excepteur sint occaecat cupidatat non proident, sunt in culpa qui officia deserunt mollit anim id est laborum.",
           opText);
text.EndParagraph();

// when no instance of MTextParagraphOptions, the current paragraph and it will inherit the previous ones
text.StartParagraph();
// writes text with the default text options defined by the TextStyle of the MText entity
text.Write("Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do eiusmod tempor incididunt ut labore et dolore magna aliqua." +
           " Ut enim ad minim veniam, quis nostrud exercitation ullamco laboris nisi ut aliquip ex ea commodo consequat." +
           " Duis aute irure dolor in reprehenderit in voluptate velit esse cillum dolore eu fugiat nulla pariatur." +
           " Excepteur sint occaecat cupidatat non proident, sunt in culpa qui officia deserunt mollit anim id est laborum.");
text.EndParagraph();

text.StartParagraph(new MTextParagraphOptions());
text.Write("Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do eiusmod tempor incididunt ut labore et dolore magna aliqua." +
           " Ut enim ad minim veniam, quis nostrud exercitation ullamco laboris nisi ut aliquip ex ea commodo consequat." +
           " Duis aute irure dolor in reprehenderit in voluptate velit esse cillum dolore eu fugiat nulla pariatur." +
           " Excepteur sint occaecat cupidatat non proident, sunt in culpa qui officia deserunt mollit anim id est laborum.");
// the call to the EndParagraph method for the last paragraph, strictly speaking, is not needed
text.EndParagraph();

string data = text.PlainText();
Console.Write(data);
Console.ReadLine();
DxfDocument doc = new();
doc.Entities.Add(text);
doc.Save("test1.dxf");
