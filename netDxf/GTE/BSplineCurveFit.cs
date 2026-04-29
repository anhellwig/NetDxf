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
/// Fits a B-spline curve to sample data using a least-squares approximation.
/// </summary>
/// <remarks>
/// The algorithm implemented here is based on the document
/// https://www.geometrictools.com/Documentation/BSplineCurveLeastSquaresFit.pdf
/// </remarks>
public class BSplineCurveFit
{
    // Input sample information.

    // The fitted B-spline curve, open and with uniform knots.
 
    /// <summary>
    /// Initializes a new instance of the <see cref="BSplineCurveFit"/> class.
    /// </summary>
    /// <param name="sampleData">The sample points to approximate.</param>
    /// <param name="degree">The degree of the fitted B-spline curve.</param>
    /// <param name="numControls">The number of control points for the fitted curve.</param>
    /// <remarks>
    /// The preconditions for calling the constructor are
    /// 1 &lt;= degree &amp;&amp; degree &lt; numControls &lt;= numSamples - degree - 1.
    /// The samples points are contiguous blocks of 'dimension' double values
    /// stored in <paramref name="sampleData"/>.
    /// </remarks>
    public BSplineCurveFit(Vector3[] sampleData, int degree, int numControls)
    {
        NumSamples = sampleData.Length;
        SampleData = sampleData;
        Degree = degree;
        NumControls = numControls;
        ControlData = new Vector3[numControls];

        Debug.Assert(1 <= degree && degree < numControls, "Invalid degree.");
        Debug.Assert(sampleData != null, "Invalid sample data.");
        Debug.Assert(numControls <= NumSamples - degree - 1, "Invalid number of controls.");

        BasisFunctionInput input = new()
        {
            NumControls = numControls,
            Degree = degree,
            Uniform = true,
            Periodic = false,
            NumUniqueKnots = numControls - degree + 1
        };
        input.UniqueKnots = new UniqueKnot[input.NumUniqueKnots];
        input.UniqueKnots[0].T = 0.0;
        input.UniqueKnots[0].Multiplicity = degree + 1;

        int last = input.NumUniqueKnots - 1;
        double factor = 1.0 / last;
        for (int i = 1; i < last; ++i)
        {
            input.UniqueKnots[i].T = factor * i;
            input.UniqueKnots[i].Multiplicity = 1;
        }

        input.UniqueKnots[last].T = 1.0;
        input.UniqueKnots[last].Multiplicity = degree + 1;
        BasisFunction = new BasisFunction(input);

        // Fit the data points with a B-spline curve using a least-squares
        // error metric.  The problem is of the form A^T*A*Q = A^T*P,
        // where A^T*A is a banded matrix, P contains the sample data, and
        // Q is the unknown vector of control points.
        double tMultiplier = 1.0 / (NumSamples - 1.0);
        double t;
        int i0, i1, i2, imin, imax;

        // Construct the matrix A^T*A.
        int degp1 = Degree + 1;
        int numBands = NumControls > degp1 ? degp1 : Degree;
        BandedMatrix ATAMat = new(NumControls, numBands, numBands);
        for (i0 = 0; i0 < NumControls; i0++)
        {
            for (i1 = 0; i1 < i0; i1++)
            {
                ATAMat[i0, i1] = ATAMat[i1, i0];
            }

            int i1Max = i0 + Degree;
            if (i1Max >= NumControls)
            {
                i1Max = NumControls - 1;
            }

            for (i1 = i0; i1 <= i1Max; i1++)
            {
                double value = 0.0;
                for (i2 = 0; i2 < NumSamples; i2++)
                {
                    t = tMultiplier * i2;
                    BasisFunction.Evaluate(t, 0, out imin, out imax);
                    if (imin <= i0 && i0 <= imax && imin <= i1 && i1 <= imax)
                    {
                        double b0 = BasisFunction.GetValue(0, i0);
                        double b1 = BasisFunction.GetValue(0, i1);
                        value += b0 * b1;
                    }
                }

                ATAMat[i0, i1] = value;
            }
        }

        // Construct the matrix A^T.
        double[] ATMat = new double[NumControls * NumSamples];

        for (i0 = 0; i0 < NumControls; i0++)
        {
            for (i1 = 0; i1 < NumSamples; i1++)
            {
                t = tMultiplier * i1;
                BasisFunction.Evaluate(t, 0, out imin, out imax);
                if (imin <= i0 && i0 <= imax)
                {
                    ATMat[i0 * NumSamples + i1] = BasisFunction.GetValue(0, i0);
                }
            }
        }

        // Compute X0 = (A^T*A)^{-1}*A^T by solving the linear system
        // A^T*A*X = A^T.
        bool solved = ATAMat.SolveSystem(ref ATMat, NumSamples);
        Debug.Assert(solved, "Failed to solve linear system.");

        // The control points for the fitted curve are stored in the
        // vector Q = X0*P, where P is the vector of sample data.
        for (i0 = 0; i0 < NumControls; i0++)
        {
            Vector3 Q = ControlData[i0];
            for (i1 = 0; i1 < NumSamples; i1++)
            {
                Vector3 P = SampleData[i1];
                double xValue = ATMat[i0 * NumSamples + i1];
                Q += xValue * P;
            }

            ControlData[i0] = Q;
        }

        // TRANSLATION NOTE
        // In the original code the first and last controls are set to the same position of the sample data
        // but the purpose of fitting a curve that averages the points of the sample data I do not expect that
        // the first and last controls are exactly int the same positions as the first and last points of the sample data
        // A similar situation we have with the BSplineReduction class but vice versa.
        // The original code do not set the first and last points to be the same as the original control points,
        // but in this case I expect them to be the same.
        // END

        // Set the first and last output control points to match the first
        // and last input samples.  This supports the application of
        // fitting keyframe data with B-spline curves.  The user expects
        // that the curve passes through the first and last positions in
        // order to support matching two consecutive keyframe sequences.
        //this.controlData[0] = this.sampleData[0];
        //this.controlData[this.controlData.Length - 1] = this.sampleData[this.sampleData.Length - 1];
    }

