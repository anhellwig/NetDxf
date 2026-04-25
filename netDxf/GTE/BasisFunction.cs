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
/// Represents a distinct knot value and its multiplicity in a knot vector.
/// </summary>
public struct UniqueKnot
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UniqueKnot"/> struct.
    /// </summary>
    /// <param name="t">The knot value.</param>
    /// <param name="multiplicity">The multiplicity of the knot.</param>
    public UniqueKnot(double t, int multiplicity)
    {
        T = t;
        Multiplicity = multiplicity;
    }

    /// <summary>
    /// Gets or sets the knot value.
    /// </summary>
    public double T { get; set; }

    /// <summary>
    /// Gets or sets the multiplicity of the knot.
    /// </summary>
    public int Multiplicity { get; set; }
}

/// <summary>
/// Stores the input parameters used to construct a <see cref="BasisFunction"/>.
/// </summary>
public struct BasisFunctionInput
{
    /// <summary>
    /// Initializes an open uniform curve with t in [0,1].
    /// </summary>
    /// <param name="inNumControls">The number of control points.</param>
    /// <param name="inDegree">The spline degree.</param>
    public BasisFunctionInput(int inNumControls, int inDegree)
    {
        NumControls = inNumControls;
        Degree = inDegree;
        Uniform = true;
        Periodic = false;
        NumUniqueKnots = NumControls - Degree + 1;
        UniqueKnots = new UniqueKnot[NumUniqueKnots];
        UniqueKnots[0] = new UniqueKnot(0, Degree + 1);
        for (int i = 1; i <= NumUniqueKnots - 2; i++)
        {
            UniqueKnots[i] = new UniqueKnot(i / (NumUniqueKnots - 1.0), 1);
        }

        UniqueKnots[UniqueKnots.Length - 1] = new UniqueKnot(1, Degree + 1);
    }

    /// <summary>
    /// Gets or sets the number of control points.
    /// </summary>
    public int NumControls { get; set; }

