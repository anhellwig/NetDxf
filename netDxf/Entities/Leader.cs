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
using netDxf.Collections;
using netDxf.Tables;

namespace netDxf.Entities;

/// <summary>
/// Represents a leader <see cref="EntityObject">entity</see>.
/// </summary>
public class Leader :
    EntityObject
{
    /// <summary>
    /// Represents the method that will handle leader style change notifications for a <see cref="Leader"/>.
    /// </summary>
    /// <param name="sender">The leader whose style changed.</param>
    /// <param name="e">The event data containing the old and new styles.</param>
    public delegate void LeaderStyleChangedEventHandler(Leader sender, TableObjectChangedEventArgs<DimensionStyle> e);

    /// <summary>
    /// Occurs when the leader style changes.
    /// </summary>
    public event LeaderStyleChangedEventHandler LeaderStyleChanged;

    /// <summary>
    /// Raises the <see cref="LeaderStyleChanged"/> event.
    /// </summary>
    /// <param name="oldStyle">The previous leader style.</param>
    /// <param name="newStyle">The new leader style.</param>
    /// <returns>The style to assign after the event has been handled.</returns>
    protected virtual DimensionStyle OnDimensionStyleChangedEvent(DimensionStyle oldStyle, DimensionStyle newStyle)
    {
        LeaderStyleChangedEventHandler ae = LeaderStyleChanged;
        if (ae != null)
        {
            TableObjectChangedEventArgs<DimensionStyle> eventArgs = new(oldStyle, newStyle);
            ae(this, eventArgs);
            return eventArgs.NewValue;
        }

        return newStyle;
    }

    /// <summary>
    /// Represents the method that will handle notifications when an annotation is added to a <see cref="Leader"/>.
    /// </summary>
    /// <param name="sender">The leader whose annotation changed.</param>
    /// <param name="e">The event data containing the added annotation.</param>
    public delegate void AnnotationAddedEventHandler(Leader sender, EntityChangeEventArgs e);

    /// <summary>
    /// Occurs when an annotation is added to the leader.
    /// </summary>
    public event AnnotationAddedEventHandler AnnotationAdded;

    /// <summary>
    /// Raises the <see cref="AnnotationAdded"/> event.
    /// </summary>
    /// <param name="item">The annotation that was added.</param>
    protected virtual void OnAnnotationAddedEvent(EntityObject item)
    {
        AnnotationAddedEventHandler ae = AnnotationAdded;
        ae?.Invoke(this, new EntityChangeEventArgs(item));
    }

    /// <summary>
    /// Represents the method that will handle notifications when an annotation is removed from a <see cref="Leader"/>.
    /// </summary>
    /// <param name="sender">The leader whose annotation changed.</param>
    /// <param name="e">The event data containing the removed annotation.</param>
    public delegate void AnnotationRemovedEventHandler(Leader sender, EntityChangeEventArgs e);

    /// <summary>
    /// Occurs when an annotation is removed from the leader.
    /// </summary>
    public event AnnotationRemovedEventHandler AnnotationRemoved;

    /// <summary>
    /// Raises the <see cref="AnnotationRemoved"/> event.
    /// </summary>
    /// <param name="item">The annotation that was removed.</param>
    protected virtual void OnAnnotationRemovedEvent(EntityObject item)
    {
        AnnotationRemovedEventHandler ae = AnnotationRemoved;
        ae?.Invoke(this, new EntityChangeEventArgs(item));
    }

    /// <summary>
    /// Represents the method that will handle notifications when a style override is added to a <see cref="Leader"/>.
    /// </summary>
    /// <param name="sender">The leader whose style override collection changed.</param>
    /// <param name="e">The event data containing the added override.</param>
    public delegate void
        DimensionStyleOverrideAddedEventHandler(Leader sender, DimensionStyleOverrideChangeEventArgs e);

    /// <summary>
    /// Occurs when a leader style override is added.
    /// </summary>
    public event DimensionStyleOverrideAddedEventHandler DimensionStyleOverrideAdded;

    /// <summary>
    /// Raises the <see cref="DimensionStyleOverrideAdded"/> event.
    /// </summary>
    /// <param name="item">The override that was added.</param>
    protected virtual void OnDimensionStyleOverrideAddedEvent(DimensionStyleOverride item)
    {
        DimensionStyleOverrideAddedEventHandler ae = DimensionStyleOverrideAdded;
        ae?.Invoke(this, new DimensionStyleOverrideChangeEventArgs(item));
    }

    /// <summary>
    /// Represents the method that will handle notifications when a style override is removed from a <see cref="Leader"/>.
    /// </summary>
    /// <param name="sender">The leader whose style override collection changed.</param>
    /// <param name="e">The event data containing the removed override.</param>
    public delegate void DimensionStyleOverrideRemovedEventHandler(Leader sender,
        DimensionStyleOverrideChangeEventArgs e);

    /// <summary>
    /// Occurs when a leader style override is removed.
    /// </summary>
    public event DimensionStyleOverrideRemovedEventHandler DimensionStyleOverrideRemoved;

    /// <summary>
    /// Raises the <see cref="DimensionStyleOverrideRemoved"/> event.
    /// </summary>
    /// <param name="item">The override that was removed.</param>
    protected virtual void OnDimensionStyleOverrideRemovedEvent(DimensionStyleOverride item)
    {
        DimensionStyleOverrideRemovedEventHandler ae = DimensionStyleOverrideRemoved;
        ae?.Invoke(this, new DimensionStyleOverrideChangeEventArgs(item));
    }

    private DimensionStyle style;
    private EntityObject annotation;
    private bool hasHookline;
    private AciColor lineColor;
    private Vector2 direction;

    /// <summary>
    /// Initializes a new instance of the <see cref="Leader"/> class.
    /// </summary>
    /// <param name="vertexes">List of leader vertexes in local coordinates.</param>
    public Leader(IEnumerable<Vector2> vertexes)
        : this(vertexes, DimensionStyle.Default)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Leader"/> class.
    /// </summary>
    /// <param name="vertexes">List of leader vertexes in local coordinates.</param>
    /// <param name="style">Leader style.</param>
    public Leader(IEnumerable<Vector2> vertexes, DimensionStyle style)
        : this(vertexes, style, false)
    {
    }

    internal Leader(IEnumerable<Vector2> vertexes, DimensionStyle style, bool hasHookline)
        : base(EntityType.Leader, DxfObjectCode.Leader)
    {
        if (vertexes == null)
        {
            throw new ArgumentNullException(nameof(vertexes));
        }

        Vertexes = new List<Vector2>(vertexes);
        if (Vertexes.Count < 2)
        {
            throw new ArgumentOutOfRangeException(nameof(vertexes), Vertexes.Count,
                "The leader vertexes list requires at least two points.");
        }

        this.style = style ?? throw new ArgumentNullException(nameof(style));
        this.hasHookline = hasHookline;
        ShowArrowhead = true;
        PathType = LeaderPathType.StraightLineSegments;
        annotation = null;
        lineColor = AciColor.ByLayer;
        Elevation = 0.0;
        Offset = Vector2.Zero;
        direction = Vector2.UnitX;
        StyleOverrides = new DimensionStyleOverrideDictionary();
        StyleOverrides.BeforeAddItem += StyleOverrides_BeforeAddItem;
        StyleOverrides.AddItem += StyleOverrides_AddItem;
        StyleOverrides.BeforeRemoveItem += StyleOverrides_BeforeRemoveItem;
        StyleOverrides.RemoveItem += StyleOverrides_RemoveItem;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Leader"/> class.
    /// </summary>
    /// <param name="text">Leader text annotation.</param>
    /// <param name="vertexes">List of leader vertexes in local coordinates.</param>
    public Leader(string text, IEnumerable<Vector2> vertexes)
        : this(text, vertexes, DimensionStyle.Default)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Leader"/> class.
    /// </summary>
    /// <param name="text">Leader text annotation.</param>
    /// <param name="vertexes">List of leader vertexes in local coordinates.</param>
    /// <param name="style">Leader style.</param>
    public Leader(string text, IEnumerable<Vector2> vertexes, DimensionStyle style)
        : this(vertexes, style)
    {
        Annotation = BuildAnnotation(text);
        CalculateAnnotationDirection();
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Leader"/> class.
    /// </summary>
    /// <param name="tolerance">Leader tolerance annotation.</param>
    /// <param name="vertexes">List of leader vertexes in local coordinates.</param>
    public Leader(ToleranceEntry tolerance, IEnumerable<Vector2> vertexes)
        : this(tolerance, vertexes, DimensionStyle.Default)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Leader"/> class.
    /// </summary>
    /// <param name="tolerance">Leader tolerance annotation.</param>
    /// <param name="vertexes">List of leader vertexes in local coordinates.</param>
    /// <param name="style">Leader style.</param>
    public Leader(ToleranceEntry tolerance, IEnumerable<Vector2> vertexes, DimensionStyle style)
        : this(vertexes, style)
    {
        Annotation = BuildAnnotation(tolerance);
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Leader"/> class.
    /// </summary>
    /// <param name="block">Leader block annotation.</param>
    /// <param name="vertexes">List of leader vertexes in local coordinates.</param>
    public Leader(Block block, IEnumerable<Vector2> vertexes)
        : this(block, vertexes, DimensionStyle.Default)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Leader"/> class.
    /// </summary>
    /// <param name="block">Leader block annotation.</param>
    /// <param name="vertexes">List of leader vertexes in local coordinates.</param>
    /// <param name="style">Leader style.</param>
    public Leader(Block block, IEnumerable<Vector2> vertexes, DimensionStyle style)
        : this(vertexes, style)
    {
        Annotation = BuildAnnotation(block);
    }

    /// <summary>
    /// Gets or sets the leader style.
    /// </summary>
    public DimensionStyle Style
    {
        get => style;
        set
        {
            if (value == null)
            {
                throw new ArgumentNullException(nameof(value));
            }

            style = OnDimensionStyleChangedEvent(style, value);
        }
    }

    /// <summary>
    /// Gets the dimension style overrides list.
    /// </summary>
    /// <remarks>
    /// Any dimension style value stored in this list will override its corresponding value in the assigned style.
    /// </remarks>
    public DimensionStyleOverrideDictionary StyleOverrides { get; }

    /// <summary>
    /// Gets or sets if the arrowhead is drawn.
    /// </summary>
    public bool ShowArrowhead { get; set; }

    /// <summary>
    /// Gets or sets the way the leader is drawn.
    /// </summary>
    public LeaderPathType PathType { get; set; }

    /// <summary>
    /// Gets the leader vertexes list in local coordinates.
    /// </summary>
    /// <remarks>
    /// The leader vertexes list must have at least two points.
    /// </remarks>
    public List<Vector2> Vertexes { get; }

    /// <summary>
    /// Gets or sets the leader annotation entity.
    /// </summary>
    /// <remarks>
    /// Only MText, Text, Tolerance, and Insert entities are supported as a leader annotation.
    /// Even if AutoCad allows a Text entity to be part of a Leader it is not recommended, always use a MText entity instead.
    /// <br />
    /// Set the annotation property to null to create a Leader without annotation.
    /// </remarks>
    public EntityObject Annotation
    {
        get => annotation;
        set
        {
            if (value != null)
            {
                if (!(value.Type is EntityType.MText or EntityType.Text or EntityType.Insert or EntityType.Tolerance))
                {
                    throw new ArgumentException(
                        "Only MText, Text, Insert, and Tolerance entities are supported as a leader annotation.",
                        nameof(value));
                }
            }

            // nothing else to do if it is the same
            if (ReferenceEquals(annotation, value))
            {
                return;
            }

            // remove the previous annotation
            if (annotation != null)
            {
                annotation.RemoveReactor(this);
                OnAnnotationRemovedEvent(annotation);
            }

            // add the new annotation
            if (value != null)
            {
                value.AddReactor(this);
                OnAnnotationAddedEvent(value);
            }

            annotation = value;
        }
    }

    /// <summary>
    /// Gets or sets the leader hook position (last leader vertex).
    /// </summary>
    /// <remarks>
    /// This property allows easy access to the last leader vertex, aka leader hook position.
    /// </remarks>
    public Vector2 Hook
    {
        get => Vertexes[Vertexes.Count - 1];
        set => Vertexes[Vertexes.Count - 1] = value;
    }

    /// <summary>
    /// Gets if the leader has a hook line.
    /// </summary>
    /// <remarks>
    /// If set to true an additional vertex point (StartHookLine) will be created before the leader end point (hook).
    /// By default, only leaders with text annotation have hook lines.
    /// </remarks>
    public bool HasHookline
    {
        get => hasHookline;
        set
        {
            if (Vertexes.Count < 2)
            {
                throw new Exception("The leader vertexes list requires at least two points.");
            }

            if (hasHookline != value)
            {
                if (value)
                {
                    Vertexes.Insert(Vertexes.Count - 1, CalculateHookLine());
                }
                else
                {
                    Vertexes.RemoveAt(Vertexes.Count - 2);
                }
            }

            hasHookline = value;
        }
    }

    /// <summary>
    /// Gets or sets the leader line color if the style parameter DIMCLRD is set as BYBLOCK.
    /// </summary>
    public AciColor LineColor
    {
        get => lineColor;
        set => lineColor = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Gets or sets the entity <see cref="Vector3">normal</see>.
    /// </summary>
    public new Vector3 Normal
    {
        get => base.Normal;
        set => base.Normal = value;
    }

    /// <summary>
    /// Gets or sets the leader elevation.
    /// </summary>
    /// <remarks>This is the distance from the origin to the plane of the leader.</remarks>
    public double Elevation { get; set; }

    /// <summary>
    /// Gets or sets the offset from the last leader vertex (hook) to the annotation position.
    /// </summary>
    public Vector2 Offset { get; set; }

    /// <summary>
    /// Gets or sets the leader annotation direction.
    /// </summary>
    public Vector2 Direction
    {
        get => direction;
        set => direction = Vector2.Normalize(value);
    }

    /// <summary>
    /// Updates the leader entity to reflect the latest changes made to its properties.
    /// </summary>
    /// <param name="resetAnnotationPosition">
    /// If true the annotation position will be modified according to the position of the leader hook (last leader vertex),
    /// otherwise the leader hook will be moved according to the actual annotation position.
    /// </param>
    /// <remarks>
    /// This method should be manually called if the annotation position is modified, or the leader properties like
    /// <see cref="Style"/>, <see cref="Annotation"/>, and/or <see cref="Offset"/>.
    /// </remarks>
    public void Update(bool resetAnnotationPosition)
    {
        if (Vertexes.Count < 2)
        {
            throw new Exception("The leader vertexes list requires at least two points.");
        }

        if (annotation == null)
        {
            return;
        }

        CalculateAnnotationDirection();

        if (resetAnnotationPosition)
        {
            ResetAnnotationPosition();
        }
        else
        {
            ResetHookPosition();
        }

        if (hasHookline)
        {
            Vector2 vertex = CalculateHookLine();
            Vertexes[Vertexes.Count - 2] = vertex;
        }
    }

    private void CalculateAnnotationDirection()
    {
        double angle = 0.0;

        if (annotation != null)
        {
            switch (annotation.Type)
            {
                case EntityType.MText:
                    MText mText = (MText)annotation;
                    angle = mText.Rotation;
                    switch (mText.AttachmentPoint)
                    {
                        case MTextAttachmentPoint.TopRight:
                        case MTextAttachmentPoint.MiddleRight:
                        case MTextAttachmentPoint.BottomRight:
                            angle += 180.0;
                            break;
                    }

                    break;
                case EntityType.Text:
                    Text text = (Text)annotation;
                    angle = text.Rotation;
                    switch (text.Alignment)
                    {
                        case TextAlignment.TopRight:
                        case TextAlignment.MiddleRight:
                        case TextAlignment.BottomRight:
                        case TextAlignment.BaselineRight:
                            angle += 180.0;
                            break;
                    }

                    break;
                case EntityType.Insert:
                    angle = ((Insert)annotation).Rotation;
                    break;
                case EntityType.Tolerance:
                    angle = ((Tolerance)annotation).Rotation;
                    break;
                default:
                    throw new ArgumentException(
                        "Only MText, Text, Insert, and Tolerance entities are supported as a leader annotation.",
                        nameof(annotation));
            }
        }

        direction = Vector2.Rotate(Vector2.UnitX, angle * MathHelper.DegToRad);
    }

    private Vector2 CalculateHookLine()
    {
        DimensionStyleOverride styleOverride;

        double dimScale = Style.DimScaleOverall;
        if (StyleOverrides.TryGetValue(DimensionStyleOverrideType.DimScaleOverall, out styleOverride))
        {
            dimScale = (double)styleOverride.Value;
        }

        double arrowSize = Style.ArrowSize;
        if (StyleOverrides.TryGetValue(DimensionStyleOverrideType.ArrowSize, out styleOverride))
        {
            arrowSize = (double)styleOverride.Value;
        }

        return Hook - Direction * arrowSize * dimScale;
    }

    /// <summary>
    /// Resets the leader hook position according to the annotation position.
    /// </summary>
    private void ResetHookPosition()
    {
        DimensionStyleOverride styleOverride;

        DimensionStyleTextVerticalPlacement textVerticalPlacement = Style.TextVerticalPlacement;
        if (StyleOverrides.TryGetValue(DimensionStyleOverrideType.TextVerticalPlacement, out styleOverride))
        {
            textVerticalPlacement = (DimensionStyleTextVerticalPlacement)styleOverride.Value;
        }

        double textGap = Style.TextOffset;
        if (StyleOverrides.TryGetValue(DimensionStyleOverrideType.TextOffset, out styleOverride))
        {
            textGap = (double)styleOverride.Value;
        }

        double dimScale = Style.DimScaleOverall;
        if (StyleOverrides.TryGetValue(DimensionStyleOverrideType.DimScaleOverall, out styleOverride))
        {
            dimScale = (double)styleOverride.Value;
        }

        double textHeight = Style.TextHeight;
        if (StyleOverrides.TryGetValue(DimensionStyleOverrideType.TextHeight, out styleOverride))
        {
            textHeight = (double)styleOverride.Value;
        }

        AciColor textColor = Style.TextColor;
        if (StyleOverrides.TryGetValue(DimensionStyleOverrideType.TextColor, out styleOverride))
        {
            textColor = (AciColor)styleOverride.Value;
        }

        Vector2 position;
        Vector2 textOffset;
        Vector2 dir = Direction;
        int side;
        textGap *= dimScale;

        switch (annotation.Type)
        {
            case EntityType.MText:
                MText mText = (MText)annotation;
                side = MathHelper.Sign(dir.X);
                if (side == 0) side = MathHelper.Sign(dir.Y);
                if (mText.Rotation is > 90.0 and <= 270.0) side *= -1;

                if (side >= 0)
                {
                    mText.AttachmentPoint = mText.AttachmentPoint switch
                    {
                        MTextAttachmentPoint.TopRight => MTextAttachmentPoint.TopLeft,
                        MTextAttachmentPoint.MiddleRight => MTextAttachmentPoint.MiddleLeft,
                        MTextAttachmentPoint.BottomRight => MTextAttachmentPoint.BottomLeft,
                        _ => mText.AttachmentPoint
                    };
                }
                else
                {
                    mText.AttachmentPoint = mText.AttachmentPoint switch
                    {
                        MTextAttachmentPoint.TopLeft => MTextAttachmentPoint.TopRight,
                        MTextAttachmentPoint.MiddleLeft => MTextAttachmentPoint.MiddleRight,
                        MTextAttachmentPoint.BottomLeft => MTextAttachmentPoint.BottomRight,
                        _ => mText.AttachmentPoint
                    };
                }

                textOffset = textVerticalPlacement == DimensionStyleTextVerticalPlacement.Centered
                    ? new Vector2(side * textGap, 0.0)
                    : new Vector2(side * textGap, textGap);

                position = MathHelper.Transform(mText.Position, Normal, out _);
                Hook = position - Offset - Vector2.Rotate(textOffset, mText.Rotation * MathHelper.DegToRad);

                mText.Height = textHeight * dimScale;
                mText.Color = textColor.IsByBlock ? AciColor.ByLayer : textColor;
                break;

            case EntityType.Text:
                Text text = (Text)annotation;
                side = MathHelper.Sign(dir.X);
                if (side == 0) side = MathHelper.Sign(dir.Y);
                if (text.Rotation is > 90.0 and <= 270.0) side *= -1;

                if (side >= 0)
                {
                    text.Alignment = text.Alignment switch
                    {
                        TextAlignment.TopRight => TextAlignment.TopLeft,
                        TextAlignment.MiddleRight => TextAlignment.MiddleLeft,
                        TextAlignment.BottomRight => TextAlignment.BottomLeft,
                        TextAlignment.BaselineRight => TextAlignment.BaselineLeft,
                        _ => text.Alignment
                    };
                }
                else
                {
                    text.Alignment = text.Alignment switch
                    {
                        TextAlignment.TopLeft => TextAlignment.TopRight,
                        TextAlignment.MiddleLeft => TextAlignment.MiddleRight,
                        TextAlignment.BottomLeft => TextAlignment.BottomRight,
                        TextAlignment.BaselineLeft => TextAlignment.BaselineRight,
                        _ => text.Alignment
                    };
                }

                textOffset = textVerticalPlacement == DimensionStyleTextVerticalPlacement.Centered
                    ? new Vector2(side * textGap, 0.0)
                    : new Vector2(side * textGap, textGap);

                position = MathHelper.Transform(text.Position, Normal, out _);
                Hook = position - Offset - Vector2.Rotate(textOffset, text.Rotation * MathHelper.DegToRad);

                text.Height = textHeight * dimScale;
                text.Color = textColor.IsByBlock ? AciColor.ByLayer : textColor;
                break;

            case EntityType.Insert:
                Insert ins = (Insert)annotation;
                position = MathHelper.Transform(ins.Position, Normal, out _);
                Hook = position - Offset;
                ins.Color = textColor.IsByBlock ? AciColor.ByLayer : textColor;
                break;

            case EntityType.Tolerance:
                Tolerance tol = (Tolerance)annotation;
                position = MathHelper.Transform(tol.Position, Normal, out _);
                Hook = position - Offset;
                tol.Color = textColor.IsByBlock ? AciColor.ByLayer : textColor;
                break;

            default:
                throw new Exception($"The entity type: {annotation.Type} not supported as a leader annotation.");
        }
    }

    /// <summary>
    /// Resets the annotation position according to the leader hook.
    /// </summary>
    private void ResetAnnotationPosition()
    {
        DimensionStyleOverride styleOverride;

        DimensionStyleTextVerticalPlacement textVerticalPlacement = Style.TextVerticalPlacement;
        if (StyleOverrides.TryGetValue(DimensionStyleOverrideType.TextVerticalPlacement, out styleOverride))
        {
            textVerticalPlacement = (DimensionStyleTextVerticalPlacement)styleOverride.Value;
        }

        double textGap = Style.TextOffset;
        if (StyleOverrides.TryGetValue(DimensionStyleOverrideType.TextOffset, out styleOverride))
        {
            textGap = (double)styleOverride.Value;
        }

        double dimScale = Style.DimScaleOverall;
        if (StyleOverrides.TryGetValue(DimensionStyleOverrideType.DimScaleOverall, out styleOverride))
        {
            dimScale = (double)styleOverride.Value;
        }

        double textHeight = Style.TextHeight;
        if (StyleOverrides.TryGetValue(DimensionStyleOverrideType.TextHeight, out styleOverride))
        {
            textHeight = (double)styleOverride.Value;
        }

        AciColor textColor = Style.TextColor;
        if (StyleOverrides.TryGetValue(DimensionStyleOverrideType.TextColor, out styleOverride))
        {
            textColor = (AciColor)styleOverride.Value;
        }

        Vector2 hook = Hook;
        Vector2 position;
        Vector2 textOffset;
        Vector2 dir = Direction;
        int side;
        textGap *= dimScale;

        switch (annotation.Type)
        {
            case EntityType.MText:
                MText mText = (MText)annotation;
                side = MathHelper.Sign(dir.X);
                if (side == 0) side = MathHelper.Sign(dir.Y);
                if (mText.Rotation is > 90.0 and <= 270.0) side *= -1;

                if (side >= 0)
                {
                    mText.AttachmentPoint = mText.AttachmentPoint switch
                    {
                        MTextAttachmentPoint.TopRight => MTextAttachmentPoint.TopLeft,
                        MTextAttachmentPoint.MiddleRight => MTextAttachmentPoint.MiddleLeft,
                        MTextAttachmentPoint.BottomRight => MTextAttachmentPoint.BottomLeft,
                        _ => mText.AttachmentPoint
                    };
                }
                else
                {
                    mText.AttachmentPoint = mText.AttachmentPoint switch
                    {
                        MTextAttachmentPoint.TopLeft => MTextAttachmentPoint.TopRight,
                        MTextAttachmentPoint.MiddleLeft => MTextAttachmentPoint.MiddleRight,
                        MTextAttachmentPoint.BottomLeft => MTextAttachmentPoint.BottomRight,
                        _ => mText.AttachmentPoint
                    };
                }

                textOffset = textVerticalPlacement == DimensionStyleTextVerticalPlacement.Centered
                    ? new Vector2(side * textGap, 0.0)
                    : new Vector2(side * textGap, textGap);

                position = hook + Offset + Vector2.Rotate(textOffset, mText.Rotation * MathHelper.DegToRad);

                mText.Position = MathHelper.Transform(position, Normal, Elevation);
                mText.Height = textHeight * dimScale;
                mText.Color = textColor.IsByBlock ? AciColor.ByLayer : textColor;
                break;

            case EntityType.Text:
                Text text = (Text)annotation;
                side = MathHelper.Sign(dir.X);
                if (side == 0) side = MathHelper.Sign(dir.Y);
                if (text.Rotation is > 90.0 and <= 270.0) side *= -1;

                if (side >= 0)
                {
                    text.Alignment = text.Alignment switch
                    {
                        TextAlignment.TopRight => TextAlignment.TopLeft,
                        TextAlignment.MiddleRight => TextAlignment.MiddleLeft,
                        TextAlignment.BottomRight => TextAlignment.BottomLeft,
                        TextAlignment.BaselineRight => TextAlignment.BaselineLeft,
                        _ => text.Alignment
                    };
                }
                else
                {
                    text.Alignment = text.Alignment switch
                    {
                        TextAlignment.TopLeft => TextAlignment.TopRight,
                        TextAlignment.MiddleLeft => TextAlignment.MiddleRight,
                        TextAlignment.BottomLeft => TextAlignment.BottomRight,
                        TextAlignment.BaselineLeft => TextAlignment.BaselineRight,
                        _ => text.Alignment
                    };
                }

                textOffset = textVerticalPlacement == DimensionStyleTextVerticalPlacement.Centered
                    ? new Vector2(side * textGap, 0.0)
                    : new Vector2(side * textGap, textGap);

                position = hook + Offset + Vector2.Rotate(textOffset, text.Rotation * MathHelper.DegToRad);
                text.Position = MathHelper.Transform(position, Normal, Elevation);
                text.Height = textHeight * dimScale;
                text.Color = textColor.IsByBlock ? AciColor.ByLayer : textColor;
                break;

            case EntityType.Insert:
                Insert ins = (Insert)annotation;
                position = hook + Offset;
                ins.Position = MathHelper.Transform(position, Normal, Elevation);
                ins.Color = textColor.IsByBlock ? AciColor.ByLayer : textColor;
                break;

            case EntityType.Tolerance:
                Tolerance tol = (Tolerance)annotation;
                position = hook + Offset;
                tol.Position = MathHelper.Transform(position, Normal, Elevation);
                tol.Color = textColor.IsByBlock ? AciColor.ByLayer : textColor;
                break;

            default:
                throw new Exception($"The entity type: {annotation.Type} not supported as a leader annotation.");
        }
    }

    private MText BuildAnnotation(string text)
    {
        int side = Math.Sign(Vertexes[Vertexes.Count - 1].X - Vertexes[Vertexes.Count - 2].X);
        MTextAttachmentPoint attachment;
        Vector2 textOffset;
        if (style.TextVerticalPlacement == DimensionStyleTextVerticalPlacement.Centered)
        {
            textOffset = new Vector2(side * style.TextOffset * style.DimScaleOverall, 0.0);
            attachment = side >= 0 ? MTextAttachmentPoint.MiddleLeft : MTextAttachmentPoint.MiddleRight;
        }
        else
        {
            textOffset = new Vector2(side * style.TextOffset * style.DimScaleOverall,
                style.TextOffset * style.DimScaleOverall);
            attachment = side >= 0 ? MTextAttachmentPoint.BottomLeft : MTextAttachmentPoint.BottomRight;
        }

        Vector2 position = Hook + textOffset;
        Vector3 mTextPosition = MathHelper.Transform(position, Normal, Elevation);
        MText entity = new(text, mTextPosition, style.TextHeight * style.DimScaleOverall, 0.0, style.TextStyle)
        {
            Color = style.TextColor.IsByBlock ? AciColor.ByLayer : style.TextColor,
            AttachmentPoint = attachment
        };

        if (!MathHelper.IsZero(Vertexes[Vertexes.Count - 1].Y - Vertexes[Vertexes.Count - 2].Y))
        {
            HasHookline = true;
        }

        return entity;
    }

    private Insert BuildAnnotation(Block block)
    {
        return new Insert(block, Vertexes[Vertexes.Count - 1])
        {
            Color = style.TextColor.IsByBlock ? AciColor.ByLayer : style.TextColor
        };
    }

    private Tolerance BuildAnnotation(ToleranceEntry tolerance)
    {
        return new Tolerance(tolerance, Vertexes[Vertexes.Count - 1])
        {
            Color = style.TextColor.IsByBlock ? AciColor.ByLayer : style.TextColor,
            Style = style
        };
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

        double newElevation = Elevation;

        Matrix3 transOW = MathHelper.ArbitraryAxis(Normal);
        Matrix3 transWO = MathHelper.ArbitraryAxis(newNormal).Transpose();

        for (int i = 0; i < Vertexes.Count; i++)
        {
            Vector3 v = transOW * new Vector3(Vertexes[i].X, Vertexes[i].Y, Elevation);
            v = transformation * v + translation;
            v = transWO * v;
            Vertexes[i] = new Vector2(v.X, v.Y);
            newElevation = v.Z;
        }

        Vector3 newOffset = transOW * new Vector3(Offset.X, Offset.Y, Elevation);
        newOffset = transformation * newOffset;
        newOffset = transWO * newOffset;
        Offset = new Vector2(newOffset.X, newOffset.Y);

        Elevation = newElevation;
        Normal = newNormal;

        annotation?.TransformBy(transformation, translation);
    }

    /// <summary>
    /// Creates a new <see cref="Leader"/> that is a copy of the current instance.
    /// </summary>
    /// <returns>A new <see cref="Leader"/> that is a copy of this instance.</returns>
    public override object Clone()
    {
        Leader entity = new(Vertexes)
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
            //Leader properties
            Elevation = Elevation,
            Style = (DimensionStyle)style.Clone(),
            ShowArrowhead = ShowArrowhead,
            PathType = PathType,
            LineColor = lineColor,
            Annotation = (EntityObject)annotation?.Clone(),
            Offset = Offset,
            hasHookline = hasHookline
        };

        foreach (DimensionStyleOverride styleOverride in StyleOverrides.Values)
        {
            object copy = styleOverride.Value is ICloneable value ? value.Clone() : styleOverride.Value;
            entity.StyleOverrides.Add(new DimensionStyleOverride(styleOverride.Type, copy));
        }

        foreach (XData data in XData.Values)
        {
            entity.XData.Add((XData)data.Clone());
        }

        return entity;
    }

    private void StyleOverrides_BeforeAddItem(DimensionStyleOverrideDictionary sender,
        DimensionStyleOverrideDictionaryEventArgs e)
    {
        if (sender.TryGetValue(e.Item.Type, out DimensionStyleOverride old))
        {
            if (ReferenceEquals(old.Value, e.Item.Value))
            {
                e.Cancel = true;
            }
        }
    }

    private void StyleOverrides_AddItem(DimensionStyleOverrideDictionary sender,
        DimensionStyleOverrideDictionaryEventArgs e)
    {
        OnDimensionStyleOverrideAddedEvent(e.Item);
    }

    private void StyleOverrides_BeforeRemoveItem(DimensionStyleOverrideDictionary sender,
        DimensionStyleOverrideDictionaryEventArgs e)
    {
    }

    private void StyleOverrides_RemoveItem(DimensionStyleOverrideDictionary sender,
        DimensionStyleOverrideDictionaryEventArgs e)
    {
        OnDimensionStyleOverrideRemovedEvent(e.Item);
    }
}