    /// <summary>
    /// Gets the number of input sample points.
    /// </summary>
    public int NumSamples { get; }

    /// <summary>
    /// Gets the input sample points.
    /// </summary>
    public Vector3[] SampleData { get; }

    /// <summary>
    /// Gets the degree of the fitted B-spline curve.
    /// </summary>
    public int Degree { get; }

    /// <summary>
    /// Gets the number of control points in the fitted B-spline curve.
    /// </summary>
    public int NumControls { get; }

    /// <summary>
    /// Gets the control points of the fitted B-spline curve.
    /// </summary>
    public Vector3[] ControlData { get; }

    /// <summary>
    /// Gets the basis function associated with the fitted B-spline curve.
    /// </summary>
    public BasisFunction BasisFunction { get; }

    /// <summary>
    /// Evaluates the fitted B-spline curve or one of its derivatives at the specified parameter value.
    /// </summary>
    /// <param name="t">The curve parameter to evaluate.</param>
    /// <param name="order">The derivative order to evaluate.</param>
    /// <param name="value">Receives the evaluated value.</param>
    /// <remarks>
    /// Evaluation of the B-spline curve.  It is defined for 0 &lt;= t &lt;= 1.
    /// If a t-value is outside [0,1], an open spline clamps it to [0,1].
    /// </remarks>
    public void Evaluate(double t, int order, out Vector3 value)
    {
        BasisFunction.Evaluate(t, order, out int imin, out int imax);

        Vector3 source = ControlData[imin];
        double basisValue = BasisFunction.GetValue(order, imin);
        value = basisValue * source;

        for (int i = imin + 1; i <= imax; i++)
        {
            source = ControlData[i];
            basisValue = BasisFunction.GetValue(order, i);
            value += basisValue * source;
        }
    }

    /// <summary>
    /// Gets the fitted curve position at the specified parameter value.
    /// </summary>
    /// <param name="t">The curve parameter to evaluate.</param>
    /// <returns>The curve position at <paramref name="t"/>.</returns>
    public Vector3 GetPosition(double t)
    {
        Evaluate(t, 0, out Vector3 position);
        return position;
    }
}
