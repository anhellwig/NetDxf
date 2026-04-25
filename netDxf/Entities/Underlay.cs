#region netDxf library licensed under the MIT License

// 
//                       netDxf library
// Copyright (c) Daniel Carvajal (haplokuon@gmail.com)
// 
// Permission is hereby granted, free of charge, to any person obtaining a copy
// of this software and associated documentation files (the "Software"), to deal
// in the Software without restriction, including without limitation the rights
// to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
// copies of the Software, and to permit persons to whom the Software is
// furnished to do so, subject to the following conditions:
// 
// The above copyright notice and this permission notice shall be included in all
// copies or substantial portions of the Software.
// 
// THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
// IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
// FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
// AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
// LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
// OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
// SOFTWARE.
// 

#endregion

using System;
using System.Collections.Generic;
using netDxf.Objects;
using netDxf.Tables;

namespace netDxf.Entities;

/// <summary>
/// Represents an underlay <see cref="EntityObject">entity</see>.
/// </summary>
public class Underlay :
    EntityObject
{
    /// <summary>
    /// Represents the method that will handle underlay definition change notifications for an <see cref="Underlay"/>.
    /// </summary>
    /// <param name="sender">The underlay whose definition changed.</param>
    /// <param name="e">The event data containing the old and new underlay definitions.</param>
    public delegate void UnderlayDefinitionChangedEventHandler(Underlay sender,
        TableObjectChangedEventArgs<UnderlayDefinition> e);

    /// <summary>
    /// Occurs when the underlay definition changes.
    /// </summary>
    public event UnderlayDefinitionChangedEventHandler UnderlayDefinitionChanged;

    /// <summary>
    /// Raises the <see cref="UnderlayDefinitionChanged"/> event.
    /// </summary>
    /// <param name="oldUnderlayDefinition">The previous underlay definition.</param>
    /// <param name="newUnderlayDefinition">The new underlay definition.</param>
    /// <returns>The underlay definition to assign after the event has been handled.</returns>
    protected virtual UnderlayDefinition OnUnderlayDefinitionChangedEvent(UnderlayDefinition oldUnderlayDefinition,
        UnderlayDefinition newUnderlayDefinition)
    {
        UnderlayDefinitionChangedEventHandler ae = UnderlayDefinitionChanged;
        if (ae != null)
        {
            TableObjectChangedEventArgs<UnderlayDefinition> eventArgs = new(oldUnderlayDefinition,
                newUnderlayDefinition);
            ae(this, eventArgs);
            return eventArgs.NewValue;
        }

        return newUnderlayDefinition;
    }

    private UnderlayDefinition definition;
    private Vector2 scale;
    private double rotation;
    private short contrast;
    private short fade;

    internal Underlay()
        : base(EntityType.Underlay, DxfObjectCode.Underlay)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Underlay"/> class.
    /// </summary>
    /// <param name="definition"><see cref="UnderlayDefinition">Underlay definition</see>.</param>
    public Underlay(UnderlayDefinition definition)
        : this(definition, Vector3.Zero, 1.0)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Underlay"/> class.
    /// </summary>
    /// <param name="definition"><see cref="UnderlayDefinition">Underlay definition</see>.</param>
    /// <param name="position">Underlay <see cref="Vector3">position</see> in world coordinates.</param>
    public Underlay(UnderlayDefinition definition, Vector3 position)
        : this(definition, position, 1.0)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Underlay"/> class.
    /// </summary>
    /// <param name="definition"><see cref="UnderlayDefinition">Underlay definition</see>.</param>
    /// <param name="position">Underlay <see cref="Vector3">position</see> in world coordinates.</param>
    /// <param name="scale">Underlay scale.</param>
    public Underlay(UnderlayDefinition definition, Vector3 position, double scale)
        : base(EntityType.Underlay, DxfObjectCode.Underlay)
    {
        this.definition = definition ?? throw new ArgumentNullException(nameof(definition));
        Position = position;
        if (scale <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(scale), scale,
                "The Underlay scale must be greater than zero.");
        }

        this.scale = new Vector2(scale);
        rotation = 0.0;
        contrast = 100;
        fade = 0;
        DisplayOptions = UnderlayDisplayFlags.ShowUnderlay;
        ClippingBoundary = null;
        CodeName = this.definition.Type switch
        {
            UnderlayType.DGN => DxfObjectCode.UnderlayDgn,
            UnderlayType.DWF => DxfObjectCode.UnderlayDwf,
            UnderlayType.PDF => DxfObjectCode.UnderlayPdf,
            _ => CodeName
        };
    }

    /// <summary>
    /// Gets the underlay definition.
    /// </summary>
    public UnderlayDefinition Definition
    {
        get => definition;
        set
        {
            if (value == null)
            {
                throw new ArgumentNullException(nameof(value));
            }

            definition = OnUnderlayDefinitionChangedEvent(definition, value);

            CodeName = value.Type switch
            {
                UnderlayType.DGN => DxfObjectCode.UnderlayDgn,
                UnderlayType.DWF => DxfObjectCode.UnderlayDwf,
                UnderlayType.PDF => DxfObjectCode.UnderlayPdf,
                _ => CodeName
            };
        }
    }

    /// <summary>
    /// Gets or sets the underlay position in world coordinates.
    /// </summary>
    public Vector3 Position { get; set; }

    /// <summary>
    /// Gets or sets the underlay scale.
    /// </summary>
    /// <remarks>
    /// Any of the vector scale components cannot be zero.<br />
    /// Even thought the DXF has a code for the Z scale it seems that it has no use.
    /// The X and Y components multiplied by the original size of the PDF page represent the width and height of the final underlay.
    /// The Z component even thought it is present in the DXF it seems it has no use.
    /// </remarks>
    public Vector2 Scale
    {
        get => scale;
        set
        {
            if (MathHelper.IsZero(value.X) || MathHelper.IsZero(value.Y))
            {
                throw new ArgumentOutOfRangeException(nameof(value), value,
                    "Any of the vector scale components cannot be zero.");
            }

            scale = value;
        }
    }

    /// <summary>
    /// Gets or sets the underlay rotation around its normal.
    /// </summary>
    public double Rotation
    {
        get => rotation;
        set => rotation = MathHelper.NormalizeAngle(value);
    }

    /// <summary>
    /// Gets or sets the underlay contrast.
    /// </summary>
    /// <remarks>Valid values range from 20 to 100.</remarks>
    public short Contrast
    {
        get => contrast;
        set
        {
            if (value is < 20 or > 100)
            {
                throw new ArgumentOutOfRangeException(nameof(value), value,
                    "Accepted contrast values range from 20 to 100.");
            }

            contrast = value;
        }
    }

    /// <summary>
    /// Gets or sets the underlay fade.
    /// </summary>
    /// <remarks>Valid values range from 0 to 80.</remarks>
    public short Fade
    {
        get => fade;
        set
        {
            if (value is < 0 or > 80)
            {
                throw new ArgumentOutOfRangeException(nameof(value), value, "Accepted fade values range from 0 to 80.");
            }

            fade = value;
        }
    }

    /// <summary>
    /// Gets or sets the underlay display options.
    /// </summary>
    public UnderlayDisplayFlags DisplayOptions { get; set; }

    /// <summary>
    /// Gets or sets the underlay clipping boundary.
    /// </summary>
    /// <remarks>
    /// Set as null to restore the default clipping boundary, show the full underlay without clipping.
    /// </remarks>
    public ClippingBoundary ClippingBoundary { get; set; }

    /// <summary>
    /// Moves, scales, and/or rotates the current entity given a 3x3 transformation matrix and a translation vector.
    /// </summary>
    /// <param name="transformation">Transformation matrix.</param>
    /// <param name="translation">Translation vector.</param>
    /// <remarks>
    /// Non-uniform scaling for rotated underlays is not supported.
    /// This is not a limitation of the code but the DXF format, unlike the Image there is no way to define the local UV vectors.<br />
    /// Matrix3 adopts the convention of using column vectors to represent a transformation matrix.
    /// </remarks>
    public override void TransformBy(Matrix3 transformation, Vector3 translation)
    {
        Vector3 newPosition = transformation * Position + translation;
        Vector3 newNormal = transformation * Normal;
        if (Vector3.Equals(Vector3.Zero, newNormal))
        {
            newNormal = Normal;
        }

        Matrix3 transOW = MathHelper.ArbitraryAxis(Normal);

        Matrix3 transWO = MathHelper.ArbitraryAxis(newNormal);
        transWO = transWO.Transpose();

        List<Vector2> uv = MathHelper.Transform(
            [
                Scale.X * Vector2.UnitX,
                Scale.Y * Vector2.UnitY
            ],
            rotation * MathHelper.DegToRad,
            CoordinateSystem.Object, CoordinateSystem.World);

        Vector3 v;
        v = transOW * new Vector3(uv[0].X, uv[0].Y, 0.0);
        v = transformation * v;
        v = transWO * v;
        Vector2 newUvector = new(v.X, v.Y);

        v = transOW * new Vector3(uv[1].X, uv[1].Y, 0.0);
        v = transformation * v;
        v = transWO * v;
        Vector2 newVvector = new(v.X, v.Y);

        int sign = Math.Sign(transformation.M11 * transformation.M22 * transformation.M33) < 0 ? -1 : 1;

        double scaleX = sign * newUvector.Modulus();
        scaleX = MathHelper.IsZero(scaleX) ? MathHelper.Epsilon : scaleX;
        double scaleY = newVvector.Modulus();
        scaleY = MathHelper.IsZero(scaleY) ? MathHelper.Epsilon : scaleY;

        Vector2 newScale = new(scaleX, scaleY);
        double newRotation = Vector2.Angle(sign * newUvector) * MathHelper.RadToDeg;

        Position = newPosition;
        Normal = newNormal;
        Rotation = newRotation;
        Scale = newScale;
    }

    /// <summary>
    /// Creates a new Underlay that is a copy of the current instance.
    /// </summary>
    /// <returns>A new Underlay that is a copy of this instance.</returns>
    public override object Clone()
    {
        Underlay entity = new()
        {
            //EntityObject properties
            Layer = (Layer)Layer.Clone(),
            Linetype = (Linetype)Linetype.Clone(),
            Color = (AciColor)Color.Clone(),
            Lineweight = Lineweight,
            Transparency = (Transparency)Transparency.Clone(),
            LinetypeScale = LinetypeScale,
            Normal = Normal,
            IsVisible = IsVisible,
            //Underlay properties
            Definition = (UnderlayDefinition)definition.Clone(),
            Position = Position,
            Scale = scale,
            Rotation = rotation,
            Contrast = contrast,
            Fade = fade,
            DisplayOptions = DisplayOptions,
            ClippingBoundary = ClippingBoundary != null ? (ClippingBoundary)ClippingBoundary.Clone() : null
        };

        foreach (XData data in XData.Values)
            entity.XData.Add((XData)data.Clone());

        return entity;
    }
}
