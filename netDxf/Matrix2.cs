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
using System.Text;
using System.Threading;

namespace netDxf;

/// <summary>
/// Represents a 2x2 double precision matrix.
/// </summary>
public struct Matrix2 :
    IEquatable<Matrix2>
{
    private double m11;
    private double m12;
    private double m21;
    private double m22;
    private bool dirty;
    private bool isIdentity;

    /// <summary>
    /// Initializes a new instance of the <see cref="Matrix2"/> struct.
    /// </summary>
    /// <param name="m11">Element [0,0].</param>
    /// <param name="m12">Element [0,1].</param>
    /// <param name="m21">Element [1,0].</param>
    /// <param name="m22">Element [1,1].</param>
    public Matrix2(double m11, double m12,
        double m21, double m22)
    {
        this.m11 = m11;
        this.m12 = m12;

        this.m21 = m21;
        this.m22 = m22;

        dirty = true;
        isIdentity = false;
    }

    /// <summary>
    /// Gets the zero matrix.
    /// </summary>
    public static Matrix2 Zero =>
        new(0.0, 0.0,
                0.0, 0.0)
            { dirty = false, isIdentity = false };

    /// <summary>
    /// Gets the identity matrix.
    /// </summary>
    public static Matrix2 Identity =>
        new(1.0, 0.0,
                0.0, 1.0)
            { dirty = false, isIdentity = true };

    /// <summary>
    /// Gets or sets the matrix element [0,0].
    /// </summary>
    public double M11
    {
        readonly get => m11;
        set
        {
            m11 = value;
            dirty = true;
        }
    }

    /// <summary>
    /// Gets or sets the matrix element [0,1].
    /// </summary>
    public double M12
    {
        readonly get => m12;
        set
        {
            m12 = value;
            dirty = true;
        }
    }

    /// <summary>
    /// Gets or sets the matrix element [1,0].
    /// </summary>
    public double M21
    {
        readonly get => m21;
        set
        {
            m21 = value;
            dirty = true;
        }
    }

    /// <summary>
    /// Gets or sets the matrix element [1,1].
    /// </summary>
    public double M22
    {
        readonly get => m22;
        set
        {
            m22 = value;
            dirty = true;
        }
    }

    /// <summary>Gets or sets the component at the given row and column index in the matrix.</summary>
    /// <param name="row">The row index of the matrix.</param>
    /// <param name="column">The column index of the matrix.</param>
    /// <returns>The component at the given row and column index in the matrix.</returns>
    public double this[int row, int column]
    {
        readonly get
        {
            return row switch
            {
                0 => column switch
                {
                    0 => m11,
                    1 => m12,
                    _ => throw new ArgumentOutOfRangeException(nameof(column))
                },
                1 => column switch
                {
                    0 => m21,
                    1 => m22,
                    _ => throw new ArgumentOutOfRangeException(nameof(column))
                },
                _ => throw new ArgumentOutOfRangeException(nameof(row))
            };
        }
        set
        {
            switch (row)
            {
                case 0:
                    switch (column)
                    {
                        case 0:
                            m11 = value;
                            break;
                        case 1:
                            m12 = value;
                            break;
                        default:
                            throw new ArgumentOutOfRangeException(nameof(column));
                    }

                    break;

                case 1:
                    switch (column)
                    {
                        case 0:
                            m21 = value;
                            break;
                        case 1:
                            m22 = value;
                            break;
                        default:
                            throw new ArgumentOutOfRangeException(nameof(column));
                    }

                    break;

                default:
                    throw new ArgumentOutOfRangeException(nameof(row));
            }

            dirty = true;
        }
    }

    /// <summary>
    /// Gets if the actual matrix is the identity.
    /// </summary>
    /// <remarks>
    /// The checks to see if the matrix is the identity uses the MathHelper.Epsilon as the threshold for testing values close to one and zero.
    /// </remarks>
    public bool IsIdentity
    {
        get
        {
            if (dirty)
            {
                dirty = false;

                if (!MathHelper.IsOne(M11))
                {
                    isIdentity = false;
                    return isIdentity;
                }

                if (!MathHelper.IsZero(M12))
                {
                    isIdentity = false;
                    return isIdentity;
                }

                if (!MathHelper.IsZero(M21))
                {
                    isIdentity = false;
                    return isIdentity;
                }

                if (!MathHelper.IsOne(M22))
                {
                    isIdentity = false;
                    return isIdentity;
                }

                isIdentity = true;
                return isIdentity;
            }

            return isIdentity;
        }
    }

    /// <summary>
    /// Matrix addition.
    /// </summary>
    /// <param name="a">The first matrix.</param>
    /// <param name="b">The second matrix.</param>
    /// <returns>The result of the addition.</returns>
    public static Matrix2 operator +(Matrix2 a, Matrix2 b)
    {
        return new Matrix2(a.M11 + b.M11, a.M12 + b.M12,
            a.M21 + b.M21, a.M22 + b.M22);
    }

    /// <summary>
    /// Matrix addition.
    /// </summary>
    /// <param name="a">The first matrix.</param>
    /// <param name="b">The second matrix.</param>
    /// <returns>The result of the addition.</returns>
    public static Matrix2 Add(Matrix2 a, Matrix2 b)
    {
        return new Matrix2(a.M11 + b.M11, a.M12 + b.M12,
            a.M21 + b.M21, a.M22 + b.M22);
    }

    /// <summary>
    /// Matrix subtraction.
    /// </summary>
    /// <param name="a">The first matrix.</param>
    /// <param name="b">The second matrix.</param>
    /// <returns>The result of the subtraction.</returns>
    public static Matrix2 operator -(Matrix2 a, Matrix2 b)
    {
        return new Matrix2(a.M11 - b.M11, a.M12 - b.M12,
            a.M21 - b.M21, a.M22 - b.M22);
    }

    /// <summary>
    /// Matrix subtraction.
    /// </summary>
    /// <param name="a">The first matrix.</param>
    /// <param name="b">The second matrix.</param>
    /// <returns>The result of the subtraction.</returns>
    public static Matrix2 Subtract(Matrix2 a, Matrix2 b)
    {
        return new Matrix2(a.M11 - b.M11, a.M12 - b.M12,
            a.M21 - b.M21, a.M22 - b.M22);
    }

    /// <summary>
    /// Product of two matrices.
    /// </summary>
    /// <param name="a">The first matrix.</param>
    /// <param name="b">The second matrix.</param>
    /// <returns>The result of the multiplication.</returns>
    public static Matrix2 operator *(Matrix2 a, Matrix2 b)
    {
        if (a.IsIdentity)
        {
            return b;
        }

        if (b.IsIdentity)
        {
            return a;
        }

        return new Matrix2(a.M11 * b.M11 + a.M12 * b.M21, a.M11 * b.M12 + a.M12 * b.M22,
            a.M21 * b.M11 + a.M22 * b.M21, a.M21 * b.M12 + a.M22 * b.M22);
    }

    /// <summary>
    /// Product of two matrices.
    /// </summary>
    /// <param name="a">The first matrix.</param>
    /// <param name="b">The second matrix.</param>
    /// <returns>The result of the multiplication.</returns>
    public static Matrix2 Multiply(Matrix2 a, Matrix2 b)
    {
        if (a.IsIdentity)
        {
            return b;
        }

        if (b.IsIdentity)
        {
            return a;
        }

        return new Matrix2(a.M11 * b.M11 + a.M12 * b.M21, a.M11 * b.M12 + a.M12 * b.M22,
            a.M21 * b.M11 + a.M22 * b.M21, a.M21 * b.M12 + a.M22 * b.M22);
    }

    /// <summary>
    /// Product of a matrix with a vector.
    /// </summary>
    /// <param name="a">The matrix.</param>
    /// <param name="u">The vector.</param>
    /// <returns>The result of the multiplication.</returns>
    /// <remarks><see cref="Matrix2"/> adopts the convention of using column vectors.</remarks>
    public static Vector2 operator *(Matrix2 a, Vector2 u)
    {
        return a.IsIdentity
            ? u
            : new Vector2(a.M11 * u.X + a.M12 * u.Y,
                a.M21 * u.X + a.M22 * u.Y);
    }

    /// <summary>
    /// Product of a matrix with a vector.
    /// </summary>
    /// <param name="a">The matrix.</param>
    /// <param name="u">The vector.</param>
    /// <returns>The result of the multiplication.</returns>
    /// <remarks><see cref="Matrix2"/> adopts the convention of using column vectors.</remarks>
    public static Vector2 Multiply(Matrix2 a, Vector2 u)
    {
        return a.IsIdentity
            ? u
            : new Vector2(a.M11 * u.X + a.M12 * u.Y,
                a.M21 * u.X + a.M22 * u.Y);
    }

    /// <summary>
    /// Product of a matrix with a scalar.
    /// </summary>
    /// <param name="m">The matrix.</param>
    /// <param name="a">The scalar.</param>
    /// <returns>The result of the multiplication.</returns>
    public static Matrix2 operator *(Matrix2 m, double a)
    {
        return new Matrix2(m.M11 * a, m.M12 * a,
            m.M21 * a, m.M22 * a);
    }

    /// <summary>
    /// Product of a matrix with a scalar.
    /// </summary>
    /// <param name="m">The matrix.</param>
    /// <param name="a">The scalar.</param>
    /// <returns>The result of the multiplication.</returns>
    public static Matrix2 Multiply(Matrix2 m, double a)
    {
        return new Matrix2(m.M11 * a, m.M12 * a,
            m.M21 * a, m.M22 * a);
    }

    /// <summary>
    /// Check if the components of two matrices are equal.
    /// </summary>
    /// <param name="u">The first matrix.</param>
    /// <param name="v">The second matrix.</param>
    /// <returns>True if the matrix components are equal or false in any other case.</returns>
    public static bool operator ==(Matrix2 u, Matrix2 v)
    {
        return Equals(u, v);
    }

    /// <summary>
    /// Check if the components of two matrices are different.
    /// </summary>
    /// <param name="u">The first matrix.</param>
    /// <param name="v">The second matrix.</param>
    /// <returns>True if the matrix components are different or false in any other case.</returns>
    public static bool operator !=(Matrix2 u, Matrix2 v)
    {
        return !Equals(u, v);
    }

    /// <summary>
    /// Calculate the determinant of the matrix.
    /// </summary>
    /// <returns>The determinant of the matrix.</returns>
    public double Determinant()
    {
        return IsIdentity ? 1.0 : m11 * m22 - m12 * m21;
    }

    /// <summary>
    /// Calculates the inverse matrix.
    /// </summary>
    /// <returns>The inverse of the matrix.</returns>
    public Matrix2 Inverse()
    {
        if (IsIdentity)
        {
            return Identity;
        }

        double det = Determinant();
        if (MathHelper.IsZero(det))
        {
            throw new ArithmeticException("The matrix is not invertible.");
        }

        det = 1 / det;

        return new Matrix2(det * m22, -det * m12,
            -det * m21, det * m11);
    }

    /// <summary>
    /// Obtains the transpose matrix.
    /// </summary>
    /// <returns>The transpose of the matrix.</returns>
    public Matrix2 Transpose()
    {
        return IsIdentity
            ? Identity
            : new Matrix2(m11, m21,
                m12, m22);
    }

    /// <summary>
    /// Builds a rotation matrix for a rotation.
    /// </summary>
    /// <param name="angle">The counter-clockwise angle in radians.</param>
    /// <returns>The resulting matrix.</returns>
    /// <remarks><see cref="Matrix2"/> adopts the convention of using column vectors to represent a transformation matrix.</remarks>
    public static Matrix2 Rotation(double angle)
    {
        double cos = Math.Cos(angle);
        double sin = Math.Sin(angle);
        return new Matrix2(cos, -sin, sin, cos);
    }

    /// <summary>
    /// Build a scaling matrix.
    /// </summary>
    /// <param name="value">Single scale factor for x and y axis.</param>
    /// <returns>A scaling matrix.</returns>
    public static Matrix2 Scale(double value)
    {
        return Scale(value, value);
    }

    /// <summary>
    /// Build a scaling matrix.
    /// </summary>
    /// <param name="value">Scale factors for x and y axis.</param>
    /// <returns>A scaling matrix.</returns>
    public static Matrix2 Scale(Vector2 value)
    {
        return Scale(value.X, value.Y);
    }

    /// <summary>
    /// Build a scaling matrix.
    /// </summary>
    /// <param name="x">Scale factor for x-axis.</param>
    /// <param name="y">Scale factor for y-axis.</param>
    /// <returns>A scaling matrix.</returns>
    public static Matrix2 Scale(double x, double y)
    {
        return new Matrix2(x, 0.0,
            0.0, y);
    }

    /// <summary>
    /// Check if the components of two matrices are approximate equal.
    /// </summary>
    /// <param name="a">The first matrix.</param>
    /// <param name="b">The second matrix.</param>
    /// <returns>True if the matrix components are almost equal or false in any other case.</returns>
    public static bool Equals(Matrix2 a, Matrix2 b)
    {
        return a.Equals(b, MathHelper.Epsilon);
    }

    /// <summary>
    /// Check if the components of two matrices are approximate equal.
    /// </summary>
    /// <param name="a">The first matrix.</param>
    /// <param name="b">The second matrix.</param>
    /// <param name="threshold">Maximum tolerance.</param>
    /// <returns>True if the matrix components are almost equal or false in any other case.</returns>
    public static bool Equals(Matrix2 a, Matrix2 b, double threshold)
    {
        return a.Equals(b, threshold);
    }

    /// <summary>
    /// Check if the components of two matrices are approximate equal.
    /// </summary>
    /// <param name="other">The matrix to compare with.</param>
    /// <returns>True if the matrix components are almost equal or false in any other case.</returns>
    public readonly bool Equals(Matrix2 other)
    {
        return Equals(other, MathHelper.Epsilon);
    }

    /// <summary>
    /// Check if the components of two matrices are approximate equal.
    /// </summary>
    /// <param name="obj">The matrix to compare with.</param>
    /// <param name="threshold">Maximum tolerance.</param>
    /// <returns>True if the matrix components are almost equal or false in any other case.</returns>
    public readonly bool Equals(Matrix2 obj, double threshold)
    {
        return
            MathHelper.IsEqual(obj.M11, M11, threshold) &&
            MathHelper.IsEqual(obj.M12, M12, threshold) &&
            MathHelper.IsEqual(obj.M21, M21, threshold) &&
            MathHelper.IsEqual(obj.M22, M22, threshold);
    }

    /// <summary>
    /// Indicates whether this instance and a specified object are equal.
    /// </summary>
    /// <param name="obj">Another object to compare with.</param>
    /// <returns>True if obj and this instance are the same type and represent the same value; otherwise, false.</returns>
    public override readonly bool Equals(object obj)
    {
        if (obj is Matrix2 matrix)
        {
            return Equals(matrix);
        }

        return false;
    }

    /// <summary>
    /// Returns the hash code for this instance.
    /// </summary>
    /// <returns>A 32-bit signed integer that is the hash code for this instance.</returns>
    public override readonly int GetHashCode()
    {
        return M11.GetHashCode() ^ M12.GetHashCode() ^ M21.GetHashCode() ^ M22.GetHashCode();
    }

    /// <summary>
    /// Obtains a string that represents the matrix.
    /// </summary>
    /// <returns>A string representation.</returns>
    public override readonly string ToString()
    {
        string separator = Thread.CurrentThread.CurrentCulture.TextInfo.ListSeparator;
        StringBuilder s = new();
        s.Append(string.Format("|{0}{2} {1}|" + Environment.NewLine, m11, m12, separator));
        s.Append(string.Format("|{0}{2} {1}|", m21, m22, separator));
        return s.ToString();
    }

    /// <summary>
    /// Obtains a string that represents the matrix.
    /// </summary>
    /// <param name="provider">An IFormatProvider interface implementation that supplies culture-specific formatting information.</param>
    /// <returns>A string representation.</returns>
    public readonly string ToString(IFormatProvider provider)
    {
        string separator = Thread.CurrentThread.CurrentCulture.TextInfo.ListSeparator;
        StringBuilder s = new();
        s.Append(string.Format("|{0}{2} {1}|" + Environment.NewLine, m11.ToString(provider), m12.ToString(provider),
            separator));
        s.Append(string.Format("|{0}{2} {1}|", m21.ToString(provider), m22.ToString(provider), separator));
        return s.ToString();
    }
}
