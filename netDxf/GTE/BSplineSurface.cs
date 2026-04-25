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
/// Represents a non-uniform B-spline surface.
/// </summary>
public class BSplineSurface
    : ParametricSurface
{
    private readonly BasisFunction[] basisFunctions;
    private readonly int[] numControls;
    private readonly Vector3[] controls;

    /// <summary>
    /// Initializes a new instance of the <see cref="BSplineSurface"/> class.
    /// </summary>
    /// <param name="input0">The basis-function input for the u-direction.</param>
    /// <param name="input1">The basis-function input for the v-direction.</param>
    /// <param name="controls">The control points to copy, or <c>null</c> to defer initialization.</param>
    /// <remarks>
    /// If the input controls is non-null, a copy is made of the controls.
    /// To defer setting the control points, pass <c>null</c>
    /// and later access the control points via GetControls() or
    /// SetControl() member functions. The input <paramref name="controls"/> must be stored
    /// in row-major order, control[i0 + numControls0*i1]. As a 2D array,
    /// this corresponds to control2D[i1][i0].
    /// </remarks>
    public BSplineSurface(BasisFunctionInput input0, BasisFunctionInput input1, Vector3[] controls)
        : base(0.0, 1.0, 0.0, 1.0, true)
    {
        basisFunctions = [new BasisFunction(input0), new BasisFunction(input1)];
        numControls = [input0.NumControls, input1.NumControls];

        // The mBasisFunction stores the domain but so does ParametricCurve.
        uMin = basisFunctions[0].MinDomain;
        uMax = basisFunctions[0].MaxDomain;
        vMin = basisFunctions[1].MinDomain;
        vMax = basisFunctions[1].MaxDomain;

        // The replication of control points for periodic splines is
        // avoided by wrapping the i-loop index in Evaluate.
        this.controls = new Vector3[numControls[0] * numControls[1]];
        if (controls != null)
        {
            controls.CopyTo(this.controls, 0);
        }

        isConstructed = true;
    }

    /// <summary>
    /// Gets the basis function for the specified parameter direction.
    /// </summary>
    /// <param name="dim">The parameter direction index: 0 for u, 1 for v. Must be in {0,1}.</param>
    /// <returns>The basis function for the requested direction.</returns>
    public BasisFunction BasisFunction(int dim)
    {
        return basisFunctions[dim];
    }

    /// <summary>
    /// Gets the number of control points in the specified parameter direction.
    /// </summary>
    /// <param name="dim">The parameter direction index: 0 for u, 1 for v.</param>
    /// <returns>The number of control points for the requested direction.</returns>
    public int NumControls(int dim)
    {
        return numControls[dim];
    }

    /// <summary>
    /// Gets the control points stored in row-major order.
    /// </summary>
    public Vector3[] Controls()
    {
        return controls;
    }

    /// <summary>
    /// Sets the control point at the specified surface grid index.
    /// </summary>
    /// <param name="i0">The u-direction control index.</param>
    /// <param name="i1">The v-direction control index.</param>
    /// <param name="control">The control point value.</param>
    public void SetControl(int i0, int i1, Vector3 control)
    {
        if (0 <= i0 && i0 < NumControls(0) && 0 <= i1 && i1 < NumControls(1))
        {
            controls[i0 + numControls[0] * i1] = control;
        }
    }

    /// <summary>
    /// Gets the control point at the specified surface grid index.
    /// </summary>
    /// <param name="i0">The u-direction control index.</param>
    /// <param name="i1">The v-direction control index.</param>
    /// <returns>The requested control point, or the first control point when the indices are invalid.</returns>
    public Vector3 GetControl(int i0, int i1)
    {
        if (0 <= i0 && i0 < NumControls(0) && 0 <= i1 && i1 < NumControls(1))
        {
            return controls[i0 + numControls[0] * i1];
        }

        return controls[0];
    }

    /// <summary>
    /// Evaluates the surface and its derivatives at the specified parameter values.
    /// </summary>
    /// <param name="u">The u-parameter at which to evaluate the surface. Must be in [0,1].</param>
    /// <param name="v">The v-parameter at which to evaluate the surface. Must be in [0,1].</param>
    /// <param name="order">The highest derivative order to compute, from 0 through 2.</param>
    /// <param name="jet">Receives the position and derivatives up to the requested order.</param>
    /// <remarks>
    /// Evaluation of the surface. The function supports derivative
    /// calculation through order 2; that is, order &lt;= 2 is required. If
    /// you want only the position, pass in order of 0. If you want the
    /// position and first-order derivatives, pass in order of 1, and so
    /// on. The values in <paramref name="jet"/> are ordered as: position X; first-order
    /// derivatives dX/du, dX/dv; second-order derivatives d2X/du2,
    /// d2X/dudv, d2X/dv2.
    /// </remarks>
    public override void Evaluate(double u, double v, int order, out Vector3[] jet)
    {
        int supOrder = SUP_ORDER;
        jet = new Vector3[supOrder];

        if (!isConstructed || order >= supOrder)
        {
            // Return a zero-valued jet for invalid state.
            return;
        }

        basisFunctions[0].Evaluate(u, order, out int iumin, out int iumax);
        basisFunctions[1].Evaluate(v, order, out int ivmin, out int ivmax);

        // Compute position.
        jet[0] = Compute(0, 0, iumin, iumax, ivmin, ivmax);
        if (order >= 1)
        {
            // Compute first-order derivatives.
            jet[1] = Compute(1, 0, iumin, iumax, ivmin, ivmax);
            jet[2] = Compute(0, 1, iumin, iumax, ivmin, ivmax);
            if (order >= 2)
            {
                // Compute second-order derivatives.
                jet[3] = Compute(2, 0, iumin, iumax, ivmin, ivmax);
                jet[4] = Compute(1, 1, iumin, iumax, ivmin, ivmax);
                jet[5] = Compute(0, 2, iumin, iumax, ivmin, ivmax);
            }
        }
    }

    // Support for Evaluate(...).
    private Vector3 Compute(int uOrder, int vOrder, int iumin, int iumax, int ivmin, int ivmax)
    {
        // The j*-indices introduce a tiny amount of overhead in order to
        // handle both aperiodic and periodic splines.  For aperiodic
        // splines, j* = i* always.

        int numControls0 = numControls[0];
        int numControls1 = numControls[1];
        Vector3 result = Vector3.Zero;
        for (int iv = ivmin; iv <= ivmax; iv++)
        {
            double tmpv = basisFunctions[1].GetValue(vOrder, iv);
            int jv = iv >= numControls1 ? iv - numControls1 : iv;
            for (int iu = iumin; iu <= iumax; iu++)
            {
                double tmpu = basisFunctions[0].GetValue(uOrder, iu);
                int ju = iu >= numControls0 ? iu - numControls0 : iu;
                result += tmpu * tmpv * controls[ju + numControls0 * jv];
            }
        }

        return result;
    }
}
