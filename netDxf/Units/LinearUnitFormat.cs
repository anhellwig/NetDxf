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
using System.Globalization;

namespace netDxf.Units;

/// <summary>
/// Utility methods to format a decimal number to its different string representations.
/// </summary>
public static class LinearUnitFormat
{
    /// <summary>
    /// Converts a length value into its scientific string representation.
    /// </summary>
    /// <param name="length">The length value.</param>
    /// <param name="format">The unit style format.</param>
    /// <returns>A string that represents the length in scientific units.</returns>
    public static string ToScientific(double length, UnitStyleFormat format)
    {
        if (format == null)
        {
            throw new ArgumentNullException(nameof(format));
        }

        NumberFormatInfo numberFormat = new()
        {
            NumberDecimalSeparator = format.DecimalSeparator
        };

        return length.ToString(DecimalNumberFormat(format) + "E+00", numberFormat);
    }

    /// <summary>
    /// Converts a length value into its decimal string representation.
    /// </summary>
    /// <param name="length">The length value.</param>
    /// <param name="format">The unit style format.</param>
    /// <returns>A string that represents the length in decimal units.</returns>
    public static string ToDecimal(double length, UnitStyleFormat format)
    {
        if (format == null)
        {
            throw new ArgumentNullException(nameof(format));
        }

        NumberFormatInfo numberFormat = new()
        {
            NumberDecimalSeparator = format.DecimalSeparator
        };

        return length.ToString(DecimalNumberFormat(format), numberFormat);
    }

    /// <summary>
    /// Converts a length value into its feet and fractional inches string representation.
    /// </summary>
    /// <param name="length">The length value.</param>
    /// <param name="format">The unit style format.</param>
    /// <returns>A string that represents the length in feet and fractional inches.</returns>
    /// <remarks>The Architectural format assumes that each drawing unit represents one inch.</remarks>
    public static string ToArchitectural(double length, UnitStyleFormat format)
    {
        if (format == null)
        {
            throw new ArgumentNullException(nameof(format));
        }

        int feet = (int)(length / 12);
        double inchesDec = length - 12 * feet;
        int inches = (int)inchesDec;

        if (MathHelper.IsZero(inchesDec))
        {
            if (feet == 0)
            {
                if (format.SuppressZeroFeet)
                {
                    return $"0{format.InchesSymbol}";
                }

                if (format.SuppressZeroInches)
                {
                    return $"0{format.FeetSymbol}";
                }

                return $"0{format.FeetSymbol}{format.FeetInchesSeparator}0{format.InchesSymbol}";
            }

            if (format.SuppressZeroInches)
            {
                return $"{feet}{format.FeetSymbol}";
            }

            return $"{feet}{format.FeetSymbol}{format.FeetInchesSeparator}0{format.InchesSymbol}";
        }

        GetFraction(inchesDec, (short)Math.Pow(2, format.LinearDecimalPlaces), out int numerator, out int denominator);

        if (numerator == 0)
        {
            if (inches == 0)
            {
                if (feet == 0)
                {
                    if (format.SuppressZeroFeet)
                    {
                        return $"0{format.InchesSymbol}";
                    }

                    if (format.SuppressZeroInches)
                    {
                        return $"0{format.FeetSymbol}";
                    }

                    return $"0{format.FeetSymbol}{format.FeetInchesSeparator}0{format.InchesSymbol}";
                }

                if (format.SuppressZeroInches)
                {
                    return $"{feet}{format.FeetSymbol}";
                }

                return $"{feet}{format.FeetSymbol}{format.FeetInchesSeparator}0{format.InchesSymbol}";
            }

            if (feet == 0)
            {
                if (format.SuppressZeroFeet)
                {
                    return $"{inches}{format.InchesSymbol}";
                }

                return $"0{format.FeetSymbol}{format.FeetInchesSeparator}{inches}{format.InchesSymbol}";
            }

            return $"{feet}{format.FeetSymbol}{format.FeetInchesSeparator}{inches}{format.InchesSymbol}";
        }

        string text = string.Empty;
        string feetStr;
        if (format.SuppressZeroFeet && feet == 0)
        {
            feetStr = string.Empty;
        }
        else
        {
            feetStr = feet + format.FeetSymbol + format.FeetInchesSeparator;
        }

        text = format.FractionType switch
        {
            FractionFormatType.Diagonal => "\\A1;" + feetStr + inches + "{\\H" + format.FractionHeightScale + "x;\\S" +
                                           numerator + "#" + denominator + ";}" + format.InchesSymbol,
            FractionFormatType.Horizontal => "\\A1;" + feetStr + inches + "{\\H" + format.FractionHeightScale +
                                             "x;\\S" + numerator + "/" + denominator + ";}" + format.InchesSymbol,
            FractionFormatType.NotStacked => feetStr + inches + " " + numerator + "/" + denominator +
                                             format.InchesSymbol,
            _ => text
        };
        return text;
    }

