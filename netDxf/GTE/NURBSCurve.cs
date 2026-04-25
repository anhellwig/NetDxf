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
/// Represents a non-uniform rational B-spline curve.
/// </summary>
public class NURBSCurve :
    ParametricCurve
{
    /// <summary>
    /// Initializes a new instance of the <see cref="NURBSCurve"/> class.
    /// </summary>
    /// <param name="input">The basis function input that defines the knot vector and degree.</param>
    /// <param name="controls">The control points to copy, or <c>null</c> to defer initialization.</param>
    /// <param name="weights">The control weights to copy, or <c>null</c> to defer initialization.</param>
    /// <remarks>
    /// If the input controls is non-null, a copy is made of
    /// the controls. To defer setting the control points or weights, pass
    /// <c>null</c> and later access the control points or weights via
    /// GetControls(), GetWeights(), SetControl(), or SetWeight() member
    /// functions. The domain is t in [t[d],t[n]], where t[d] and t[n] are
    /// knots with d the degree and n the number of control points.
    /// </remarks>
    public NURBSCurve(BasisFunctionInput input, Vector3[] controls, double[] weights)
        : base(0.0, 1.0)
    {
        BasisFunction = new BasisFunction(input);

        // The mBasisFunction stores the domain but so does ParametricCurve.
        SetTimeInterval(BasisFunction.MinDomain, BasisFunction.MaxDomain);

        // The replication of control points for periodic splines is
        // avoided by wrapping the i-loop index in Evaluate.
        Controls = new Vector3[input.NumControls];
        if (controls != null)
        {
            controls.CopyTo(Controls, 0);
        }

        Weights = new double[input.NumControls];
        if (weights != null)
        {
            weights.CopyTo(Weights, 0);
        }

        isConstructed = true;
    }

    /// <summary>
    /// Gets the basis function used to evaluate the curve.
    /// </summary>
    public BasisFunction BasisFunction { get; }

    /// <summary>
    /// Gets the number of control points.
    /// </summary>
    public int NumControls => Controls.Length;

    /// <summary>
    /// Gets the control points.
    /// </summary>
    public Vector3[] Controls { get; }

    /// <summary>
    /// Gets the control weights.
    /// </summary>
    public double[] Weights { get; }

    /// <summary>
    /// Sets the control point at the specified index.
    /// </summary>
    /// <param name="i">The control point index.</param>
    /// <param name="control">The control point value.</param>
    public void SetControl(int i, Vector3 control)
    {
        if (0 <= i && i < NumControls)
        {
            Controls[i] = control;
        }
    }

    /// <summary>
    /// Gets the control point at the specified index.
    /// </summary>
    /// <param name="i">The control point index.</param>
    /// <returns>The control point at the specified index, or the first control point when the index is invalid.</returns>
    public Vector3 GetControl(int i)
    {
        if (0 <= i && i < NumControls)
        {
            return Controls[i];
        }

        // Invalid index, return something.
        return Controls[0];
    }

    /// <summary>
    /// Sets the weight at the specified index.
    /// </summary>
    /// <param name="i">The control weight index.</param>
    /// <param name="weight">The weight value.</param>
    public void SetWeight(int i, double weight)
    {
        if (0 <= i && i < NumControls)
        {
            Weights[i] = weight;
        }
    }

    /// <summary>
    /// Gets the weight at the specified index.
    /// </summary>
    /// <param name="i">The control weight index.</param>
    /// <returns>The weight at the specified index, or the first weight when the index is invalid.</returns>
    public double GetWeight(int i)
    {
        if (0 <= i && i < NumControls)
        {
            return Weights[i];
        }

        // Invalid index, return something.
        return Weights[0];
    }

    /// <inheritdoc/>
    public override void Evaluate(double t, int order, out Vector3[] jet)
    {
        const int supOrder = SUP_ORDER;
        jet = new Vector3[supOrder];

        if (!isConstructed || order >= supOrder)
        {
            // Return a zero-valued jet for invalid state.
            return;
        }

        BasisFunction.Evaluate(t, order, out int imin, out int imax);

        // Compute position.
        Compute(0, imin, imax, out Vector3 X, out double w);
        double invW = 1.0 / w;
        jet[0] = invW * X;

        if (order >= 1)
        {
            // Compute first derivative.
            Compute(1, imin, imax, out Vector3 xDer1, out double wDer1);
            jet[1] = invW * (xDer1 - wDer1 * jet[0]);

            if (order >= 2)
            {
                // Compute second derivative.
                Compute(2, imin, imax, out Vector3 xDer2, out double wDer2);
                jet[2] = invW * (xDer2 - 2.0 * wDer1 * jet[1] - wDer2 * jet[0]);

                if (order == 3)
                {
                    // Compute third derivative.
                    Compute(3, imin, imax, out Vector3 xDer3, out double wDer3);
                    jet[3] = invW * (xDer3 - 3.0 * wDer1 * jet[2] - 3.0 * wDer2 * jet[1] - wDer3 * jet[0]);
                }
            }
        }
    }

    /// <summary>
    /// Computes the weighted control-point sum and total weight for the specified derivative order.
    /// </summary>
    /// <param name="order">The derivative order to evaluate.</param>
    /// <param name="imin">The first basis-function index in the active support.</param>
    /// <param name="imax">The last basis-function index in the active support.</param>
    /// <param name="x">Receives the weighted control-point sum.</param>
    /// <param name="w">Receives the weighted basis-function sum.</param>
    /// <remarks>Support for <see cref="Evaluate(double, int, out Vector3[])"/>.</remarks>
    protected void Compute(int order, int imin, int imax, out Vector3 x, out double w)
    {
        // The j-index introduces a tiny amount of overhead in order to
        // handle both aperiodic and periodic splines.  For aperiodic
        // splines, j = i always.

        int numControls = NumControls;
        x = Vector3.Zero;
        w = 0.0;
        for (int i = imin; i <= imax; ++i)
        {
            int j = (i >= numControls ? i - numControls : i);
            double tmp = BasisFunction.GetValue(order, i) * Weights[j];
            x += tmp * Controls[j];
            w += tmp;
        }
    }
}
