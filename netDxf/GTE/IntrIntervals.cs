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



// The query tests overlap, whether a single point or an entire 
// interval.

/// <summary>
/// Tests intervals for static overlap or dynamic contact over time.
/// </summary>
/// <remarks>
/// The intervals are of the form [t0,t1], [t0,+infinity) or (-infinity,t1].
/// Degenerate intervals are allowed (t0 = t1). The queries do not perform
/// validation on the input intervals to test whether t0 &lt;= t1.
/// </remarks>
public class TIQueryIntervals
{
    /// <summary>
    /// Gets a value indicating whether the intervals intersect or will intersect within the queried time range.
    /// </summary>
    public bool Intersect { get; }

    /// <summary>
    /// Gets the first time of contact for a dynamic query.
    /// </summary>
    /// <remarks>
    /// Dynamic queries (intervals moving with constant speeds). If
    /// <see cref="Intersect"/> is true, the contact times are valid and
    ///     0 &lt;= firstTime &lt;= lastTime,  firstTime &lt;= maxTime
    /// If <see cref="Intersect"/> is false, there are two cases reported. If the
    /// intervals will intersect at firstTime &gt; maxTime, the contact
    /// times are reported just as when <see cref="Intersect"/> is true. However,
    /// if the intervals will not intersect, then firstTime and
    /// lastTime are both set to zero (invalid because <see cref="Intersect"/> is
    /// false).
    /// </remarks>
    public double FirstTime { get; }

    /// <summary>
    /// Gets the last time of contact for a dynamic query.
    /// </summary>
    /// <remarks>
    /// Dynamic queries (intervals moving with constant speeds). If
    /// <see cref="Intersect"/> is true, the contact times are valid and
    ///     0 &lt;= firstTime &lt;= lastTime,  firstTime &lt;= maxTime
    /// If <see cref="Intersect"/> is false, there are two cases reported. If the
    /// intervals will intersect at firstTime &gt; maxTime, the contact
    /// times are reported just as when <see cref="Intersect"/> is true. However,
    /// if the intervals will not intersect, then firstTime and
    /// lastTime are both set to zero (invalid because <see cref="Intersect"/> is
    /// false).
    /// </remarks>
    public double LastTime { get; }

