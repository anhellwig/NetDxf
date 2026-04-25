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
using System.Diagnostics;
using System.Text;
using System.Text.RegularExpressions;
using netDxf.Tables;

namespace netDxf.Entities;

/// <summary>
/// Represents a tolerance <see cref="EntityObject">entity</see>.
/// </summary>
public class Tolerance :
    EntityObject
{
    /// <summary>
    /// Represents the method that will handle tolerance style change notifications for a <see cref="Tolerance"/>.
    /// </summary>
    /// <param name="sender">The tolerance whose style changed.</param>
    /// <param name="e">The event data containing the old and new styles.</param>
    public delegate void ToleranceStyleChangedEventHandler(Tolerance sender,
        TableObjectChangedEventArgs<DimensionStyle> e);

    /// <summary>
    /// Occurs when the tolerance style changes.
    /// </summary>
    public event ToleranceStyleChangedEventHandler ToleranceStyleChanged;

    /// <summary>
    /// Raises the <see cref="ToleranceStyleChanged"/> event.
    /// </summary>
    /// <param name="oldStyle">The previous tolerance style.</param>
    /// <param name="newStyle">The new tolerance style.</param>
    /// <returns>The style to assign after the event has been handled.</returns>
    protected virtual DimensionStyle OnDimensionStyleChangedEvent(DimensionStyle oldStyle, DimensionStyle newStyle)
    {
        ToleranceStyleChangedEventHandler ae = ToleranceStyleChanged;
        if (ae != null)
        {
            TableObjectChangedEventArgs<DimensionStyle> eventArgs = new(oldStyle, newStyle);
            ae(this, eventArgs);
            return eventArgs.NewValue;
        }

        return newStyle;
    }

    private DimensionStyle style;
    private double textHeight;
    private double rotation;

    /// <summary>
    /// Initializes a new instance of the <see cref="Tolerance"/> class.
    /// </summary>
    public Tolerance()
        : this(null, Vector3.Zero)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Tolerance"/> class.
    /// </summary>
    /// <param name="tolerance"></param>
    public Tolerance(ToleranceEntry tolerance)
        : this(tolerance, Vector3.Zero)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Tolerance"/> class.
    /// </summary>
    /// <param name="tolerance"></param>
    /// <param name="position"></param>
    public Tolerance(ToleranceEntry tolerance, Vector2 position)
        : this(tolerance, new Vector3(position.X, position.Y, 0.0))
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Tolerance"/> class.
    /// </summary>
    /// <param name="tolerance"></param>
    /// <param name="position"></param>
    public Tolerance(ToleranceEntry tolerance, Vector3 position)
        : base(EntityType.Tolerance, DxfObjectCode.Tolerance)
    {
        Entry1 = tolerance;
        Entry2 = null;
        ProjectedToleranceZoneValue = string.Empty;
        ShowProjectedToleranceZoneSymbol = false;
        DatumIdentifier = string.Empty;

        style = DimensionStyle.Default;
        textHeight = style.TextHeight;
        Position = position;
        rotation = 0.0;
    }

    /// <summary>
    /// Gets or sets the first tolerance entry.
    /// </summary>
    public ToleranceEntry Entry1 { get; set; }

    /// <summary>
    /// Gets or sets the second tolerance entry.
    /// </summary>
    public ToleranceEntry Entry2 { get; set; }

    /// <summary>
    /// Gets or sets the text height.
    /// </summary>
    /// <remarks>
    /// Valid values must be greater than zero.
    /// By default it initially uses the text height defined in the style, when saved in the DXF this value is stored as extended data information.
    /// </remarks>
    public double TextHeight
    {
        get => textHeight;
        set
        {
            if (value <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(value), value,
                    "The tolerance text height must be greater than zero.");
            }

            textHeight = value;
        }
    }

    /// <summary>
    /// Gets or sets the projected tolerance zone value.
    /// </summary>
    /// <remarks>
    /// A projected tolerance zone controls the variation in height of the extended portion of a fixed perpendicular part
    /// and refines the tolerance to that specified by positional tolerances.
    /// </remarks>
    public string ProjectedToleranceZoneValue { get; set; }

    /// <summary>
    /// Gets or sets if the projected tolerance zone symbol will be shown after the projected tolerance zone value.
    /// </summary>
    public bool ShowProjectedToleranceZoneSymbol { get; set; }

    /// <summary>
    /// Gets or sets the datum identifying symbol.
    /// </summary>
    /// <remarks>
    /// A datum is a theoretically exact geometric reference from which you can establish the location and tolerance zones of other features.
    /// A point, line, plane, cylinder, or other geometry can serve as a datum.
    /// </remarks>
    public string DatumIdentifier { get; set; }

    /// <summary>
    /// Gets or sets the <see cref="DimensionStyle">leader style</see>.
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
    /// Gets or sets the leader <see cref="Vector3">position</see> in world coordinates.
    /// </summary>
    public Vector3 Position { get; set; }

    /// <summary>
    /// Gets or sets the leader rotation in degrees.
    /// </summary>
    public double Rotation
    {
        get => rotation;
        set => rotation = MathHelper.NormalizeAngle(value);
    }

    /// <summary>
    /// Converts the actual tolerance to its string representation.
    /// </summary>
    /// <returns>The tolerance string representation.</returns>
    public string ToStringRepresentation()
    {
        StringBuilder value = new();
        bool newLine = false;

        if (Entry1 != null)
        {
            value.Append(ToleranceEntryToString(Entry1));
            newLine = true;
        }

        if (Entry2 != null)
        {
            if (newLine)
                value.Append("^J");

            value.Append(ToleranceEntryToString(Entry2));
            newLine = true;
        }

        if (!(string.IsNullOrEmpty(ProjectedToleranceZoneValue) && !ShowProjectedToleranceZoneSymbol))
        {
            if (newLine)
                value.Append("^J");

            value.Append(ProjectedToleranceZoneValue);
            if (ShowProjectedToleranceZoneSymbol)
                value.Append("{\\Fgdt;p}");
            newLine = true;
        }

        if (!string.IsNullOrEmpty(DatumIdentifier))
        {
            if (newLine)
                value.Append("^J");

            value.Append(DatumIdentifier);
        }

        return value.ToString();
    }

    /// <summary>
    /// Converts the string representation of a tolerance to its tolerance entity equivalent.
    /// </summary>
    /// <param name="s">A string that represents a tolerance to convert.</param>
    /// <returns>The Tolerance entity equivalent to the tolerance contained in s.</returns>
    public static Tolerance ParseStringRepresentation(string s)
    {
        string[] lines = Regex.Split(s, "\\^J");

        ToleranceEntry t1 = null;
        ToleranceEntry t2 = null;
        string projValue = string.Empty;
        bool showProjSymbol = false;
        string datumIdentifier = string.Empty;

        for (int i = 0; i < lines.Length; i++)
        {
            string line = lines[i];
            if (line.StartsWith("{") || line.StartsWith("%%v"))
            {
                switch (i)
                {
                    case 0:
                        t1 = ParseToleranceEntry(line);
                        break;
                    case 1:
                        t2 = ParseToleranceEntry(line);
                        break;
                }
            }
            else
            {
                if (i == lines.Length - 1)
                {
                    datumIdentifier = line;
                }
                else
                {
                    StringBuilder value = new();

                    CharEnumerator chars = line.GetEnumerator();
                    while (chars.MoveNext())
                    {
                        char token = chars.Current;
                        if (token == '{')
                        {
                            char symbol = Symbol(chars);
                            if (symbol == 'p')
                                showProjSymbol = true;
                        }
                        else
                        {
                            value.Append(token);
                        }
                    }

                    projValue = value.ToString();
                }
            }
        }

        Tolerance tolerance = new()
        {
            Entry1 = t1,
            Entry2 = t2,
            ProjectedToleranceZoneValue = projValue,
            ShowProjectedToleranceZoneSymbol = showProjSymbol,
            DatumIdentifier = datumIdentifier
        };

        return tolerance;
    }

    /// <summary>
    /// Tries to convert the specified string representation of a tolerance to its tolerance entity equivalent.
    /// A return value indicates whether the conversion succeeded or failed.
    /// </summary>
    /// <param name="s">A string that represents the tolerance to convert.</param>
    /// <param name="result">If the conversion has been successful, it contains the tolerance entity equivalent to the string representation; otherwise, null.</param>
    /// <returns>True if the string was converted successfully; otherwise, false.</returns>
    public static bool TryParseStringRepresentation(string s, out Tolerance result)
    {
        try
        {
            result = ParseStringRepresentation(s);
        }
        catch
        {
            result = null;
            return false;
        }

        return true;
    }

    private static string ToleranceEntryToString(ToleranceEntry entry)
    {
        StringBuilder value = new();
        switch (entry.GeometricSymbol)
        {
            case ToleranceGeometricSymbol.None:
                break;
            case ToleranceGeometricSymbol.Position:
                value.Append("{\\Fgdt;j}");
                break;
            case ToleranceGeometricSymbol.Concentricity:
                value.Append("{\\Fgdt;r}");
                break;
            case ToleranceGeometricSymbol.Symmetry:
                value.Append("{\\Fgdt;i}");
                break;
            case ToleranceGeometricSymbol.Parallelism:
                value.Append("{\\Fgdt;f}");
                break;
            case ToleranceGeometricSymbol.Perpendicularity:
                value.Append("{\\Fgdt;b}");
                break;
            case ToleranceGeometricSymbol.Angularity:
                value.Append("{\\Fgdt;a}");
                break;
            case ToleranceGeometricSymbol.Cylindricity:
                value.Append("{\\Fgdt;g}");
                break;
            case ToleranceGeometricSymbol.Flatness:
                value.Append("{\\Fgdt;c}");
                break;
            case ToleranceGeometricSymbol.Roundness:
                value.Append("{\\Fgdt;e}");
                break;
            case ToleranceGeometricSymbol.Straightness:
                value.Append("{\\Fgdt;u}");
                break;
            case ToleranceGeometricSymbol.ProfileSurface:
                value.Append("{\\Fgdt;d}");
                break;
            case ToleranceGeometricSymbol.ProfileLine:
                value.Append("{\\Fgdt;k}");
                break;
            case ToleranceGeometricSymbol.CircularRunout:
                value.Append("{\\Fgdt;h}");
                break;
            case ToleranceGeometricSymbol.TotalRunOut:
                value.Append("{\\Fgdt;t}");
                break;
        }

        value.Append(ToleranceValueToString(entry.Tolerance1));
        value.Append(ToleranceValueToString(entry.Tolerance2));
        value.Append(DatumValueToString(entry.Datum1));
        value.Append(DatumValueToString(entry.Datum2));
        value.Append(DatumValueToString(entry.Datum3));

        return value.ToString();
    }

    private static string ToleranceValueToString(ToleranceValue tolerance)
    {
        StringBuilder value = new();
        value.Append("%%v");

        if (tolerance != null)
        {
            if (tolerance.ShowDiameterSymbol)
                value.Append("{\\Fgdt;n}");
            value.Append(tolerance.Value);
            switch (tolerance.MaterialCondition)
            {
                case ToleranceMaterialCondition.None:
                    break;
                case ToleranceMaterialCondition.Maximum:
                    value.Append("{\\Fgdt;m}");
                    break;
                case ToleranceMaterialCondition.Least:
                    value.Append("{\\Fgdt;l}");
                    break;
                case ToleranceMaterialCondition.Regardless:
                    value.Append("{\\Fgdt;s}");
                    break;
            }
        }

        return value.ToString();
    }

    private static string DatumValueToString(DatumReferenceValue datum)
    {
        StringBuilder value = new();
        value.Append("%%v");

        if (datum != null)
        {
            value.Append(datum.Value);
            switch (datum.MaterialCondition)
            {
                case ToleranceMaterialCondition.None:
                    break;
                case ToleranceMaterialCondition.Maximum:
                    value.Append("{\\Fgdt;m}");
                    break;
                case ToleranceMaterialCondition.Least:
                    value.Append("{\\Fgdt;l}");
                    break;
                case ToleranceMaterialCondition.Regardless:
                    value.Append("{\\Fgdt;s}");
                    break;
            }
        }

        return value.ToString();
    }

    private static ToleranceEntry ParseToleranceEntry(string line)
    {
        string[] values = Regex.Split(line, "%%v");

        ToleranceGeometricSymbol geom = ToleranceGeometricSymbol.None;
        ToleranceValue t1 = null;
        ToleranceValue t2 = null;
        DatumReferenceValue d1 = null;
        DatumReferenceValue d2 = null;
        DatumReferenceValue d3 = null;

        // the values array should contain up to 6 elements 
        Debug.Assert(values.Length <= 6, "The tolerance string representation is not well formatted");

        if (!string.IsNullOrEmpty(values[0]))
        {
            if (values[0].StartsWith("{"))
            {
                // geometric symbol
                CharEnumerator chars = values[0].GetEnumerator();
                char symbol = Symbol(chars);
                geom = ParseGeometricSymbol(symbol);
            }
        }

        for (int i = 1; i < values.Length; i++)
        {
            string value = values[i];

            switch (i)
            {
                case 1:
                    t1 = ParseToleranceValue(value);
                    break;
                case 2:
                    t2 = ParseToleranceValue(value);
                    break;
                case 3:
                    d1 = ParseDatumReferenceValue(value);
                    break;
                case 4:
                    d2 = ParseDatumReferenceValue(value);
                    break;
                case 5:
                    d3 = ParseDatumReferenceValue(value);
                    break;
            }
        }

        ToleranceEntry t = new()
        {
            GeometricSymbol = geom,
            Tolerance1 = t1,
            Tolerance2 = t2,
            Datum1 = d1,
            Datum2 = d2,
            Datum3 = d3
        };

        return t;
    }

    private static char Symbol(CharEnumerator chars)
    {
        while (chars.MoveNext())
        {
            if (chars.Current == ';')
            {
                if (chars.MoveNext())
                {
                    char s = chars.Current;
                    if (chars.MoveNext())
                    {
                        if (chars.Current == '}')
                        {
                            return s;
                        }

                        Debug.Assert(false, "The tolerance string representation is not well formatted");
                        return '\0';
                    }

                    Debug.Assert(false, "The tolerance string representation is not well formatted");
                    return '\0';
                }

                Debug.Assert(false, "The tolerance string representation is not well formatted");
                return '\0';
            }
        }

        Debug.Assert(false, "The tolerance string representation is not well formatted");
        return '\0';
    }

    private static ToleranceGeometricSymbol ParseGeometricSymbol(char symbol)
    {
        ToleranceGeometricSymbol geom = symbol switch
        {
            'j' => ToleranceGeometricSymbol.Position,
            'r' => ToleranceGeometricSymbol.Concentricity,
            'i' => ToleranceGeometricSymbol.Symmetry,
            'f' => ToleranceGeometricSymbol.Parallelism,
            'b' => ToleranceGeometricSymbol.Perpendicularity,
            'a' => ToleranceGeometricSymbol.Angularity,
            'g' => ToleranceGeometricSymbol.Cylindricity,
            'c' => ToleranceGeometricSymbol.Flatness,
            'e' => ToleranceGeometricSymbol.Roundness,
            'u' => ToleranceGeometricSymbol.Straightness,
            'd' => ToleranceGeometricSymbol.ProfileSurface,
            'k' => ToleranceGeometricSymbol.ProfileLine,
            'h' => ToleranceGeometricSymbol.CircularRunout,
            't' => ToleranceGeometricSymbol.TotalRunOut,
            _ => ToleranceGeometricSymbol.None
        };

        return geom;
    }

    private static ToleranceMaterialCondition ParseMaterialCondition(char symbol)
    {
        ToleranceMaterialCondition mat = symbol switch
        {
            'm' => ToleranceMaterialCondition.Maximum,
            'l' => ToleranceMaterialCondition.Least,
            's' => ToleranceMaterialCondition.Regardless,
            _ => ToleranceMaterialCondition.None
        };

        return mat;
    }

    private static ToleranceValue ParseToleranceValue(string s)
    {
        if (string.IsNullOrEmpty(s))
        {
            return null;
        }

        bool hasDiameterSymbol = false;
        StringBuilder value = new();
        ToleranceMaterialCondition mat = ToleranceMaterialCondition.None;

        CharEnumerator chars = s.GetEnumerator();
        while (chars.MoveNext())
        {
            char token = chars.Current;
            if (token == '{')
            {
                char symbol = Symbol(chars);
                if (symbol == 'n')
                {
                    hasDiameterSymbol = true;
                }
                else
                {
                    mat = ParseMaterialCondition(symbol);
                }
            }
            else
            {
                value.Append(token);
            }
        }

        ToleranceValue t = new()
        {
            ShowDiameterSymbol = hasDiameterSymbol,
            Value = value.ToString(),
            MaterialCondition = mat
        };

        return t;
    }

    private static DatumReferenceValue ParseDatumReferenceValue(string s)
    {
        if (string.IsNullOrEmpty(s))
            return null;

        StringBuilder value = new();
        ToleranceMaterialCondition mat = ToleranceMaterialCondition.None;

        CharEnumerator chars = s.GetEnumerator();
        while (chars.MoveNext())
        {
            char token = chars.Current;
            if (token == '{')
            {
                char symbol = Symbol(chars);
                mat = ParseMaterialCondition(symbol);
            }
            else
            {
                value.Append(token);
            }
        }

        DatumReferenceValue d = new()
        {
            Value = value.ToString(),
            MaterialCondition = mat
        };

        return d;
    }

    /// <summary>
    /// Moves, scales, and/or rotates the current entity given a 3x3 transformation matrix and a translation vector.
    /// </summary>
    /// <param name="transformation">Transformation matrix.</param>
    /// <param name="translation">Translation vector.</param>
    /// <remarks>
    /// Non-uniform scaling is not supported, also is not possible to make a symmetry of a Tolerance.<br />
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
        transOW *= Matrix3.RotationZ(Rotation * MathHelper.DegToRad);

        Matrix3 transWO = MathHelper.ArbitraryAxis(newNormal);
        transWO = transWO.Transpose();

        Vector3 v = transOW * Vector3.UnitX;
        v = transformation * v;
        v = transWO * v;
        Vector2 axisPoint = new(v.X, v.Y);
        double newRotation = Vector2.Angle(axisPoint) * MathHelper.RadToDeg;

        double scale = axisPoint.Modulus();
        double newTextHeight = TextHeight * scale;
        if (MathHelper.IsZero(newTextHeight))
        {
            newTextHeight = MathHelper.Epsilon;
        }

        TextHeight = newTextHeight;
        Position = newPosition;
        Rotation = newRotation;
        Normal = newNormal;
    }

    /// <summary>
    /// Creates a new AlignedDimension that is a copy of the current instance.
    /// </summary>
    /// <returns>A new AlignedDimension that is a copy of this instance.</returns>
    public override object Clone()
    {
        Tolerance entity = new()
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
            //Tolerance properties
            Entry1 = (ToleranceEntry)Entry1?.Clone(),
            Entry2 = (ToleranceEntry)Entry2?.Clone(),
            ProjectedToleranceZoneValue = ProjectedToleranceZoneValue,
            ShowProjectedToleranceZoneSymbol = ShowProjectedToleranceZoneSymbol,
            DatumIdentifier = DatumIdentifier,
            Style = (DimensionStyle)style.Clone(),
            TextHeight = textHeight,
            Position = Position,
            Rotation = rotation
        };

        foreach (XData data in XData.Values)
        {
            entity.XData.Add((XData)data.Clone());
        }

        return entity;
    }
}
