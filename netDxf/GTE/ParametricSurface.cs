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
/// Represents a parameterized surface X(u,v) that can be evaluated over a two-dimensional domain.
/// </summary>
public abstract class ParametricSurface
{
    /// <summary>
    /// The minimum and maximum parameter values for the surface domain.
    /// </summary>
    protected double uMin, uMax, vMin, vMax;

    /// <summary>
    /// Indicates whether the surface domain is rectangular.
    /// </summary>
    protected bool isRectangular;

    /// <summary>
    /// Indicates whether construction completed successfully.
    /// </summary>
    protected bool isConstructed;

    /// <summary>
    /// Initializes a parameterized surface over the specified domain.
    /// </summary>
    /// <param name="umin">The minimum u-parameter value.</param>
    /// <param name="umax">The maximum u-parameter value.</param>
    /// <param name="vmin">The minimum v-parameter value.</param>
    /// <param name="vmax">The maximum v-parameter value.</param>
    /// <param name="isRectangular"><c>true</c> when the domain is rectangular; otherwise, triangular.</param>
    /// <remarks>
    /// The parametric domain is either rectangular or triangular.
    /// Valid (u,v) values for a rectangular domain satisfy
    ///   umin &lt;= u &lt;= umax,  vmin &lt;= v &lt;= vmax
    /// and valid (u,v) values for a triangular domain satisfy
    ///   umin &lt;= u &lt;= umax,  vmin &lt;= v &lt;= vmax,
    ///   (vmax-vmin)*(u-umin)+(umax-umin)*(v-vmax) &lt;= 0
    /// </remarks>
    protected ParametricSurface(double umin, double umax, double vmin, double vmax, bool isRectangular)
    {
        uMin = umin;
        uMax = umax;
        vMin = vmin;
        vMax = vmax;
        this.isRectangular = isRectangular;
        isConstructed = false;
    }

    /// <summary>
    /// Gets a value indicating whether construction completed successfully.
    /// </summary>
    public bool IsConstructed => isConstructed;

    /// <summary>
    /// Gets the minimum u-parameter value.
    /// </summary>
    public double UMin => uMin;

    /// <summary>
    /// Gets the maximum u-parameter value.
    /// </summary>
    public double UMax => uMax;

    /// <summary>
    /// Gets the minimum v-parameter value.
    /// </summary>
    public double VMin => vMin;

    /// <summary>
    /// Gets the maximum v-parameter value.
    /// </summary>
    public double VMax => vMax;

    /// <summary>
    /// Gets a value indicating whether the surface domain is rectangular.
    /// </summary>
    public bool IsIsRectangular => isRectangular;

    /// <summary>
    /// The number of jet entries needed to store the position and derivatives through second order.
    /// </summary>
    public const int SUP_ORDER = 6;

    /// <summary>
    /// Evaluates the surface and its derivatives at the specified parameter values.
    /// </summary>
    /// <param name="u">The u-parameter at which to evaluate the surface.</param>
    /// <param name="v">The v-parameter at which to evaluate the surface.</param>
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
    public abstract void Evaluate(double u, double v, int order, out Vector3[] jet);

    // Differential geometric quantities.
    /// <summary>
    /// Gets the surface position at the specified parameter values.
    /// </summary>
    /// <param name="u">The u-parameter at which to evaluate the position.</param>
    /// <param name="v">The v-parameter at which to evaluate the position.</param>
    /// <returns>The surface position at <paramref name="u"/> and <paramref name="v"/>.</returns>
    public Vector3 GetPosition(double u, double v)
    {
        Evaluate(u, v, 0, out Vector3[] jet);
        return jet[0];
    }

    /// <summary>
    /// Gets the unit-length tangent vector in the u-direction at the specified parameter values.
    /// </summary>
    /// <param name="u">The u-parameter at which to evaluate the tangent.</param>
    /// <param name="v">The v-parameter at which to evaluate the tangent.</param>
    /// <returns>The normalized u-direction tangent vector.</returns>
    public Vector3 GetUTangent(double u, double v)
    {
        Evaluate(u, v, 1, out Vector3[] jet);
        return Vector3.Normalize(jet[1]);
    }

    /// <summary>
    /// Gets the unit-length tangent vector in the v-direction at the specified parameter values.
    /// </summary>
    /// <param name="u">The u-parameter at which to evaluate the tangent.</param>
    /// <param name="v">The v-parameter at which to evaluate the tangent.</param>
    /// <returns>The normalized v-direction tangent vector.</returns>
    public Vector3 GetVTangent(double u, double v)
    {
        Evaluate(u, v, 1, out Vector3[] jet);
        return Vector3.Normalize(jet[2]);
    }
}
