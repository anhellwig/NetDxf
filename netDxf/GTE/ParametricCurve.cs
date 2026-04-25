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

namespace netDxf.GTE;

/// <summary>
/// Represents a parameterized curve that can be evaluated over a time interval.
/// </summary>
/// <remarks>
/// Abstract base class for a parameterized curve X(t), where t is the
/// parameter in [tmin,tmax] and X is an N-tuple position.  The first
/// constructor is for single-segment curves. The second constructor is
/// for multiple-segment curves. The times must be strictly increasing.
/// </remarks>
public abstract class ParametricCurve
{
    /// <summary>
    /// The default Romberg integration order.
    /// </summary>
    protected const int DEFAULT_ROMBERG_ORDER = 8;
    /// <summary>
    /// The default maximum number of bisection iterations.
    /// </summary>
    protected const int DEFAULT_MAX_BISECTIONS = 1024;
    /// <summary>
    /// The maximum supported derivative order plus one.
    /// </summary>
    protected const int SUP_ORDER = 4;

    /// <summary>
    /// The segment boundary times for the curve domain.
    /// </summary>
    protected readonly double[] times;
    /// <summary>
    /// The cached lengths of the curve segments.
    /// </summary>
    protected readonly double[] segmentLength;
    /// <summary>
    /// The cached accumulated lengths of the curve segments.
    /// </summary>
    protected readonly double[] acumulatedLength;
    /// <summary>
    /// The Romberg integration order used for length calculations.
    /// </summary>
    protected int rombergOrder;
    /// <summary>
    /// The maximum number of bisection iterations used for inverse length queries.
    /// </summary>
    protected int maxBisections;
    /// <summary>
    /// Indicates whether construction completed successfully.
    /// </summary>
    protected bool isConstructed;

    /// <summary>
    /// Initializes a single-segment curve over the specified time interval.
    /// </summary>
    /// <param name="tmin">The minimum time value.</param>
    /// <param name="tmax">The maximum time value.</param>
    protected ParametricCurve(double tmin, double tmax) :
        this(1, [tmin, tmax])
    {
    }

    /// <summary>
    /// Initializes a multi-segment curve using the specified segment boundary times.
    /// </summary>
    /// <param name="numSegments">The number of curve segments.</param>
    /// <param name="times">The strictly increasing segment boundary times.</param>
    protected ParametricCurve(int numSegments, double[] times)
    {
        this.times = new double[numSegments + 1];
        times.CopyTo(this.times, 0);
        segmentLength = new double[numSegments];
        acumulatedLength = new double[numSegments];
        rombergOrder = DEFAULT_ROMBERG_ORDER;
        maxBisections = DEFAULT_MAX_BISECTIONS;
        isConstructed = false;
    }

    /// <summary>
    /// Gets a value indicating whether construction completed successfully.
    /// </summary>
    public bool IsConstructed => isConstructed;

    // Member access.
    /// <summary>
    /// Gets the minimum time value in the curve domain.
    /// </summary>
    public double TMin => times[0];

    /// <summary>
    /// Gets the maximum time value in the curve domain.
    /// </summary>
    public double TMax => times[times.Length - 1];

    /// <summary>
    /// Gets the number of curve segments.
    /// </summary>
    public int NumSegments => segmentLength.Length;

    /// <summary>
    /// Gets the segment boundary times.
    /// </summary>
    public double[] Times => times;

    // The default value is 8.
    /// <summary>
    /// Gets or sets the Romberg integration order used for length calculations.
    /// </summary>
    public int RombergOrder
    {
        get => rombergOrder;
        set => rombergOrder = Math.Max(value, 1);
    }

    // The default value is 1024.
    /// <summary>
    /// Gets or sets the maximum number of bisection iterations used for inverse length queries.
    /// </summary>
    public int MaxBisections
    {
        get => maxBisections;
        set => maxBisections = Math.Max(value, 1);
    }

    /// <summary>
    /// Sets the time interval for a single-segment curve.
    /// </summary>
    /// <param name="tmin">The minimum time value.</param>
    /// <param name="tmax">The maximum time value.</param>
    /// <remarks>
    /// This method applies only when the <see cref="ParametricCurve(double, double)"/> constructor is used (two
    /// times rather than a sequence of three or more times).
    /// </remarks>
    public void SetTimeInterval(double tmin, double tmax)
    {
        if (times.Length == 2)
        {
            times[0] = tmin;
            times[1] = tmax;
        }
    }

