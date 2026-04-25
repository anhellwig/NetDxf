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
using netDxf.Units;

namespace netDxf.Tables;

/// <summary>
/// Represents a dimension style value that overrides a property of the style associated with a dimension.
/// </summary>
public class DimensionStyleOverride
{
    /// <summary>
    /// Initializes a new instance of the <see cref="DimensionStyleOverride"/> class.
    /// </summary>
    /// <param name="type">Type of the dimension style to override.</param>
    /// <param name="value">Value of the dimension style to override.</param>
    public DimensionStyleOverride(DimensionStyleOverrideType type, object value)
    {
        // check if the value is valid for its assigned type
        switch (type)
        {
            case DimensionStyleOverrideType.DimLineColor:
                if (value is not AciColor)
                {
                    throw new ArgumentException(
                        $"The DimensionStyleOverrideType.{type} dimension style override must be a valid {typeof(AciColor)}",
                        nameof(value));
                }

                break;
            case DimensionStyleOverrideType.DimLineLinetype:
                if (value is not Linetype)
                {
                    throw new ArgumentException(
                        $"The DimensionStyleOverrideType.{type} dimension style override must be a valid {typeof(Linetype)}",
                        nameof(value));
                }

                break;
            case DimensionStyleOverrideType.DimLineLineweight:
                if (value is not Lineweight)
                {
                    throw new ArgumentException(
                        $"The DimensionStyleOverrideType.{type} dimension style override must be a valid {typeof(Lineweight)}",
                        nameof(value));
                }

                break;
            case DimensionStyleOverrideType.DimLine1Off:
                if (value is not bool)
                {
                    throw new ArgumentException(
                        $"The DimensionStyleOverrideType.{type} dimension style override must be a valid {typeof(bool)}",
                        nameof(value));
                }

                break;
            case DimensionStyleOverrideType.DimLine2Off:
                if (value is not bool)
                {
                    throw new ArgumentException(
                        $"The DimensionStyleOverrideType.{type} dimension style override must be a valid {typeof(bool)}",
                        nameof(value));
                }

                break;
            case DimensionStyleOverrideType.DimLineExtend:
                if (value is not double lineExt)
                {
                    throw new ArgumentException(
                        $"The DimensionStyleOverrideType.{type} dimension style override must be a valid {typeof(double)}",
                        nameof(value));
                }

                if (lineExt < 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(value), lineExt,
                        $"The DimensionStyleOverrideType.{type} dimension style override must be equals or greater than zero.");
                }

                break;
            case DimensionStyleOverrideType.ExtLineColor:
                if (value is not AciColor)
                {
                    throw new ArgumentException(
                        $"The DimensionStyleOverrideType.{type} dimension style override must be a valid {typeof(AciColor)}",
                        nameof(value));
                }

                break;
            case DimensionStyleOverrideType.ExtLine1Linetype:
                if (value is not Linetype)
                {
                    throw new ArgumentException(
                        $"The DimensionStyleOverrideType.{type} dimension style override must be a valid {typeof(Linetype)}",
                        nameof(value));
                }

                break;
            case DimensionStyleOverrideType.ExtLine2Linetype:
                if (value is not Linetype)
                {
                    throw new ArgumentException(
                        $"The DimensionStyleOverrideType.{type} dimension style override must be a valid {typeof(Linetype)}",
                        nameof(value));
                }

                break;
            case DimensionStyleOverrideType.ExtLineLineweight:
                if (value is not Lineweight)
                {
                    throw new ArgumentException(
                        $"The DimensionStyleOverrideType.{type} dimension style override must be a valid {typeof(Lineweight)}",
                        nameof(value));
                }

                break;
            case DimensionStyleOverrideType.ExtLine1Off:
                if (value is not bool)
                {
                    throw new ArgumentException(
                        $"The DimensionStyleOverrideType.{type} dimension style override must be a valid {typeof(bool)}",
                        nameof(value));
                }

                break;
            case DimensionStyleOverrideType.ExtLine2Off:
                if (value is not bool)
                {
                    throw new ArgumentException(
                        $"The DimensionStyleOverrideType.{type} dimension style override must be a valid {typeof(bool)}",
                        nameof(value));
                }

                break;
            case DimensionStyleOverrideType.ExtLineOffset:
                if (value is not double lineOffset)
                {
                    throw new ArgumentException(
                        $"The DimensionStyleOverrideType.{type} dimension style override must be a valid {typeof(double)}",
                        nameof(value));
                }

                if (lineOffset < 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(value), lineOffset,
                        $"The DimensionStyleOverrideType.{type} dimension style override must be equals or greater than zero.");
                }