    /// <summary>
    /// Gets or sets the spline degree.
    /// </summary>
    public int Degree { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the knot sequence is uniform.
    /// </summary>
    public bool Uniform { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the spline is periodic.
    /// </summary>
    public bool Periodic { get; set; }

    /// <summary>
    /// Gets or sets the number of unique knots.
    /// </summary>
    public int NumUniqueKnots { get; set; }

    /// <summary>
    /// Gets or sets the array of unique knots and their multiplicities.
    /// </summary>
    public UniqueKnot[] UniqueKnots { get; set; }
}

/// <summary>
/// Represents a B-spline basis function and provides evaluation of its values and derivatives.
/// </summary>
/// <remarks>
/// Let n be the number of control points. Let d be the degree, where
/// 1 &lt;= d &lt;= n-1.  The number of knots is k = n + d + 1.  The knots
/// are t[i] for 0 &lt;= i &lt; k and must be non decreasing, t[i] &lt;= t[i+1],
/// but a knot value can be repeated.  Let s be the number of distinct
/// knots.  Let the distinct knots be u[j] for 0 &lt;= j &lt; s, so u[j] &lt;
/// u[j+1] for all j.  The set of u[j] is called a 'breakpoint
/// sequence'.  Let m[j] >= 1 be the multiplicity; that is, if t[i] is
/// the first occurrence of u[j], then t[i+r] = t[i] for 1 &lt;= r &lt; m[j].
/// The multiplicities have the constraints m[0] &lt;= d+1, m[s-1] &lt;= d+1,
/// and m[j] &lt;= d for 1 &lt;= j &lt;= s-2.  Also, k = sum_{j=0}^{s-1} m[j],
/// which says the multiplicities account for all k knots.
///
/// Given a knot vector (t[0],...,t[n+d]), the domain of the
/// corresponding B-spline curve is the interval [t[d],t[n]].
///
/// The corresponding B-spline or NURBS curve is characterized as
/// follows.  See "Geometric Modeling with Splines: An Introduction" by
/// Elaine Cohen, Richard F. Riesenfeld and Gershon Elber, AK Peters,
/// 2001, Natick MA.  The curve is 'open' when m[0] = m[s-1] = d+1;
/// otherwise, it is 'floating'.  An open curve is uniform when the
/// knots t[d] through t[n] are equally spaced; that is, t[i+1] - t[i]
/// are a common value for d &lt;= i &lt;= n-1.  By implication, s = n-d+1
/// and m[j] = 1 for 1 &lt;= j &lt;= s-2.  An open curve that does not
/// satisfy these conditions is said to be nonuniform.  A floating
/// curve is uniform when m[j] = 1 for 0 &lt;= j &lt;= s-1 and t[i+1] - t[i]
/// are a common value for 0 &lt;= i &lt;= k-2; otherwise, the floating curve
/// is nonuniform.
///
/// A special case of a floating curve is a periodic curve.  The intent
/// is that the curve is closed, so the first and last control points
/// should be the same, which ensures C^{0} continuity.  Higher-order
/// continuity is obtained by repeating more control points.  If the
/// control points are P[0] through P[n-1], append the points P[0]
/// through P[d-1] to ensure C^{d-1} continuity.  Additionally, the
/// knots must be chosen properly.  You may choose t[d] through t[n] as
/// you wish.  The other knots are defined by
///   t[i] - t[i-1] = t[n-d+i] - t[n-d+i-1]
///   t[n+i] - t[n+i-1] = t[d+i] - t[d+i-1]
/// for 1 &lt;= i &lt;= d.
/// </remarks>
public class BasisFunction
{
    private readonly struct Key
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Key"/> struct.
        /// </summary>
        /// <param name="knotValue">The unique knot value.</param>
        /// <param name="knotIndex">The knot index associated with the value.</param>
        public Key(double knotValue, int knotIndex)
        {
            KnotValue = knotValue;
            KnotIndex = knotIndex;
        }

        /// <summary>
        /// Gets the unique knot value.
        /// </summary>
        public double KnotValue { get; }

        /// <summary>
        /// Gets the knot index associated with the value.
        /// </summary>
        public int KnotIndex { get; }
    }

    // Constructor inputs and values derived from them.
    private double tLength;

    // Lookup information for the GetIndex() function.  The first element
    // of the pair is a unique knot value.  The second element is the
    // index in mKnots[] for the last occurrence of that knot value.
    private Key[] keys;

    // Storage for the basis functions and their first three derivatives;
    // mJet[i] is array[d+1][n+d].
    private double[][][] jet;

    /// <summary>
    /// Initializes a new instance of the <see cref="BasisFunction"/> class.
    /// </summary>
    /// <param name="input">The basis-function construction parameters.</param>
    /// <remarks>
    /// The determination that the curve is open or floating is based on the multiplicities.
    /// The <see cref="BasisFunctionInput.Uniform"/> input is used to avoid misclassifications
    /// due to floating-point rounding errors. Specifically, the breakpoints might be equally
    /// spaced (uniform) as real numbers, but the floating-point
    /// representations can have rounding errors that cause the knot
    /// differences not to be exactly the same constant. A periodic curve
    /// can have uniform or nonuniform knots. This object makes copies of
    /// the input arrays.
    /// </remarks>
    public BasisFunction(BasisFunctionInput input)
    {
        Create(input);
    }

    /// <summary>
    /// Initializes the basis function from the specified input data.
    /// </summary>
    /// <param name="input">The basis-function construction parameters.</param>
    /// <remarks>
    /// Support for explicit creation in classes that have array
    /// members involving BasisFunction. This is a call-once function.
    /// </remarks>
    public void Create(BasisFunctionInput input)
    {
        Debug.Assert(input.NumControls >= 2, "Invalid number of control points.");
        Debug.Assert(1 <= input.Degree && input.Degree < input.NumControls, "Invalid degree.");
        Debug.Assert(input.NumUniqueKnots >= 2, "Invalid number of unique knots.");

        NumControls = input.Periodic ? input.NumControls + input.Degree : input.NumControls;
        Degree = input.Degree;
        MinDomain = 0;
        MaxDomain = 0;
        tLength = 0;
        IsOpen = false;
        IsUniform = input.Uniform;
        IsPeriodic = input.Periodic;
        jet = new double[4][][];

        UniqueKnots = new UniqueKnot[input.UniqueKnots.Length];
        input.UniqueKnots.CopyTo(UniqueKnots, 0);

        double u = UniqueKnots[0].T;
        for (int i = 1; i < input.NumUniqueKnots - 1; i++)
        {
            double uNext = UniqueKnots[i].T;
            Debug.Assert(u < uNext, "Unique knots are not strictly increasing.");
            u = uNext;
        }

        int mult0 = UniqueKnots[0].Multiplicity;
        Debug.Assert(mult0 >= 1 && mult0 <= Degree + 1, "Invalid first multiplicity.");

        int mult1 = UniqueKnots[UniqueKnots.Length - 1].Multiplicity;
        Debug.Assert(mult1 >= 1 && mult1 <= Degree + 1, "Invalid last multiplicity.");

        for (int i = 1; i <= input.NumUniqueKnots - 2; i++)
        {
            int mult = UniqueKnots[i].Multiplicity;
            Debug.Assert(mult >= 1 && mult <= Degree + 1, "Invalid interior multiplicity.");
        }

        IsOpen = mult0 == mult1 && mult0 == Degree + 1;

        Knots = new double[NumControls + Degree + 1];
        keys = new Key[input.NumUniqueKnots];
        int sum = 0;
        for (int i = 0, j = 0; i < input.NumUniqueKnots; i++)
        {
            double tCommon = UniqueKnots[i].T;
            int mult = UniqueKnots[i].Multiplicity;
            for (int k = 0; k < mult; k++, j++)
            {
                Knots[j] = tCommon;
            }

            keys[i] = new Key(tCommon, sum - 1);
            sum += mult;
        }

        MinDomain = Knots[Degree];
        MaxDomain = Knots[NumControls];
        tLength = MaxDomain - MinDomain;

        int numRows = Degree + 1;
        int numCols = NumControls + Degree;
        for (int i = 0; i < 4; ++i)
        {
            jet[i] = new double[numRows][];
            for (int j = 0; j < numRows; j++)
            {
                jet[i][j] = new double[numCols];
            }
        }
    }

    /// <summary>
    /// Gets the number of control points.
    /// </summary>
    public int NumControls { get; private set; }

    /// <summary>
    /// Gets the spline degree.
    /// </summary>
    public int Degree { get; private set; }

    /// <summary>
    /// Gets the number of unique knots.
    /// </summary>
    public int NumUniqueKnots => UniqueKnots.Length;

    /// <summary>
    /// Gets the total number of knots in the expanded knot vector.
    /// </summary>
    public int NumKnots => Knots.Length;

    /// <summary>
    /// Gets the minimum parameter value in the spline domain.
    /// </summary>
    public double MinDomain { get; private set; }

    /// <summary>
    /// Gets the maximum parameter value in the spline domain.
    /// </summary>
    public double MaxDomain { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the spline is open.
    /// </summary>
    public bool IsOpen { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the knot sequence is uniform.
    /// </summary>
    public bool IsUniform { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the spline is periodic.
    /// </summary>
    public bool IsPeriodic { get; private set; }

    /// <summary>
    /// Gets the unique knot values and their multiplicities.
    /// </summary>
    public UniqueKnot[] UniqueKnots { get; private set; }

    /// <summary>
    /// Gets the expanded knot vector.
    /// </summary>
    public double[] Knots { get; private set; }

    /// <summary>
    /// Evaluates the basis function and its derivatives through order 3 at the specified parameter value.
    /// </summary>
    /// <param name="t">The parameter value at which to evaluate.</param>
    /// <param name="order">The highest derivative order to compute.</param>
    /// <param name="minIndex">Receives the first index of the nonzero basis-function support.</param>
    /// <param name="maxIndex">Receives the last index of the nonzero basis-function support.</param>
    /// <remarks>
    /// Evaluation of the basis function and its derivatives through 
    /// order 3. For the function value only, pass order 0. For the
    /// function and first derivative, pass order 1, and so on.
    /// </remarks>
    public void Evaluate(double t, int order, out int minIndex, out int maxIndex)
    {
        Debug.Assert(order <= 3, "Invalid order.");

        int i = GetIndex(ref t);
        jet[0][0][i] = 1.0;

        if (order >= 1)
        {
            jet[1][0][i] = 0.0;
            if (order >= 2)
            {
                jet[2][0][i] = 0.0;
                if (order >= 3)
                {
                    jet[3][0][i] = 0.0;
                }
            }
        }

        double n0 = t - Knots[i], n1 = Knots[i + 1] - t;
        double e0, e1, d0, d1, invD0, invD1;
        int j;
        for (j = 1; j <= Degree; j++)
        {
            d0 = Knots[i + j] - Knots[i];
            d1 = Knots[i + 1] - Knots[i - j + 1];
            invD0 = d0 > 0.0 ? 1.0 / d0 : 0.0;
            invD1 = d1 > 0.0 ? 1.0 / d1 : 0.0;

            e0 = n0 * jet[0][j - 1][i];
            jet[0][j][i] = e0 * invD0;
            e1 = n1 * jet[0][j - 1][i - j + 1];
            jet[0][j][i - j] = e1 * invD1;

            if (order >= 1)
            {
                e0 = n0 * jet[1][j - 1][i] + jet[0][j - 1][i];
                jet[1][j][i] = e0 * invD0;
                e1 = n1 * jet[1][j - 1][i - j + 1] - jet[0][j - 1][i - j + 1];
                jet[1][j][i - j] = e1 * invD1;

                if (order >= 2)
                {
                    e0 = n0 * jet[2][j - 1][i] + 2 * jet[1][j - 1][i];
                    jet[2][j][i] = e0 * invD0;
                    e1 = n1 * jet[2][j - 1][i - j + 1] - 2 * jet[1][j - 1][i - j + 1];
                    jet[2][j][i - j] = e1 * invD1;

                    if (order >= 3)
                    {
                        e0 = n0 * jet[3][j - 1][i] + 3 * jet[2][j - 1][i];
                        jet[3][j][i] = e0 * invD0;
                        e1 = n1 * jet[3][j - 1][i - j + 1] - 3 * jet[2][j - 1][i - j + 1];
                        jet[3][j][i - j] = e1 * invD1;
                    }
                }
            }
        }

        for (j = 2; j <= Degree; j++)
        {
            for (int k = i - j + 1; k < i; k++)
            {
                n0 = t - Knots[k];
                n1 = Knots[k + j + 1] - t;
                d0 = Knots[k + j] - Knots[k];
                d1 = Knots[k + j + 1] - Knots[k + 1];
                invD0 = d0 > 0 ? 1 / d0 : 0;
                invD1 = d1 > 0 ? 1 / d1 : 0;

                e0 = n0 * jet[0][j - 1][k];
                e1 = n1 * jet[0][j - 1][k + 1];
                jet[0][j][k] = e0 * invD0 + e1 * invD1;

                if (order >= 1)
                {
                    e0 = n0 * jet[1][j - 1][k] + jet[0][j - 1][k];
                    e1 = n1 * jet[1][j - 1][k + 1] - jet[0][j - 1][k + 1];
                    jet[1][j][k] = e0 * invD0 + e1 * invD1;

                    if (order >= 2)
                    {
                        e0 = n0 * jet[2][j - 1][k] + 2 * jet[1][j - 1][k];
                        e1 = n1 * jet[2][j - 1][k + 1] - 2 * jet[1][j - 1][k + 1];
                        jet[2][j][k] = e0 * invD0 + e1 * invD1;

                        if (order >= 3)
                        {
                            e0 = n0 * jet[3][j - 1][k] + 3 * jet[2][j - 1][k];
                            e1 = n1 * jet[3][j - 1][k + 1] - 3 * jet[2][j - 1][k + 1];
                            jet[3][j][k] = e0 * invD0 + e1 * invD1;
                        }
                    }
                }
            }
        }

        minIndex = i - Degree;
        maxIndex = i;
    }

    /// <summary>
    /// Gets a basis-function value or derivative computed by the most recent call to <see cref="Evaluate"/>.
    /// </summary>
    /// <param name="order">The derivative order, from 0 through 3.</param>
    /// <param name="i">The basis-function index.</param>
    /// <returns>The evaluated value for the specified order and index.</returns>
    /// <remarks>
    /// Access the results of the call to <see cref="Evaluate"/>. The index <paramref name="i"/> must
    /// satisfy minIndex &lt;= i &lt;= maxIndex. If it is not, the function
    /// returns zero. The separation of evaluation and access is based on
    /// local control of the basis function; that is, only the accessible
    /// values are (potentially) not zero.
    /// </remarks>
    public double GetValue(int order, int i)
    {
        if (order < 4)
        {
            if (0 <= i && i < NumControls + Degree)
            {
                return jet[order][Degree][i];
            }

            throw new ArgumentException("Invalid index.", nameof(i));
        }

        throw new ArgumentException("Invalid order.", nameof(order));
    }

    // Determine the index i for which knot[i] <= t < knot[i+1].  The
    // t-value is modified (wrapped for periodic splines, clamped for
    // non periodic splines).
    private int GetIndex(ref double t)
    {
        // Find the index i for which knot[i] <= t < knot[i+1].
        if (IsPeriodic)
        {
            // Wrap to [tmin,tmax].
            double r = (t - MinDomain) % tLength;
            if (r < 0.0)
            {
                r += tLength;
            }

            t = MinDomain + r;
        }

        // Clamp to [tmin,tmax]. For the periodic case, this handles
        // small numerical rounding errors near the domain endpoints.
        if (t <= MinDomain)
        {
            t = MinDomain;
            return Degree;
        }

        if (t >= MaxDomain)
        {
            t = MaxDomain;
            return NumControls - 1;
        }

        // At this point, tmin < t < tmax.
        foreach (Key key in keys)
        {
            if (t < key.KnotValue)
            {
                return key.KnotIndex;
            }
        }

        // We should not reach this code.
        throw new Exception("Unexpected condition.");
    }
}