    private TIQueryIntervals()
    {
        Intersect = false;
        FirstTime = 0.0;
        LastTime = 0.0;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="TIQueryIntervals"/> class for a static query between two finite intervals.
    /// </summary>
    /// <param name="interval0">The first finite interval.</param>
    /// <param name="interval1">The second finite interval.</param>
    /// <remarks>
    /// Static query. The <see cref="FirstTime"/> and <see cref="LastTime"/> values are set to zero by
    /// the parameterless constructor, but they are invalid for the static query
    /// regardless of the value of <see cref="Intersect"/>.
    /// </remarks>
    public TIQueryIntervals(double[] interval0, double[] interval1)
        : this()
    {
        Intersect = interval0[0] <= interval1[1] && interval0[1] >= interval1[0];
    }


    /// <summary>
    /// Initializes a new instance of the <see cref="TIQueryIntervals"/> class for a static query between a finite interval and a semi-infinite interval.
    /// </summary>
    /// <param name="finite">The finite interval.</param>
    /// <param name="a">The finite endpoint of the semi-infinite interval.</param>
    /// <param name="isPositiveInfinite"><c>true</c> for <c>[a,+infinity)</c>; <c>false</c> for <c>(-infinity,a]</c>.</param>
    /// <remarks>
    /// Static queries where at least one interval is semiinfinite. The
    /// two types of semiinfinite intervals are [a,+infinity), which I call
    /// a positive-infinite interval, and (-infinity,a], which I call a
    /// negative-infinite interval. The <see cref="FirstTime"/> and <see cref="LastTime"/> values are
    /// set to zero by the parameterless constructor, but they are invalid for the
    /// static query regardless of the value of <see cref="Intersect"/>.
    /// </remarks>
    public TIQueryIntervals(double[] finite, double a, bool isPositiveInfinite)
        : this()
    {
        if (isPositiveInfinite)
        {
            Intersect = finite[1] >= a;
        }
        else // is negative-infinite
        {
            Intersect = finite[0] <= a;
        }
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="TIQueryIntervals"/> class for a static query between two semi-infinite intervals.
    /// </summary>
    /// <param name="a0">The finite endpoint of the first semi-infinite interval.</param>
    /// <param name="isPositiveInfinite0"><c>true</c> for <c>[a0,+infinity)</c>; <c>false</c> for <c>(-infinity,a0]</c>.</param>
    /// <param name="a1">The finite endpoint of the second semi-infinite interval.</param>
    /// <param name="isPositiveInfinite1"><c>true</c> for <c>[a1,+infinity)</c>; <c>false</c> for <c>(-infinity,a1]</c>.</param>
    public TIQueryIntervals(double a0, bool isPositiveInfinite0, double a1, bool isPositiveInfinite1)
        : this()
    {
        if (isPositiveInfinite0)
        {
            if (isPositiveInfinite1)
            {
                Intersect = true;
            }
            else // interval1 is negative-infinite
            {
                Intersect = a0 <= a1;
            }
        }
        else // interval0 is negative-infinite
        {
            if (isPositiveInfinite1)
            {
                Intersect = a0 >= a1;
            }
            else // interval1 is negative-infinite
            {
                Intersect = true;
            }
        }
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="TIQueryIntervals"/> class for a dynamic query between moving finite intervals.
    /// </summary>
    /// <param name="maxTime">The maximum time to consider for first contact.</param>
    /// <param name="interval0">The first interval at time zero.</param>
    /// <param name="speed0">The speed of the first interval.</param>
    /// <param name="interval1">The second interval at time zero.</param>
    /// <param name="speed1">The speed of the second interval.</param>
    /// <remarks>
    /// Dynamic query. Current time is 0, maxTime > 0 is required.
    /// </remarks>
    public TIQueryIntervals(double maxTime, double[] interval0, double speed0, double[] interval1, double speed1)
        : this()
    {
        double zero = 0.0;

        if (interval0[1] < interval1[0])
        {
            // interval0 initially to the left of interval1.
            double diffSpeed = speed0 - speed1;
            if (diffSpeed > zero)
            {
                // The intervals must move towards each other. 'intersect'
                // is true when the intervals will intersect by maxTime.
                double diffPos = interval1[0] - interval0[1];
                Intersect = (diffPos <= maxTime * diffSpeed);
                FirstTime = diffPos / diffSpeed;
                LastTime = (interval1[1] - interval0[0]) / diffSpeed;
            }
        }
        else if (interval0[0] > interval1[1])
        {
            // interval0 initially to the right of interval1.
            double diffSpeed = speed1 - speed0;
            if (diffSpeed > zero)
            {
                // The intervals must move towards each other. 'intersect'
                // is true when the intervals will intersect by maxTime.
                double diffPos = interval0[0] - interval1[1];
                Intersect = (diffPos <= maxTime * diffSpeed);
                FirstTime = diffPos / diffSpeed;
                LastTime = (interval0[1] - interval1[0]) / diffSpeed;
            }
        }
        else
        {
            // The intervals are initially intersecting.
            Intersect = true;
            FirstTime = zero;
            if (speed1 > speed0)
            {
                LastTime = (interval0[1] - interval1[0]) / (speed1 - speed0);
            }
            else if (speed1 < speed0)
            {
                LastTime = (interval1[1] - interval0[0]) / (speed0 - speed1);
            }
            else
            {
                LastTime = double.MaxValue;
            }
        }

        // The this constructor set 'intersect' to false and the
        // 'firstTime' and 'lastTime' to zero.
    }
}

/// <summary>
/// Identifies the type of overlap reported by a full interval intersection query.
/// </summary>
public enum FIQueryIntervalsType
{
    /// <summary>
    /// The intervals do not intersect.
    /// </summary>
    IsEmpty = 0,

    /// <summary>
    /// The intervals intersect at a single point, [t0,t0].
    /// </summary>
    IsPoint = 1,

    /// <summary>
    /// The intervals overlap on a finite interval, [t0,t1].
    /// </summary>
    IsFinite = 2,

    /// <summary>
    /// The overlap is a positive-infinite interval, [t0,+infinity).
    /// </summary>
    /// <remarks>
    /// <see cref="FIQueryIntervals.Overlap"/>[1] is +1 as a message that the right endpoint is +infinity.
    /// </remarks>
    IsPositiveInfinite = 3,

    /// <summary>
    /// The overlap is a negative-infinite interval, (-infinity,t1].
    /// </summary>
    /// <remarks>
    /// <see cref="FIQueryIntervals.Overlap"/>[0] is -1 as a message that the left endpoint is -infinity.
    /// </remarks>
    IsNegativeInfinite = 4,

    /// <summary>
    /// The dynamic queries reports time of first and last contact rather than a static overlap interval.
    /// </summary>
    IsDynamicQuery = 5,
}

/// <summary>
/// Computes full intersection information for static or dynamic interval queries.
/// </summary>
/// <remarks>
/// The query finds overlap, whether a single point or an entire
/// interval.
///
/// Static queries (no motion of intervals over time). The number
/// of number of intersections is 0 (no overlap), 1 (intervals are
/// just touching), or 2 (intervals overlap in an interval). If
/// <see cref="Intersect"/> is false, numIntersections is 0 and <see cref="Overlap"/> is
/// set to [0,0]. If <see cref="Intersect"/> is true, numIntersections is
/// 1 or 2. When 1, <see cref="Overlap"/> is set to [x,x], which is degenerate
/// and represents the single intersection point x. When 2,
/// <see cref="Overlap"/> is the interval of intersection.
///
/// The type is one of <see cref="FIQueryIntervalsType.IsEmpty"/>, <see cref="FIQueryIntervalsType.IsPoint"/>,
/// <see cref="FIQueryIntervalsType.IsFinite"/>, <see cref="FIQueryIntervalsType.IsPositiveInfinite"/>,
/// <see cref="FIQueryIntervalsType.IsNegativeInfinite"/> or <see cref="FIQueryIntervalsType.IsDynamicQuery"/>.
///
/// Dynamic queries (intervals moving with constant speeds). If
/// <see cref="Intersect"/> is true, the contact times are valid and
///     0 &lt;= <see cref="FirstTime"/> &lt;= <see cref="LastTime"/>,  <see cref="FirstTime"/> &lt;= maxTime
/// If <see cref="Intersect"/> is false, there are two cases reported. If the
/// intervals will intersect at <see cref="FirstTime"/> &gt; maxTime, the contact
/// times are reported just as when <see cref="Intersect"/> is true. However,
/// if the intervals will not intersect, then <see cref="FirstTime"/> and
/// <see cref="LastTime"/> are both set to zero (invalid because <see cref="Intersect"/> is
/// false).
/// </remarks>
public class FIQueryIntervals
{
    /// <summary>
    /// Gets a value indicating whether the intervals intersect or will intersect within the queried time range.
    /// </summary>
    public bool Intersect { get; }

    /// <summary>
    /// Gets the number of intersection endpoints stored in <see cref="Overlap"/>.
    /// </summary>
    public int NumIntersections { get; }

    /// <summary>
    /// Gets the overlap interval or point reported by the query.
    /// </summary>
    public double[] Overlap { get; }

    /// <summary>
    /// Gets the type of overlap reported by the query.
    /// </summary>
    public FIQueryIntervalsType Type { get; }

    /// <summary>
    /// Gets the first time of contact for a dynamic query.
    /// </summary>
    public double FirstTime { get; }

    /// <summary>
    /// Gets the last time of contact for a dynamic query.
    /// </summary>
    public double LastTime { get; }

    private FIQueryIntervals()
    {
        Intersect = false;
        NumIntersections = 0;
        Overlap = [0.0, 0.0];
        Type = FIQueryIntervalsType.IsEmpty;
        FirstTime = 0.0;
        LastTime = 0.0;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="FIQueryIntervals"/> class for a static query between two finite intervals.
    /// </summary>
    /// <param name="interval0">The first finite interval.</param>
    /// <param name="interval1">The second finite interval.</param>
    public FIQueryIntervals(double[] interval0, double[] interval1)
        : this()
    {
        if (interval0[1] < interval1[0] || interval0[0] > interval1[1])
        {
            NumIntersections = 0;
            Overlap[0] = 0.0;
            Overlap[1] = 0.0;
            Type = FIQueryIntervalsType.IsEmpty;
        }
        else if (interval0[1] > interval1[0])
        {
            if (interval0[0] < interval1[1])
            {
                Overlap[0] = (interval0[0] < interval1[0] ? interval1[0] : interval0[0]);
                Overlap[1] = (interval0[1] > interval1[1] ? interval1[1] : interval0[1]);
                if (Overlap[0] < Overlap[1])
                {
                    NumIntersections = 2;
                    Type = FIQueryIntervalsType.IsFinite;
                }
                else
                {
                    NumIntersections = 1;
                    Type = FIQueryIntervalsType.IsPoint;
                }
            }
            else // interval0[0] == interval1[1]
            {
                NumIntersections = 1;
                Overlap[0] = interval0[0];
                Overlap[1] = Overlap[0];
                Type = FIQueryIntervalsType.IsPoint;
            }
        }
        else // interval0[1] == interval1[0]
        {
            NumIntersections = 1;
            Overlap[0] = interval0[1];
            Overlap[1] = Overlap[0];
            Type = FIQueryIntervalsType.IsPoint;
        }

        Intersect = NumIntersections > 0;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="FIQueryIntervals"/> class for a static query between a finite interval and a semi-infinite interval.
    /// </summary>
    /// <param name="finite">The finite interval.</param>
    /// <param name="a">The finite endpoint of the semi-infinite interval.</param>
    /// <param name="isPositiveInfinite"><c>true</c> for <c>[a,+infinity)</c>; <c>false</c> for <c>(-infinity,a]</c>.</param>
    /// <remarks>
    /// Static queries where at least one interval is semiinfinite. The
    /// two types of semiinfinite intervals are [a,+infinity), which I call
    /// a positive-infinite interval, and (-infinity,a], which I call a
    /// negative-infinite interval.
    /// </remarks>
    public FIQueryIntervals(double[] finite, double a, bool isPositiveInfinite)
        : this()
    {
        if (isPositiveInfinite)
        {
            if (finite[1] > a)
            {
                Overlap[0] = Math.Max(finite[0], a);
                Overlap[1] = finite[1];
                if (Overlap[0] < Overlap[1])
                {
                    NumIntersections = 2;
                    Type = FIQueryIntervalsType.IsFinite;
                }
                else
                {
                    NumIntersections = 1;
                    Type = FIQueryIntervalsType.IsPoint;
                }
            }
            else if (Math.Abs(finite[1] - a) < double.Epsilon)
            {
                NumIntersections = 1;
                Overlap[0] = a;
                Overlap[1] = Overlap[0];
                Type = FIQueryIntervalsType.IsPoint;
            }
            else
            {
                NumIntersections = 0;
                Overlap[0] = 0.0;
                Overlap[1] = 0.0;
                Type = FIQueryIntervalsType.IsEmpty;
            }
        }
        else // is negative-infinite
        {
            if (finite[0] < a)
            {
                Overlap[0] = finite[0];
                Overlap[1] = Math.Min(finite[1], a);
                if (Overlap[0] < Overlap[1])
                {
                    NumIntersections = 2;
                    Type = FIQueryIntervalsType.IsFinite;
                }
                else
                {
                    NumIntersections = 1;
                    Type = FIQueryIntervalsType.IsPoint;
                }
            }
            else if (Math.Abs(finite[0] - a) < double.Epsilon)
            {
                NumIntersections = 1;
                Overlap[0] = a;
                Overlap[1] = Overlap[0];
                Type = FIQueryIntervalsType.IsPoint;
            }
            else
            {
                NumIntersections = 0;
                Overlap[0] = 0.0;
                Overlap[1] = 0.0;
                Type = FIQueryIntervalsType.IsEmpty;
            }
        }

        Intersect = (NumIntersections > 0);
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="FIQueryIntervals"/> class for a static query between two semi-infinite intervals.
    /// </summary>
    /// <param name="a0">The finite endpoint of the first semi-infinite interval.</param>
    /// <param name="isPositiveInfinite0"><c>true</c> for <c>[a0,+infinity)</c>; <c>false</c> for <c>(-infinity,a0]</c>.</param>
    /// <param name="a1">The finite endpoint of the second semi-infinite interval.</param>
    /// <param name="isPositiveInfinite1"><c>true</c> for <c>[a1,+infinity)</c>; <c>false</c> for <c>(-infinity,a1]</c>.</param>
    public FIQueryIntervals(double a0, bool isPositiveInfinite0, double a1, bool isPositiveInfinite1)
        : this()
    {
        if (isPositiveInfinite0)
        {
            if (isPositiveInfinite1)
            {
                // overlap[1] is +infinity, but set it to +1 because double
                // might not have a representation for +infinity. The
                // type indicates the interval is positive-infinite, so
                // the +1 is a reminder that overlap[1] is +infinity.
                NumIntersections = 1;
                Overlap[0] = Math.Max(a0, a1);
                Overlap[1] = 1.0;
                Type = FIQueryIntervalsType.IsPositiveInfinite;
            }
            else // interval1 is negative-infinite
            {
                if (a0 > a1)
                {
                    NumIntersections = 0;
                    Overlap[0] = 0.0;
                    Overlap[1] = 0.0;
                    Type = FIQueryIntervalsType.IsEmpty;
                }
                else if (a0 < a1)
                {
                    NumIntersections = 2;
                    Overlap[0] = a0;
                    Overlap[1] = a1;
                    Type = FIQueryIntervalsType.IsFinite;
                }
                else // a0 == a1
                {
                    NumIntersections = 1;
                    Overlap[0] = a0;
                    Overlap[1] = Overlap[0];
                    Type = FIQueryIntervalsType.IsPoint;
                }
            }
        }
        else // interval0 is negative-infinite
        {
            if (isPositiveInfinite1)
            {
                if (a0 < a1)
                {
                    NumIntersections = 0;
                    Overlap[0] = 0.0;
                    Overlap[1] = 0.0;
                    Type = FIQueryIntervalsType.IsEmpty;
                }
                else if (a0 > a1)
                {
                    NumIntersections = 2;
                    Overlap[0] = a1;
                    Overlap[1] = a0;
                    Type = FIQueryIntervalsType.IsFinite;
                }
                else
                {
                    NumIntersections = 1;
                    Overlap[0] = a1;
                    Overlap[1] = Overlap[0];
                    Type = FIQueryIntervalsType.IsPoint;
                }

                Intersect = a0 >= a1;
            }
            else // interval1 is negative-infinite
            {
                // overlap[0] is -infinity, but set it to -1 because double
                // might not have a representation for -infinity. The
                // type indicates the interval is negative-infinite, so
                // the -1 is a reminder that overlap[0] is -infinity.
                NumIntersections = 1;
                Overlap[0] = -1.0;
                Overlap[1] = Math.Min(a0, a1);
                Type = FIQueryIntervalsType.IsNegativeInfinite;
            }
        }

        Intersect = (NumIntersections > 0);
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="FIQueryIntervals"/> class for a dynamic query between moving finite intervals.
    /// </summary>
    /// <param name="maxTime">The maximum time to consider for first contact. Must be a positive number.</param>
    /// <param name="interval0">The first interval at time zero.</param>
    /// <param name="speed0">The speed of the first interval.</param>
    /// <param name="interval1">The second interval at time zero.</param>
    /// <param name="speed1">The speed of the second interval.</param>
    /// <remarks>
    /// Dynamic query. Current time is 0, <paramref name="maxTime"/> &gt; 0 is required.
    /// </remarks>
    public FIQueryIntervals(double maxTime, double[] interval0, double speed0, double[] interval1, double speed1)
        : this()
    {
        Type = FIQueryIntervalsType.IsDynamicQuery;

        if (interval0[1] < interval1[0])
        {
            // interval0 initially to the left of interval1.
            double diffSpeed = speed0 - speed1;
            if (diffSpeed > 0.0)
            {
                // The intervals must move towards each other. 'intersect'
                // is true when the intervals will intersect by maxTime.
                double diffPos = interval1[0] - interval0[1];
                Intersect = (diffPos <= maxTime * diffSpeed);
                NumIntersections = 1;
                FirstTime = diffPos / diffSpeed;
                LastTime = (interval1[1] - interval0[0]) / diffSpeed;
                Overlap[0] = interval0[0] + FirstTime * speed0;
                Overlap[1] = Overlap[0];
            }
        }
        else if (interval0[0] > interval1[1])
        {
            // interval0 initially to the right of interval1.
            double diffSpeed = speed1 - speed0;
            if (diffSpeed > 0.0)
            {
                // The intervals must move towards each other. 'intersect'
                // is true when the intervals will intersect by maxTime.
                double diffPos = interval0[0] - interval1[1];
                Intersect = (diffPos <= maxTime * diffSpeed);
                NumIntersections = 1;
                FirstTime = diffPos / diffSpeed;
                LastTime = (interval0[1] - interval1[0]) / diffSpeed;
                Overlap[0] = interval1[1] + FirstTime * speed1;
                Overlap[1] = Overlap[0];
            }
        }
        else
        {
            // The intervals are initially intersecting.
            Intersect = true;
            FirstTime = 0.0;
            if (speed1 > speed0)
            {
                LastTime = (interval0[1] - interval1[0]) / (speed1 - speed0);
            }
            else if (speed1 < speed0)
            {
                LastTime = (interval1[1] - interval0[0]) / (speed0 - speed1);
            }
            else
            {
                LastTime = double.MaxValue;
            }

            if (interval0[1] > interval1[0])
            {
                if (interval0[0] < interval1[1])
                {
                    NumIntersections = 2;
                    Overlap[0] = (interval0[0] < interval1[0] ? interval1[0] : interval0[0]);
                    Overlap[1] = (interval0[1] > interval1[1] ? interval1[1] : interval0[1]);
                }
                else // interval0[0] == interval1[1]
                {
                    NumIntersections = 1;
                    Overlap[0] = interval0[0];
                    Overlap[1] = Overlap[0];
                }
            }
            else // interval0[1] == interval1[0]
            {
                NumIntersections = 1;
                Overlap[0] = interval0[1];
                Overlap[1] = Overlap[0];
            }
        }

        // The this constructor sets the correct state for no-intersection.
    }
}
