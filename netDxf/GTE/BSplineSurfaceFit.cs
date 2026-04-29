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

using System.Diagnostics;

namespace netDxf.GTE;

/// <summary>
/// Fits a B-spline surface to sample data using a least-squares approximation.
/// </summary>
/// <remarks>
/// The algorithm implemented here is based on the document
/// https://www.geometrictools.com/Documentation/BSplineSurfaceLeastSquaresFit.pdf
/// </remarks>
public class BSplineSurfaceFit
{
    // Input sample information.
    private readonly int[] numSamples;

    // The fitted B-spline surface, open and with uniform knots.
    private readonly int[] degree;
    private readonly int[] numControls;
    private readonly BasisFunction[] basisFunctions;

    /// <summary>
    /// Initializes a new instance of the <see cref="BSplineSurfaceFit"/> class.
    /// </summary>
    /// <param name="degree0">The spline degree in the first parameter direction.</param>
    /// <param name="numControls0">The number of control points in the first parameter direction.</param>
    /// <param name="numSamples0">The number of samples in the first parameter direction.</param>
    /// <param name="degree1">The spline degree in the second parameter direction.</param>
    /// <param name="numControls1">The number of control points in the second parameter direction.</param>
    /// <param name="numSamples1">The number of samples in the second parameter direction.</param>
    /// <param name="sampleData">The sample points to approximate, stored in row-major order.</param>
    /// <remarks>
    /// The preconditions for calling the constructor are
    ///   1 &lt;= degree0 &amp;&amp; degree0 + 1 &lt; numControls0 &lt;= numSamples0
    ///   1 &lt;= degree1 &amp;&amp; degree1 + 1 &lt; numControls1 &lt;= numSamples1
    /// The sample data must be in row-major order. The control data is
    /// also stored in row-major order.
    /// </remarks>
    public BSplineSurfaceFit(int degree0, int numControls0, int numSamples0, int degree1, int numControls1,
        int numSamples1, Vector3[] sampleData)
    {
        Debug.Assert(1 <= degree0 && degree0 + 1 < numControls0, "Invalid degree.");
        Debug.Assert(numControls0 <= numSamples0, "Invalid number of controls.");
        Debug.Assert(1 <= degree1 && degree1 + 1 < numControls1, "Invalid degree.");
        Debug.Assert(numControls1 <= numSamples1, "Invalid number of controls.");
        Debug.Assert(sampleData != null, "Invalid sample data.");

        SampleData = sampleData;
        ControlData = new Vector3[numControls0 * numControls1];
        degree = [degree0, degree1];
        numSamples = [numSamples0, numSamples1];
        numControls = [numControls0, numControls1];
        basisFunctions = new BasisFunction[2];

        BasisFunctionInput input = new();
        double[] tMultiplier = new double[2];
        int dim;
        for (dim = 0; dim < 2; dim++)
        {
            input.NumControls = numControls[dim];
            input.Degree = degree[dim];
            input.Uniform = true;
            input.Periodic = false;
            input.NumUniqueKnots = numControls[dim] - degree[dim] + 1;
            input.UniqueKnots = new UniqueKnot[input.NumUniqueKnots];
            input.UniqueKnots[0].T = 0.0;
            input.UniqueKnots[0].Multiplicity = degree[dim] + 1;
            int last = input.NumUniqueKnots - 1;
            double factor = 1.0 / last;
            for (int i = 1; i < last; i++)
            {
                input.UniqueKnots[i].T = factor * i;
                input.UniqueKnots[i].Multiplicity = 1;
            }

            input.UniqueKnots[last].T = 1.0;
            input.UniqueKnots[last].Multiplicity = degree[dim] + 1;
            tMultiplier[dim] = 1.0 / (numSamples[dim] - 1.0);

            basisFunctions[dim] = new BasisFunction(input);
        }

        // Fit the data points with a B-spline surface using a
        // least-squares error metric.  The problem is of the form
        // A0^T*A0*Q*A1^T*A1 = A0^T*P*A1, where A0^T*A0 and A1^T*A1 are
        // banded matrices, P contains the sample data, and Q is the
        // unknown matrix of control points.
        double t;
        int i0, i1, i2, imin, imax;

        // Construct the matrices A0^T*A0 and A1^T*A1.
        BandedMatrix[] ATAMat =
        [
            new(numControls[0], degree[0] + 1, degree[0] + 1),
            new(numControls[1], degree[1] + 1, degree[1] + 1)
        ];

        for (dim = 0; dim < 2; dim++)
        {
            for (i0 = 0; i0 < numControls[dim]; i0++)
            {
                for (i1 = 0; i1 < i0; i1++)
                {
                    ATAMat[dim][i0, i1] = ATAMat[dim][i1, i0];
                }

                int i1Max = i0 + degree[dim];
                if (i1Max >= numControls[dim])
                {
                    i1Max = numControls[dim] - 1;
                }

                for (i1 = i0; i1 <= i1Max; i1++)
                {
                    double value = 0;
                    for (i2 = 0; i2 < numSamples[dim]; i2++)
                    {
                        t = tMultiplier[dim] * i2;
                        basisFunctions[dim].Evaluate(t, 0, out imin, out imax);
                        if (imin <= i0 && i0 <= imax && imin <= i1 && i1 <= imax)
                        {
                            double b0 = basisFunctions[dim].GetValue(0, i0);
                            double b1 = basisFunctions[dim].GetValue(0, i1);
                            value += b0 * b1;
                        }
                    }

                    ATAMat[dim][i0, i1] = value;
                }
            }
        }

        // Construct the matrices A0^T and A1^T.  A[d]^T has
        // mNumControls[d] rows and mNumSamples[d] columns.
        double[][] ATMat = new double[2][];
        for (dim = 0; dim < 2; dim++)
        {
            ATMat[dim] = new double[numControls[dim] * numSamples[dim]];
            for (i0 = 0; i0 < numControls[dim]; i0++)
            {
                for (i1 = 0; i1 < numSamples[dim]; i1++)
                {
                    t = tMultiplier[dim] * i1;
                    basisFunctions[dim].Evaluate(t, 0, out imin, out imax);
                    if (imin <= i0 && i0 <= imax)
                    {
                        ATMat[dim][i0 * numSamples[dim] + i1] = basisFunctions[dim].GetValue(0, i0);
                    }
                }
            }
        }

        // Compute X0 = (A0^T*A0)^{-1}*A0^T and X1 = (A1^T*A1)^{-1}*A1^T
        // by solving the linear systems A0^T*A0*X0 = A0^T and
        // A1^T*A1*X1 = A1^T.
        for (dim = 0; dim < 2; dim++)
        {
            bool solved = ATAMat[dim].SolveSystem(ref ATMat[dim], numSamples[dim]);
            Debug.Assert(solved, "Failed to solve linear system in BSplineSurfaceFit constructor.");
        }

        // The control points for the fitted surface are stored in the matrix
        // Q = X0*P*X1^T, where P is the matrix of sample data.
        for (i1 = 0; i1 < numControls[1]; i1++)
        {
            for (i0 = 0; i0 < numControls[0]; i0++)
            {
                Vector3 sum = Vector3.Zero;
                for (int j1 = 0; j1 < numSamples[1]; j1++)
                {
                    double x1Value = ATMat[1][i1 * numSamples[1] + j1];
                    for (int j0 = 0; j0 < numSamples[0]; j0++)
                    {
                        double x0Value = ATMat[0][i0 * numSamples[0] + j0];
                        Vector3 sample = SampleData[j0 + numSamples[0] * j1];
                        sum += x0Value * x1Value * sample;
                    }
                }

                ControlData[i0 + numControls[0] * i1] = sum;
            }
        }
    }

