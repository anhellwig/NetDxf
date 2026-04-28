using netDxf;
using netDxf.Blocks;
using netDxf.Entities;
using netDxf.Units;

Block blockMM = new("BlockMM");
blockMM.Record.Units = DrawingUnits.Millimeters;
AttributeDefinition attDefMM = new("MyAttributeMM")
{
    Height = 1.0,
    Value = "This is block mm"
};
blockMM.AttributeDefinitions.Add(attDefMM);
Line line1MM = new(Vector2.Zero, Vector2.UnitX);
blockMM.Entities.Add(line1MM);
Insert insMM = new(blockMM);
insMM.TransformAttributes();

Block blockCM = new("BlockCM");
blockCM.Record.Units = DrawingUnits.Centimeters;
AttributeDefinition attDefCM = new("MyAttributeCM")
{
    Height = 1.0,
    Value = "This is block cm"
};
blockCM.AttributeDefinitions.Add(attDefCM);
Line line1CM = new(Vector2.Zero, Vector2.UnitY);
blockCM.Entities.Add(line1CM);
blockCM.Entities.Add(insMM);
Insert insCM = new(blockCM);

DxfDocument doc = new();
doc.DrawingVariables.InsUnits = DrawingUnits.Meters;
//doc.Entities.Add(insMM);
doc.Entities.Add(insCM);

doc.Save("test.dxf");