                break;
            case DimensionStyleOverrideType.ExtLineExtend:
                if (value is not double extLineExt)
                {
                    throw new ArgumentException(
                        $"The DimensionStyleOverrideType.{type} dimension style override must be a valid {typeof(double)}",
                        nameof(value));
                }

                if (extLineExt < 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(value), extLineExt,
                        $"The DimensionStyleOverrideType.{type} dimension style override must be equals or greater than zero.");
                }

                break;
            case DimensionStyleOverrideType.ExtLineFixed:
                if (value is not bool)
                {
                    throw new ArgumentException(
                        $"The DimensionStyleOverrideType.{type} dimension style override must be a valid {typeof(bool)}",
                        nameof(value));
                }

                break;
            case DimensionStyleOverrideType.ExtLineFixedLength:
                if (value is not double extLineFixedLength)
                {
                    throw new ArgumentException(
                        $"The DimensionStyleOverrideType.{type} dimension style override must be a valid {typeof(double)}",
                        nameof(value));
                }

                if (extLineFixedLength < 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(value), extLineFixedLength,
                        $"The DimensionStyleOverrideType.{type} dimension style override must be equals or greater than zero.");
                }

                break;
            case DimensionStyleOverrideType.ArrowSize:
                if (value is not double arrowSize)
                {
                    throw new ArgumentException(
                        $"The DimensionStyleOverrideType.{type} dimension style override must be a valid {typeof(double)}",
                        nameof(value));
                }

                if (arrowSize < 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(value), arrowSize,
                        $"The DimensionStyleOverrideType.{type} dimension style override must be equals or greater than zero.");
                }

                break;
            case DimensionStyleOverrideType.CenterMarkSize:
                if (value is not double)
                {
                    throw new ArgumentException(
                        $"The DimensionStyleOverrideType.{type} dimension style override must be a valid {typeof(double)}",
                        nameof(value));
                }

                break;
            case DimensionStyleOverrideType.LeaderArrow:
                if (value == null)
                {
                    break;
                }

                if (value is not Block)
                {
                    throw new ArgumentException(
                        $"The DimensionStyleOverrideType.{type} dimension style override must be a valid {typeof(Block)}",
                        nameof(value));
                }

                break;
            case DimensionStyleOverrideType.DimArrow1:
                if (value == null)
                {
                    break;
                }

                if (value is not Block)
                {
                    throw new ArgumentException(
                        $"The DimensionStyleOverrideType.{type} dimension style override must be a valid {typeof(Block)}",
                        nameof(value));
                }

                break;
            case DimensionStyleOverrideType.DimArrow2:
                if (value == null)
                {
                    break;
                }

                if (value is not Block)
                {
                    throw new ArgumentException(
                        $"The DimensionStyleOverrideType.{type} dimension style override must be a valid {typeof(Block)}",
                        nameof(value));
                }

                break;
            case DimensionStyleOverrideType.TextStyle:
                if (value is not TextStyle)
                {
                    throw new ArgumentException(
                        $"The DimensionStyleOverrideType.{type} dimension style override must be a valid {typeof(TextStyle)}",
                        nameof(value));
                }

                break;
            case DimensionStyleOverrideType.TextColor:
                if (value is not AciColor)
                {
                    throw new ArgumentException(
                        $"The DimensionStyleOverrideType.{type} dimension style override must be a valid {typeof(AciColor)}",
                        nameof(value));
                }

                break;
            case DimensionStyleOverrideType.TextFillColor:
                if (value == null)
                {
                    break;
                }

                if (value is not AciColor)
                {
                    throw new ArgumentException(
                        $"The DimensionStyleOverrideType.{type} dimension style override must be a valid {typeof(AciColor)}",
                        nameof(value));
                }

                break;
            case DimensionStyleOverrideType.TextHeight:
                if (value is not double textHeight)
                {
                    throw new ArgumentException(
                        $"The DimensionStyleOverrideType.{type} dimension style override must be a valid {typeof(double)}",
                        nameof(value));
                }

                if (textHeight <= 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(value), textHeight,
                        $"The {type} dimension style override must be greater than zero.");
                }

                break;
            case DimensionStyleOverrideType.TextOffset:
                if (value is not double)
                {
                    throw new ArgumentException(
                        $"The DimensionStyleOverrideType.{type} dimension style override must be a valid {typeof(double)}",
                        nameof(value));
                }

                break;
            case DimensionStyleOverrideType.TextVerticalPlacement:
                if (value is not DimensionStyleTextVerticalPlacement)
                {
                    throw new ArgumentException(
                        $"The DimensionStyleOverrideType.{type} dimension style override must be a valid {typeof(DimensionStyleTextVerticalPlacement)}",
                        nameof(value));
                }

                break;
            case DimensionStyleOverrideType.TextHorizontalPlacement:
                if (value is not DimensionStyleTextHorizontalPlacement)
                {
                    throw new ArgumentException(
                        $"The DimensionStyleOverrideType.{type} dimension style override must be a valid {typeof(DimensionStyleTextHorizontalPlacement)}",
                        nameof(value));
                }

                break;
            case DimensionStyleOverrideType.TextInsideAlign:
                if (value is not bool)
                {
                    throw new ArgumentException(
                        $"The DimensionStyleOverrideType.{type} dimension style override must be a valid {typeof(bool)}",
                        nameof(value));
                }

                break;
            case DimensionStyleOverrideType.TextOutsideAlign:
                if (value is not bool)
                {
                    throw new ArgumentException(
                        $"The DimensionStyleOverrideType.{type} dimension style override must be a valid {typeof(bool)}",
                        nameof(value));
                }

                break;
            case DimensionStyleOverrideType.TextDirection:
                if (value is not DimensionStyleTextDirection)
                {
                    throw new ArgumentException(
                        $"The DimensionStyleOverrideType.{type} dimension style override must be a valid {typeof(DimensionStyleTextDirection)}",
                        nameof(value));
                }

                break;
            case DimensionStyleOverrideType.TextFractionHeightScale:
                if (value is not double heightScale)
                {
                    throw new ArgumentException(
                        $"The DimensionStyleOverrideType.{type} dimension style override must be a valid {typeof(double)}",
                        nameof(value));
                }

                if (heightScale <= 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(value), heightScale,
                        $"The {type} dimension style override must be greater than zero.");
                }

                break;
            case DimensionStyleOverrideType.FitDimLineForce:
                if (value is not bool)
                {
                    throw new ArgumentException(
                        $"The DimensionStyleOverrideType.{type} dimension style override must be a valid {typeof(bool)}",
                        nameof(value));
                }

                break;
            case DimensionStyleOverrideType.FitDimLineInside:
                if (value is not bool)
                {
                    throw new ArgumentException(
                        $"The DimensionStyleOverrideType.{type} dimension style override must be a valid {typeof(bool)}",
                        nameof(value));
                }

                break;
            case DimensionStyleOverrideType.DimScaleOverall:
                if (value is not double scaleOverall)
                {
                    throw new ArgumentException(
                        $"The DimensionStyleOverrideType.{type} dimension style override must be a valid {typeof(double)}",
                        nameof(value));
                }

                if (scaleOverall < 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(value), scaleOverall,
                        $"The DimensionStyleOverrideType.{type} dimension style override must be equals or greater than zero.");
                }

                break;
            case DimensionStyleOverrideType.FitOptions:
                if (value is not DimensionStyleFitOptions)
                {
                    throw new ArgumentException(
                        $"The DimensionStyleOverrideType.{type} dimension style override must be a valid {typeof(DimensionStyleFitOptions)}",
                        nameof(value));
                }

                break;
            case DimensionStyleOverrideType.FitTextInside:
                if (value is not bool)
                {
                    throw new ArgumentException(
                        $"The DimensionStyleOverrideType.{type} dimension style override must be a valid {typeof(bool)}",
                        nameof(value));
                }

                break;
            case DimensionStyleOverrideType.FitTextMove:
                if (value is not DimensionStyleFitTextMove)
                {
                    throw new ArgumentException(
                        $"The DimensionStyleOverrideType.{type} dimension style override must be a valid {typeof(DimensionStyleFitTextMove)}",
                        nameof(value));
                }

                break;
            case DimensionStyleOverrideType.AngularPrecision:
                if (value is not short angularPrecision)
                {
                    throw new ArgumentException(
                        $"The DimensionStyleOverrideType.{type} dimension style override must be a valid {typeof(short)}",
                        nameof(value));
                }

                if (angularPrecision < -1)
                {
                    throw new ArgumentOutOfRangeException(nameof(value), angularPrecision,
                        $"The {type} dimension style override must be greater than -1.");
                }

                break;
            case DimensionStyleOverrideType.LengthPrecision:
                if (value is not short lengthPrecision)
                {
                    throw new ArgumentException(
                        $"The DimensionStyleOverrideType.{type} dimension style override must be a valid {typeof(short)}",
                        nameof(value));
                }

                if (lengthPrecision < 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(value), lengthPrecision,
                        $"The {type} dimension style override must be equals or greater than zero.");
                }

                break;
            case DimensionStyleOverrideType.DimPrefix:
                if (value is not string)
                {
                    throw new ArgumentException(
                        $"The DimensionStyleOverrideType.{type} dimension style override must be a valid {typeof(string)}",
                        nameof(value));
                }

                break;
            case DimensionStyleOverrideType.DimSuffix:
                if (value is not string)
                {
                    throw new ArgumentException(
                        $"The DimensionStyleOverrideType.{type} dimension style override must be a valid {typeof(string)}",
                        nameof(value));
                }

                break;
            case DimensionStyleOverrideType.DecimalSeparator:
                if (value is not char)
                {
                    throw new ArgumentException(
                        $"The DimensionStyleOverrideType.{type} dimension style override must be a valid {typeof(char)}",
                        nameof(value));
                }

                break;
            case DimensionStyleOverrideType.DimScaleLinear:
                if (value is not double scaleLinear)
                {
                    throw new ArgumentException(
                        $"The DimensionStyleOverrideType.{type} dimension style override must be a valid {typeof(double)}",
                        nameof(value));
                }

                if (MathHelper.IsZero(scaleLinear))
                {
                    throw new ArgumentOutOfRangeException(nameof(value), scaleLinear,
                        $"The DimensionStyleOverrideType.{type} dimension style override cannot be zero.");
                }

                break;
            case DimensionStyleOverrideType.DimLengthUnits:
                if (value is not LinearUnitType)
                {
                    throw new ArgumentException(
                        $"The DimensionStyleOverrideType.{type} dimension style override must be a valid {typeof(LinearUnitType)}",
                        nameof(value));
                }

                break;
            case DimensionStyleOverrideType.DimAngularUnits:
                if (value is not AngleUnitType)
                {
                    throw new ArgumentException(
                        $"The DimensionStyleOverrideType.{type} dimension style override must be a valid {typeof(AngleUnitType)}",
                        nameof(value));
                }

                break;
            case DimensionStyleOverrideType.FractionalType:
                if (value is not FractionFormatType)
                {
                    throw new ArgumentException(
                        $"The DimensionStyleOverrideType.{type} dimension style override must be a valid {typeof(FractionFormatType)}",
                        nameof(value));
                }

                break;
            case DimensionStyleOverrideType.SuppressLinearLeadingZeros:
                if (value is not bool)
                {
                    throw new ArgumentException(
                        $"The DimensionStyleOverrideType.{type} dimension style override must be a valid {typeof(bool)}",
                        nameof(value));
                }

                break;
            case DimensionStyleOverrideType.SuppressLinearTrailingZeros:
                if (value is not bool)
                {
                    throw new ArgumentException(
                        $"The DimensionStyleOverrideType.{type} dimension style override must be a valid {typeof(bool)}",
                        nameof(value));
                }

                break;
            case DimensionStyleOverrideType.SuppressAngularLeadingZeros:
                if (value is not bool)
                {
                    throw new ArgumentException(
                        $"The DimensionStyleOverrideType.{type} dimension style override must be a valid {typeof(bool)}",
                        nameof(value));
                }

                break;
            case DimensionStyleOverrideType.SuppressAngularTrailingZeros:
                if (value is not bool)
                {
                    throw new ArgumentException(
                        $"The DimensionStyleOverrideType.{type} dimension style override must be a valid {typeof(bool)}",
                        nameof(value));
                }

                break;
            case DimensionStyleOverrideType.SuppressZeroFeet:
                if (value is not bool)
                {
                    throw new ArgumentException(
                        $"The DimensionStyleOverrideType.{type} dimension style override must be a valid {typeof(bool)}",
                        nameof(value));
                }

                break;
            case DimensionStyleOverrideType.SuppressZeroInches:
                if (value is not bool)
                {
                    throw new ArgumentException(
                        $"The DimensionStyleOverrideType.{type} dimension style override must be a valid {typeof(bool)}",
                        nameof(value));
                }

                break;
            case DimensionStyleOverrideType.DimRoundoff:
                if (value is not double roundoff)
                {
                    throw new ArgumentException(
                        $"The DimensionStyleOverrideType.{type} dimension style override must be a valid {typeof(double)}",
                        nameof(value));
                }

                if (roundoff < 0.000001 && !MathHelper.IsZero(roundoff, double.Epsilon))
                {
                    throw new ArgumentOutOfRangeException(nameof(value), roundoff,
                        $"The {type} dimension style override must be equals or greater than 0.000001 or zero (no rounding off).");
                }

                break;
            case DimensionStyleOverrideType.AltUnitsEnabled:
                if (value is not bool)
                {
                    throw new ArgumentException(
                        $"The DimensionStyleOverrideType.{type} dimension style override must be a valid {typeof(bool)}",
                        nameof(value));
                }

                break;
            case DimensionStyleOverrideType.AltUnitsLengthUnits:
                if (value is not LinearUnitType)
                {
                    throw new ArgumentException(
                        $"The DimensionStyleOverrideType.{type} dimension style override must be a valid {typeof(LinearUnitType)}",
                        nameof(value));
                }

                break;
            case DimensionStyleOverrideType.AltUnitsStackedUnits:
                if (value is not bool)
                {
                    throw new ArgumentException(
                        $"The DimensionStyleOverrideType.{type} dimension style override must be a valid {typeof(bool)}",
                        nameof(value));
                }

                break;
            case DimensionStyleOverrideType.AltUnitsLengthPrecision:
                if (value is not short auLengthPrecision)
                {
                    throw new ArgumentException(
                        $"The DimensionStyleOverrideType.{type} dimension style override must be a valid {typeof(short)}",
                        nameof(value));
                }

                if (auLengthPrecision < 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(value), auLengthPrecision,
                        $"The {type} dimension style override must be equals or greater than zero.");
                }

                break;
            case DimensionStyleOverrideType.AltUnitsMultiplier:
                if (value is not double auMultiplier)
                {
                    throw new ArgumentException(
                        $"The DimensionStyleOverrideType.{type} dimension style override must be a valid {typeof(double)}",
                        nameof(value));
                }

                if (auMultiplier <= 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(value), auMultiplier,
                        $"The {type} dimension style override must be greater than zero.");
                }

                break;
            case DimensionStyleOverrideType.AltUnitsRoundoff:
                if (value is not double auRoundoff)
                {
                    throw new ArgumentException(
                        $"The DimensionStyleOverrideType.{type} dimension style override must be a valid {typeof(double)}",
                        nameof(value));
                }

                if (auRoundoff < 0.000001 && !MathHelper.IsZero(auRoundoff, double.Epsilon))
                {
                    throw new ArgumentOutOfRangeException(nameof(value), auRoundoff,
                        $"The {type} dimension style override must be equals or greater than 0.000001 or zero (no rounding off).");
                }

                break;
            case DimensionStyleOverrideType.AltUnitsPrefix:
                if (value is not string)
                {
                    throw new ArgumentException(
                        $"The DimensionStyleOverrideType.{type} dimension style override must be a valid {typeof(string)}",
                        nameof(value));
                }

                break;
            case DimensionStyleOverrideType.AltUnitsSuffix:
                if (value is not string)
                {
                    throw new ArgumentException(
                        $"The DimensionStyleOverrideType.{type} dimension style override must be a valid {typeof(string)}",
                        nameof(value));
                }

                break;
            case DimensionStyleOverrideType.AltUnitsSuppressLinearLeadingZeros:
                if (value is not bool)
                {
                    throw new ArgumentException(
                        $"The DimensionStyleOverrideType.{type} dimension style override must be a valid {typeof(bool)}",
                        nameof(value));
                }

                break;
            case DimensionStyleOverrideType.AltUnitsSuppressLinearTrailingZeros:
                if (value is not bool)
                {
                    throw new ArgumentException(
                        $"The DimensionStyleOverrideType.{type} dimension style override must be a valid {typeof(bool)}",
                        nameof(value));
                }

                break;
            case DimensionStyleOverrideType.AltUnitsSuppressZeroFeet:
                if (value is not bool)
                {
                    throw new ArgumentException(
                        $"The DimensionStyleOverrideType.{type} dimension style override must be a valid {typeof(bool)}",
                        nameof(value));
                }

                break;
            case DimensionStyleOverrideType.AltUnitsSuppressZeroInches:
                if (value is not bool)
                {
                    throw new ArgumentException(
                        $"The DimensionStyleOverrideType.{type} dimension style override must be a valid {typeof(bool)}",
                        nameof(value));
                }

                break;
            case DimensionStyleOverrideType.TolerancesDisplayMethod:
                if (value is not DimensionStyleTolerancesDisplayMethod)
                {
                    throw new ArgumentException(
                        $"The DimensionStyleOverrideType.{type} dimension style override must be a valid {typeof(LinearUnitType)}",
                        nameof(value));
                }

                break;
            case DimensionStyleOverrideType.TolerancesUpperLimit:
                if (value is not double)
                {
                    throw new ArgumentException(
                        $"The DimensionStyleOverrideType.{type} dimension style override must be a valid {typeof(double)}",
                        nameof(value));
                }

                break;
            case DimensionStyleOverrideType.TolerancesLowerLimit:
                if (value is not double)
                {
                    throw new ArgumentException(
                        $"The DimensionStyleOverrideType.{type} dimension style override must be a valid {typeof(double)}",
                        nameof(value));
                }

                break;
            case DimensionStyleOverrideType.TolerancesVerticalPlacement:
                if (value is not DimensionStyleTolerancesVerticalPlacement)
                {
                    throw new ArgumentException(
                        $"The DimensionStyleOverrideType.{type} dimension style override must be a valid {typeof(LinearUnitType)}",
                        nameof(value));
                }

                break;
            case DimensionStyleOverrideType.TolerancesPrecision:
                if (value is not short tolPrecision)
                {
                    throw new ArgumentException(
                        $"The DimensionStyleOverrideType.{type} dimension style override must be a valid {typeof(short)}",
                        nameof(value));
                }

                if (tolPrecision < 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(value), tolPrecision,
                        $"The {type} dimension style override must be equals or greater than zero.");
                }

                break;
            case DimensionStyleOverrideType.TolerancesSuppressLinearLeadingZeros:
                if (value is not bool)
                {
                    throw new ArgumentException(
                        $"The DimensionStyleOverrideType.{type} dimension style override must be a valid {typeof(bool)}",
                        nameof(value));
                }

                break;
            case DimensionStyleOverrideType.TolerancesSuppressLinearTrailingZeros:
                if (value is not bool)
                {
                    throw new ArgumentException(
                        $"The DimensionStyleOverrideType.{type} dimension style override must be a valid {typeof(bool)}",
                        nameof(value));
                }

                break;
            case DimensionStyleOverrideType.TolerancesSuppressZeroFeet:
                if (value is not bool)
                {
                    throw new ArgumentException(
                        $"The DimensionStyleOverrideType.{type} dimension style override must be a valid {typeof(bool)}",
                        nameof(value));
                }

                break;
            case DimensionStyleOverrideType.TolerancesSuppressZeroInches:
                if (value is not bool)
                {
                    throw new ArgumentException(
                        $"The DimensionStyleOverrideType.{type} dimension style override must be a valid {typeof(bool)}",
                        nameof(value));
                }

                break;
            case DimensionStyleOverrideType.TolerancesAlternatePrecision:
                if (value is not short tolAltPrecision)
                {
                    throw new ArgumentException(
                        $"The DimensionStyleOverrideType.{type} dimension style override must be a valid {typeof(short)}",
                        nameof(value));
                }

                if (tolAltPrecision < 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(value), tolAltPrecision,
                        $"The {type} dimension style override must be equals or greater than zero.");
                }

                break;
            case DimensionStyleOverrideType.TolerancesAltSuppressLinearLeadingZeros:
                if (value is not bool)
                {
                    throw new ArgumentException(
                        $"The DimensionStyleOverrideType.{type} dimension style override must be a valid {typeof(bool)}",
                        nameof(value));
                }

                break;
            case DimensionStyleOverrideType.TolerancesAltSuppressLinearTrailingZeros:
                if (value is not bool)
                {
                    throw new ArgumentException(
                        $"The DimensionStyleOverrideType.{type} dimension style override must be a valid {typeof(bool)}",
                        nameof(value));
                }

                break;
            case DimensionStyleOverrideType.TolerancesAltSuppressZeroFeet:
                if (value is not bool)
                {
                    throw new ArgumentException(
                        $"The DimensionStyleOverrideType.{type} dimension style override must be a valid {typeof(bool)}",
                        nameof(value));
                }

                break;
            case DimensionStyleOverrideType.TolerancesAltSuppressZeroInches:
                if (value is not bool)
                {
                    throw new ArgumentException(
                        $"The DimensionStyleOverrideType.{type} dimension style override must be a valid {typeof(bool)}",
                        nameof(value));
                }

                break;
        }

        Type = type;
        Value = value;
    }

    /// <summary>
    /// Obtains a string that represents the actual dimension style override.
    /// </summary>
    /// <returns>A string text.</returns>
    public override string ToString()
    {
        return $"{Type} : {Value}";
    }

    /// <summary>
    /// Gets the type of the dimension style to override.
    /// </summary>
    public DimensionStyleOverrideType Type { get; }

    /// <summary>
    /// Gets the value of the dimension style to override.
    /// </summary>
    public object Value { get; }
}
