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
using netDxf.Collections;
using netDxf.Tables;

namespace netDxf.Entities;

/// <summary>
/// Represents a view in paper space of the model.
/// </summary>
/// <remarks>
/// The viewport with id equals 1 is the view of the paper space layout itself and it does not show the model.
/// </remarks>
public class Viewport :
    EntityObject
{
    /// <summary>
    /// Represents the method that will handle notifications when a clipping boundary is added to a <see cref="Viewport"/>.
    /// </summary>
    /// <param name="sender">The viewport whose clipping boundary changed.</param>
    /// <param name="e">The event data containing the added clipping boundary.</param>
    public delegate void ClippingBoundaryAddedEventHandler(Viewport sender, EntityChangeEventArgs e);

    /// <summary>
    /// Occurs when a clipping boundary is added to the viewport.
    /// </summary>
    public event ClippingBoundaryAddedEventHandler ClippingBoundaryAdded;

    /// <summary>
    /// Raises the <see cref="ClippingBoundaryAdded"/> event.
    /// </summary>
    /// <param name="item">The clipping boundary that was added.</param>
    protected virtual void OnClippingBoundaryAddedEvent(EntityObject item)
    {
        ClippingBoundaryAddedEventHandler ae = ClippingBoundaryAdded;
        ae?.Invoke(this, new EntityChangeEventArgs(item));
    }

    /// <summary>
    /// Represents the method that will handle notifications when a clipping boundary is removed from a <see cref="Viewport"/>.
    /// </summary>
    /// <param name="sender">The viewport whose clipping boundary changed.</param>
    /// <param name="e">The event data containing the removed clipping boundary.</param>
    public delegate void ClippingBoundaryRemovedEventHandler(Viewport sender, EntityChangeEventArgs e);

    /// <summary>
    /// Occurs when a clipping boundary is removed from the viewport.
    /// </summary>
    public event ClippingBoundaryRemovedEventHandler ClippingBoundaryRemoved;

    /// <summary>
    /// Raises the <see cref="ClippingBoundaryRemoved"/> event.
    /// </summary>
    /// <param name="item">The clipping boundary that was removed.</param>
    protected virtual void OnClippingBoundaryRemovedEvent(EntityObject item)
    {
        ClippingBoundaryRemovedEventHandler ae = ClippingBoundaryRemoved;
        ae?.Invoke(this, new EntityChangeEventArgs(item));
    }

    private Vector3 center;
    private short stacking;
    private EntityObject boundary;

    /// <summary>
    /// Initializes a new viewport object.
    /// </summary>
    public Viewport()
        : this(2)
    {
        Status |= ViewportStatusFlags.GridMode;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Viewport"/> class with the specified corners.
    /// </summary>
    /// <param name="bottomLeftCorner">The bottom-left corner of the viewport.</param>
    /// <param name="topRightCorner">The top-right corner of the viewport.</param>
    public Viewport(Vector2 bottomLeftCorner, Vector2 topRightCorner)
        : this(2)
    {
        center = new Vector3((topRightCorner.X + bottomLeftCorner.X) * 0.5,
            (topRightCorner.Y + bottomLeftCorner.Y) * 0.5, 0);
        Width = (topRightCorner.X - bottomLeftCorner.X) * 0.5;
        Height = (topRightCorner.Y - bottomLeftCorner.Y) * 0.5;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Viewport"/> class with the specified center, width, and height.
    /// </summary>
    /// <param name="center">The center point of the viewport.</param>
    /// <param name="width">The width of the viewport.</param>
    /// <param name="height">The height of the viewport.</param>
    public Viewport(Vector2 center, double width, double height)
        : this(2)
    {
        this.center = new Vector3(center.X, center.Y, 0.0);
        Width = width;
        Height = height;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Viewport"/> class with the specified clipping boundary.
    /// </summary>
    /// <param name="clippingBoundary">The clipping boundary of the viewport.</param>
    public Viewport(EntityObject clippingBoundary)
        : this(2)
    {
        ClippingBoundary = clippingBoundary;
    }

    internal Viewport(short id)
        : base(EntityType.Viewport, DxfObjectCode.Viewport)
    {
        center = Vector3.Zero;
        Width = 297;
        Height = 210;
        stacking = id;
        Id = id;
        ViewCenter = Vector2.Zero;
        SnapBase = Vector2.Zero;
        SnapSpacing = new Vector2(10.0);
        GridSpacing = new Vector2(10.0);
        ViewDirection = Vector3.UnitZ;
        ViewTarget = Vector3.Zero;
        LensLength = 50.0;
        FrontClipPlane = 0.0;
        BackClipPlane = 0.0;
        ViewHeight = 250;
        SnapAngle = 0.0;
        TwistAngle = 0.0;
        CircleZoomPercent = 1000;
        Status = ViewportStatusFlags.AdaptiveGridDisplay |
                 ViewportStatusFlags.DisplayGridBeyondDrawingLimits |
                 ViewportStatusFlags.CurrentlyAlwaysEnabled |
                 ViewportStatusFlags.UcsIconVisibility |
                 ViewportStatusFlags.GridMode;
        FrozenLayers = [];
        FrozenLayers.BeforeAddItem += FrozenLayers_BeforeAddItem;
        UcsOrigin = Vector3.Zero;
        UcsXAxis = Vector3.UnitX;
        UcsYAxis = Vector3.UnitY;
        Elevation = 0.0;
        boundary = null;
    }

    /// <summary>
    /// Gets or sets the center point in paper space units.
    /// </summary>
    public Vector3 Center
    {
        get => center;
        set => center = value;
    }

    /// <summary>
    /// Gets or sets the width in paper space units.
    /// </summary>
    public double Width { get; set; }

    /// <summary>
    /// Gets or sets the height in paper space units.
    /// </summary>
    public double Height { get; set; }

    /// <summary>
    /// Viewport status field:<br />
    /// -1 = On, but is fully off screen, or is one of the viewports that is not active because the $MAXACTVP count is currently being exceeded.<br />
    /// 0 = Off<br />
    /// 1 = Stacking value reserved for the layout view.
    /// positive value = On and active. The value indicates the order of stacking for the viewports, where 1 is the active viewport, 2 is the next, and so forth.
    /// </summary>
    public short Stacking
    {
        get => stacking;
        set
        {
            if (value < -1)
            {
                throw new ArgumentOutOfRangeException(nameof(value), "The stacking value must be greater than -1.");
            }

            stacking = value;
        }
    }

    /// <summary>
    /// Gets or sets the viewport ID.
    /// </summary>
    internal short Id { get; set; }

    /// <summary>
    /// Gets or sets the view center point (in DCS).
    /// </summary>
    public Vector2 ViewCenter { get; set; }

    /// <summary>
    /// Gets or sets the snap base point.
    /// </summary>
    public Vector2 SnapBase { get; set; }

    /// <summary>
    /// Gets or sets the snap spacing.
    /// </summary>
    public Vector2 SnapSpacing { get; set; }

    /// <summary>
    /// Gets or sets the grid spacing.
    /// </summary>
    public Vector2 GridSpacing { get; set; }

    /// <summary>
    /// Gets or sets the view direction vector (in WCS).
    /// </summary>
    public Vector3 ViewDirection { get; set; }

    /// <summary>
    /// Gets or sets the view target point (in WCS).
    /// </summary>
    public Vector3 ViewTarget { get; set; }

    /// <summary>
    /// Gets or sets the perspective lens length.
    /// </summary>
    public double LensLength { get; set; }

    /// <summary>
    /// Gets or sets the front clip plane Z value.
    /// </summary>
    public double FrontClipPlane { get; set; }

    /// <summary>
    /// Gets or sets the back clip plane Z value.
    /// </summary>
    public double BackClipPlane { get; set; }

    /// <summary>
    /// Gets or sets the view height (in model space units).
    /// </summary>
    public double ViewHeight { get; set; }

    /// <summary>
    /// Gets or sets the snap angle.
    /// </summary>
    public double SnapAngle { get; set; }

    /// <summary>
    /// Gets or sets the view twist angle.
    /// </summary>
    public double TwistAngle { get; set; }

    /// <summary>
    /// Gets or sets the circle zoom percent.
    /// </summary>
    public short CircleZoomPercent { get; set; }

    /// <summary>
    /// Gets the list of layers that are frozen in this viewport.
    /// </summary>
    /// <remarks>
    /// The FrozenLayers list cannot contain null items and layers that belong to different documents.
    /// Even if duplicate items should not cause any problems, it is not allowed to have two layers with the same name in the list.
    /// </remarks>
    public ObservableCollection<Layer> FrozenLayers { get; }

    /// <summary>
    /// Gets or sets the <see cref="ViewportStatusFlags">viewport status flags</see>:
    /// </summary>
    public ViewportStatusFlags Status { get; set; }

    /// <summary>
    /// Gets or sets the UCS origin.
    /// </summary>
    public Vector3 UcsOrigin { get; set; }

    /// <summary>
    /// Gets or sets the UCS X axis.
    /// </summary>
    public Vector3 UcsXAxis { get; set; }

    /// <summary>
    /// Gets or sets the UCS Y axis.
    /// </summary>
    public Vector3 UcsYAxis { get; set; }

    /// <summary>
    /// Gets or sets the elevation.
    /// </summary>
    public double Elevation { get; set; }

    /// <summary>
    /// Entity that serves as the viewport clipping boundary (only present if viewport is non-rectangular).
    /// </summary>
    /// <remarks>
    /// AutoCad does not allow the creation of viewports from open shapes such as LwPolylines, Polylines, or ellipse arcs;
    /// but if they are edited afterward, making them open, it will not complain, and they will work without problems.
    /// So, it is possible to use open shapes as clipping boundaries, even if it is not recommended.
    /// It might not be supported by all programs that read DXF files and a redraw of the layout might be required to show them correctly inside AutoCad.<br />
    /// Only X and Y coordinates will be used the entity normal will be considered as UnitZ.<br />
    /// When the viewport is added to the document this entity will be added too.
    /// </remarks>
    public EntityObject ClippingBoundary
    {
        get => boundary;
        set
        {
            if (value != null)
            {
                BoundingRectangle abbr;
                switch (value.Type)
                {
                    case EntityType.Circle:
                        Circle circle = (Circle)value;
                        abbr = new BoundingRectangle(new Vector2(circle.Center.X, circle.Center.Y), circle.Radius);
                        break;
                    case EntityType.Ellipse:
                        Ellipse ellipse = (Ellipse)value;
                        abbr = new BoundingRectangle(new Vector2(ellipse.Center.X, ellipse.Center.Y), ellipse.MajorAxis,
                            ellipse.MinorAxis, ellipse.Rotation);
                        break;
                    case EntityType.Polyline2D:
                        Polyline2D poly2D = (Polyline2D)value;
                        abbr = new BoundingRectangle(
                            poly2D.PolygonalVertexes(6, MathHelper.Epsilon, MathHelper.Epsilon));
                        break;
                    case EntityType.Polyline3D:
                        Polyline3D poly3D = (Polyline3D)value;
                        List<Vector2> pPoints = [];
                        foreach (Vector3 point in poly3D.Vertexes)
                        {
                            pPoints.Add(new Vector2(point.X, point.Y));
                        }

                        abbr = new BoundingRectangle(pPoints);
                        break;
                    case EntityType.Spline:
                        Spline spline = (Spline)value;
                        List<Vector2> sPoints = [];
                        foreach (Vector3 point in spline.ControlPoints)
                        {
                            sPoints.Add(new Vector2(point.X, point.Y));
                        }

                        abbr = new BoundingRectangle(sPoints);
                        break;
                    default:
                        throw new ArgumentException(
                            "Only lightweight polylines, polylines, circles, ellipses and splines are allowed as a viewport clipping boundary.");
                }

                Width = abbr.Width;
                Height = abbr.Height;
                center = new Vector3(abbr.Center.X, abbr.Center.Y, 0.0);
                Status |= ViewportStatusFlags.NonRectangularClipping;
            }
            else
            {
                Status &= ~ViewportStatusFlags.NonRectangularClipping;
            }

            // nothing else to do if it is the same
            if (ReferenceEquals(boundary, value))
                return;

            // remove the previous clipping boundary
            if (boundary != null)
            {
                boundary.RemoveReactor(this);
                OnClippingBoundaryRemovedEvent(boundary);
            }

            // add the new clipping boundary
            if (value != null)
            {
                value.AddReactor(this);
                OnClippingBoundaryAddedEvent(value);
            }

            boundary = value;
        }
    }

    /// <summary>
    /// Moves, scales, and/or rotates the current entity given a 3x3 transformation matrix and a translation vector.
    /// </summary>
    /// <param name="transformation">Transformation matrix.</param>
    /// <param name="translation">Translation vector.</param>
    /// <remarks>Matrix3 adopts the convention of using column vectors to represent a transformation matrix.</remarks>
    public override void TransformBy(Matrix3 transformation, Vector3 translation)
    {
        Vector3 newNormal = transformation * Normal;
        if (Vector3.Equals(Vector3.Zero, newNormal))
        {
            newNormal = Normal;
        }

        Normal = newNormal;

        EntityObject clippingEntity = ClippingBoundary;
        if (clippingEntity == null)
        {
            if (transformation.IsIdentity)
            {
                center += translation;
                return;
            }

            // when a view port is transformed a Polyline2D will be generated
            List<Polyline2DVertex> vertexes =
            [
                new(center.X - Width * 0.5, center.Y - Height * 0.5),
                new(center.X + Width * 0.5, center.Y - Height * 0.5),
                new(center.X + Width * 0.5, center.Y + Height * 0.5),
                new(center.X - Width * 0.5, center.Y + Height * 0.5)
            ];
            clippingEntity = new Polyline2D(vertexes, true);
        }

        clippingEntity.TransformBy(transformation, translation);
        ClippingBoundary = clippingEntity;
    }

    /// <summary>
    /// Creates a new viewport that is a copy of the current instance.
    /// </summary>
    /// <returns>A new viewport that is a copy of this instance.</returns>
    public override object Clone()
    {
        Viewport viewport = new()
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
            //viewport properties
            ClippingBoundary = (EntityObject)boundary?.Clone(),
            Center = center,
            Width = Width,
            Height = Height,
            Stacking = stacking,
            Id = Id,
            ViewCenter = ViewCenter,
            SnapBase = SnapBase,
            SnapSpacing = SnapSpacing,
            GridSpacing = GridSpacing,
            ViewDirection = ViewDirection,
            ViewTarget = ViewTarget,
            LensLength = LensLength,
            FrontClipPlane = FrontClipPlane,
            BackClipPlane = BackClipPlane,
            ViewHeight = ViewHeight,
            SnapAngle = SnapAngle,
            TwistAngle = TwistAngle,
            CircleZoomPercent = CircleZoomPercent,
            Status = Status,
            UcsOrigin = UcsOrigin,
            UcsXAxis = UcsXAxis,
            UcsYAxis = UcsYAxis,
            Elevation = Elevation
        };

        foreach (Layer layer in FrozenLayers)
            viewport.FrozenLayers.Add((Layer)layer.Clone());

        foreach (XData data in XData.Values)
            viewport.XData.Add((XData)data.Clone());

        return viewport;
    }

    private void FrozenLayers_BeforeAddItem(ObservableCollection<Layer> sender, ObservableCollectionEventArgs<Layer> e)
    {
        if (e.Item == null)
        {
            // the frozen layer list cannot contain null items
            e.Cancel = true;
        }
        else if (Owner != null && e.Item.Owner == null)
        {
            // the frozen layer and the viewport must belong to the same document
            e.Cancel = true;
        }
        else if (Owner == null && e.Item.Owner != null)
        {
            // the frozen layer and the viewport must belong to the same document
            e.Cancel = true;
        }
        else if (Owner != null && e.Item.Owner != null)
        {
            // the frozen layer and the viewport must belong to the same document
            if (!ReferenceEquals(Owner.Owner.Owner.Owner, e.Item.Owner.Owner))
            {
                e.Cancel = true;
            }
        }
        else if (FrozenLayers.Contains(e.Item))
        {
            // the frozen layer list cannot contain duplicates
            e.Cancel = true;
        }
    }
}
