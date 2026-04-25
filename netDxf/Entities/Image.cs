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
/// Represents a raster image <see cref="EntityObject">entity</see>.
/// </summary>
public class Image :
    EntityObject
{
    /// <summary>
    /// Represents the method that will handle image definition change notifications for an <see cref="Image"/>.
    /// </summary>
    /// <param name="sender">The image whose definition changed.</param>
    /// <param name="e">The event data containing the old and new image definitions.</param>
    public delegate void ImageDefinitionChangedEventHandler(Image sender,
        TableObjectChangedEventArgs<ImageDefinition> e);

    /// <summary>
    /// Occurs when the image definition changes.
    /// </summary>
    public event ImageDefinitionChangedEventHandler ImageDefinitionChanged;

    /// <summary>
    /// Raises the <see cref="ImageDefinitionChanged"/> event.
    /// </summary>
    /// <param name="oldImageDefinition">The previous image definition.</param>
    /// <param name="newImageDefinition">The new image definition.</param>
    /// <returns>The image definition to assign after the event has been handled.</returns>
    protected virtual ImageDefinition OnImageDefinitionChangedEvent(ImageDefinition oldImageDefinition,
        ImageDefinition newImageDefinition)
    {
        ImageDefinitionChangedEventHandler ae = ImageDefinitionChanged;
        if (ae != null)
        {
            TableObjectChangedEventArgs<ImageDefinition> eventArgs = new(oldImageDefinition, newImageDefinition);
            ae(this, eventArgs);
            return eventArgs.NewValue;
        }

        return newImageDefinition;
    }

    private Vector2 uvector;
    private Vector2 vvector;
    private double width;
    private double height;
    private ImageDefinition imageDefinition;
    private short brightness;
    private short contrast;
    private short fade;
    private ClippingBoundary clippingBoundary;

    internal Image()
        : base(EntityType.Image, DxfObjectCode.Image)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Image"/> class.
    /// </summary>
    /// <param name="imageDefinition">Image definition.</param>
    /// <param name="position">Image <see cref="Vector2">position</see> in world coordinates.</param>
    /// <param name="size">Image <see cref="Vector2">size</see> in world coordinates.</param>
    public Image(ImageDefinition imageDefinition, Vector2 position, Vector2 size)
        : this(imageDefinition, new Vector3(position.X, position.Y, 0.0), size.X, size.Y)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Image"/> class.
    /// </summary>
    /// <param name="imageDefinition">Image definition.</param>
    /// <param name="position">Image <see cref="Vector3">position</see> in world coordinates.</param>
    /// <param name="size">Image <see cref="Vector2">size</see> in world coordinates.</param>
    public Image(ImageDefinition imageDefinition, Vector3 position, Vector2 size)
        : this(imageDefinition, position, size.X, size.Y)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Image"/> class.
    /// </summary>
    /// <param name="imageDefinition">Image definition.</param>
    /// <param name="position">Image <see cref="Vector2">position</see> in world coordinates.</param>
    /// <param name="width">Image width in world coordinates.</param>
    /// <param name="height">Image height in world coordinates.</param>
    public Image(ImageDefinition imageDefinition, Vector2 position, double width, double height)
        : this(imageDefinition, new Vector3(position.X, position.Y, 0.0), width, height)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Image"/> class.
    /// </summary>
    /// <param name="imageDefinition">Image definition.</param>
    /// <param name="position">Image <see cref="Vector3">position</see> in world coordinates.</param>
    /// <param name="width">Image width in world coordinates.</param>
    /// <param name="height">Image height in world coordinates.</param>
    public Image(ImageDefinition imageDefinition, Vector3 position, double width, double height)
        : base(EntityType.Image, DxfObjectCode.Image)
    {
        this.imageDefinition = imageDefinition ?? throw new ArgumentNullException(nameof(imageDefinition));
        Position = position;
        uvector = Vector2.UnitX;
        vvector = Vector2.UnitY;
        if (width <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(width), width, "The Image width must be greater than zero.");
        }

        this.width = width;
        if (height <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(height), height,
                "The Image height must be greater than zero.");
        }

        this.height = height;
        Clipping = false;
        brightness = 50;
        contrast = 50;
        fade = 0;
        DisplayOptions = ImageDisplayFlags.ShowImage | ImageDisplayFlags.ShowImageWhenNotAlignedWithScreen |
                         ImageDisplayFlags.UseClippingBoundary;
        clippingBoundary = new ClippingBoundary(0, 0, imageDefinition.Width, imageDefinition.Height);
    }

    /// <summary>
    /// Gets or sets the image <see cref="Vector3">position</see> in world coordinates.
    /// </summary>
    public Vector3 Position { get; set; }

    /// <summary>
    /// Gets or sets the image <see cref="Vector2">U-vector</see>.
    /// </summary>
    public Vector2 Uvector
    {
        get => uvector;
        set
        {
            if (Vector2.Equals(Vector2.Zero, value))
            {
                throw new ArgumentException("The U vector can not be the zero vector.", nameof(value));
            }

            uvector = Vector2.Normalize(value);
        }
    }

    /// <summary>
    /// Gets or sets the image <see cref="Vector2">V-vector</see>.
    /// </summary>
    public Vector2 Vvector
    {
        get => vvector;
        set
        {
            if (Vector2.Equals(Vector2.Zero, value))
            {
                throw new ArgumentException("The V vector can not be the zero vector.", nameof(value));
            }

            vvector = Vector2.Normalize(value);
        }
    }

    /// <summary>
    /// Gets or sets the height of the image in drawing units.
    /// </summary>
    public double Height
    {
        get => height;
        set
        {
            if (value <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(value), value,
                    "The Image height must be greater than zero.");
            }

            height = value;
        }
    }

    /// <summary>
    /// Gets or sets the width of the image in drawing units.
    /// </summary>
    public double Width
    {
        get => width;
        set
        {
            if (value <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(value), value,
                    "The Image width must be greater than zero.");
            }

            width = value;
        }
    }

    /// <summary>
    /// Gets or sets the image rotation in degrees.
    /// </summary>
    /// <remarks>The image rotation is the angle of the U-vector.</remarks>
    public double Rotation
    {
        get => Vector2.Angle(uvector) * MathHelper.RadToDeg;
        set
        {
            List<Vector2> uv = MathHelper.Transform(new List<Vector2> { uvector, vvector },
                MathHelper.NormalizeAngle(value) * MathHelper.DegToRad,
                CoordinateSystem.Object, CoordinateSystem.World);
            uvector = uv[0];
            vvector = uv[1];
        }
    }

    /// <summary>
    /// Gets the <see cref="ImageDefinition">image definition</see>.
    /// </summary>
    public ImageDefinition Definition
    {
        get => imageDefinition;
        set
        {
            if (value == null)
            {
                throw new ArgumentNullException(nameof(value));
            }

            imageDefinition = OnImageDefinitionChangedEvent(imageDefinition, value);
        }
    }

    /// <summary>
    /// Gets or sets the clipping state: false = off, true = on.
    /// </summary>
    public bool Clipping { get; set; }

    /// <summary>
    /// Gets or sets the brightness value (0-100; default = 50)
    /// </summary>
    public short Brightness
    {
        get => brightness;
        set
        {
            if (value is < 0 or > 100)
            {
                throw new ArgumentOutOfRangeException(nameof(value), value,
                    "Accepted brightness values range from 0 to 100.");
            }

            brightness = value;
        }
    }

    /// <summary>
    /// Gets or sets the contrast value (0-100; default = 50)
    /// </summary>
    public short Contrast
    {
        get => contrast;
        set
        {
            if (value is < 0 or > 100)
            {
                throw new ArgumentOutOfRangeException(nameof(value), value,
                    "Accepted contrast values range from 0 to 100.");
            }

            contrast = value;
        }
    }

    /// <summary>
    /// Gets or sets the fade value (0-100; default = 0)
    /// </summary>
    public short Fade
    {
        get => fade;
        set
        {
            if (value is < 0 or > 100)
            {
                throw new ArgumentOutOfRangeException(nameof(value), value,
                    "Accepted fade values range from 0 to 100.");
            }

            fade = value;
        }
    }

    /// <summary>
    /// Gets or sets the image display options.
    /// </summary>
    public ImageDisplayFlags DisplayOptions { get; set; }

    /// <summary>
    /// Gets or sets the image clipping boundary.
    /// </summary>
    /// <remarks>
    /// The vertexes coordinates of the clipping boundary are expressed in local coordinates of the image in pixels.
    /// Set as null to restore the default clipping boundary, full image.
    /// </remarks>
    public ClippingBoundary ClippingBoundary
    {
        get => clippingBoundary;
        set => clippingBoundary = value ?? new ClippingBoundary(0, 0, Definition.Width, Definition.Height);
    }

    /// <summary>
    /// Moves, scales, and/or rotates the current entity given a 3x3 transformation matrix and a translation vector.
    /// </summary>
    /// <param name="transformation">Transformation matrix.</param>
    /// <param name="translation">Translation vector.</param>
    /// <remarks>Matrix3 adopts the convention of using column vectors to represent a transformation matrix.</remarks>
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

        Vector3 v;
        v = transOW * new Vector3(Uvector.X * Width, Uvector.Y * Width, 0.0);
        v = transformation * v;
        v = transWO * v;
        Vector2 newUvector = new(v.X, v.Y);

        double newWidth;
        if (Vector2.Equals(Vector2.Zero, newUvector))
        {
            newUvector = Uvector;
            newWidth = MathHelper.Epsilon;
        }
        else
        {
            newWidth = newUvector.Modulus();
        }

        v = transOW * new Vector3(Vvector.X * Height, Vvector.Y * Height, 0.0);
        v = transformation * v;
        v = transWO * v;
        Vector2 newVvector = new(v.X, v.Y);

        double newHeight;
        if (Vector2.Equals(Vector2.Zero, newVvector))
        {
            newVvector = Uvector;
            newHeight = MathHelper.Epsilon;
        }
        else
        {
            newHeight = newVvector.Modulus();
        }

        Position = newPosition;
        Normal = newNormal;
        Uvector = newUvector;
        Vvector = newVvector;
        Width = newWidth;
        Height = newHeight;
    }

    /// <summary>
    /// Creates a new <see cref="Image"/> that is a copy of the current instance.
    /// </summary>
    /// <returns>A new <see cref="Image"/> that is a copy of this instance.</returns>
    public override object Clone()
    {
        Image entity = new()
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
            //Image properties
            Position = Position,
            Height = height,
            Width = width,
            Uvector = uvector,
            Vvector = vvector,
            //Rotation = this.rotation,
            Definition = (ImageDefinition)imageDefinition.Clone(),
            Clipping = Clipping,
            Brightness = brightness,
            Contrast = contrast,
            Fade = fade,
            DisplayOptions = DisplayOptions,
            ClippingBoundary = (ClippingBoundary)clippingBoundary.Clone()
        };

        foreach (XData data in XData.Values)
        {
            entity.XData.Add((XData)data.Clone());
        }

        return entity;
    }
}