    /// <summary>
    /// Gets the number of samples in the specified parameter direction.
    /// </summary>
    /// <param name="dimension">The parameter direction index: 0 or 1.</param>
    /// <returns>The number of samples for the requested direction.</returns>
    public int NumSamples(int dimension)
    {
        return numSamples[dimension];
    }

    /// <summary>
    /// Gets the input sample points stored in row-major order.
    /// </summary>
    public Vector3[] SampleData { get; }

    /// <summary>
    /// Gets the spline degree in the specified parameter direction.
    /// </summary>
    /// <param name="dimension">The parameter direction index: 0 or 1.</param>
    /// <returns>The degree for the requested direction.</returns>
    public int Degree(int dimension)
    {
        return degree[dimension];
    }

    /// <summary>
    /// Gets the number of control points in the specified parameter direction.
    /// </summary>
    /// <param name="dimension">The parameter direction index: 0 or 1.</param>
    /// <returns>The number of control points for the requested direction.</returns>
    public int NumControls(int dimension)
    {
        return numControls[dimension];
    }

    /// <summary>
    /// Gets the control points of the fitted B-spline surface, stored in row-major order.
    /// </summary>
    public Vector3[] ControlData { get; }

    /// <summary>
    /// Gets the basis function associated with the specified parameter direction.
    /// </summary>
    /// <param name="dimension">The parameter direction index: 0 or 1.</param>
    /// <returns>The basis function for the requested direction.</returns>
    public BasisFunction BasisFunction(int dimension)
    {
        return basisFunctions[dimension];
    }

    /// <summary>
    /// Gets the fitted surface position at the specified parameter values.
    /// </summary>
    /// <param name="u">The first surface parameter.</param>
    /// <param name="v">The second surface parameter.</param>
    /// <returns>The surface position at <paramref name="u"/> and <paramref name="v"/>.</returns>
    /// <remarks>
    /// Evaluation of the B-spline surface. It is defined for
    /// 0 &lt;= u &lt;= 1 and 0 &lt;= v &lt;= 1. If a parameter value is outside
    /// [0,1], it is clamped to [0,1].
    /// </remarks>
    public Vector3 GetPosition(double u, double v)
    {
        basisFunctions[0].Evaluate(u, 0, out int iumin, out int iumax);
        basisFunctions[1].Evaluate(v, 0, out int ivmin, out int ivmax);

        Vector3 position = Vector3.Zero;
        for (int iv = ivmin; iv <= ivmax; iv++)
        {
            double value1 = basisFunctions[1].GetValue(0, iv);
            for (int iu = iumin; iu <= iumax; iu++)
            {
                double value0 = basisFunctions[0].GetValue(0, iu);
                Vector3 control = ControlData[iu + numControls[0] * iv];
                position += value0 * value1 * control;
            }
        }

        return position;
    }
}