    /// <summary>
    /// Evaluates the curve and its derivatives at the specified parameter value.
    /// </summary>
    /// <param name="t">The parameter at which to evaluate the curve.</param>
    /// <param name="order">The highest derivative order to compute, from 0 through 3.</param>
    /// <param name="jet">Receives the position and derivatives up to the requested order.</param>
    /// <remarks>
    /// Evaluation of the curve. The function supports derivative
    /// calculation through order 3; that is, order &lt;= 3 is required. If
    /// you want only the position, pass in order of 0. If you want the
    /// position and first derivative, pass in order of 1, and so on.
    /// The values are ordered as: position, first derivative, second derivative, third derivative.
    /// </remarks>
    public abstract void Evaluate(double t, int order, out Vector3[] jet);

    /// <summary>
    /// Gets the position on the curve at the specified parameter value.
    /// </summary>
    /// <param name="t">The parameter at which to evaluate the position.</param>
    /// <returns>The curve position at <paramref name="t"/>.</returns>
    public Vector3 GetPosition(double t)
    {
        Evaluate(t, 0, out Vector3[] position);
        return position[0];
    }

    /// <summary>
    /// Gets the unit-length tangent vector on the curve at the specified parameter value.
    /// </summary>
    /// <param name="t">The parameter at which to evaluate the tangent.</param>
    /// <returns>The normalized tangent vector at <paramref name="t"/>.</returns>
    public Vector3 GetTangent(double t)
    {
        // (position, tangent)
        Evaluate(t, 1, out Vector3[] jet);
        return Vector3.Normalize(jet[1]);
    }

    /// <summary>
    /// Gets the speed of the curve at the specified parameter value.
    /// </summary>
    /// <param name="t">The parameter at which to evaluate the speed.</param>
    /// <returns>The magnitude of the first derivative at <paramref name="t"/>.</returns>
    public double GetSpeed(double t)
    {
        // (position, tangent)
        Evaluate(t, 1, out Vector3[] jet);
        return jet[1].Modulus();
    }

    /// <summary>
    /// Computes the arc length of the curve between two parameter values.
    /// </summary>
    /// <param name="t0">The starting parameter value.</param>
    /// <param name="t1">The ending parameter value.</param>
    /// <returns>The arc length between <paramref name="t0"/> and <paramref name="t1"/>.</returns>
    public double GetLength(double t0, double t1)
    {
        double LowerBound(double[] array, int first, int last, double val)
        {
            for (int i = first; i < last; i++)
            {
                if (array[i] >= val)
                {
                    return array[i];
                }
            }

            return double.NaN;
        }

        double speed(double t)
        {
            return GetSpeed(t);
        }

        if (Math.Abs(segmentLength[0]) < double.Epsilon)
        {
            // Lazy initialization of lengths of segments.
            int numSegments = segmentLength.Length;
            double accumulated = 0;
            for (int i = 0, ip1 = 1; i < numSegments; ++i, ++ip1)
            {
                segmentLength[i] = Integration.Romberg(rombergOrder, times[i], times[ip1], speed);
                accumulated += segmentLength[i];
                acumulatedLength[i] = accumulated;
            }
        }

        t0 = Math.Max(t0, TMin);
        t1 = Math.Min(t1, TMax);

        double iter0 = LowerBound(times, 0, times.Length, t0);
        int index0 = (int)(iter0 - times[0]);
        double iter1 = LowerBound(times, 0, times.Length, t1);
        int index1 = (int)(iter1 - times[0]);

        double length;
        if (index0 < index1)
        {
            length = 0;
            if (t0 < iter0)
            {
                length += Integration.Romberg(rombergOrder, t0, times[index0], speed);
            }

            int isup;
            if (t1 < iter1)
            {
                length += Integration.Romberg(rombergOrder, times[index1 - 1], t1, speed);
                isup = index1 - 1;
            }
            else
            {
                isup = index1;
            }

            for (int i = index0; i < isup; ++i)
            {
                length += segmentLength[i];
            }
        }
        else
        {
            length = Integration.Romberg(rombergOrder, t0, t1, speed);
        }

        return length;
    }

