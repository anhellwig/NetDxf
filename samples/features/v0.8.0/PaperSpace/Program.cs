using netDxf;
using netDxf.Collections;
using netDxf.Entities;
using netDxf.Objects;

// Sample on how to work with Layouts

DxfDocument dxf = new();
// A new DxfDocument will create the default "Model" layout that is associated with the ModelSpace block. This layout cannot be erased or renamed.
Line line = new(new Vector2(0), new Vector2(100));
// The line will be added to the "Model" layout since this is the active one by default.
dxf.Entities.Add(line);

// Create a new Layout, all new layouts will be associated with different PaperSpace blocks,
// while there can be only one ModelSpace multiple PaperSpace blocks might exist in the document
Layout layout1 = new("Layout1");

// When the layout is added to the list, a new PaperSpace block will be created automatically
dxf.Layouts.Add(layout1);
// Set this new Layout as the active one. All entities will now be added to this layout.
dxf.Entities.ActiveLayout = layout1.Name;

// Create a viewport, this is the window to the ModelSpace
Viewport viewport1 = new()
{
    Width = 100,
    Height = 100,
    Center = new Vector3(50, 50, 0),
};

// Add it to the "Layout1" since this is the active one
dxf.Entities.Add(viewport1);
// Also add a circle
Circle circle = new(new Vector2(150), 25);
dxf.Entities.Add(circle);

// Create a second Layout, add it to the list, and set it as the active one.
Layout layout2 = new("Layout2");
dxf.Layouts.Add(layout2);
dxf.Entities.ActiveLayout = layout2.Name;

// viewports might have a non rectangular boundary, in this case we will use an ellipse.
Ellipse ellipse = new(new Vector2(100), 200, 150);
Viewport viewport2 = new()
{
    ClippingBoundary = ellipse,
};

// Add the viewport to the document. This will also add the ellipse to the document.
dxf.Entities.Add(viewport2);


Layout layout3 = new("AnyName");
dxf.Layouts.Add(layout3);
//layout can also be renamed
layout3.Name = "Layout3";
dxf.Entities.ActiveLayout = layout3.Name;
Viewport test = (Viewport)viewport2.Clone();
dxf.Entities.Add(test);


// Save the document as always.
dxf.Save("PaperSpace.dxf");

#region CAUTION - This is subject to change in the future, use it with care

// You cannot directly remove the ellipse from the document since it has been attached to a viewport
bool ok = dxf.Entities.Remove(ellipse); // OK = false

// If an entity has been attached to another, its reactor will point to its owner
// This information is subject to change in the future to become a list, an entity can be attached to multiple objects;
// but at the moment only the viewport clipping boundary make use of this.
// This is the way AutoCad also handles hatch and dimension associativity, that I might implement in the future
DxfObject reactor = ellipse.Reactors[0]; // in this case reactor points to viewport2

// You need to delete the viewport instead. This deletes the viewport and the ellipse
//dxf.Entities.Remove(viewport2);

// another way of deleting the ellipse, is first to assign another clipping boundary to the viewport or just set it to null
viewport2.ClippingBoundary = null;
// now it will be possible to delete the ellipse. This will not delete the viewport.
ok = dxf.Entities.Remove(ellipse); // OK = true

// Save the document if you want to test the changes
dxf.Save("PaperSpace2.dxf");

#endregion

DxfDocument dxfLoad = DxfDocument.Load("PaperSpace.dxf");

// For every entity you can check its layout
// The entity Owner will return the block to which it belongs, it can be a *Model_Space, *Paper_Space, ... or a common block if the entity is part of its geometry.
// The block record stores information about the block and one of them is the layout, this mimics the way the dxf stores this information.
// Remember only the internal blocks *Model_Space, *Paper_Space, *Paper_Space0, *Paper_Space1, ... have an associated layout,
// all other blocks will return null is asked for block.Record.Layout
Layout associatedLayout = dxfLoad.Entities.Lines.ElementAt(0).Owner.Record.Layout;

// or you can get the complete list of entities of a layout
foreach (Layout layout in dxfLoad.Layouts)
{
    EntityCollection entities = dxfLoad.Layouts[layout.Name].AssociatedBlock.Entities;
}

// You can also remove any layout from the list, except the "Model".
// Remember all entities that has been added to this layout will also be removed.
// This mimics the behavior in AutoCad, when a layout is deleted all entities in it will also be deleted.
dxfLoad.Layouts.Remove(layout1.Name);

Layout layout4 = (Layout)layout3.Clone("Layout4");
dxfLoad.Layouts.Add(layout4);
// when cloning a PaperSpace layout its contents will not be cloned it needs to be done manually after adding the layout to the DXF
foreach (EntityObject entity in layout3.AssociatedBlock.Entities)
{
    dxfLoad.Entities.ActiveLayout = layout4.Name;
    dxfLoad.Entities.Add((EntityObject)entity.Clone());
}

dxfLoad.Save("PaperSpace removed.dxf");
