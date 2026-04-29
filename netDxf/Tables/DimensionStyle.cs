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
using netDxf.Units;

namespace netDxf.Tables;

/// <summary>
/// Represents a dimension style.
/// </summary>
public class DimensionStyle :
    TableObject
{
    /// <summary>
    /// Represents the method that will handle linetype change notifications for a <see cref="DimensionStyle"/>.
    /// </summary>
    /// <param name="sender">The dimension style whose linetype changed.</param>
    /// <param name="e">The event data containing the old and new linetypes.</param>
    public delegate void LinetypeChangedEventHandler(TableObject sender, TableObjectChangedEventArgs<Linetype> e);

    /// <summary>
    /// Occurs when a linetype used by the dimension style changes.
    /// </summary>
    public event LinetypeChangedEventHandler LinetypeChanged;

    /// <summary>
    /// Raises the <see cref="LinetypeChanged"/> event.
    /// </summary>
    /// <param name="oldLinetype">The previous linetype.</param>
    /// <param name="newLinetype">The new linetype.</param>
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

    /// <summary>
    /// Represents the method that will handle text style change notifications for a <see cref="DimensionStyle"/>.
    /// </summary>
    /// <param name="sender">The dimension style whose text style changed.</param>
    /// <param name="e">The event data containing the old and new text styles.</param>
    public delegate void TextStyleChangedEventHandler(TableObject sender, TableObjectChangedEventArgs<TextStyle> e);

    /// <summary>
    /// Occurs when the text style used by the dimension style changes.
    /// </summary>
    public event TextStyleChangedEventHandler TextStyleChanged;

    /// <summary>
    /// Raises the <see cref="TextStyleChanged"/> event.
    /// </summary>
    /// <param name="oldTextStyle">The previous text style.</param>
    /// <param name="newTextStyle">The new text style.</param>
    /// <returns>The text style to assign after the event has been handled.</returns>
    protected virtual TextStyle OnTextStyleChangedEvent(TextStyle oldTextStyle, TextStyle newTextStyle)
    {
        TextStyleChangedEventHandler ae = TextStyleChanged;
        if (ae != null)
        {
            TableObjectChangedEventArgs<TextStyle> eventArgs = new(oldTextStyle, newTextStyle);
            ae(this, eventArgs);
            return eventArgs.NewValue;
        }

        return newTextStyle;
    }

    /// <summary>
    /// Represents the method that will handle block change notifications for a <see cref="DimensionStyle"/>.
    /// </summary>
    /// <param name="sender">The dimension style whose block reference changed.</param>
    /// <param name="e">The event data containing the old and new blocks.</param>
    public delegate void BlockChangedEventHandler(TableObject sender, TableObjectChangedEventArgs<Block> e);

    /// <summary>
    /// Occurs when a block used by the dimension style changes.
    /// </summary>
    public event BlockChangedEventHandler BlockChanged;

    /// <summary>
    /// Raises the <see cref="BlockChanged"/> event.
    /// </summary>
    /// <param name="oldBlock">The previous block reference.</param>
    /// <param name="newBlock">The new block reference.</param>
    /// <returns>The block to assign after the event has been handled.</returns>
    protected virtual Block OnBlockChangedEvent(Block oldBlock, Block newBlock)
    {
        BlockChangedEventHandler ae = BlockChanged;
        if (ae != null)
        {
            TableObjectChangedEventArgs<Block> eventArgs = new(oldBlock, newBlock);
            ae(this, eventArgs);
            return eventArgs.NewValue;
        }

        return newBlock;
    }

    // dimension and extension lines
    private AciColor dimclrd;
    private Linetype dimltype;
    private double dimdle;
    private double dimdli;

    private AciColor dimclre;
    private Linetype dimltex1;
    private Linetype dimltex2;
    private double dimexo;
    private double dimexe;
    private double dimfxl;

    // symbols and arrows
    private double dimasz;
    private Block dimldrblk;
    private Block dimblk1;
    private Block dimblk2;

    // text
    private TextStyle dimtxsty;
    private AciColor dimclrt;
    private double dimtxt;
    private double dimtfac;

    // fit
    private double dimscale;

    // primary units
    private short dimadec;
    private short dimdec;
    private string dimPrefix;
    private string dimSuffix;
    private double dimlfac;
    private AngleUnitType dimaunit;
    private double dimrnd;

    // alternate units
    private DimensionStyleAlternateUnits alternateUnits;

    // tolerances
    private DimensionStyleTolerances tolerances;

    /// <summary>
    /// Default dimension style name.
    /// </summary>
    public const string DefaultName = "Standard";

    /// <summary>
    /// Gets the default dimension style.
    /// </summary>
    public static DimensionStyle Default => new(DefaultName);

    /// <summary>
    /// Gets the ISO-25 dimension style as defined in AutoCad.
    /// </summary>
    public static DimensionStyle Iso25
    {
        get
        {
            DimensionStyle style = new("ISO-25")
            {
                DimBaselineSpacing = 3.75,
                ExtLineExtend = 1.25,
                ExtLineOffset = 0.625,
                ArrowSize = 2.5,
                CenterMarkSize = 2.5,
                TextHeight = 2.5,
                TextOffset = 0.625,
                TextOutsideAlign = true,
                TextInsideAlign = true,
                TextVerticalPlacement = DimensionStyleTextVerticalPlacement.Above,
                FitDimLineForce = true,
                DecimalSeparator = ',',
                LengthPrecision = 2,
                SuppressLinearTrailingZeros = true,
                AlternateUnits =
                {
                    LengthPrecision = 3,
                    Multiplier = 0.0394
                },
                Tolerances =
                {
                    VerticalPlacement = DimensionStyleTolerancesVerticalPlacement.Bottom,
                    Precision = 2,
                    SuppressLinearTrailingZeros = true,
                    AlternatePrecision = 3
                }
            };
            return style;
        }
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="DimensionStyle"/> class.
    /// </summary>
    /// <param name="name">The dimension style name.</param>
    public DimensionStyle(string name)
        : this(name, true)
    {
    }

    internal DimensionStyle(string name, bool checkName)
        : base(name, DxfObjectCode.DimStyle, checkName)
    {
        if (string.IsNullOrEmpty(name))
        {
            throw new ArgumentNullException(nameof(name),
                "The dimension style name should be at least one character long.");
        }

        IsReserved = name.Equals(DefaultName, StringComparison.OrdinalIgnoreCase);

        // dimension and extension lines
        dimclrd = AciColor.ByBlock;
        dimltype = Linetype.ByBlock;
        DimLineLineweight = Lineweight.ByBlock;
        dimdle = 0.0;
        dimdli = 0.38;
        DimLine1Off = false;
        DimLine2Off = false;

        dimclre = AciColor.ByBlock;
        dimltex1 = Linetype.ByBlock;
        dimltex2 = Linetype.ByBlock;
        ExtLineLineweight = Lineweight.ByBlock;
        ExtLine1Off = false;
        ExtLine2Off = false;
        dimexo = 0.0625;
        dimexe = 0.18;
        ExtLineFixed = false;
        dimfxl = 1.0;

        // symbols and arrows
        dimldrblk = null;
        dimblk1 = null;
        dimblk2 = null;
        dimasz = 0.18;
        CenterMarkSize = 0.09;

        // text
        dimtxsty = TextStyle.Default;
        dimclrt = AciColor.ByBlock;
        TextFillColor = null;
        dimtxt = 0.18;
        TextVerticalPlacement = DimensionStyleTextVerticalPlacement.Centered;
        TextHorizontalPlacement = DimensionStyleTextHorizontalPlacement.Centered;
        TextOffset = 0.09;
        TextInsideAlign = false;
        TextOutsideAlign = false;
        TextDirection = DimensionStyleTextDirection.LeftToRight;
        dimtfac = 1.0;

        // fit
        FitDimLineForce = false;
        FitDimLineInside = true;
        dimscale = 1.0;
        FitOptions = DimensionStyleFitOptions.BestFit;
        FitTextInside = false;
        FitTextMove = DimensionStyleFitTextMove.BesideDimLine;

        // primary units
        dimdec = 4;
        dimadec = 0;
        dimPrefix = string.Empty;
        dimSuffix = string.Empty;
        DecimalSeparator = '.';
        dimlfac = 1.0;
        dimaunit = AngleUnitType.DecimalDegrees;
        DimLengthUnits = LinearUnitType.Decimal;
        FractionType = FractionFormatType.Horizontal;
        SuppressLinearLeadingZeros = false;
        SuppressLinearTrailingZeros = false;
        SuppressZeroFeet = true;
        SuppressZeroInches = true;
        SuppressAngularLeadingZeros = false;
        SuppressAngularTrailingZeros = false;
        dimrnd = 0.0;

        // alternate units
        alternateUnits = new DimensionStyleAlternateUnits();

        // tolerances
        tolerances = new DimensionStyleTolerances();
    }

    /// <summary>
    /// Gets or set the color assigned to dimension lines, arrowheads, and dimension leader lines. (DIMCLRD)
    /// </summary>
    /// <remarks>
    /// Default: ByBlock<br />
    /// Only indexed AciColors are supported.
    /// </remarks>
    public AciColor DimLineColor
    {
        get => dimclrd;
        set => dimclrd = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Gets or sets the line type of the dimension line. (DIMLTYPE)
    /// </summary>
    /// <remarks>
    /// Default: ByBlock
    /// </remarks>
    public Linetype DimLineLinetype
    {
        get => dimltype;
        set
        {
            if (value == null)
            {
                throw new ArgumentNullException(nameof(value));
            }

            dimltype = OnLinetypeChangedEvent(dimltype, value);
        }
    }

    /// <summary>
    /// Gets or sets the line weight to dimension lines. (DIMLWD)
    /// </summary>
    /// <remarks>
    /// Default: ByBlock
    /// </remarks>
    public Lineweight DimLineLineweight { get; set; }

    /// <summary>
    /// Suppresses display of the first dimension line. (DIMSD1)
    /// </summary>
    /// <remarks>
    /// Default: false<br />
    /// To completely suppress the dimension line set both <see cref="DimLine1Off"/> and <see cref="DimLine2Off"/> to false.
    /// </remarks>
    public bool DimLine1Off { get; set; }

    /// <summary>
    /// Suppresses display of the second dimension line. (DIMSD2)
    /// </summary>
    /// <remarks>
    /// Default: false<br />
    /// To completely suppress the dimension line set both <see cref="DimLine1Off"/> and <see cref="DimLine2Off"/> to false.
    /// </remarks>
    public bool DimLine2Off { get; set; }

    /// <summary>
    /// Gets or sets the distance the dimension line extends beyond the extension line when
    /// oblique, architectural tick, integral, or no marks are drawn for arrowheads. (DIMDLE)
    /// </summary>
    /// <remarks>
    /// Default: 0.0
    /// </remarks>
    public double DimLineExtend
    {
        get => dimdle;
        set
        {
            if (value < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(value), value,
                    "The DimLineExtend must be equals or greater than zero.");
            }

            dimdle = value;
        }
    }

    /// <summary>
    /// Gets or sets the spacing of the dimension lines in baseline dimensions. (DIMDLI)
    /// </summary>
    /// <remarks>
    /// Default: 0.38<br />
    /// This value is stored only for information purposes.
    /// Base dimensions are a compound entity made of several dimensions, there is no actual DXF entity that represents that.
    /// </remarks>
    public double DimBaselineSpacing
    {
        get => dimdli;
        set
        {
            if (value < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(value), value,
                    "The DimBaselineSpacing must be equals or greater than zero.");
            }

            dimdli = value;
        }
    }

    /// <summary>
    /// Gets or sets the color assigned to extension lines, center marks, and centerlines. (DIMCLRE)
    /// </summary>
    /// <remarks>
    /// Default: ByBlock<br />
    /// Only indexed AciColors are supported.
    /// </remarks>
    public AciColor ExtLineColor
    {
        get => dimclre;
        set => dimclre = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Gets or sets the line type of the first extension line. (DIMLTEX1)
    /// </summary>
    /// <remarks>
    /// Default: ByBlock
    /// </remarks>
    public Linetype ExtLine1Linetype
    {
        get => dimltex1;
        set
        {
            if (value == null)
            {
                throw new ArgumentNullException(nameof(value));
            }

            dimltex1 = OnLinetypeChangedEvent(dimltex1, value);
        }
    }

    /// <summary>
    /// Gets or sets the line type of the second extension line. (DIMLTEX2)
    /// </summary>
    /// <remarks>
    /// Default: ByBlock
    /// </remarks>
    public Linetype ExtLine2Linetype
    {
        get => dimltex2;
        set
        {
            if (value == null)
            {
                throw new ArgumentNullException(nameof(value));
            }

            dimltex2 = OnLinetypeChangedEvent(dimltex2, value);
        }
    }

    /// <summary>
    /// Gets or sets line weight of extension lines. (DIMLWE)
    /// </summary>
    /// <remarks>
    /// Default: ByBlock
    /// </remarks>
    public Lineweight ExtLineLineweight { get; set; }

    /// <summary>
    /// Suppresses display of the first extension line. (DIMSE1)
    /// </summary>
    /// <remarks>
    /// Default: false
    /// </remarks>
    public bool ExtLine1Off { get; set; }

    /// <summary>
    /// Suppresses display of the second extension line. (DIMSE2)
    /// </summary>
    /// <remarks>
    /// Default: false
    /// </remarks>
    public bool ExtLine2Off { get; set; }

    /// <summary>
    /// Gets or sets how far extension lines are offset from origin points. (DIMEXO)
    /// </summary>
    /// <remarks>
    /// Default: 0.0625
    /// </remarks>
    public double ExtLineOffset
    {
        get => dimexo;
        set
        {
            if (value < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(value), value,
                    "The ExtLineOffset must be equals or greater than zero.");
            }

            dimexo = value;
        }
    }

    /// <summary>
    /// Gets or sets how far to extend the extension line beyond the dimension line. (DIMEXE)
    /// </summary>
    /// <remarks>
    /// Default: 0.18
    /// </remarks>
    public double ExtLineExtend
    {
        get => dimexe;
        set
        {
            if (value < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(value), value,
                    "The ExtLineExtend must be equals or greater than zero.");
            }

            dimexe = value;
        }
    }

    /// <summary>
    /// Enables fixed length extension lines. (DIMFXLON)
    /// </summary>
    /// <remarks>
    /// Default: false
    /// </remarks>
    public bool ExtLineFixed { get; set; }

    /// <summary>
    /// Gets or sets the total length of the extension lines starting from the dimension line toward the dimension origin. (DIMFXL)
    /// </summary>
    /// <remarks>
    /// Default: 1.0
    /// </remarks>
    public double ExtLineFixedLength
    {
        get => dimfxl;
        set
        {
            if (value < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(value), value,
                    "The ExtLineFixedLength must be equals or greater than zero.");
            }

            dimfxl = value;
        }
    }

    /// <summary>
    /// Gets or sets the arrowhead block for the first end of the dimension line. (DIMBLK1)
    /// </summary>
    /// <remarks>
    /// Default: null. Closed filled.
    /// </remarks>
    public Block DimArrow1
    {
        get => dimblk1;
        set => dimblk1 = value == null ? null : OnBlockChangedEvent(dimblk1, value);
    }

    /// <summary>
    /// Gets or sets the arrowhead block for the second end of the dimension line. (DIMBLK2)
    /// </summary>
    /// <remarks>
    /// Default: null. Closed filled.
    /// </remarks>
    public Block DimArrow2
    {
        get => dimblk2;
        set => dimblk2 = value == null ? null : OnBlockChangedEvent(dimblk2, value);
    }

    /// <summary>
    /// Gets or sets the arrowhead block for leaders. (DIMLDRBLK)
    /// </summary>
    /// <remarks>
    /// Default: null. Closed filled.
    /// </remarks>
    public Block LeaderArrow
    {
        get => dimldrblk;
        set => dimldrblk = value == null ? null : OnBlockChangedEvent(dimldrblk, value);
    }

    /// <summary>
    /// Controls the size of dimension line and leader line arrowheads. Also controls the size of hook lines. (DIMASZ)
    /// </summary>
    /// <remarks>
    /// Default: 0.18
    /// </remarks>
    public double ArrowSize
    {
        get => dimasz;
        set
        {
            if (value < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(value), value,
                    "The ArrowSize must be equals or greater than zero.");
            }

            dimasz = value;
        }
    }

    /// <summary>
    /// Controls the drawing of circle or arc center marks and centerlines. (DIMCEN)
    /// </summary>
    /// <remarks>
    /// Default: 0.09<br/>
    /// 0 - No center marks or lines are drawn.<br />
    /// greater than 0 - Center marks are drawn.<br />
    /// lower than 0 - Center marks and centerlines are drawn.<br />
    /// The absolute value specifies the size of the center mark or center line. 
    /// The size of the center line is the length of the center line segment that extends outside the circle or arc.
    /// It is also the size of the gap between the center mark and the start of the center line. 
    /// The size of the center mark is the distance from the center of the circle or arc to the end of the center mark.
    /// </remarks>
    public double CenterMarkSize { get; set; }

    /// <summary>
    /// Gets or sets the text style of the dimension. (DIMTXTSTY)
    /// </summary>
    /// <remarks>
    /// Default: Standard
    /// </remarks>
    public TextStyle TextStyle
    {
        get => dimtxsty;
        set
        {
            if (value == null)
            {
                throw new ArgumentNullException(nameof(value));
            }

            dimtxsty = OnTextStyleChangedEvent(dimtxsty, value);
        }
    }

    /// <summary>
    /// Gets or set the color of dimension text. (DIMCLRT)
    /// </summary>
    /// <remarks>
    /// Default: ByBlock<br />
    /// Only indexed AciColors are supported.
    /// </remarks>
    public AciColor TextColor
    {
        get => dimclrt;
        set => dimclrt = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Gets or set the background color of dimension text. Set to null to specify no color. (DIMTFILLCLR)
    /// </summary>
    /// <remarks>
    /// Default: null<br />
    /// Only indexed AciColors are supported.
    /// </remarks>
    public AciColor TextFillColor { get; set; }

    /// <summary>
    /// Gets or sets the height of dimension text, unless the current text style has a fixed height. (DIMTXT)
    /// </summary>
    /// <remarks>
    /// Default: 0.18
    /// </remarks>
    public double TextHeight
    {
        get => dimtxt;
        set
        {
            if (value <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(value), value,
                    "The TextHeight must be greater than zero.");
            }

            dimtxt = value;
        }
    }

    /// <summary>
    /// Gets or sets the horizontal positioning of dimension text. (DIMJUST)
    /// </summary>
    /// <remarks>
    /// Default: Centered
    /// </remarks>
    public DimensionStyleTextHorizontalPlacement TextHorizontalPlacement { get; set; }

    /// <summary>
    /// Gets or sets the vertical position of text in relation to the dimension line. (DIMTAD)
    /// </summary>
    /// <remarks>
    /// Default: Centered
    /// </remarks>
    public DimensionStyleTextVerticalPlacement TextVerticalPlacement { get; set; }

    /// <summary>
    /// Gets or sets the distance around the dimension text when the dimension line breaks to accommodate dimension text. (DIMGAP)
    /// </summary>
    /// <remarks>
    /// Default: 0.09<br />
    /// Displays a rectangular frame around the dimension text when negative values are used.
    /// </remarks>
    public double TextOffset { get; set; }

    /// <summary>
    /// Gets or sets if the dimension text is placed horizontally when inside extension lines. (DIMTIH)
    /// </summary>
    /// <remarks>
    /// Default: false
    /// </remarks>
    public bool TextInsideAlign { get; set; }

    /// <summary>
    /// Gets or sets if the dimension text is placed horizontally when outside extension lines. (DIMTOH)
    /// </summary>
    /// <remarks>
    /// Default: false
    /// </remarks>
    public bool TextOutsideAlign { get; set; }

    /// <summary>
    /// Gets or sets the direction of the dimension text. (DIMTXTDIRECTION)
    /// </summary>
    /// <remarks>
    /// Default: LeftToRight
    /// </remarks>
    public DimensionStyleTextDirection TextDirection { get; set; }

    /// <summary>
    /// Gets or sets the scale of fractions relative to dimension text height. (DIMTFAC)
    /// </summary>
    /// <remarks>
    /// Default: 1.0<br />
    /// This value is only applicable to Architectural and Fractional units, and also
    /// controls the height factor applied to the tolerance text in relation with the dimension text height.
    /// </remarks>
    public double TextFractionHeightScale
    {
        get => dimtfac;
        set
        {
            if (value <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(value), value,
                    "The TextFractionHeightScale must be greater than zero.");
            }

            dimtfac = value;
        }
    }

    /// <summary>
    /// Gets or sets the drawing of a dimension line between the extension lines even when the text is placed outside the extension lines. (DIMTOFL)
    /// </summary>
    /// <remarks>
    /// Default: false
    /// </remarks>
    public bool FitDimLineForce { get; set; }

    /// <summary>
    /// Gets or sets the drawing of the dimension line and arrowheads even if not enough space is available inside the extension lines. (DIMSOXD)
    /// </summary>
    /// <remarks>
    /// Default: true<br />
    /// If not enough space is available inside the extension lines and FitTextInside is true,
    /// setting FitDimLineInside to false suppresses the arrowheads. If FitDimLineInside is false,
    /// FitDimLineInside has no effect.
    /// </remarks>
    public bool FitDimLineInside { get; set; }

    /// <summary>
    /// Get or set the overall scale factor applied to dimensioning variables that specify sizes, distances, or offsets. (DIMSCALE)
    /// </summary>
    /// <remarks>
    /// Default: 1.0<br/>
    /// DIMSCALE does not affect measured lengths, coordinates, or angles.<br/>
    /// DIMSCALE values of zero are not supported, any imported drawing with a zero value will set the scale to the default 1.0.
    /// </remarks>
    public double DimScaleOverall
    {
        get => dimscale;
        set
        {
            if (value <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(value), value,
                    "The DimScaleOverall must be greater than zero.");
            }

            dimscale = value;
        }
    }

    /// <summary>
    /// Gets or sets the placement of text and arrowheads based on the space available between the extension lines. (DIMATFIT)
    /// </summary>
    /// <remarks>
    /// Default: BestFit<br/>
    /// Not implemented in the dimension drawing.
    /// </remarks>
    public DimensionStyleFitOptions FitOptions { get; set; }

    /// <summary>
    /// Gets or sets the drawing of text between the extension lines. (DIMTIX)
    /// </summary>
    /// <remarks>
    /// Default: false
    /// </remarks>
    public bool FitTextInside { get; set; }

    /// <summary>
    /// Gets or sets the position of the text when it's moved either manually or automatically. (DIMTMOVE)
    /// </summary>
    /// <remarks>
    /// Default: BesideDimLine
    /// </remarks>
    public DimensionStyleFitTextMove FitTextMove { get; set; }

    /// <summary>
    /// Gets or sets the number of precision places displayed in angular dimensions. (DIMADEC)
    /// </summary>
    /// <remarks>
    /// Default: 0<br/>
    /// If set to -1 angular dimensions display the number of decimal places specified by LengthPrecision.
    /// It is recommended to use values in the range 0 to 8.
    /// </remarks>
    public short AngularPrecision
    {
        get => dimadec;
        set
        {
            if (value < -1)
            {
                throw new ArgumentOutOfRangeException(nameof(value), value,
                    "The AngularPrecision must be greater than -1.");
            }

            dimadec = value;
        }
    }

    /// <summary>
    /// Gets or sets the number of decimal places displayed for the primary units of a dimension. (DIMDEC)
    /// </summary>
    /// <remarks>
    /// Default: 2<br/>
    /// It is recommended to use values in the range 0 to 8.<br/>
    /// For architectural and fractional the precision used for the minimum fraction is 1/2^LinearDecimalPlaces.
    /// </remarks>
    public short LengthPrecision
    {
        get => dimdec;
        set
        {
            if (value < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(value), value,
                    "The LengthPrecision must be equals or greater than zero.");
            }

            dimdec = value;
        }
    }

    /// <summary>
    /// Gets or sets the text prefix for the dimension. (DIMPOST)
    /// </summary>
    /// <remarks>
    /// Default: string.Empty
    /// </remarks>
    public string DimPrefix
    {
        get => dimPrefix;
        set => dimPrefix = value ?? string.Empty;
    }

    /// <summary>
    /// Gets or sets the text suffix for the dimension. (DIMPOST)
    /// </summary>
    /// <remarks>
    /// Default: string.Empty
    /// </remarks>
    public string DimSuffix
    {
        get => dimSuffix;
        set => dimSuffix = value ?? string.Empty;
    }

    /// <summary>
    /// Gets or sets a single-character decimal separator to use when creating dimensions whose unit format is decimal. (DIMDSEP)
    /// </summary>
    /// <remarks>
    /// Default: "."
    /// </remarks>
    public char DecimalSeparator { get; set; }

    /// <summary>
    /// Gets or sets a scale factor for linear dimension measurements. (DIMLFAC)
    /// </summary>
    /// <remarks>
    /// All linear dimension distances, including radii, diameters, and coordinates, are multiplied by DimScaleLinear before being converted to dimension text.<br />
    /// Positive values of DimScaleLinear are applied to dimensions in both model space and paper space; negative values are applied to paper space only.<br />
    /// DimScaleLinear has no effect on angular dimensions.
    /// </remarks>
    public double DimScaleLinear
    {
        get => dimlfac;
        set
        {
            if (MathHelper.IsZero(value))
            {
                throw new ArgumentOutOfRangeException(nameof(value), value, "The scale factor cannot be zero.");
            }

            dimlfac = value;
        }
    }

    /// <summary>
    /// Gets or sets the units for all dimension types except angular. (DIMLUNIT)
    /// </summary>
    /// <remarks>
    /// Scientific<br/>
    /// Decimal<br/>
    /// Engineering<br/>
    /// Architectural<br/>
    /// Fractional
    /// </remarks>
    public LinearUnitType DimLengthUnits { get; set; }

    /// <summary>
    /// Gets or sets the units format for angular dimensions. (DIMAUNIT)
    /// </summary>
    /// <remarks>
    /// Decimal degrees<br/>
    /// Degrees/minutes/seconds<br/>
    /// Gradians<br/>
    /// Radians
    /// </remarks>
    public AngleUnitType DimAngularUnits
    {
        get => dimaunit;
        set
        {
            if (value == AngleUnitType.SurveyorUnits)
            {
                throw new ArgumentException("Surveyor's units are not applicable in angular dimensions.");
            }

            dimaunit = value;
        }
    }

    /// <summary>
    /// Gets or sets the fraction format when DIMLUNIT is set to Architectural or Fractional. (DIMFRAC)
    /// </summary>
    /// <remarks>
    /// Horizontal stacking<br/>
    /// Diagonal stacking<br/>
    /// Not stacked (for example, 1/2)
    /// </remarks>
    public FractionFormatType FractionType { get; set; }

    /// <summary>
    /// Suppresses leading zeros in linear decimal dimensions; for example, 0.5000 becomes .5000. (DIMZIN)
    /// </summary>
    /// <remarks>
    /// This value is part of the DIMZIN variable.
    /// </remarks>
    public bool SuppressLinearLeadingZeros { get; set; }

    /// <summary>
    /// Suppresses trailing zeros in linear decimal dimensions. (DIMZIN)
    /// </summary>
    /// <remarks>
    /// This value is part of the DIMZIN variable.
    /// </remarks>
    public bool SuppressLinearTrailingZeros { get; set; }

    /// <summary>
    /// Suppresses zero feet in architectural dimensions. (DIMZIN)
    /// </summary>
    /// <remarks>
    /// This value is part of the DIMZIN variable.
    /// </remarks>
    public bool SuppressZeroFeet { get; set; }

    /// <summary>
    /// Suppresses zero inches in architectural dimensions. (DIMZIN)
    /// </summary>
    /// <remarks>
    /// This value is part of the DIMZIN variable.
    /// </remarks>
    public bool SuppressZeroInches { get; set; }

    /// <summary>
    /// Suppresses leading zeros in angular decimal dimensions. (DIMZIN)
    /// </summary>
    /// <remarks>
    /// This value is part of the DIMAZIN variable.
    /// </remarks>
    public bool SuppressAngularLeadingZeros { get; set; }

    /// <summary>
    /// Suppresses trailing zeros in angular decimal dimensions. (DIMZIN)
    /// </summary>
    /// <remarks>
    /// This value is part of the DIMAZIN variable.
    /// </remarks>
    public bool SuppressAngularTrailingZeros { get; set; }

    /// <summary>
    /// Gets or sets the value to round all dimensioning distances. (DIMRND)
    /// </summary>
    /// <remarks>
    /// Default: 0 (no rounding off).<br/>
    /// If DIMRND is set to 0.25, all distances round to the nearest 0.25 unit.
    /// If you set DIMRND to 1.0, all distances round to the nearest integer.
    /// Note that the number of digits edited after the decimal point depends on the precision set by DIMDEC.
    /// DIMRND does not apply to angular dimensions.
    /// </remarks>
    public double DimRoundoff
    {
        get => dimrnd;
        set
        {
            if (value < 0.000001 && !MathHelper.IsZero(value, double.Epsilon))
            {
                throw new ArgumentOutOfRangeException(nameof(value), value,
                    "The nearest value to round all distances must be equal or greater than 0.000001 or zero (no rounding off).");
            }

            dimrnd = value;
        }
    }

    /// <summary>
    /// Gets or sets the alternate units format for dimensions.
    /// </summary>
    /// <remarks>Alternative units are not applicable for angular dimensions.</remarks>
    public DimensionStyleAlternateUnits AlternateUnits
    {
        get => alternateUnits;
        set => alternateUnits = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Gets or sets the tolerances format for dimensions.
    /// </summary>
    public DimensionStyleTolerances Tolerances
    {
        get => tolerances;
        set => tolerances = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Gets the owner of the actual dimension style.
    /// </summary>
    public new DimensionStyles Owner
    {
        get => (DimensionStyles)base.Owner;
        internal set => base.Owner = value;
    }

    /// <summary>
    /// Checks if this instance has been referenced by other DxfObjects. 
    /// </summary>
    /// <returns>
    /// Returns true if this instance has been referenced by other DxfObjects, false otherwise.
    /// It will always return false if this instance does not belong to a document.
    /// </returns>
    /// <remarks>
    /// This method returns the same value as the HasReferences method that can be found in the <see cref="TableObjects{T}"/> class.
    /// </remarks>
    public override bool HasReferences()
    {
        return Owner != null && Owner.HasReferences(Name);
    }

    /// <summary>
    /// Gets the list of DxfObjects referenced by this instance.
    /// </summary>
    /// <returns>
    /// A list of DxfObjectReference that contains the DxfObject referenced by this instance and the number of times it does.
    /// It will return null if this instance does not belong to a document.
    /// </returns>
    /// <remarks>
    /// This method returns the same list as the GetReferences method that can be found in the <see cref="TableObjects{T}"/> class.
    /// </remarks>
    public override List<DxfObjectReference> GetReferences()
    {
        return Owner?.GetReferences(Name);
    }

    /// <summary>
    /// Creates a new DimensionStyle that is a copy of the current instance.
    /// </summary>
    /// <param name="newName">DimensionStyle name of the copy.</param>
    /// <returns>A new DimensionStyle that is a copy of this instance.</returns>
    public override TableObject Clone(string newName)
    {
        DimensionStyle copy = new(newName)
        {
            // dimension lines
            DimLineColor = (AciColor)dimclrd.Clone(),
            DimLineLinetype = (Linetype)dimltype.Clone(),
            DimLineLineweight = DimLineLineweight,
            DimLine1Off = DimLine1Off,
            DimLine2Off = DimLine2Off,
            DimBaselineSpacing = dimdli,
            DimLineExtend = dimdle,

            // extension lines
            ExtLineColor = (AciColor)dimclre.Clone(),
            ExtLine1Linetype = (Linetype)dimltex1.Clone(),
            ExtLine2Linetype = (Linetype)dimltex2.Clone(),
            ExtLineLineweight = ExtLineLineweight,
            ExtLine1Off = ExtLine1Off,
            ExtLine2Off = ExtLine2Off,
            ExtLineOffset = dimexo,
            ExtLineExtend = dimexe,

            // symbols and arrows
            ArrowSize = dimasz,
            CenterMarkSize = CenterMarkSize,
            LeaderArrow = (Block)dimldrblk?.Clone(),
            DimArrow1 = (Block)dimblk1?.Clone(),
            DimArrow2 = (Block)dimblk2?.Clone(),

            // text appearance
            TextStyle = (TextStyle)dimtxsty.Clone(),
            TextColor = (AciColor)dimclrt.Clone(),
            TextFillColor = (AciColor)TextFillColor?.Clone(),
            TextHeight = dimtxt,
            TextHorizontalPlacement = TextHorizontalPlacement,
            TextVerticalPlacement = TextVerticalPlacement,
            TextOffset = TextOffset,
            TextFractionHeightScale = dimtfac,

            // fit
            FitDimLineForce = FitDimLineForce,
            FitDimLineInside = FitDimLineInside,
            DimScaleOverall = dimscale,
            FitOptions = FitOptions,
            FitTextInside = FitTextInside,
            FitTextMove = FitTextMove,

            // primary units
            AngularPrecision = dimadec,
            LengthPrecision = dimdec,
            DimPrefix = dimPrefix,
            DimSuffix = dimSuffix,
            DecimalSeparator = DecimalSeparator,
            DimScaleLinear = dimlfac,
            DimLengthUnits = DimLengthUnits,
            DimAngularUnits = dimaunit,
            FractionType = FractionType,
            SuppressLinearLeadingZeros = SuppressLinearLeadingZeros,
            SuppressLinearTrailingZeros = SuppressLinearTrailingZeros,
            SuppressZeroFeet = SuppressZeroFeet,
            SuppressZeroInches = SuppressZeroInches,
            SuppressAngularLeadingZeros = SuppressAngularLeadingZeros,
            SuppressAngularTrailingZeros = SuppressAngularTrailingZeros,
            DimRoundoff = dimrnd,

            // alternate units
            AlternateUnits = (DimensionStyleAlternateUnits)alternateUnits.Clone(),

            // tolerances
            Tolerances = (DimensionStyleTolerances)tolerances.Clone()
        };

        foreach (XData data in XData.Values)
        {
            copy.XData.Add((XData)data.Clone());
        }

        return copy;
    }

    /// <summary>
    /// Creates a new <see cref="DimensionStyle"/> that is a copy of the current instance.
    /// </summary>
    /// <returns>A new <see cref="DimensionStyle"/> that is a copy of this instance.</returns>
    public override object Clone()
    {
        return Clone(Name);
    }
}
