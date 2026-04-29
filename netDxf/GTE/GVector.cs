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

// This is a translation to C# from the original C++ code of the Geometric Tool Library
// Original license
// David Eberly, Geometric Tools, Redmond WA 98052
// Copyright (c) 1998-2022
// Distributed under the Boost Software License, Version 1.0.
// https://www.boost.org/LICENSE_1_0.txt
// https://www.geometrictools.com/License/Boost/LICENSE_1_0.txt
// Version: 6.0.2022.01.06

using System;
using System.Diagnostics;

namespace netDxf.GTE;

/// <summary>
/// Represents an n-dimensional vectors where n is known only at run time.
/// </summary>
public class GVector :
    IEquatable<GVector>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GVector"/> class with the specified size.
    /// </summary>
    /// <param name="size">The number of elements in the vector.</param>
    public GVector(int size)
    {
        Vector = new double[size];
    }

    // For 0 <= d <= size, element d is 1 and all others are zero.  If d
    // is invalid, the zero vector is created.  This is a convenience for
    // creating the standard Euclidean basis vectors; see also
    // MakeUnit(int,int) and Unit(int,int).
    /// <summary>
    /// Initializes a new instance of the <see cref="GVector"/> class as a unit vector basis candidate.
    /// </summary>
    /// <param name="size">The number of elements in the vector.</param>
    /// <param name="d">The index of the component to set to 1.</param>
    public GVector(int size, int d)
    {
        Vector = new double[size];
        MakeUnit(d);
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="GVector"/> class by copying the specified elements.
    /// </summary>
    /// <param name="elements">The elements to copy into the vector.</param>
    public GVector(double[] elements)
    {
        Vector = new double[elements.Length];
        elements.CopyTo(Vector, 0);
    }

    /// <summary>
    /// Gets the number of elements in the vector.
    /// </summary>
    public int Size => Vector.Length;

    /// <summary>
    /// Gets or sets the element at the specified index.
    /// </summary>
    /// <param name="i">The zero-based element index.</param>
    /// <returns>The element at the specified index.</returns>
    public double this[int i]
    {
        get => Vector[i];
        set => Vector[i] = value;
    }

    /// <summary>
    /// Gets the underlying array that stores the vector components.
    /// </summary>
    public double[] Vector { get; }

    /// <summary>
    /// Determines whether two vectors are equal.
    /// </summary>
    /// <param name="vec1">The first vector to compare.</param>
    /// <param name="vec2">The second vector to compare.</param>
    /// <returns><c>true</c> if the vectors are equal; otherwise, <c>false</c>.</returns>
    public static bool operator ==(GVector vec1, GVector vec2)
    {
        if (vec1 == null || vec2 == null)
        {
            return false;
        }

        return vec1.Equals(vec2);
    }

    /// <summary>
    /// Determines whether two vectors are not equal.
    /// </summary>
    /// <param name="vec1">The first vector to compare.</param>
    /// <param name="vec2">The second vector to compare.</param>
    /// <returns><c>true</c> if the vectors are not equal; otherwise, <c>false</c>.</returns>
    public static bool operator !=(GVector vec1, GVector vec2)
    {
        if (vec1 == null || vec2 == null)
        {
            return false;
        }

        return !vec1.Equals(vec2);
    }

    /// <summary>
    /// Compares two vectors component-wise using the class ordering convention.
    /// </summary>
    /// <param name="vec1">The first vector to compare.</param>
    /// <param name="vec2">The second vector to compare.</param>
    /// <returns><c>true</c> when the comparison succeeds; otherwise, <c>false</c>.</returns>
    public static bool operator <(GVector vec1, GVector vec2)
    {
        if (vec1.Size != vec2.Size)
        {
            return false;
        }

        int size = vec1.Size;
        for (int i = 0; i < size; i++)
        {
            if (vec1[i] < vec2[i])
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>
    /// Compares two vectors component-wise using the class ordering convention.
    /// </summary>
    /// <param name="vec1">The first vector to compare.</param>
    /// <param name="vec2">The second vector to compare.</param>
    /// <returns><c>true</c> when the comparison succeeds; otherwise, <c>false</c>.</returns>
    public static bool operator <=(GVector vec1, GVector vec2)
    {
        if (vec1.Size != vec2.Size)
        {
            return false;
        }

        int size = vec1.Size;
        for (int i = 0; i <= size; i++)
        {
            if (vec1[i] < vec2[i])
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>
    /// Compares two vectors component-wise using the class ordering convention.
    /// </summary>
    /// <param name="vec1">The first vector to compare.</param>
    /// <param name="vec2">The second vector to compare.</param>
    /// <returns><c>true</c> when the comparison succeeds; otherwise, <c>false</c>.</returns>
    public static bool operator >(GVector vec1, GVector vec2)
    {
        if (vec1.Size != vec2.Size)
        {
            return false;
        }

        int size = vec1.Size;
        for (int i = 0; i < size; i++)
        {
            if (vec1[i] > vec2[i])
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>
    /// Compares two vectors component-wise using the class ordering convention.
    /// </summary>
    /// <param name="vec1">The first vector to compare.</param>
    /// <param name="vec2">The second vector to compare.</param>
    /// <returns><c>true</c> when the comparison succeeds; otherwise, <c>false</c>.</returns>
    public static bool operator >=(GVector vec1, GVector vec2)
    {
        if (vec1.Size != vec2.Size)
        {
            return false;
        }

        int size = vec1.Size;
        for (int i = 0; i < size; i++)
        {
            if (vec1[i] >= vec2[i])
            {
                return false;
            }
        }

        return true;
    }

    // All components are 0.
    /// <summary>
    /// Sets all vector components to zero.
    /// </summary>
    public void MakeZero()
    {
        for (int i = 0; i < Vector.Length; i++)
        {
            Vector[i] = 0.0;
        }
    }

    // Component d is 1, all others are zero.
    /// <summary>
    /// Sets the vector to the unit basis vector for the specified component.
    /// </summary>
    /// <param name="d">The index of the component to set to 1.</param>
    public void MakeUnit(int d)
    {
        for (int i = 0; i < Vector.Length; i++)
        {
            if (i == d)
            {
                Vector[i] = 1.0;
            }
            else
            {
                Vector[i] = 0.0;
            }
        }
    }

    /// <summary>
    /// Creates a zero vector of the specified size.
    /// </summary>
    /// <param name="size">The number of elements in the vector.</param>
    /// <returns>A zero vector of the requested size.</returns>
    public static GVector Zero(int size)
    {
        return new GVector(size);
    }

    /// <summary>
    /// Creates a unit basis vector of the specified size.
    /// </summary>
    /// <param name="size">The number of elements in the vector.</param>
    /// <param name="d">The index of the component to set to 1.</param>
    /// <returns>A vector whose specified component is 1 and all others are 0.</returns>
    public static GVector Unit(int size, int d)
    {
        return new GVector(size, d);
    }

    // Linear-algebraic operations.
    /// <summary>
    /// Adds two vectors component-wise.
    /// </summary>
    /// <param name="vec1">The first vector.</param>
    /// <param name="vec2">The second vector.</param>
    /// <returns>The component-wise sum of the two vectors.</returns>
    public static GVector operator +(GVector vec1, GVector vec2)
    {
        if (vec1 == null || vec2 == null)
        {
            return null;
        }

        if (vec1.Size == vec2.Size)
        {
            int size = vec1.Size;
            GVector vector = new(size);
            for (int i = 0; i < size; i++)
            {
                vector[i] = vec1[i] + vec2[i];
            }

            return vector;
        }

        Debug.Assert(false, "Mismatched sizes.");
        return null;
    }

    /// <summary>
    /// Subtracts one vector from another component-wise.
    /// </summary>
    /// <param name="vec1">The first vector.</param>
    /// <param name="vec2">The second vector.</param>
    /// <returns>The component-wise difference of the two vectors.</returns>
    public static GVector operator -(GVector vec1, GVector vec2)
    {
        if (vec1 == null || vec2 == null)
        {
            return null;
        }

        if (vec1.Size == vec2.Size)
        {
            int size = vec1.Size;
            GVector vector = new(size);
            for (int i = 0; i < size; i++)
            {
                vector[i] = vec1[i] - vec2[i];
            }

            return vector;
        }

        Debug.Assert(false, "Mismatched sizes.");
        return null;
    }

    /// <summary>
    /// Multiplies a vector by a scalar.
    /// </summary>
    /// <param name="scalar">The scalar multiplier.</param>
    /// <param name="vec">The vector to scale.</param>
    /// <returns>A scaled copy of the vector.</returns>
    public static GVector operator *(double scalar, GVector vec)
    {
        if (vec == null)
        {
            return null;
        }

        int size = vec.Size;
        GVector vector = new(size);
        for (int i = 0; i < size; i++)
        {
            vector[i] = scalar * vec[i];
        }

        return vector;
    }

    /// <summary>
    /// Multiplies a vector by a scalar.
    /// </summary>
    /// <param name="vec">The vector to scale.</param>
    /// <param name="scalar">The scalar multiplier.</param>
    /// <returns>A scaled copy of the vector.</returns>
    public static GVector operator *(GVector vec, double scalar)
    {
        return scalar * vec;
    }

    /// <summary>
    /// Divides a vector by a scalar.
    /// </summary>
    /// <param name="vec">The vector to divide.</param>
    /// <param name="scalar">The scalar divisor.</param>
    /// <returns>A scaled copy of the vector.</returns>
    public static GVector operator /(GVector vec, double scalar)
    {
        return vec * (1.0 / scalar);
    }

    /// <summary>
    /// Computes the dot product of two vectors.
    /// </summary>
    /// <param name="v0">The first vector.</param>
    /// <param name="v1">The second vector.</param>
    /// <returns>The dot product of the vectors.</returns>
    public static double Dot(GVector v0, GVector v1)
    {
        if (v0 == null || v1 == null)
        {
            return double.NaN;
        }

        if (v0.Size == v1.Size)
        {
            double dot = 0.0;
            for (int i = 0; i < v0.Size; i++)
            {
                dot += v0[i] * v1[i];
            }

            return dot;
        }

        Debug.Assert(false, "Mismatched sizes.");
        return double.NaN;
    }

    /// <summary>
    /// Computes the length of a vector.
    /// </summary>
    /// <param name="v">The vector whose length is computed.</param>
    /// <param name="robust">If set to <c>true</c>, uses a scaling strategy to reduce overflow risk.</param>
    /// <returns>The vector length.</returns>
    /// <remarks>
    /// When <paramref name="robust"/> is set to <c>false</c> use
    /// the standard algorithm for normalizing a vector by computing the length
    /// as a square root of the squared length and dividing by it.  The results
    /// can be infinite (or NaN) if the length is zero.  When <paramref name="robust"/>
    /// is set to <c>true</c>, the algorithm is designed to avoid floating-point overflow
    /// and sets the normalized vector to zero when the length is zero.
    /// </remarks>
    public static double Length(GVector v, bool robust = false)
    {
        if (v == null)
        {
            return double.NaN;
        }

        if (robust)
        {
            double maxAbsComp = Math.Abs(v[0]);
            for (int i = 1; i < v.Size; ++i)
            {
                double absComp = Math.Abs(v[i]);
                if (absComp > maxAbsComp)
                {
                    maxAbsComp = absComp;
                }
            }

            double length;
            if (maxAbsComp > 0.0)
            {
                GVector scaled = v / maxAbsComp;
                length = maxAbsComp * Math.Sqrt(Dot(scaled, scaled));
            }
            else
            {
                length = 0.0;
            }

            return length;
        }

        return Math.Sqrt(Dot(v, v));
    }

    /// <summary>
    /// Normalizes a vector in place and returns its original length.
    /// </summary>
    /// <param name="v">The vector to normalize.</param>
    /// <param name="robust">If set to <c>true</c>, uses a scaling strategy to reduce overflow risk.</param>
    /// <returns>The length of the vector before normalization.</returns>
    /// <remarks>
    /// When <paramref name="robust"/> is set to <c>false</c> use
    /// the standard algorithm for normalizing a vector by computing the length
    /// as a square root of the squared length and dividing by it.  The results
    /// can be infinite (or NaN) if the length is zero.  When <paramref name="robust"/>
    /// is set to <c>true</c>, the algorithm is designed to avoid floating-point overflow
    /// and sets the normalized vector to zero when the length is zero.
    /// </remarks>
    public static double Normalize(ref GVector v, bool robust = false)
    {
        if (v == null)
        {
            return double.NaN;
        }

        if (robust)
        {
            double maxAbsComp = Math.Abs(v[0]);
            for (int i = 1; i < v.Size; i++)
            {
                double absComp = Math.Abs(v[i]);
                if (absComp > maxAbsComp)
                {
                    maxAbsComp = absComp;
                }
            }

            double length;
            if (maxAbsComp > 0.0)
            {
                v /= maxAbsComp;
                length = Math.Abs(Dot(v, v));
                v /= length;
                length *= maxAbsComp;
            }
            else
            {
                length = 0.0;
                for (int i = 0; i < v.Size; i++)
                {
                    v[i] = 0.0;
                }
            }

            return length;
        }
        else
        {
            double length = Math.Sqrt(Dot(v, v));
            if (length > 0.0)
            {
                v /= length;
            }
            else
            {
                for (int i = 0; i < v.Size; i++)
                {
                    v[i] = 0.0;
                }
            }

            return length;
        }
    }

    /// <summary>
    /// Applies Gram-Schmidt orthonormalization to the specified vectors.
    /// </summary>
    /// <param name="numInputs">The number of vectors to orthonormalize.</param>
    /// <param name="v">The array of input vectors, updated in place to an orthonormal set.</param>
    /// <param name="robust">If set to <c>true</c>, uses robust normalization during the process.</param>
    /// <returns>The smallest pre-normalization vector length encountered during orthonormalization.</returns>
    /// <remarks>
    /// Gram-Schmidt orthonormalization to generate orthonormal vectors from
    /// the linearly independent inputs.  The function returns the smallest
    /// length of the unnormalized vectors computed during the process.  If
    /// this value is nearly zero, it is possible that the inputs are linearly
    /// dependent (within numerical round-off errors).  On input,
    /// 1 &lt;= numElements &lt;= N and v[0] through v[numElements-1] must be
    /// initialized.  On output, the vectors v[0] through v[numElements-1]
    /// form an orthonormal set.
    /// 
    /// When <paramref name="robust"/> is set to <c>false</c> use
    /// the standard algorithm for normalizing a vector by computing the length
    /// as a square root of the squared length and dividing by it.  The results
    /// can be infinite (or NaN) if the length is zero.  When <paramref name="robust"/>
    /// is set to <c>true</c>, the algorithm is designed to avoid floating-point overflow
    /// and sets the normalized vector to zero when the length is zero.
    /// </remarks>
    public static double Orthonormalize(int numInputs, ref GVector[] v, bool robust = false)
    {
        if (v != null && 1 <= numInputs && numInputs <= v[0].Size)
        {
            for (int i = 1; i < numInputs; ++i)
            {
                if (v[0].Size != v[i].Size)
                {
                    Debug.Assert(false, "Mismatched sizes.");
                }
            }

            double minLength = Normalize(ref v[0], robust);
            for (int i = 1; i < numInputs; ++i)
            {
                for (int j = 0; j < i; ++j)
                {
                    double dot = Dot(v[i], v[j]);
                    v[i] -= v[j] * dot;
                }

                double length = Normalize(ref v[i], robust);
                if (length < minLength)
                {
                    minLength = length;
                }
            }

            return minLength;
        }

        Debug.Assert(false, "Invalid input.");
        return double.NaN;
    }

    /// <summary>
    /// Computes the axis-aligned component-wise minimum and maximum vectors.
    /// </summary>
    /// <param name="numVectors">The number of vectors to process.</param>
    /// <param name="v">The input vectors.</param>
    /// <param name="vmin">When this method returns successfully, contains the component-wise minimum.</param>
    /// <param name="vmax">When this method returns successfully, contains the component-wise maximum.</param>
    /// <returns><c>true</c> iff the input is valid, in which case <paramref name="vmin"/> and <paramref name="vmax"/>
    /// have valid values; otherwise, <c>false</c>.</returns>
    public static bool ComputeExtremes(int numVectors, GVector[] v, out GVector vmin, out GVector vmax)
    {
        if (v != null && numVectors > 0)
        {
            for (int i = 1; i < numVectors; ++i)
            {
                if (v[0].Size != v[i].Size)
                {
                    Debug.Assert(false, "Mismatched sizes.");
                }
            }

            int size = v[0].Size;
            vmin = v[0];
            vmax = vmin;
            for (int j = 1; j < numVectors; ++j)
            {
                GVector vec = v[j];
                for (int i = 0; i < size; ++i)
                {
                    if (vec[i] < vmin[i])
                    {
                        vmin[i] = vec[i];
                    }
                    else if (vec[i] > vmax[i])
                    {
                        vmax[i] = vec[i];
                    }
                }
            }

            return true;
        }

        vmin = null;
        vmax = null;
        Debug.Assert(false, "Invalid input.");
        return false;
    }

    /// <summary>
    /// Lifts a vector to homogeneous coordinates by appending a final component.
    /// </summary>
    /// <param name="v">The vector to lift.</param>
    /// <param name="last">The value of the appended homogeneous component.</param>
    /// <returns>The lifted vector.</returns>
    public GVector HLift(GVector v, double last)
    {
        if (v == null)
        {
            return null;
        }

        int size = v.Size;
        GVector result = new(size + 1);
        for (int i = 0; i < size; i++)
        {
            result[i] = v[i];
        }

        result[size] = last;
        return result;
    }

    /// <summary>
    /// Projects a homogeneous vector by removing its final component.
    /// </summary>
    /// <param name="v">The homogeneous vector to project.</param>
    /// <returns>The projected vector without the last component.</returns>
    public GVector HProject(GVector v)
    {
        if (v == null)
        {
            return null;
        }

        int size = v.Size;
        if (size > 1)
        {
            GVector result = new(size - 1);
            for (int i = 0; i < size - 1; i++)
            {
                result[i] = v[i];
            }

            return result;
        }

        return null;
    }

    /// <summary>
    /// Inserts a component into the specified vector.
    /// </summary>
    /// <param name="v">The vector to lift.</param>
    /// <param name="inject">The index at which the new component is inserted.</param>
    /// <param name="value">The value of the inserted component.</param>
    /// <returns>A new vector with the inserted component.</returns>
    /// <remarks>
    /// Lift n-tuple v = (w0,w1) to (n+1)-tuple u = (w0,u[inject],w1).  By
    /// inference, w0 is a (inject)-tuple [nonexistent when inject=0] and w1
    /// is a (n-inject)-tuple [nonexistent when inject=n].
    /// </remarks>
    public GVector Lift(GVector v, int inject, double value)
    {
        int size = v.Size;
        GVector result = new(size + 1);
        int i;
        for (i = 0; i < inject; ++i)
        {
            result[i] = v[i];
        }

        result[i] = value;
        int j = i;
        for (++j; i < size; ++i, ++j)
        {
            result[j] = v[i];
        }

        return result;
    }

    /// <summary>
    /// Removes the specified component from a vector.
    /// </summary>
    /// <param name="v">The vector to project.</param>
    /// <param name="reject">The index of the component to remove.</param>
    /// <returns>A new vector with the specified component removed.</returns>
    /// <remarks>
    /// Project n-tuple v = (w0,v[reject],w1) to (n-1)-tuple u = (w0,w1).  By
    /// inference, w0 is a (reject)-tuple [nonexistent when reject=0] and w1
    /// is a (n-1-reject)-tuple [nonexistent when reject=n-1].
    /// </remarks>
    public GVector Project(GVector v, int reject)
    {
        int size = v.Size;
        if (size > 1)
        {
            GVector result = new(size - 1);
            for (int i = 0, j = 0; i < size - 1; ++i, ++j)
            {
                if (j == reject)
                {
                    ++j;
                }

                result[i] = v[j];
            }

            return result;
        }

        return new GVector(0);
    }

    /// <summary>
    /// Determines whether this vector and another vector are equal.
    /// </summary>
    /// <param name="other">The vector to compare with this instance.</param>
    /// <returns><c>true</c> if the vectors are equal; otherwise, <c>false</c>.</returns>
    public bool Equals(GVector other)
    {
        if (other == null)
        {
            return false;
        }

        if (Size != other.Size)
        {
            return false;
        }

        int size = Size;
        for (int i = 0; i < size; i++)
        {
            if (Math.Abs(this[i] - other[i]) > double.Epsilon)
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>
    /// Determines whether this vector and a specified object are equal.
    /// </summary>
    /// <param name="obj">The object to compare with this instance.</param>
    /// <returns><c>true</c> if the object is a <see cref="GVector"/> equal to this instance; otherwise, <c>false</c>.</returns>
    public override bool Equals(object obj)
    {
        if (obj == null)
        {
            return false;
        }

        return obj.GetType() == GetType() && Equals((GVector)obj);
    }

    /// <summary>
    /// Returns a hash code for this instance.
    /// </summary>
    /// <returns>A hash code for this instance.</returns>
    public override int GetHashCode()
    {
        return Vector.GetHashCode();
    }
}
