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
using netDxf.Blocks;
using netDxf.Tables;

namespace netDxf.Entities;

/// <summary>
/// Represents a generic entity.
/// </summary>
public abstract class EntityObject :
    DxfObject,
    ICloneable
{
    /// <summary>
    /// Represents the method that will handle layer change notifications for an <see cref="EntityObject"/>.
    /// </summary>
    /// <param name="sender">The entity whose layer changed.</param>
    /// <param name="e">The event data containing the old and new layers.</param>
    public delegate void LayerChangedEventHandler(EntityObject sender, TableObjectChangedEventArgs<Layer> e);

    /// <summary>
    /// Occurs when the entity layer changes.
    /// </summary>
    public event LayerChangedEventHandler LayerChanged;

    /// <summary>
    /// Raises the <see cref="LayerChanged"/> event.
    /// </summary>
    /// <param name="oldLayer">The previous layer assigned to the entity.</param>
    /// <param name="newLayer">The new layer assigned to the entity.</param>
    /// <returns>The layer to assign after the event has been handled.</returns>
    protected virtual Layer OnLayerChangedEvent(Layer oldLayer, Layer newLayer)
    {
        LayerChangedEventHandler ae = LayerChanged;
        if (ae != null)
        {
            TableObjectChangedEventArgs<Layer> eventArgs = new(oldLayer, newLayer);
            ae(this, eventArgs);
            return eventArgs.NewValue;
        }

        return newLayer;
    }

    /// <summary>
    /// Represents the method that will handle linetype change notifications for an <see cref="EntityObject"/>.
    /// </summary>
    /// <param name="sender">The entity whose linetype changed.</param>
    /// <param name="e">The event data containing the old and new linetypes.</param>
    public delegate void LinetypeChangedEventHandler(EntityObject sender, TableObjectChangedEventArgs<Linetype> e);

    /// <summary>
    /// Occurs when the entity linetype changes.
    /// </summary>
    public event LinetypeChangedEventHandler LinetypeChanged;

    /// <summary>
    /// Raises the <see cref="LinetypeChanged"/> event.
    /// </summary>
    /// <param name="oldLinetype">The previous linetype assigned to the entity.</param>
    /// <param name="newLinetype">The new linetype assigned to the entity.</param>
    /// <returns>The linetype to assign after the event has been handled.</returns>
    protected virtual Linetype OnLinetypeChangedEvent(Linetype oldLinetype, Linetype newLinetype)
    {
        LinetypeChangedEventHandler ae = LinetypeChanged;
        if (ae != null)
        {
            TableObjectChangedEventArgs<Linetype> eventArgs = new(oldLinetype, newLinetype);
            ae(this, eventArgs);
            return eventArgs.NewValue;
        }

        return newLinetype;
    }

    private AciColor color;
    private Layer layer;
    private Linetype linetype;
    private Transparency transparency;
    private double linetypeScale;
    private Vector3 normal;
    private readonly List<DxfObject> reactors;

    /// <summary>
    /// Initializes a new instance of the <see cref="EntityObject"/> class.
    /// </summary>
    /// <param name="type">The entity type.</param>
    /// <param name="dxfCode">The DXF code.</param>
    protected EntityObject(EntityType type, string dxfCode)
        : base(dxfCode)
    {
        Type = type;
        color = AciColor.ByLayer;
        layer = Layer.Default;
        linetype = Linetype.ByLayer;
        Lineweight = Lineweight.ByLayer;
        transparency = Transparency.ByLayer;
        linetypeScale = 1.0;
        IsVisible = true;
        normal = Vector3.UnitZ;
        reactors = [];
    }

    /// <summary>
    /// Gets the list of DXF objects that has been attached to this entity.
    /// </summary>
    public IReadOnlyList<DxfObject> Reactors => reactors;

    /// <summary>
    /// Gets the entity <see cref="EntityType">type</see>.
    /// </summary>
    public EntityType Type { get; }

    /// <summary>
    /// Gets or sets the entity <see cref="AciColor">color</see>.
    /// </summary>
    public AciColor Color
    {
        get => color;
        set => color = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Gets or sets the entity <see cref="Layer">layer</see>.
    /// </summary>
    public Layer Layer
    {
        get => layer;
        set
        {
            if (value == null)
            {
                throw new ArgumentNullException(nameof(value));
            }

            layer = OnLayerChangedEvent(layer, value);
        }
    }

    /// <summary>
    /// Gets or sets the entity <see cref="Linetype">line type</see>.
    /// </summary>
    public Linetype Linetype
    {
        get => linetype;
        set
        {
            if (value == null)
            {
                throw new ArgumentNullException(nameof(value));
            }

            linetype = OnLinetypeChangedEvent(linetype, value);
        }
    }

    /// <summary>
    /// Gets or sets the entity <see cref="Lineweight">line weight</see>, one unit is always 1/100 mm (default = ByLayer).
    /// </summary>
    public Lineweight Lineweight { get; set; }

    /// <summary>
    /// Gets or sets layer <see cref="Transparency">transparency</see> (default: ByLayer).
    /// </summary>
    public Transparency Transparency
    {
        get => transparency;
        set => transparency = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Gets or sets the entity line type scale.
    /// </summary>
    public double LinetypeScale
    {
        get => linetypeScale;
        set
        {
            if (value <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(value), value,
                    "The line type scale must be greater than zero.");
            }

            linetypeScale = value;
        }
    }

    /// <summary>
    /// Gets or set the entity visibility.
    /// </summary>
    public bool IsVisible { get; set; }

    /// <summary>
    /// Gets or sets the entity <see cref="Vector3">normal</see>.
    /// </summary>
    public Vector3 Normal
    {
        get => normal;
        set
        {
            normal = Vector3.Normalize(value);
            if (Vector3.IsZero(normal))
            {
                throw new ArgumentException("The normal can not be the zero vector.", nameof(value));
            }
        }
    }

    /// <summary>
    /// Gets the owner of the actual DXF object.
    /// </summary>
    public new Block Owner
    {
        get => (Block)base.Owner;
        internal set => base.Owner = value;
    }

    internal void AddReactor(DxfObject o)
    {
        reactors.Add(o);
    }

    internal bool RemoveReactor(DxfObject o)
    {
        return reactors.Remove(o);
    }

    /// <summary>
    /// Moves, scales, and/or rotates the current entity given a 3x3 transformation matrix and a translation vector.
    /// </summary>
    /// <param name="transformation">Transformation matrix.</param>
    /// <param name="translation">Translation vector.</param>
    /// <remarks>Matrix3 adopts the convention of using column vectors to represent a transformation matrix.</remarks>
    public abstract void TransformBy(Matrix3 transformation, Vector3 translation);

    /// <summary>
    /// Moves, scales, and/or rotates the current entity given a 4x4 transformation matrix.
    /// </summary>
    /// <param name="transformation">Transformation matrix.</param>
    /// <remarks>Matrix4 adopts the convention of using column vectors to represent a transformation matrix.</remarks>
    public void TransformBy(Matrix4 transformation)
    {
        Matrix3 m = new(transformation.M11, transformation.M12, transformation.M13,
            transformation.M21, transformation.M22, transformation.M23,
            transformation.M31, transformation.M32, transformation.M33);
        Vector3 v = new(transformation.M14, transformation.M24, transformation.M34);

        TransformBy(m, v);
    }

    /// <summary>
    /// Converts the value of this instance to its equivalent string representation.
    /// </summary>
    /// <returns>The string representation.</returns>
    public override string ToString()
    {
        return Type.ToString();
    }

    /// <summary>
    /// Creates a new entity that is a copy of the current instance.
    /// </summary>
    /// <returns>A new entity that is a copy of this instance.</returns>
    public abstract object Clone();
}
