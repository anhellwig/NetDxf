using netDxf;
using netDxf.Blocks;
using netDxf.Entities;
using netDxf.Objects;
using netDxf.Units;

DxfDocument dxf = new();

// setting the LUnit variable to engineering or architectural will also set the InsUnits variable to Inches,
// this need to be this way since AutoCad will show those units in feet and inches and will always consider the drawing base units as inches.
// You can change again the InsUnits it at your own risk.
// its main purpose is at the user interface level
//dxf.DrawingVariables.LUnits = LinearUnitType.Engineering;

// this is the recommended document unit type
dxf.DrawingVariables.LUnits = LinearUnitType.Decimal;

// this is the real important unit,
// it is used when inserting blocks or images into the drawing as this and the block units will give the scale of the resulting Insert
dxf.DrawingVariables.InsUnits = DrawingUnits.Millimeters;

// the angle unit type is purely cosmetic as it has no influence on how the angles are stored in the dxf 
// its purpose is only at the user interface level
dxf.DrawingVariables.AUnits = AngleUnitType.Radians;

// even though we have set the drawing angles in radians the dxf always stores angle data in degrees,
// this arc goes from 45 to 270 degrees and not radians or whatever the AUnits header variable says.
Arc arc = new(Vector2.Zero, 5, 45, 270);
// Remember, at the moment, once the entity has been added to the document is not safe to modify it, changes in some of their properties might generate problems
dxf.Entities.Add(arc);

// the units of this line will correspond to the ones set in InsUnits
Line lineM = new(new Vector2(-5, -5), new Vector2(5, 5));
dxf.Entities.Add(lineM);

// All entities added to a block are expressed in the coordinates defined by the block
// You can set a default unit so all new blocks will use them, the default value is Unitless
// You might want to use the same units as the drawing, this is just a convenient way to make sure all blocks share the same units 
BlockRecord.DefaultUnits = dxf.DrawingVariables.InsUnits;

// In this case the line will be 10 cm long
Line lineCm = new(new Vector2(-5, 0), new Vector2(5, 0));
Block blockCm = new("CmBlock");
// You can override the default units changing the block.Record.Units value
blockCm.Record.Units = DrawingUnits.Centimeters;
blockCm.Entities.Add(lineCm);
Insert insCm = new(blockCm);

// In this case the line will be 10 dm long
Line lineDm = new(new Vector2(0, 5), new Vector2(0, -5));
Block blockDm = new("DmBlock");
blockDm.Record.Units = DrawingUnits.Decimeters;
// AllowExploding and ScaleUniformy properties will only be recognized by dxf version AutoCad2007 and upwards
blockDm.Record.AllowExploding = false;
blockDm.Record.ScaleUniformly = true;
blockDm.Entities.Add(lineDm);
blockDm.Entities.Add(insCm);
Insert insDm = new(blockDm);

dxf.Entities.Add(insDm);

// the image units are stored in the raster variables units, it is recommended to use the same units as the document to avoid confusions
dxf.RasterVariables.Units = ImageUnits.Millimeters;
// Sometimes AutoCad does not like image file relative paths, in any case reloading the references will fix the problem
string imgFile = "image.jpg";
System.Drawing.Image img = System.Drawing.Image.FromFile(imgFile);
ImageDefinition imageDefinition = new("MyImage", imgFile, img.Width, img.HorizontalResolution, img.Height, img.VerticalResolution, ImageResolutionUnits.Inches)
{
    // the resolution units is only used to calculate the image resolution that will return pixels per inch or per centimeter (the use of NoUnits is not recommended).
    ResolutionUnits = ImageResolutionUnits.Inches
};
// this image will be 10x10 mm in size
Image image = new(imageDefinition, Vector3.Zero, 10, 10);
dxf.Entities.Add(image);

dxf.Save("Document Units.dxf");

DxfDocument dxfLoad = DxfDocument.Load("Document Units.dxf");
