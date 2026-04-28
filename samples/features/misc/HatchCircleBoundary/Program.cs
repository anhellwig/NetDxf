using netDxf;
using netDxf.Entities;

DxfDocument dxf = new();

// create a circle that will be our hatch boundary in this case it is a circle with center (5.5, -5.5, 0.0) and a radius 10.0
Circle circle = new(new Vector3(5.5, -5.5, 0), 10);

// create the hatch boundary path with only the circle (a circle is already a closed loop it is all we need to define a valid boundary path)
// a hatch can have many boundaries (closed loops) and every boundary path can be made of several entities (lines, polylines, arcs, circles and ellipses)
List<HatchBoundaryPath> boundary =
[
    new HatchBoundaryPath([circle])
];

// create the hatch in this case we will use the predefined Solid hatch pattern and our circle as the boundary path
//Hatch hatch = new Hatch(HatchPattern.Solid, boundary);
Hatch hatch = new(HatchPattern.Line, boundary, true);
// to give a color to the hatch, we have to options:

// create a new layer with a color for the hatch (in this case by default the hatch will have a ByLayer color)
//Layer hatchLayer = new Layer("HathLayer") {Color = AciColor.Green};
//hatch.Layer = hatchLayer;

// or give the hatch a color just for it
// old AutoCAD versions only had 255 colors (indexed color), now in AutoCAD you can use true colors (8 bits per channel) but at the moment this is not supported.
// if you try to give r, g, b values to define a color it will be converted to an indexed color
// (I haven't tested this code a lot, so errors might appear and the result might not be what you expected).
hatch.Color = AciColor.Red;

// the hatch by itself will not show the boundary, but we can use the same entity to show the limits of the hatch, adding it to the document 
dxf.Entities.Add(circle);

// add the hatch to the document
dxf.Entities.Add(hatch);

dxf.Save("circle solid fill.dxf");
