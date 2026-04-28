using netDxf;
using netDxf.Entities;
using netDxf.Tables;
using System.Drawing;

DxfDocument dxf = new();

//xData sample
XData xdata = new(new ApplicationRegistry("netDxf"));
xdata.XDataRecord.Add(new XDataRecord(XDataCode.String, "extended data with netDxf"));
xdata.XDataRecord.Add(XDataRecord.OpenControlString);
xdata.XDataRecord.Add(new XDataRecord(XDataCode.WorldSpacePositionX, 0));
xdata.XDataRecord.Add(new XDataRecord(XDataCode.WorldSpacePositionY, 0));
xdata.XDataRecord.Add(new XDataRecord(XDataCode.WorldSpacePositionZ, 0));
xdata.XDataRecord.Add(XDataRecord.CloseControlString);

//text
TextStyle style = new("MyTextStyle", "Times.ttf");
//TextStyle style = TextStyle.Default;
MText mText = new(new Vector3(3, 2, 0), 1.0f, 100.0f, style)
{
    Layer = new Layer("Multiline Text")
    {
        //Color = { Index = 8 }
    },
    Rotation = 0,
    LineSpacingFactor = 1.0
};

MTextFormattingOptions options = new()
{
    Bold = true
};
mText.Write("Bold text in mText.Style", options);
mText.EndParagraph();
options.Italic = true;
mText.Write("Bold and italic text in mText.Style", options);
mText.EndParagraph();
options.Bold = false;
options.FontName = "Arial";
options.Color = AciColor.Blue;
mText.Write("Italic text in Arial", options);
mText.EndParagraph();
options.Italic = false;
options.Color = null; // back to the default text color
mText.Write("Normal text in Arial with the default paragraph height factor", options);
mText.EndParagraph();
mText.Write("No formatted text uses mText.Style");
mText.Write(" and the text continues in the same paragraph.");
mText.EndParagraph();

mText.XData.Add(xdata);

dxf.Entities.Add(mText);

dxf.Save("MText sample.dxf");
