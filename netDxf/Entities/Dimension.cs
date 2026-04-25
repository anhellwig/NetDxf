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
using netDxf.Blocks;
using netDxf.Collections;
using netDxf.Tables;

namespace netDxf.Entities;

/// <summary>
/// Represents the base class for a dimension <see cref="EntityObject">entity</see>.
/// </summary>
/// <reamarks>
/// Once a dimension is added to the DXF document, its properties should not be modified or the changes will not be reflected in the saved DXF file.
/// </reamarks>
public abstract class Dimension :
    EntityObject
{
    /// <summary>
    /// Represents the method that will handle dimension style change notifications for a <see cref="Dimension"/>.
    /// </summary>
    /// <param name="sender">The dimension whose style changed.</param>
    /// <param name="e">The event data containing the old and new dimension styles.</param>
    public delegate void DimensionStyleChangedEventHandler(Dimension sender,
        TableObjectChangedEventArgs<DimensionStyle> e);

    /// <summary>
    /// Occurs when the dimension style changes.
    /// </summary>
    public event DimensionStyleChangedEventHandler DimensionStyleChanged;

    /// <summary>
    /// Raises the <see cref="DimensionStyleChanged"/> event.
    /// </summary>
    /// <param name="oldStyle">The previous dimension style.</param>
    /// <param name="newStyle">The new dimension style.</param>
    /// <returns>The dimension style to assign after the event has been handled.</returns>
    protected virtual DimensionStyle OnDimensionStyleChangedEvent(DimensionStyle oldStyle, DimensionStyle newStyle)
    {
        DimensionStyleChangedEventHandler ae = DimensionStyleChanged;
        if (ae != null)
        {
            TableObjectChangedEventArgs<DimensionStyle> eventArgs = new(oldStyle, newStyle);
            ae(this, eventArgs);
            return eventArgs.NewValue;
        }

        return newStyle;
    }

    /// <summary>
    /// Represents the method that will handle dimension block change notifications for a <see cref="Dimension"/>.
    /// </summary>
    /// <param name="sender">The dimension whose block changed.</param>
    /// <param name="e">The event data containing the old and new blocks.</param>
    public delegate void DimensionBlockChangedEventHandler(Dimension sender, TableObjectChangedEventArgs<Block> e);

    /// <summary>
    /// Occurs when the dimension block changes.
    /// </summary>
    public event DimensionBlockChangedEventHandler DimensionBlockChanged;

    /// <summary>
    /// Raises the <see cref="DimensionBlockChanged"/> event.
    /// </summary>
    /// <param name="oldBlock">The previous dimension block.</param>
    /// <param name="newBlock">The new dimension block.</param>
    /// <returns>The block to assign after the event has been handled.</returns>
    protected virtual Block OnDimensionBlockChangedEvent(Block oldBlock, Block newBlock)
    {
        DimensionBlockChangedEventHandler ae = DimensionBlockChanged;
        if (ae != null)
        {
            TableObjectChangedEventArgs<Block> eventArgs = new(oldBlock, newBlock);
            ae(this, eventArgs);
            return eventArgs.NewValue;
        }

        return newBlock;
    }

    /// <summary>
    /// Represents the method that will handle notifications when a style override is added to a <see cref="Dimension"/>.
    /// </summary>
    /// <param name="sender">The dimension whose style override collection changed.</param>
    /// <param name="e">The event data containing the added override.</param>
    public delegate void DimensionStyleOverrideAddedEventHandler(Dimension sender,
        DimensionStyleOverrideChangeEventArgs e);

    /// <summary>
    /// Occurs when a dimension style override is added.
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
    /// Represents the method that will handle notifications when a style override is removed from a <see cref="Dimension"/>.
    /// </summary>
    /// <param name="sender">The dimension whose style override collection changed.</param>
    /// <param name="e">The event data containing the removed override.</param>
    public delegate void DimensionStyleOverrideRemovedEventHandler(Dimension sender,
        DimensionStyleOverrideChangeEventArgs e);

    /// <summary>
    /// Occurs when a dimension style override is removed.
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

    /// <summary>
    /// The reference position for the dimension line.
    /// </summary>
    protected Vector2 defPoint;

    /// <summary>
    /// The text reference position.
    /// </summary>
    protected Vector2 textRefPoint;

    private DimensionStyle style;
    private Block block;
    private double textRotation;
    private string userText;
    private double lineSpacing;

    /// <summary>
    /// Initializes a new instance of the <see cref="Dimension"/> class.
    /// </summary>
    protected Dimension(DimensionType type)
        : base(EntityType.Dimension, DxfObjectCode.Dimension)
    {
        defPoint = Vector2.Zero;
        textRefPoint = Vector2.Zero;
        DimensionType = type;
        AttachmentPoint = MTextAttachmentPoint.MiddleCenter;
        LineSpacingStyle = MTextLineSpacingStyle.AtLeast;
        lineSpacing = 1.0;
        block = null;
        style = DimensionStyle.Default;
        textRotation = 0.0;
        userText = string.Empty;
        Elevation = 0.0;
        StyleOverrides = new DimensionStyleOverrideDictionary();
        StyleOverrides.BeforeAddItem += StyleOverrides_BeforeAddItem;
        StyleOverrides.AddItem += StyleOverrides_AddItem;
        StyleOverrides.BeforeRemoveItem += StyleOverrides_BeforeRemoveItem;
        StyleOverrides.RemoveItem += StyleOverrides_RemoveItem;
    }

    /// <summary>
    /// Gets the reference <see cref="Vector2">position</see> for the dimension line in local coordinates.
    /// </summary>
    internal Vector2 DefinitionPoint
    {
        get => defPoint;
        set => defPoint = value;
    }

    /// <summary>
    /// Gets or sets if the text reference point has been set by the user. Set to false to reset the dimension text to its original position.
    /// </summary>
    public bool TextPositionManuallySet { get; set; }

    /// <summary>
    /// Gets or sets the text reference <see cref="Vector2">position</see>, the middle point of dimension text in local coordinates.
    /// </summary>
    /// <remarks>
    /// This value is related to the style property <c>FitTextMove</c>.
    /// If the style FitTextMove is set to BesidesDimLine the text reference point will take precedence over the offset value to place the dimension line.
    /// In case of Ordinate dimensions if the text has been manually set the text position will take precedence over the EndLeaderPoint only if FitTextMove
    /// has been set to OverDimLineWithoutLeader.
    /// </remarks>
    public Vector2 TextReferencePoint
    {
        get => textRefPoint;
        set
        {
            TextPositionManuallySet = true;
            textRefPoint = value;
        }
    }

    /// <summary>
    /// Gets or sets the style associated with the dimension.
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
    /// <remarks>Any dimension style value stored in this list will override its corresponding value in the assigned style to the dimension.</remarks>
    public DimensionStyleOverrideDictionary StyleOverrides { get; }

    /// <summary>
    /// Gets the dimension type.
    /// </summary>
    public DimensionType DimensionType { get; }

    /// <summary>
    /// Gets the actual measurement.
    /// </summary>
    public abstract double Measurement { get; }

    /// <summary>
    /// Gets or sets the dimension text attachment point.
    /// </summary>
    public MTextAttachmentPoint AttachmentPoint { get; set; }

    /// <summary>
    /// Get or sets the dimension text <see cref="MTextLineSpacingStyle">line spacing style</see>.
    /// </summary>
    public MTextLineSpacingStyle LineSpacingStyle { get; set; }

    /// <summary>
    /// Gets or sets the dimension text line spacing factor.
    /// </summary>
    /// <remarks>
    /// Percentage of default line spacing to be applied. Valid values range from 0.25 to 4.00, the default value 1.0.
    /// </remarks>
    public double LineSpacingFactor
    {
        get => lineSpacing;
        set
        {
            if (value is < 0.25 or > 4.0)
            {
                throw new ArgumentOutOfRangeException(nameof(value), value,
                    "The line spacing factor valid values range from 0.25 to 4.00");
            }

            lineSpacing = value;
        }
    }

    /// <summary>
    /// Gets the block that contains the entities that make up the dimension picture.
    /// </summary>
    /// <remarks>
    /// Set this value to null to force the program that reads the resulting DXF file to generate the dimension drawing block,
    /// some programs do not even care about this block and will always generate their own dimension drawings.<br />
    /// You can even use your own dimension drawing setting this value with the resulting block.
    /// The assigned block name is irrelevant, it will be automatically modified to accommodate the naming conventions of the blocks for dimension (*D#).<br />
    /// The block will be overwritten when adding the dimension to a <see cref="DxfDocument">DxfDocument</see> if <c>BuildDimensionBlocks</c> is set to true.
    /// </remarks>
    public Block Block
    {
        get => block;
        set => block = OnDimensionBlockChangedEvent(block, value);
    }

    /// <summary>
    /// Gets or sets the rotation angle in degrees of the dimension text away from its default orientation(the direction of the dimension line).
    /// </summary>
    public double TextRotation
    {
        get => textRotation;
        set => textRotation = MathHelper.NormalizeAngle(value);
    }

    /// <summary>
    /// Gets or sets the dimension text explicitly.
    /// </summary>
    /// <remarks>
    /// Dimension text explicitly entered by the user. Optional; default is the measurement.
    /// If null or "&lt;&gt;", the dimension measurement is drawn as the text,
    /// if " " (one blank space), the text is suppressed. Anything else is drawn as the text.
    /// </remarks>
    public string UserText
    {
        get => userText;
        set => userText = string.IsNullOrEmpty(value) ? string.Empty : value;
    }

    /// <summary>
    /// Gets or sets the dimension elevation, its position along its normal.
    /// </summary>
    public double Elevation { get; set; }

    /// <summary>
    /// Calculate the dimension reference points.
    /// </summary>
    protected abstract void CalculateReferencePoints();

    /// <summary>
    /// Gets the block that contains the entities that make up the dimension picture.
    /// </summary>
    /// <param name="name">Name to be assigned to the generated block.</param>
    /// <returns> The block that represents the actual dimension.</returns>
    protected abstract Block BuildBlock(string name);

    /// <summary>
    /// Updates the internal data of the dimension and if needed it rebuilds the block definition of the actual dimension.
    /// </summary>
    /// <remarks>
    /// This method needs to be manually called to reflect any change made to the dimension properties (geometry and/or style).
    /// </remarks>
    public void Update()
    {
        CalculateReferencePoints();

        if (block != null)
        {
            Block newBlock = BuildBlock(block.Name);
            block = OnDimensionBlockChangedEvent(block, newBlock);
        }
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