    /// <summary>
    /// Gets the total arc length of the curve over its full domain.
    /// </summary>
    /// <returns>The total curve length.</returns>
    public double GetTotalLength()
    {
        double lastLength = acumulatedLength[acumulatedLength.Length - 1];
        if (Math.Abs(lastLength) < double.Epsilon)
        {
            // Lazy evaluation of the accumulated length array.
            return GetLength(TMin, TMax);
        }

        return lastLength;
    }

    /// <summary>
    /// Computes the parameter value corresponding to the specified arc length from <see cref="TMin"/>.
    /// </summary>
    /// <param name="length">The arc length measured from the start of the curve.</param>
    /// <returns>The parameter value whose accumulated length matches <paramref name="length"/>.</returns>
    /// <remarks>
    /// Inverse mapping of s = Length(t) given by t = Length^{-1}(s).  The
    /// inverse length function generally cannot be written in closed form,
    /// in which case it is not directly computable.  Instead, we can
    /// specify s and estimate the root t for F(t) = Length(t) - s.  The
    /// derivative is F'(t) = Speed(t) &gt;= 0, so F(t) is non decreasing.  To
    /// be robust, we use bisection to locate the root, although it is
    /// possible to use a hybrid of Newton's method and bisection.  For
    /// details, see the document
    /// https://www.geometrictools.com/Documentation/MovingAlongCurveSpecifiedSpeed.pdf
    /// </remarks>
    public double GetTime(double length)
    {
        if (length > 0)
        {
            if (length < GetTotalLength())
            {
                double F(double t)
                {
                    double speed(double z)
                    {
                        return GetSpeed(z);
                    }

                    return Integration.Romberg(rombergOrder, times[0], t, speed) - length;
                }

                // We know that F(tmin) < 0 and F(tmax) > 0, which allows us to
                // use bisection.  Rather than bisect the entire interval, let's
                // narrow it down with a reasonable initial guess.
                double ratio = length / GetTotalLength();
                double omratio = 1.0 - ratio;
                double tmid = omratio * times[0] + ratio * times[times.Length - 1];
                double fmid = F(tmid);
                if (fmid > 0)
                {
                    RootsBisection.Find(F, times[0], tmid, -1.0, 1.0, maxBisections, out tmid);
                }
                else if (fmid < 0)
                {
                    RootsBisection.Find(F, tmid, times[times.Length - 1], -1.0, 1.0, maxBisections, out tmid);
                }

                return tmid;
            }

            return times[times.Length - 1];
        }

        return times[0];
    }

    /// <summary>
    /// Subdivides the curve uniformly in parameter space.
    /// </summary>
    /// <param name="numPoints">The number of sample points to generate. Must be two or larger.</param>
    /// <param name="ts">Receives the parameter value associated with each point.</param>
    /// <returns>The sampled curve points.</returns>
    /// <remarks>
    /// Compute a subset of curve points according to the specified attribute.
    /// The input <paramref name="numPoints"/> must be two or larger.
    /// The array <paramref name="ts"/> returns the 't' values for each point.
    /// </remarks>
    public Vector3[] SubdivideByTime(int numPoints, out double[] ts)
    {
        Vector3[] points = new Vector3[numPoints];
        ts = new double[numPoints];
        double delta = (times[times.Length - 1] - times[0]) / (numPoints - 1.0);
        for (int i = 0; i < numPoints; ++i)
        {
            double t = times[0] + delta * i;
            points[i] = GetPosition(t);
            ts[i] = t;
        }

        return points;
    }

    /// <summary>
    /// Subdivides the curve uniformly by arc length.
    /// </summary>
    /// <param name="numPoints">The number of sample points to generate.</param>
    /// <param name="ts">Receives the parameter value associated with each point.</param>
    /// <returns>The sampled curve points.</returns>
    public Vector3[] SubdivideByLength(int numPoints, out double[] ts)
    {
        Vector3[] points = new Vector3[numPoints];
        ts = new double[numPoints];
        double delta = GetTotalLength() / (numPoints - 1);
        for (int i = 0; i < numPoints; ++i)
        {
            double length = delta * i;
            double t = GetTime(length);
            points[i] = GetPosition(t);
            ts[i] = t;
        }

        return points;
    }
}
