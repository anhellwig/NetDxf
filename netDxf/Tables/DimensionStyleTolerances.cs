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

namespace netDxf.Tables;

/// <summary>
/// Represents the way tolerances are formatted in dimension entities.
/// </summary>
public class DimensionStyleTolerances :
    ICloneable
{
    private short dimtdec;
    private short dimalttd;

    /// <summary>
    /// Initializes a new instance of the <see cref="DimensionStyleTolerances"/> class.
    /// </summary>
    public DimensionStyleTolerances()
    {
        DisplayMethod = DimensionStyleTolerancesDisplayMethod.None;
        LowerLimit = 0.0;
        UpperLimit = 0.0;
        VerticalPlacement = DimensionStyleTolerancesVerticalPlacement.Middle;
        dimtdec = 4;
        SuppressLinearLeadingZeros = false;
        SuppressLinearTrailingZeros = false;
        SuppressZeroFeet = true;
        SuppressZeroInches = true;
        dimalttd = 2;
        AlternateSuppressLinearLeadingZeros = false;
        AlternateSuppressLinearTrailingZeros = false;
        AlternateSuppressZeroFeet = true;
        AlternateSuppressZeroInches = true;
    }

    /// <summary>
    /// Gets or sets the method for calculating the tolerance. (DIMTOL)
    /// </summary>
    /// <remarks>
    /// Default: None
    /// </remarks>
    public DimensionStyleTolerancesDisplayMethod DisplayMethod { get; set; }

    /// <summary>
    /// Gets or sets the maximum or upper tolerance value. When you select Symmetrical in DisplayMethod, this value is used for the tolerance. (DIMTP)
    /// </summary>
    /// <remarks>
    /// Default: 0.0
    /// </remarks>
    public double UpperLimit { get; set; }

    /// <summary>
    /// Gets or sets the minimum or lower tolerance value. (DIMTM)
    /// </summary>
    /// <remarks>
    /// Default: 0.0
    /// </remarks>
    public double LowerLimit { get; set; }

    /// <summary>
    /// Gets or sets the text vertical placement for symmetrical and deviation tolerances. (DIMTOLJ)
    /// </summary>
    /// <remarks>
    /// Default: Middle
    /// </remarks>
    public DimensionStyleTolerancesVerticalPlacement VerticalPlacement { get; set; }

    /// <summary>
    /// Gets or sets the number of decimal places. (DIMTDEC)
    /// </summary>
    /// <remarks>
    /// Default: 4<br/>
    /// It is recommended to use values in the range 0 to 8.
    /// </remarks>
    public short Precision
    {
        get => dimtdec;
        set
        {
            if (value < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(value), value,
                    "The tolerance precision must be equals or greater than zero.");
            }

            dimtdec = value;
        }
    }

    /// <summary>
    /// Suppresses leading zeros in linear decimal tolerance units. (DIMTZIN)
    /// </summary>
    /// <remarks>
    /// This value is part of the DIMTZIN variable.
    /// </remarks>
    public bool SuppressLinearLeadingZeros { get; set; }

    /// <summary>
    /// Suppresses trailing zeros in linear decimal tolerance units. (DIMTZIN)
    /// </summary>
    /// <remarks>
    /// This value is part of the DIMTZIN variable.
    /// </remarks>
    public bool SuppressLinearTrailingZeros { get; set; }

    /// <summary>
    /// Suppresses zero feet in architectural tolerance units. (DIMTZIN)
    /// </summary>
    /// <remarks>
    /// This value is part of the DIMTZIN variable.
    /// </remarks>
    public bool SuppressZeroFeet { get; set; }

    /// <summary>
    /// Suppresses zero inches in architectural tolerance units. (DIMTZIN)
    /// </summary>
    /// <remarks>
    /// This value is part of the DIMTZIN variable.
    /// </remarks>
    public bool SuppressZeroInches { get; set; }

    /// <summary>
    /// Gets or sets the number of decimal places of the tolerance alternate units. (DIMALTTD)
    /// </summary>
    /// <remarks>
    /// Default: 2<br/>
    /// It is recommended to use values in the range 0 to 8.
    /// </remarks>
    public short AlternatePrecision
    {
        get => dimalttd;
        set
        {
            if (value < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(value), value,
                    "The alternate precision must be equals or greater than zero.");
            }

            dimalttd = value;
        }
    }

    /// <summary>
    /// Suppresses leading zeros in linear decimal alternate tolerance units. (DIMALTTZ)
    /// </summary>
    /// <remarks>This value is part of the DIMALTTZ variable.</remarks>
    public bool AlternateSuppressLinearLeadingZeros { get; set; }

    /// <summary>
    /// Suppresses trailing zeros in linear decimal alternate tolerance units. (DIMALTTZ)
    /// </summary>
    /// <remarks>This value is part of the DIMALTTZ variable.</remarks>
    public bool AlternateSuppressLinearTrailingZeros { get; set; }

    /// <summary>
    /// Suppresses zero feet in architectural alternate tolerance units. (DIMALTTZ)
    /// </summary>
    /// <remarks>This value is part of the DIMALTTZ variable.</remarks>
    public bool AlternateSuppressZeroFeet { get; set; }

    /// <summary>
    /// Suppresses zero inches in architectural alternate tolerance units. (DIMALTTZ)
    /// </summary>
    /// <remarks>This value is part of the DIMALTTZ variable.</remarks>
    public bool AlternateSuppressZeroInches { get; set; }

    /// <summary>
    /// Creates a new <see cref="DimensionStyleTolerances"/> that is a copy of the current instance.
    /// </summary>
    /// <returns>A new <see cref="DimensionStyleTolerances"/> that is a copy of this instance.</returns>
    public object Clone()
    {
        return new DimensionStyleTolerances
        {
            DisplayMethod = DisplayMethod,
            UpperLimit = UpperLimit,
            LowerLimit = LowerLimit,
            VerticalPlacement = VerticalPlacement,
            Precision = dimtdec,
            SuppressLinearLeadingZeros = SuppressLinearLeadingZeros,
            SuppressLinearTrailingZeros = SuppressLinearTrailingZeros,
            SuppressZeroFeet = SuppressZeroFeet,
            SuppressZeroInches = SuppressZeroInches,
            AlternatePrecision = dimalttd,
            AlternateSuppressLinearLeadingZeros = AlternateSuppressLinearLeadingZeros,
            AlternateSuppressLinearTrailingZeros = AlternateSuppressLinearTrailingZeros,
            AlternateSuppressZeroFeet = AlternateSuppressZeroFeet,
            AlternateSuppressZeroInches = AlternateSuppressZeroInches,
        };
    }
}
