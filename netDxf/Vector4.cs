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
using System.Threading;

namespace netDxf;

/// <summary>
/// Represent a four-component vector of double precision.
/// </summary>
public struct Vector4 :
    IEquatable<Vector4>
{
    private double x;
    private double y;
    private double z;
    private double w;

    /// <summary>
    /// Initializes a new instance of the <see cref="Vector4"/> struct.
    /// </summary>
    /// <param name="x">X component.</param>
    /// <param name="y">Y component.</param>
    /// <param name="z">Z component.</param>
    /// <param name="w">W component.</param>
    public Vector4(double x, double y, double z, double w)
    {
        this.x = x;
        this.y = y;
        this.z = z;
        this.w = w;
        IsNormalized = false;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Vector4"/> struct.
    /// </summary>
    /// <param name="array">Array of four elements that represents the vector.</param>
    public Vector4(double[] array)
    {
        if (array == null)
        {
            throw new ArgumentNullException(nameof(array));
        }

        if (array.Length != 4)
        {
            throw new ArgumentOutOfRangeException(nameof(array), array.Length,
                "The dimension of the array must be four.");
        }

        x = array[0];
        y = array[1];
        z = array[2];
        w = array[3];
        IsNormalized = false;
    }

    /// <summary>
    /// Zero vector.
    /// </summary>
    public static Vector4 Zero => new(0.0, 0.0, 0.0, 0.0);

    /// <summary>
    /// Unit X vector.
    /// </summary>
    public static Vector4 UnitX => new(1.0, 0.0, 0.0, 0.0) { IsNormalized = true };

    /// <summary>
    /// Unit Y vector.
    /// </summary>
    public static Vector4 UnitY => new(0.0, 1.0, 0.0, 0.0) { IsNormalized = true };

    /// <summary>
    /// Unit Z vector.
    /// </summary>
    public static Vector4 UnitZ => new(0, 0, 1, 0) { IsNormalized = true };

    /// <summary>
    /// Unit W vector.
    /// </summary>
    public static Vector4 UnitW => new(0.0, 0.0, 0.0, 1.0) { IsNormalized = true };

    /// <summary>
    /// Represents a vector with not-a-number components.
    /// </summary>
    public static Vector4 NaN => new(double.NaN, double.NaN, double.NaN, double.NaN);

    /// <summary>
    /// Gets or sets the X component.
    /// </summary>
    public double X
    {
        readonly get => x;
        set
        {
            x = value;
            IsNormalized = false;
        }
    }

    /// <summary>
    /// Gets or sets the Y component.
    /// </summary>
    public double Y
    {
        readonly get => y;
        set
        {
            y = value;
            IsNormalized = false;
        }
    }

    /// <summary>
    /// Gets or sets the Z component.
    /// </summary>
    public double Z
    {
        readonly get => z;
        set
        {
            z = value;
            IsNormalized = false;
        }
    }

    /// <summary>
    /// Gets or sets the W component.
    /// </summary>
    public double W
    {
        readonly get => w;
        set
        {
            w = value;
            IsNormalized = false;
        }
    }

    /// <summary>
    /// Gets or sets a vector element defined by its index.
    /// </summary>
    /// <param name="index">Index of the element.</param>
    public double this[int index]
    {
        readonly get
        {
            return index switch
            {
                0 => x,
                1 => y,
                2 => z,
                3 => w,
                _ => throw new ArgumentOutOfRangeException(nameof(index))
            };
        }
        set
        {
            switch (index)
            {
                case 0:
                    x = value;
                    break;
                case 1:
                    y = value;
                    break;
                case 2:
                    z = value;
                    break;
                case 3:
                    w = value;
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(index));
            }

            IsNormalized = false;
        }
    }

    /// <summary>
    /// Gets if the vector has been normalized.
    /// </summary>
    public bool IsNormalized { get; private set; }

    /// <summary>
    ///  Returns a value indicating if any component of the specified vector evaluates to a value that is not a number <see cref="System.Double.NaN"/>.
    /// </summary>
    /// <param name="u">The vector to check.</param>
    /// <returns>Returns true if any component of the specified vector evaluates to <see cref="System.Double.NaN"/>; otherwise, false.</returns>
    public static bool IsNaN(Vector4 u)
    {
        return double.IsNaN(u.X) || double.IsNaN(u.Y) || double.IsNaN(u.Z) || double.IsNaN(u.W);
    }

    /// <summary>
    ///  Returns a value indicating if all components of the specified vector evaluates to zero.
    /// </summary>
    /// <param name="u">The vector to check.</param>
    /// <returns>Returns true if all components of the specified vector evaluates to zero; otherwise, false.</returns>
    public static bool IsZero(Vector4 u)
    {
        return MathHelper.IsZero(u.X) && MathHelper.IsZero(u.Y) && MathHelper.IsZero(u.Z) && MathHelper.IsZero(u.W);
    }

    /// <summary>
    /// Obtains the dot product of two vectors.
    /// </summary>
    /// <param name="u">The first vector.</param>
    /// <param name="v">The second vector.</param>
    /// <returns>The dot product.</returns>
    public static double DotProduct(Vector4 u, Vector4 v)
    {
        return u.X * v.X + u.Y * v.Y + u.Z * v.Z + u.W * v.W;
    }

    /// <summary>
    /// Obtains the distance between two points.
    /// </summary>
    /// <param name="u">The first vector.</param>
    /// <param name="v">The second vector.</param>
    /// <returns>Distance.</returns>
    public static double Distance(Vector4 u, Vector4 v)
    {
        return Math.Sqrt(SquareDistance(u, v));
    }

    /// <summary>
    /// Obtains the square distance between two points.
    /// </summary>
    /// <param name="u">The first vector.</param>
    /// <param name="v">The second vector.</param>
    /// <returns>Square distance.</returns>
    public static double SquareDistance(Vector4 u, Vector4 v)
    {
        return (u.X - v.X) * (u.X - v.X) + (u.Y - v.Y) * (u.Y - v.Y) + (u.Z - v.Z) * (u.Z - v.Z) +
               (u.W - v.Z) * (u.W - v.W);
    }

    /// <summary>
    /// Rounds the components of a vector.
    /// </summary>
    /// <param name="u">The vector to round.</param>
    /// <param name="numDigits">Number of decimal places in the return value.</param>
    /// <returns>The rounded vector.</returns>
    public static Vector4 Round(Vector4 u, int numDigits)
    {
        return new Vector4(Math.Round(u.X, numDigits), Math.Round(u.Y, numDigits), Math.Round(u.Z, numDigits),
            Math.Round(u.W, numDigits));
    }

    /// <summary>
    /// Normalizes the vector.
    /// </summary>
    /// <param name="u">The vector to normalize.</param>
    /// <returns>The normalized vector.</returns>
    public static Vector4 Normalize(Vector4 u)
    {
        if (u.IsNormalized)
        {
            return u;
        }

        double mod = u.Modulus();
        if (MathHelper.IsZero(mod))
        {
            return Zero;
        }

        double modInv = 1 / mod;
        return new Vector4(u.X * modInv, u.Y * modInv, u.Z * modInv, u.W * modInv) { IsNormalized = true };
    }

    /// <summary>
    /// Check if the components of two vectors are equal.
    /// </summary>
    /// <param name="u">The first vector.</param>
    /// <param name="v">The second vector.</param>
    /// <returns>True if the four components are equal or false in any other case.</returns>
    public static bool operator ==(Vector4 u, Vector4 v)
    {
        return Equals(u, v);
    }

    /// <summary>
    /// Check if the components of two vectors are different.
    /// </summary>
    /// <param name="u">The first vector.</param>
    /// <param name="v">The second vector.</param>
    /// <returns>True if the four components are different or false in any other case.</returns>
    public static bool operator !=(Vector4 u, Vector4 v)
    {
        return !Equals(u, v);
    }

    /// <summary>
    /// Adds two vectors.
    /// </summary>
    /// <param name="u">The first vector.</param>
    /// <param name="v">The second vector.</param>
    /// <returns>The addition of u plus v.</returns>
    public static Vector4 operator +(Vector4 u, Vector4 v)
    {
        return new Vector4(u.X + v.X, u.Y + v.Y, u.Z + v.Z, u.W + v.W);
    }

    /// <summary>
    /// Adds two vectors.
    /// </summary>
    /// <param name="u">The first vector.</param>
    /// <param name="v">The second vector.</param>
    /// <returns>The addition of u plus v.</returns>
    public static Vector4 Add(Vector4 u, Vector4 v)
    {
        return new Vector4(u.X + v.X, u.Y + v.Y, u.Z + v.Z, u.W + v.W);
    }

    /// <summary>
    /// Subtracts two vectors.
    /// </summary>
    /// <param name="u">The first vector.</param>
    /// <param name="v">The second vector.</param>
    /// <returns>The subtraction of u minus v.</returns>
    public static Vector4 operator -(Vector4 u, Vector4 v)
    {
        return new Vector4(u.X - v.X, u.Y - v.Y, u.Z - v.Z, u.W - v.W);
    }

    /// <summary>
    /// Subtracts two vectors.
    /// </summary>
    /// <param name="u">The first vector.</param>
    /// <param name="v">The second vector.</param>
    /// <returns>The subtraction of u minus v.</returns>
    public static Vector4 Subtract(Vector4 u, Vector4 v)
    {
        return new Vector4(u.X - v.X, u.Y - v.Y, u.Z - v.Z, u.W - v.W);
    }

    /// <summary>
    /// Negates a vector.
    /// </summary>
    /// <param name="u">The vector to negate.</param>
    /// <returns>The negative vector of u.</returns>
    public static Vector4 operator -(Vector4 u)
    {
        return new Vector4(-u.X, -u.Y, -u.Z, -u.W) { IsNormalized = u.IsNormalized };
    }

    /// <summary>
    /// Negates a vector.
    /// </summary>
    /// <param name="u">The vector to negate.</param>
    /// <returns>The negative vector of u.</returns>
    public static Vector4 Negate(Vector4 u)
    {
        return new Vector4(-u.X, -u.Y, -u.Z, -u.W) { IsNormalized = u.IsNormalized };
    }

    /// <summary>
    /// Multiplies a vector with a scalar (same as a*u, commutative property).
    /// </summary>
    /// <param name="u">The vector.</param>
    /// <param name="a">The scalar.</param>
    /// <returns>The multiplication of u times a.</returns>
    public static Vector4 operator *(Vector4 u, double a)
    {
        return new Vector4(u.X * a, u.Y * a, u.Z * a, u.W * a);
    }

    /// <summary>
    /// Multiplies a vector with a scalar (same as a*u, commutative property).
    /// </summary>
    /// <param name="u">The vector.</param>
    /// <param name="a">The scalar.</param>
    /// <returns>The multiplication of u times a.</returns>
    public static Vector4 Multiply(Vector4 u, double a)
    {
        return new Vector4(u.X * a, u.Y * a, u.Z * a, u.W * a);
    }

    /// <summary>
    /// Multiplies a scalar with a vector (same as u*a, commutative property).
    /// </summary>
    /// <param name="a">The scalar.</param>
    /// <param name="u">The vector.</param>
    /// <returns>The multiplication of u times a.</returns>
    public static Vector4 operator *(double a, Vector4 u)
    {
        return new Vector4(u.X * a, u.Y * a, u.Z * a, u.W * a);
    }

    /// <summary>
    /// Multiplies a scalar with a vector (same as u*a, commutative property).
    /// </summary>
    /// <param name="a">The scalar.</param>
    /// <param name="u">The vector.</param>
    /// <returns>The multiplication of u times a.</returns>
    public static Vector4 Multiply(double a, Vector4 u)
    {
        return new Vector4(u.X * a, u.Y * a, u.Z * a, u.W * a);
    }

    /// <summary>
    /// Multiplies two vectors component by component.
    /// </summary>
    /// <param name="u">The first vector.</param>
    /// <param name="v">The second vector.</param>
    /// <returns>The multiplication of u times v.</returns>
    public static Vector4 operator *(Vector4 u, Vector4 v)
    {
        return new Vector4(u.X * v.X, u.Y * v.Y, u.Z * v.Z, u.W * v.W);
    }

    /// <summary>
    /// Multiplies two vectors component by component.
    /// </summary>
    /// <param name="u">The first vector.</param>
    /// <param name="v">The second vector.</param>
    /// <returns>The multiplication of u times v.</returns>
    public static Vector4 Multiply(Vector4 u, Vector4 v)
    {
        return new Vector4(u.X * v.X, u.Y * v.Y, u.Z * v.Z, u.W * v.W);
    }

    /// <summary>
    /// Divides a scalar with a vector.
    /// </summary>
    /// <param name="a">The scalar.</param>
    /// <param name="u">The vector.</param>
    /// <returns>The division of u times a.</returns>
    public static Vector4 operator /(Vector4 u, double a)
    {
        double invScalar = 1 / a;
        return new Vector4(u.X * invScalar, u.Y * invScalar, u.Z * invScalar, u.W * invScalar);
    }

    /// <summary>
    /// Divides a vector with a scalar.
    /// </summary>
    /// <param name="u">The vector.</param>
    /// <param name="a">The scalar.</param>
    /// <returns>The division of u times a.</returns>
    public static Vector4 Divide(Vector4 u, double a)
    {
        double invScalar = 1 / a;
        return new Vector4(u.X * invScalar, u.Y * invScalar, u.Z * invScalar, u.W * invScalar);
    }

    /// <summary>
    /// Divides two vectors component by component.
    /// </summary>
    /// <param name="u">The first vector.</param>
    /// <param name="v">The second vector.</param>
    /// <returns>The division of u by v component by component.</returns>
    public static Vector4 operator /(Vector4 u, Vector4 v)
    {
        return new Vector4(u.X / v.X, u.Y / v.Y, u.Z / v.Z, u.W / v.W);
    }

    /// <summary>
    /// Divides two vectors component by component.
    /// </summary>
    /// <param name="u">The first vector.</param>
    /// <param name="v">The second vector.</param>
    /// <returns>The division of u by v component by component.</returns>
    public static Vector4 Divide(Vector4 u, Vector4 v)
    {
        return new Vector4(u.X / v.X, u.Y / v.Y, u.Z / v.Z, u.W / v.W);
    }

    /// <summary>
    /// Normalizes the current vector.
    /// </summary>
    public void Normalize()
    {
        if (IsNormalized)
        {
            return;
        }

        double mod = Modulus();
        if (MathHelper.IsZero(mod))
        {
            this = Zero;
            return;
        }

        double modInv = 1 / mod;
        x *= modInv;
        y *= modInv;
        z *= modInv;
        w *= modInv;

        IsNormalized = true;
    }

    /// <summary>
    /// Obtains the modulus of the vector.
    /// </summary>
    /// <returns>Vector modulus.</returns>
    public readonly double Modulus()
    {
        return IsNormalized ? 1.0 : Math.Sqrt(DotProduct(this, this));
    }

    /// <summary>
    /// Returns an array that represents the vector.
    /// </summary>
    /// <returns>An array.</returns>
    public readonly double[] ToArray()
    {
        return [x, y, z];
    }

    /// <summary>
    /// Check if the components of two vectors are approximate equal.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>True if the four components are almost equal or false in any other case.</returns>
    public static bool Equals(Vector4 a, Vector4 b)
    {
        return a.Equals(b, MathHelper.Epsilon);
    }

    /// <summary>
    /// Check if the components of two vectors are approximate equal.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <param name="threshold">Maximum tolerance.</param>
    /// <returns>True if the four components are almost equal or false in any other case.</returns>
    public static bool Equals(Vector4 a, Vector4 b, double threshold)
    {
        return a.Equals(b, threshold);
    }

    /// <summary>
    /// Check if the components of two vectors are approximate equal.
    /// </summary>
    /// <param name="other">The vector to compare with.</param>
    /// <returns>True if the four components are almost equal or false in any other case.</returns>
    public readonly bool Equals(Vector4 other)
    {
        return Equals(other, MathHelper.Epsilon);
    }

    /// <summary>
    /// Check if the components of two vectors are approximate equal.
    /// </summary>
    /// <param name="other">The vector to compare with.</param>
    /// <param name="threshold">Maximum tolerance.</param>
    /// <returns>True if the four components are almost equal or false in any other case.</returns>
    public readonly bool Equals(Vector4 other, double threshold)
    {
        return MathHelper.IsEqual(other.X, X, threshold) &&
               MathHelper.IsEqual(other.Y, Y, threshold) &&
               MathHelper.IsEqual(other.Z, Z, threshold) &&
               MathHelper.IsEqual(other.W, W, threshold);
    }

    /// <summary>
    /// Indicates whether this instance and a specified object are equal.
    /// </summary>
    /// <param name="other">Another object to compare with.</param>
    /// <returns>True if obj and this instance are the same type and represent the same value; otherwise, false.</returns>
    public override readonly bool Equals(object other)
    {
        if (other is Vector4 vector)
        {
            return Equals(vector);
        }

        return false;
    }

    /// <summary>
    /// Returns the hash code for this instance.
    /// </summary>
    /// <returns>A 32-bit signed integer that is the hash code for this instance.</returns>
    public override readonly int GetHashCode()
    {
        return X.GetHashCode() ^ Y.GetHashCode() ^ Z.GetHashCode() ^ W.GetHashCode();
    }

    /// <summary>
    /// Obtains a string that represents the vector.
    /// </summary>
    /// <returns>A string representation.</returns>
    public override readonly string ToString()
    {
        return string.Format("{0}{4} {1}{4} {2}{4} {3}", x, y, z, w,
            Thread.CurrentThread.CurrentCulture.TextInfo.ListSeparator);
    }

    /// <summary>
    /// Obtains a string that represents the vector.
    /// </summary>
    /// <param name="provider">An IFormatProvider interface implementation that supplies culture-specific formatting information.</param>
    /// <returns>A string representation.</returns>
    public readonly string ToString(IFormatProvider provider)
    {
        return string.Format("{0}{4} {1}{4} {2}{4} {3}", x.ToString(provider), y.ToString(provider),
            z.ToString(provider), w.ToString(provider), Thread.CurrentThread.CurrentCulture.TextInfo.ListSeparator);
    }
}
