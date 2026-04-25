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

namespace netDxf.GTE;

/// <summary>
/// Represents a 2D array that conforms to row-major order or column-major order, whichever the user selects via the <see cref="GTE.UseRowMajor"/> property.
/// </summary>
public class LexicoArray2
{
    private readonly double[] matrix;

    /// <summary>
    /// Initializes a new instance of the <see cref="LexicoArray2"/> class with the specified dimensions and backing storage.
    /// </summary>
    /// <param name="numRows">The number of rows.</param>
    /// <param name="numCols">The number of columns.</param>
    /// <param name="matrix">The backing array that stores the matrix elements.</param>
    public LexicoArray2(int numRows, int numCols, double[] matrix)
    {
        NumRows = numRows;
        NumCols = numCols;
        this.matrix = matrix;
    }

    /// <summary>
    /// Gets the number of rows in the array.
    /// </summary>
    public int NumRows { get; }

    /// <summary>
    /// Gets the number of columns in the array.
    /// </summary>
    public int NumCols { get; }

    /// <summary>
    /// Gets or sets the element at the specified row and column.
    /// </summary>
    /// <param name="r">The zero-based row index.</param>
    /// <param name="c">The zero-based column index.</param>
    /// <returns>The element at the specified indices.</returns>
    public double this[int r, int c]
    {
        get => GTE.UseRowMajor ? matrix[c + NumCols * r] : matrix[r + NumRows * c];
        set
        {
            if (GTE.UseRowMajor)
            {
                matrix[c + NumCols * r] = value;
            }
            else
            {
                matrix[r + NumRows * c] = value;
            }
        }
    }

    /// <summary>
    /// Copies the contents of the backing array to the specified destination array.
    /// </summary>
    /// <param name="array">The destination array.</param>
    /// <param name="index">The zero-based index in the destination array at which copying begins.</param>
    public void CopyTo(double[] array, int index)
    {
        matrix.CopyTo(array, 0);
    }
}