    /// <summary>
    /// Converts a length value into its feet and decimal inches string representation.
    /// </summary>
    /// <param name="length">The length value.</param>
    /// <param name="format">The unit style format.</param>
    /// <returns>A string that represents the length in feet and decimal inches.</returns>
    /// <remarks>The Engineering format assumes that each drawing unit represents one inch.</remarks>
    public static string ToEngineering(double length, UnitStyleFormat format)
    {
        if (format == null)
        {
            throw new ArgumentNullException(nameof(format));
        }

        NumberFormatInfo numberFormat = new()
        {
            NumberDecimalSeparator = format.DecimalSeparator
        };
        int feet = (int)(length / 12);
        double inches = length - 12 * feet;

        if (MathHelper.IsZero(inches))
        {
            if (feet == 0)
            {
                if (format.SuppressZeroFeet)
                {
                    return $"0{format.InchesSymbol}";
                }

                if (format.SuppressZeroInches)
                {
                    return $"0{format.FeetSymbol}";
                }

                return $"0{format.FeetSymbol}{format.FeetInchesSeparator}0{format.InchesSymbol}";
            }

            if (format.SuppressZeroInches)
            {
                return $"{feet}{format.FeetSymbol}";
            }

            return $"{feet}{format.FeetSymbol}{format.FeetInchesSeparator}0{format.InchesSymbol}";
        }

        string inchesDec = inches.ToString(DecimalNumberFormat(format), numberFormat);
        if (feet == 0)
        {
            if (format.SuppressZeroFeet)
            {
                return $"{inches}{format.InchesSymbol}";
            }

            return $"0{format.FeetSymbol}{format.FeetInchesSeparator}{inchesDec}{format.InchesSymbol}";
        }

        return $"{feet}{format.FeetSymbol}{format.FeetInchesSeparator}{inchesDec}{format.InchesSymbol}";
    }

    /// <summary>
    /// Converts a length value into its fractional string representation.
    /// </summary>
    /// <param name="length">The length value.</param>
    /// <param name="format">The unit style format.</param>
    /// <returns>A string that represents the length in fractional units.</returns>
    public static string ToFractional(double length, UnitStyleFormat format)
    {
        if (format == null)
        {
            throw new ArgumentNullException(nameof(format));
        }

        int num = (int)length;
        GetFraction(length, (short)Math.Pow(2, format.LinearDecimalPlaces), out int numerator, out int denominator);
        if (numerator == 0)
        {
            return $"{(int)length}";
        }

        string text = format.FractionType switch
        {
            FractionFormatType.Diagonal => "\\A1;" + num + "{\\H" + format.FractionHeightScale + "x;\\S" + numerator +
                                           "#" + denominator + ";}",
            FractionFormatType.Horizontal => "\\A1;" + num + "{\\H" + format.FractionHeightScale + "x;\\S" + numerator +
                                             "/" + denominator + ";}",
            FractionFormatType.NotStacked => num + " " + numerator + "/" + denominator,
            _ => string.Empty
        };
        return text;
    }

    private static string DecimalNumberFormat(UnitStyleFormat format)
    {
        char[] zeroes = new char[format.LinearDecimalPlaces + 2];
        if (format.SuppressLinearLeadingZeros)
        {
            zeroes[0] = '#';
        }
        else
        {
            zeroes[0] = '0';
        }

        zeroes[1] = '.';

        for (int i = 2; i < zeroes.Length; i++)
        {
            if (format.SuppressLinearTrailingZeros)
            {
                zeroes[i] = '#';
            }
            else
            {
                zeroes[i] = '0';
            }
        }

        return new string(zeroes);
    }

    private static void GetFraction(double number, int precision, out int numerator, out int denominator)
    {
        numerator = Convert.ToInt32((number - (int)number) * precision);
        int commonFactor = GetGCD(numerator, precision);
        if (commonFactor <= 0)
        {
            commonFactor = 1;
        }

        numerator = numerator / commonFactor;
        denominator = precision / commonFactor;
    }

    private static int GetGCD(int number1, int number2)
    {
        int a = number1;
        int b = number2;
        while (b != 0)
        {
            int count = a % b;
            a = b;
            b = count;
        }

        return a;
    }
}
