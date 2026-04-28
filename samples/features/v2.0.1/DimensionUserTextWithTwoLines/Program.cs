using netDxf;
using netDxf.Entities;

DxfDocument doc = new();

// You can add the code "\X" to the dimension UserText (the X must be uppercase).
// It will split the dimension text into two lines, one above the dimension line and other under.
// Bear in mind that only one "\X" is accepted, if there are more than one the first appearance will split the line,
// any subsequent appearance will be shown as "\X".
LinearDimension dim1 = new(new Vector2(-5, 5), new Vector2(5, -5), 6, 0)
{
    UserText = "My Value: <>\\XSecondLine\\XThis is still the second line"
};
doc.Entities.Add(dim1);

AlignedDimension dim2 = new(new Vector2(10, 6), new Vector2(1, 3), 1)
{
    // to properly add the code use the scape sequence "\\" or use a verbatim string
    UserText = @"My Value: <>\XSecondLine"
};
doc.Entities.Add(dim2);


// For angular dimensions what AutoCad does when the code \X is present is to create a single MText with two lines and is attachment point the MiddleCenter,
// instead of creating two MTexts, one on each side of the dimension line, as is the case of the linear dimensions.
// In these cases the dimension style property TextOffset has no effect.
Line line1 = new(new Vector2(-2, 2), new Vector2(2, -2));
Line line2 = new(new Vector2(-1, -3), new Vector2(1, 3));
Angular2LineDimension dim3 = new(line2, line1, 4)
{
    UserText = "My Value: <>\\XSecondLine"
};
doc.Entities.Add(dim3);

// When AutoCad reads a dimension entity from the drawing it uses its associated block to draw it, but once the dimension is modified its block will be rebuild.
// For unknown reasons the block of the Angular3PointDimensions is always rebuild when it is read from the file,
// making the associated block that is present in the file obsolete.
// If this would be the default behavior for all dimensions it would make the presence of its block unnecessary and a lot easier to draw dimensions.
// Something similar happen with the hatches in the old formats, it use to require to build a block to define all lines of the hatch,
// making them a lot more complex to define and the file a lot bigger than necessary.
// This limitation is no longer present, all hatch representations are build when the drawing is loaded.
Vector2 center1 = new(0, 0);
Vector2 start = new(7, 1);
Vector2 end = new(1, 7);
Angular3PointDimension dim4 = new(center1, start, end, 4)
{
    UserText = "My Value: <>\\XSecondLine"
};
doc.Entities.Add(dim4);

// for diametric, radial, and ordinate dimensions instead of creating two MText entities,
// it will write the text in two lines within the same MText.
// The MText attachment point for these cases is always MiddleRight or MiddleLeft, instead of TopCenter or BottomCenter,
// this is a limitation since, at the moment, I have no way of properly measuring the length of a text.
Vector3 center2 = new(1, 2, 0);
double radius = 3;
Circle circle = new(center2, radius);
DiametricDimension dim5 = new(circle, 0)
{
    UserText = "My Value: <>\\XSecondLine"
};
doc.Entities.Add(dim5);

RadialDimension dim6 = new(circle, 0)
{
    UserText = "My Value: <>\\XSecondLine"
};
doc.Entities.Add(dim6);

OrdinateDimension dim7 = new(new Vector2(2, 1), new Vector2(1, 0), 3, OrdinateDimensionAxis.X)
{
    UserText = "My Value: <>\\XSecondLine"
};
doc.Entities.Add(dim7);

doc.Save("UserText.dxf");
