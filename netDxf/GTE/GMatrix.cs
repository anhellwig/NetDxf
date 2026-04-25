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
/// Represents an n-by-m matrix where n and m are known only at run time.
/// </summary>
public class GMatrix :
    IEquatable<GMatrix>
{
    //// The table is length zero and mNumRows and mNumCols are set to zero.
    //public GMatrix()
    //{
    //}

    /// <summary>
    /// Initializes a new instance of the <see cref="GMatrix"/> class with the specified number of rows and columns. The elements are initialized to zero.
    /// </summary>
    /// <param name="numRows">The number of rows.</param>
    /// <param name="numCols">The number of columns.</param>
    public GMatrix(int numRows, int numCols)
    {
        NumRows = numRows;
        NumCols = numCols;
        Elements = new GVector(numRows * numCols);
    }

    // For 0 <= r < numRows and 0 <= c < numCols, element (r,c) is 1 and
    // all others are 0.  If either of r or c is invalid, the zero matrix
    // is created.  This is a convenience for creating the standard
    // Euclidean basis matrices; see also MakeUnit(int,int) and
    // Unit(int,int).
    /// <summary>
    /// Initializes a new instance of the <see cref="GMatrix"/> class as a unit basis matrix candidate.
    /// </summary>
    /// <param name="numRows">The number of rows.</param>
    /// <param name="numCols">The number of columns.</param>
    /// <param name="r">The row index of the unit entry.</param>
    /// <param name="c">The column index of the unit entry.</param>
    public GMatrix(int numRows, int numCols, int r, int c)
    {
        NumRows = numRows;
        NumCols = numCols;
        Elements = new GVector(numRows * numCols);

        MakeUnit(r, c);
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="GMatrix"/> class by copying the specified elements.
    /// </summary>
    /// <param name="numRows">The number of rows.</param>
    /// <param name="numCols">The number of columns.</param>
    /// <param name="elements">The matrix elements to copy.</param>
    public GMatrix(int numRows, int numCols, double[] elements)
    {
        NumRows = numRows;
        NumCols = numCols;
        Elements = new GVector(elements);
    }

    // Member access for which the storage representation is transparent.
    // The matrix entry in row r and column c is A(r,c).  The first
    // operator() returns a const reference rather than a double value.
    // This supports writing via standard file operations that require a
    // const pointer to data.
    //void SetSize(int numRows, int numCols)
    //{
    //    if (numRows > 0 && numCols > 0)
    //    {
    //        mNumRows = numRows;
    //        mNumCols = numCols;
    //        mElements.resize(static_cast<size_t>(mNumRows) * static_cast<size_t>(mNumCols));
    //    }
    //    else
    //    {
    //        mNumRows = 0;
    //        mNumCols = 0;
    //        mElements.clear();
    //    }
    //}

    /// <summary>
    /// Gets the matrix dimensions.
    /// </summary>
    /// <param name="rows">When this method returns, contains the number of rows.</param>
    /// <param name="cols">When this method returns, contains the number of columns.</param>
    public void GetSize(out int rows, out int cols)
    {
        rows = NumRows;
        cols = NumCols;
    }

    /// <summary>
    /// Gets the number of rows in the matrix.
    /// </summary>
    public int NumRows { get; }

    /// <summary>
    /// Gets the number of columns in the matrix.
    /// </summary>
    public int NumCols { get; }

    /// <summary>
    /// Gets the total number of stored elements.
    /// </summary>
    public int NumElements => Elements.Size;

    /// <summary>
    /// Gets the vector that stores the matrix elements.
    /// </summary>
    public GVector Elements { get; }

    /// <summary>
    /// Gets or sets the element at the specified row and column.
    /// </summary>
    /// <param name="r">The zero-based row index.</param>
    /// <param name="c">The zero-based column index.</param>
    /// <returns>The matrix element at the specified indices.</returns>
    public double this[int r, int c]
    {
        get
        {
            if (0 <= r && r < NumRows && 0 <= c && c < NumCols)
            {
                return GTE.UseRowMajor ? Elements[c + NumCols * r] : Elements[r + NumRows * c];
            }

            Debug.Assert(false, "Invalid index.");
            return double.NaN;
        }
        set
        {
            if (0 <= r && r < NumRows && 0 <= c && c < NumCols)
            {
                if (GTE.UseRowMajor)
                {
                    Elements[c + NumCols * r] = value;
                }
                else
                {
                    Elements[r + NumRows * c] = value;
                }
            }
            else
            {
                Debug.Assert(false, "Invalid index.");
            }
        }
    }

    // Member access by rows or by columns.  
    /// <summary>
    /// Sets the specified row from a vector.
    /// </summary>
    /// <param name="r">The zero-based row index.</param>
    /// <param name="vec">
    /// The vector whose components are copied into the row.
    /// The input vector must have the correct number of elements for the matrix size.
    /// </param>
    public void SetRow(int r, GVector vec)
    {
        if (0 <= r && r < NumRows)
        {
            if (vec.Size == NumCols)
            {
                for (int c = 0; c < NumCols; ++c)
                {
                    this[r, c] = vec[c];
                }

                return;
            }

            Debug.Assert(false, "Mismatched sizes.");
        }

        Debug.Assert(false, "Invalid index.");
    }

    /// <summary>
    /// Sets the specified column from a vector.
    /// </summary>
    /// <param name="c">The zero-based column index.</param>
    /// <param name="vec">The vector whose components are copied into the column.</param>
    public void SetCol(int c, GVector vec)
    {
        if (0 <= c && c < NumCols)
        {
            if (vec.Size == NumRows)
            {
                for (int r = 0; r < NumRows; ++r)
                {
                    this[r, c] = vec[r];
                }

                return;
            }

            Debug.Assert(false, "Mismatched sizes.");
        }

        Debug.Assert(false, "Invalid index.");
    }

    /// <summary>
    /// Gets a copy of the specified row.
    /// </summary>
    /// <param name="r">The zero-based row index.</param>
    /// <returns>A vector containing the row components.</returns>
    public GVector GetRow(int r)
    {
        if (0 <= r && r < NumRows)
        {
            GVector vec = new(NumCols);
            for (int c = 0; c < NumCols; ++c)
            {
                vec[c] = this[r, c];
            }

            return vec;
        }

        Debug.Assert(false, "Invalid index.");
        return new GVector(0);
    }

    /// <summary>
    /// Gets a copy of the specified column.
    /// </summary>
    /// <param name="c">The zero-based column index.</param>
    /// <returns>A vector containing the column components.</returns>
    public GVector GetCol(int c)
    {
        if (0 <= c && c < NumCols)
        {
            GVector vec = new(NumRows);
            for (int r = 0; r < NumRows; ++r)
            {
                vec[r] = this[r, c];
            }

            return vec;
        }

        Debug.Assert(false, "Invalid index.");
        return new GVector(0);
    }

    /// <summary>
    /// Gets or sets an element by its storage-order index.
    /// </summary>
    /// <param name="i">The zero-based one-dimensional element index.</param>
    /// <returns>The element at the specified storage-order index.</returns>
    /// <remarks>
    /// These accessors are useful for the manipulation of matrix entries
    /// when it does not matter whether storage is row-major or column-major.
    /// Do not use constructs such as M[c+NumCols*r] or M[r+NumRows*c] that expose
    /// the storage convention.
    /// </remarks>
    public double this[int i]
    {
        get => Elements[i];
        set => Elements[i] = value;
    }

    /// <summary>
    /// Determines whether two matrices are equal.
    /// </summary>
    /// <param name="mat1">The first matrix to compare.</param>
    /// <param name="mat2">The second matrix to compare.</param>
    /// <returns><c>true</c> if the matrices are equal; otherwise, <c>false</c>.</returns>
    public static bool operator ==(GMatrix mat1, GMatrix mat2)
    {
        if (mat1 == null || mat2 == null)
        {
            return false;
        }

        return mat1.NumRows == mat2.NumRows && mat1.NumCols == mat2.NumCols && mat1.Elements == mat2.Elements;
    }

    /// <summary>
    /// Determines whether two matrices are not equal.
    /// </summary>
    /// <param name="mat1">The first matrix to compare.</param>
    /// <param name="mat2">The second matrix to compare.</param>
    /// <returns><c>true</c> if the matrices are not equal; otherwise, <c>false</c>.</returns>
    public static bool operator !=(GMatrix mat1, GMatrix mat2)
    {
        if (mat1 == null || mat2 == null)
        {
            return false;
        }

        return mat1.NumRows == mat2.NumRows && mat1.NumCols == mat2.NumCols && mat1.Elements != mat2.Elements;
    }

    /// <summary>
    /// Compares two matrices using the class ordering convention.
    /// </summary>
    /// <param name="mat1">The first matrix to compare.</param>
    /// <param name="mat2">The second matrix to compare.</param>
    /// <returns><c>true</c> when the comparison succeeds; otherwise, <c>false</c>.</returns>
    public static bool operator <(GMatrix mat1, GMatrix mat2)
    {
        return mat1.NumRows == mat2.NumRows && mat1.NumCols == mat2.NumCols && mat1.Elements < mat2.Elements;
    }

    /// <summary>
    /// Compares two matrices using the class ordering convention.
    /// </summary>
    /// <param name="mat1">The first matrix to compare.</param>
    /// <param name="mat2">The second matrix to compare.</param>
    /// <returns><c>true</c> when the comparison succeeds; otherwise, <c>false</c>.</returns>
    public static bool operator <=(GMatrix mat1, GMatrix mat2)
    {
        return mat1.NumRows == mat2.NumRows && mat1.NumCols == mat2.NumCols && mat1.Elements <= mat2.Elements;
    }

    /// <summary>
    /// Compares two matrices using the class ordering convention.
    /// </summary>
    /// <param name="mat1">The first matrix to compare.</param>
    /// <param name="mat2">The second matrix to compare.</param>
    /// <returns><c>true</c> when the comparison succeeds; otherwise, <c>false</c>.</returns>
    public static bool operator >(GMatrix mat1, GMatrix mat2)
    {
        return mat1.NumRows == mat2.NumRows && mat1.NumCols == mat2.NumCols && mat1.Elements > mat2.Elements;
    }

    /// <summary>
    /// Compares two matrices using the class ordering convention.
    /// </summary>
    /// <param name="mat1">The first matrix to compare.</param>
    /// <param name="mat2">The second matrix to compare.</param>
    /// <returns><c>true</c> when the comparison succeeds; otherwise, <c>false</c>.</returns>
    public static bool operator >=(GMatrix mat1, GMatrix mat2)
    {
        return mat1.NumRows == mat2.NumRows && mat1.NumCols == mat2.NumCols && mat1.Elements >= mat2.Elements;
    }

    /// <summary>
    /// Sets all matrix elements to zero.
    /// </summary>
    public void MakeZero()
    {
        Elements.MakeZero();
    }

    /// <summary>
    /// Sets the matrix to a unit basis matrix for the specified row and column.
    /// </summary>
    /// <param name="r">The row index of the unit entry.</param>
    /// <param name="c">The column index of the unit entry.</param>
    /// <remarks>
    /// Component (r,c) is 1, all others zero.
    /// </remarks>
    public void MakeUnit(int r, int c)
    {
        if (0 <= r && r < NumRows && 0 <= c && c < NumCols)
        {
            MakeZero();
            this[r, c] = 1.0;
            return;
        }

        Debug.Assert(false, "Invalid index.");
    }

    /// <summary>
    /// Sets the matrix to an identity matrix, truncating to the smaller dimension when nonsquare.
    /// </summary>
    /// <remarks>
    /// Diagonal entries 1, others 0, even when non square.
    /// </remarks>
    public void MakeIdentity()
    {
        MakeZero();
        int numDiagonal = NumRows <= NumCols ? NumRows : NumCols;
        for (int i = 0; i < numDiagonal; ++i)
        {
            this[i, i] = 1.0;
        }
    }

    /// <summary>
    /// Creates a zero matrix with the specified dimensions.
    /// </summary>
    /// <param name="numRows">The number of rows.</param>
    /// <param name="numCols">The number of columns.</param>
    /// <returns>A zero matrix of the requested size.</returns>
    public static GMatrix Zero(int numRows, int numCols)
    {
        GMatrix M = new(numRows, numCols);
        M.MakeZero();
        return M;
    }

    /// <summary>
    /// Creates a unit basis matrix with the specified dimensions.
    /// </summary>
    /// <param name="numRows">The number of rows.</param>
    /// <param name="numCols">The number of columns.</param>
    /// <param name="r">The row index of the unit entry.</param>
    /// <param name="c">The column index of the unit entry.</param>
    /// <returns>A matrix whose specified entry is 1 and all others are 0.</returns>
    public static GMatrix Unit(int numRows, int numCols, int r, int c)
    {
        GMatrix M = new(numRows, numCols);
        M.MakeUnit(r, c);
        return M;
    }

    /// <summary>
    /// Creates an identity matrix with the specified dimensions.
    /// </summary>
    /// <param name="numRows">The number of rows.</param>
    /// <param name="numCols">The number of columns.</param>
    /// <returns>An identity matrix of the requested size.</returns>
    public static GMatrix Identity(int numRows, int numCols)
    {
        GMatrix M = new(numRows, numCols);
        M.MakeIdentity();
        return M;
    }

    /// <summary>
    /// Adds two matrices element-wise.
    /// </summary>
    /// <param name="m1">The first matrix.</param>
    /// <param name="m2">The second matrix.</param>
    /// <returns>The sum of the two matrices.</returns>
    public static GMatrix operator +(GMatrix m1, GMatrix m2)
    {
        if (m1.NumRows == m2.NumRows && m1.NumCols == m2.NumCols)
        {
            GMatrix result = new(m1.NumRows, m1.NumCols);
            for (int i = 0; i < result.NumElements; i++)
            {
                result[i] = m1.Elements[i] + m2.Elements[i];
            }

            return result;
        }

        Debug.Assert(false, "Mismatched sizes");
        return new GMatrix(0, 0);
    }

    /// <summary>
    /// Subtracts one matrix from another element-wise.
    /// </summary>
    /// <param name="m1">The first matrix.</param>
    /// <param name="m2">The second matrix.</param>
    /// <returns>The difference of the two matrices.</returns>
    public static GMatrix operator -(GMatrix m1, GMatrix m2)
    {
        if (m1.NumRows == m2.NumRows && m1.NumCols == m2.NumCols)
        {
            GMatrix result = new(m1.NumRows, m1.NumCols);
            for (int i = 0; i < result.NumElements; i++)
            {
                result[i] = m1.Elements[i] - m2.Elements[i];
            }

            return result;
        }

        Debug.Assert(false, "Mismatched sizes");
        return new GMatrix(0, 0);
    }

    /// <summary>
    /// Multiplies a matrix by a scalar.
    /// </summary>
    /// <param name="scalar">The scalar multiplier.</param>
    /// <param name="m">The matrix to scale.</param>
    /// <returns>A scaled copy of the matrix.</returns>
    public static GMatrix operator *(double scalar, GMatrix m)
    {
        GMatrix result = new(m.NumRows, m.NumCols);
        for (int i = 0; i < result.NumElements; i++)
        {
            result[i] = scalar * m.Elements[i];
        }

        return result;
    }

    /// <summary>
    /// Multiplies a matrix by a scalar.
    /// </summary>
    /// <param name="m">The matrix to scale.</param>
    /// <param name="scalar">The scalar multiplier.</param>
    /// <returns>A scaled copy of the matrix.</returns>
    public static GMatrix operator *(GMatrix m, double scalar)
    {
        return scalar * m;
    }

    /// <summary>
    /// Divides a matrix by a scalar.
    /// </summary>
    /// <param name="m">The matrix to divide.</param>
    /// <param name="scalar">The scalar divisor.</param>
    /// <returns>A scaled copy of the matrix.</returns>
    public static GMatrix operator /(GMatrix m, double scalar)
    {
        return m * (1 / scalar);
    }

    /// <summary>
    /// Computes the L1 norm of a matrix.
    /// </summary>
    /// <param name="m">The matrix whose norm is computed.</param>
    /// <returns>The L1 norm of the matrix.</returns>
    public static double L1Norm(GMatrix m)
    {
        double sum = 0.0;
        for (int i = 0; i < m.NumElements; i++)
        {
            sum += Math.Abs(m[i]);
        }

        return sum;
    }

    /// <summary>
    /// Computes the Euclidean norm of a matrix treated as a flattened vector.
    /// </summary>
    /// <param name="m">The matrix whose norm is computed.</param>
    /// <returns>The L2 norm of the matrix.</returns>
    public static double L2Norm(GMatrix m)
    {
        double sum = 0.0;
        for (int i = 0; i < m.NumElements; i++)
        {
            sum += m[i] * m[i];
        }

        return Math.Sqrt(sum);
    }

    /// <summary>
    /// Computes the infinity norm of a matrix treated as a flattened vector.
    /// </summary>
    /// <param name="m">The matrix whose norm is computed.</param>
    /// <returns>The maximum absolute element value.</returns>
    public static double LInfinityNorm(GMatrix m)
    {
        double maxAbsElement = 0.0;
        for (int i = 0; i < m.NumElements; i++)
        {
            double absElement = Math.Abs(m[i]);
            if (absElement > maxAbsElement)
            {
                maxAbsElement = absElement;
            }
        }

        return maxAbsElement;
    }

    /// <summary>
    /// Computes the inverse of a square matrix.
    /// </summary>
    /// <param name="m">The matrix to invert.</param>
    /// <param name="invertible">When this method returns, indicates whether the matrix is invertible.</param>
    /// <returns>The inverse matrix when inversion succeeds; otherwise, a zero-sized matrix.</returns>
    public static GMatrix Inverse(GMatrix m, out bool invertible)
    {
        invertible = false;
        if (m.NumRows == m.NumCols)
        {
            double[] invM = new double[m.NumRows * m.NumCols];
            invertible =
                GaussianElimination.Solve(m.NumRows, m.Elements.Vector, invM, out _, null, null, null, 0, null);
            return new GMatrix(m.NumRows, m.NumCols, invM);
        }

        Debug.Assert(false, "Matrix must be square.");
        return new GMatrix(0, 0);
    }

    /// <summary>
    /// Computes the determinant of a square matrix.
    /// </summary>
    /// <param name="m">The matrix whose determinant is computed.</param>
    /// <returns>The determinant of the matrix.</returns>
    public static double Determinant(GMatrix m)
    {
        if (m.NumRows == m.NumCols)
        {
            GaussianElimination.Solve(m.NumRows, m.Elements.Vector, null, out double determinant, null, null, null, 0,
                null);
            return determinant;
        }

        Debug.Assert(false, "Matrix must be square.");
        return double.NaN;
    }

    /// <summary>
    /// Computes the transpose of a matrix.
    /// </summary>
    /// <param name="m">The matrix to transpose.</param>
    /// <returns>The transpose of the matrix.</returns>
    public static GMatrix Transpose(GMatrix m)
    {
        GMatrix result = new(m.NumCols, m.NumRows);
        for (int r = 0; r < m.NumRows; ++r)
        {
            for (int c = 0; c < m.NumCols; ++c)
            {
                result[c, r] = m[r, c];
            }
        }

        return result;
    }

    /// <summary>
    /// Multiplies a matrix by a column vector.
    /// </summary>
    /// <param name="m">The matrix.</param>
    /// <param name="v">The vector.</param>
    /// <returns>The product <c>m * v</c>.</returns>
    public static GVector operator *(GMatrix m, GVector v)
    {
        if (v.Size == m.NumCols)
        {
            GVector result = new(m.NumRows);
            for (int r = 0; r < m.NumRows; ++r)
            {
                result[r] = 0;
                for (int c = 0; c < m.NumCols; ++c)
                {
                    result[r] += m[r, c] * v[c];
                }
            }

            return result;
        }

        Debug.Assert(false, "Mismatched sizes.");
        return new GVector(0);
    }

    /// <summary>
    /// Multiplies a row vector by a matrix.
    /// </summary>
    /// <param name="v">The vector.</param>
    /// <param name="m">The matrix.</param>
    /// <returns>The product <c>v^T * m</c> represented as a vector.</returns>
    public static GVector operator *(GVector v, GMatrix m)
    {
        if (v.Size == m.NumRows)
        {
            GVector result = new(m.NumCols);
            for (int c = 0; c < m.NumCols; ++c)
            {
                result[c] = 0.0;
                for (int r = 0; r < m.NumRows; ++r)
                {
                    result[c] += v[r] * m[r, c];
                }
            }

            return result;
        }

        Debug.Assert(false, "Mismatched sizes.");
        return new GVector(0);
    }

    /// <summary>
    /// Multiplies two matrices.
    /// </summary>
    /// <param name="a">The left matrix.</param>
    /// <param name="b">The right matrix.</param>
    /// <returns>The product <c>a * b</c>.</returns>
    public static GMatrix operator *(GMatrix a, GMatrix b)
    {
        return MultiplyAB(a, b);
    }

    /// <summary>
    /// Multiplies two matrices in the form <c>A * B</c>.
    /// </summary>
    /// <param name="a">The left matrix.</param>
    /// <param name="b">The right matrix.</param>
    /// <returns>The product matrix.</returns>
    public static GMatrix MultiplyAB(GMatrix a, GMatrix b)
    {
        if (a.NumCols == b.NumRows)
        {
            GMatrix result = new(a.NumRows, b.NumCols);
            int numCommon = a.NumCols;
            for (int r = 0; r < result.NumRows; ++r)
            {
                for (int c = 0; c < result.NumCols; ++c)
                {
                    result[r, c] = 0.0;
                    for (int i = 0; i < numCommon; ++i)
                    {
                        result[r, c] += a[r, i] * b[i, c];
                    }
                }
            }

            return result;
        }

        Debug.Assert(false, "Mismatched sizes.");
        return new GMatrix(0, 0);
    }

    /// <summary>
    /// Multiplies a matrix by the transpose of another matrix.
    /// </summary>
    /// <param name="a">The left matrix.</param>
    /// <param name="b">The right matrix before transposition.</param>
    /// <returns>The product <c>A * B^T</c>.</returns>
    public static GMatrix MultiplyABT(GMatrix a, GMatrix b)
    {
        if (a.NumCols == b.NumCols)
        {
            GMatrix result = new(a.NumRows, b.NumRows);
            int numCommon = a.NumCols;
            for (int r = 0; r < result.NumRows; ++r)
            {
                for (int c = 0; c < result.NumCols; ++c)
                {
                    result[r, c] = 0.0;
                    for (int i = 0; i < numCommon; ++i)
                    {
                        result[r, c] += a[r, i] * b[c, i];
                    }
                }
            }

            return result;
        }

        Debug.Assert(false, "Mismatched sizes.");
        return new GMatrix(0, 0);
    }

    /// <summary>
    /// Multiplies the transpose of one matrix by another matrix.
    /// </summary>
    /// <param name="a">The left matrix before transposition.</param>
    /// <param name="b">The right matrix.</param>
    /// <returns>The product <c>A^T * B</c>.</returns>
    public static GMatrix MultiplyATB(GMatrix a, GMatrix b)
    {
        if (a.NumRows == b.NumRows)
        {
            GMatrix result = new(a.NumCols, b.NumCols);
            int numCommon = a.NumRows;
            for (int r = 0; r < result.NumRows; ++r)
            {
                for (int c = 0; c < result.NumCols; ++c)
                {
                    result[r, c] = 0;
                    for (int i = 0; i < numCommon; ++i)
                    {
                        result[r, c] += a[i, r] * b[i, c];
                    }
                }
            }

            return result;
        }

        Debug.Assert(false, "Mismatched sizes.");
        return new GMatrix(0, 0);
    }

    /// <summary>
    /// Multiplies the transpose of one matrix by the transpose of another matrix.
    /// </summary>
    /// <param name="a">The left matrix before transposition.</param>
    /// <param name="b">The right matrix before transposition.</param>
    /// <returns>The product <c>A^T * B^T</c>.</returns>
    public static GMatrix MultiplyATBT(GMatrix a, GMatrix b)
    {
        if (a.NumRows == b.NumCols)
        {
            GMatrix result = new(a.NumCols, b.NumRows);
            int numCommon = a.NumRows;
            for (int r = 0; r < result.NumRows; ++r)
            {
                for (int c = 0; c < result.NumCols; ++c)
                {
                    result[r, c] = 0;
                    for (int i = 0; i < numCommon; ++i)
                    {
                        result[r, c] += a[i, r] * b[c, i];
                    }
                }
            }

            return result;
        }

        Debug.Assert(false, "Mismatched sizes.");
        return new GMatrix(0, 0);
    }

    /// <summary>
    /// Multiplies a matrix by a diagonal matrix stored as a vector.
    /// </summary>
    /// <param name="m">The matrix.</param>
    /// <param name="d">The diagonal entries of the right-side square diagonal matrix.</param>
    /// <returns>The product <c>M * D</c>.</returns>
    public static GMatrix MultiplyMD(GMatrix m, GVector d)
    {
        if (d.Size == m.NumCols)
        {
            GMatrix result = new(m.NumRows, m.NumCols);
            for (int r = 0; r < result.NumRows; ++r)
            {
                for (int c = 0; c < result.NumCols; ++c)
                {
                    result[r, c] = m[r, c] * d[c];
                }
            }

            return result;
        }

        Debug.Assert(false, "Mismatched sizes.");
        return new GMatrix(0, 0);
    }

    /// <summary>
    /// Multiplies a diagonal matrix stored as a vector by a matrix.
    /// </summary>
    /// <param name="d">The diagonal entries of the left-side square diagonal matrix.</param>
    /// <param name="m">The matrix.</param>
    /// <returns>The product <c>D * M</c>.</returns>
    public static GMatrix MultiplyDM(GVector d, GMatrix m)
    {
        if (d.Size == m.NumRows)
        {
            GMatrix result = new(m.NumRows, m.NumCols);
            for (int r = 0; r < result.NumRows; ++r)
            {
                for (int c = 0; c < result.NumCols; ++c)
                {
                    result[r, c] = d[r] * m[r, c];
                }
            }

            return result;
        }

        Debug.Assert(false, "Mismatched sizes.");
        return new GMatrix(0, 0);
    }

    /// <summary>
    /// Computes the outer product of two vectors.
    /// </summary>
    /// <param name="u">The left vector.</param>
    /// <param name="v">The right vector.</param>
    /// <returns>The outer-product matrix <c>u * v^T</c>.</returns>
    /// <remarks>
    /// U*V^T, U is N-by-1, V is M-by-1, result is N-by-M.
    /// </remarks>
    public static GMatrix OuterProduct(GVector u, GVector v)
    {
        GMatrix result = new(u.Size, v.Size);
        for (int r = 0; r < result.NumRows; ++r)
        {
            for (int c = 0; c < result.NumCols; ++c)
            {
                result[r, c] = u[r] * v[c];
            }
        }

        return result;
    }

    /// <summary>
    /// Sets a matrix to a diagonal matrix using the components of the specified vector, even when nonsquare.
    /// </summary>
    /// <param name="d">The vector that provides the diagonal entries.</param>
    /// <param name="m">The matrix to initialize.</param>
    public static void MakeDiagonal(GVector d, GMatrix m)
    {
        int numRows = m.NumRows;
        int numCols = m.NumCols;
        int numDiagonal = numRows <= numCols ? numRows : numCols;
        m.MakeZero();
        for (int i = 0; i < numDiagonal; ++i)
        {
            m[i, i] = d[i];
        }
    }

    /// <summary>
    /// Determines whether this matrix and another matrix are equal.
    /// </summary>
    /// <param name="other">The matrix to compare with this instance.</param>
    /// <returns><c>true</c> if the matrices are equal; otherwise, <c>false</c>.</returns>
    public bool Equals(GMatrix other)
    {
        if (other == null)
        {
            return false;
        }

        return this == other;
    }

    /// <summary>
    /// Determines whether this matrix and a specified object are equal.
    /// </summary>
    /// <param name="obj">The object to compare with this instance.</param>
    /// <returns><c>true</c> if the object is a <see cref="GMatrix"/> equal to this instance; otherwise, <c>false</c>.</returns>
    public override bool Equals(object obj)
    {
        if (obj == null)
        {
            return false;
        }

        return obj.GetType() == GetType() && Equals((GMatrix)obj);
    }

    /// <summary>
    /// Returns a hash code for this instance.
    /// </summary>
    /// <returns>A hash code for this instance.</returns>
    public override int GetHashCode()
    {
        return Elements.GetHashCode();
    }
}
