using netDxf;
using netDxf.Entities;
using netDxf.Tables;

// We will create a Leader entity creating the annotation manually and assigning to it.
// This will be the same as:
Leader original = new("Sample annotation", [new Vector2(0, 0), new Vector2(2.5, 2.5)]);

// Create a leader with no annotation
Leader leader = new([new Vector2(0, 0), new Vector2(2.5, 2.5)]);
//leader.Offset = new Vector2(0.1, 0.1);

// Create the text that will become the leader annotation
MText text = new("Sample annotation", new Vector2(5.0, 5.0), .5)
{
    Rotation = 0,
    AttachmentPoint = MTextAttachmentPoint.MiddleLeft
};
// Assign the text annotation to the leader
leader.Annotation = text;
// The next two code lines are the important ones, that use to be automatically applied but now it has to be done manually.
// When assigning a text annotation to a leader it will not automatically add a hook line to it.
// Usually Text and MText annotations have hook lines, but Insert and Tolerance annotations do not.
leader.HasHookline = true;
// Also a call to the Update method is not done automatically.
// It is needed to reflect the actual properties and style of the Leader,
// but it might be special cases when it is needed to have control over it.
leader.Update(true);

// Assign the leader to a new layer, keep in mind that the annotation will maintain its original layer
leader.Layer = new Layer("Layer1") { Color = AciColor.Blue };

// test cloning and transformation
Leader copy1 = (Leader)leader.Clone();
copy1.TransformBy(Matrix3.RotationZ(90 * MathHelper.DegToRad), Vector3.Zero);
// after transforming a Leader entity is not necessary to call the Update method
// this is just a check to ensure that the shape of the leader is kept, regardless
copy1.Update(true);

Leader copy2 = (Leader)leader.Clone();
copy2.TransformBy(Matrix3.Scale(1, -1, 1), Vector3.Zero);
copy2.Update(true);

Leader copy3 = (Leader)leader.Clone();
copy3.TransformBy(Matrix3.RotationZ(200 * MathHelper.DegToRad), Vector3.Zero);
copy3.Update(true);

// And the typical create document, add entity, and save file.
DxfDocument doc = new();
doc.Entities.Add(original);
doc.Entities.Add(leader);
doc.Entities.Add(copy1);
doc.Entities.Add(copy2);
doc.Entities.Add(copy3);
doc.Save("test.dxf");
