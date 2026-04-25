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

using System;
using System.Collections.Generic;

namespace netDxf;

/// <summary>
/// Represents a quadratic Bézier curve.
/// </summary>
public class BezierCurveQuadratic :
    BezierCurve
{
    /// <summary>
    /// Initializes a new instance of the <see cref="BezierCurveQuadratic"/> class.
    /// </summary>
    /// <param name="controlPoints">A list of three control points.</param>
    /// <remarks>
    /// The list must contain three control points.
    /// The first index represents the start point or anchor,
    /// the second represents the control point,
    /// and the last the end point.
    /// </remarks>
    public BezierCurveQuadratic(IEnumerable<Vector3> controlPoints)
        : base(controlPoints, 2)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="BezierCurveQuadratic"/> class.
    /// </summary>
    /// <param name="startPoint">Start anchor point.</param>
    /// <param name="controlPoint">Second control point.</param>
    /// <param name="endPoint">End anchor point.</param>
    public BezierCurveQuadratic(Vector3 startPoint, Vector3 controlPoint, Vector3 endPoint)
        : base([startPoint, controlPoint, endPoint], 2)
    {
    }

    /// <summary>
    /// Gets or sets the curve start point.
    /// </summary>
    public Vector3 StartPoint
    {
        get => controlPoints[0];
        set => controlPoints[0] = value;
    }

    /// <summary>
    /// Gets or sets the control point.
    /// </summary>
    public Vector3 ControlPoint
    {
        get => controlPoints[1];
        set => controlPoints[1] = value;
    }

    /// <summary>
    /// Gets or sets the curve end point.
    /// </summary>
    public Vector3 EndPoint
    {
        get => controlPoints[2];
        set => controlPoints[2] = value;
    }

    /// <summary>
    /// Obtains a point along the curve at parameter t.
    /// </summary>
    /// <param name="t">Parameter t, between 0.0 and 1.0.</param>
    /// <returns>A point along the curve.</returns>
    public override Vector3 CalculatePoint(double t)
    {
        if (t is < 0.0 or > 1.0)
        {
            throw new ArgumentOutOfRangeException(nameof(t), t, "The parameter t must be between 0.0 and 1.0.");
        }

        double c = 1.0 - t;
        return c * c * StartPoint + 2 * t * c * ControlPoint + t * t * EndPoint;
    }

    /// <summary>
    /// Calculates the tangent vector at parameter t.
    /// </summary>
    /// <param name="t">Parameter t, between 0.0 and 1.0.</param>
    /// <returns>A normalized tangent vector.</returns>
    public override Vector3 CalculateTangent(double t)
    {
        if (t is < 0.0 or > 1.0)
        {
            throw new ArgumentOutOfRangeException(nameof(t), t, "The parameter t must be between 0.0 and 1.0.");
        }

        double c = 1.0 - t;
        return Vector3.Normalize(c * StartPoint + (1 - 2 * t) * ControlPoint + t * EndPoint);
    }

    /// <summary>
    /// Splits the actual Bézier curve in two at parameter t.
    /// </summary>
    /// <param name="t">Parameter t, between 0.0 and 1.0.</param>
    /// <returns>The two curves result of dividing the actual curve at parameter t.</returns>
    public BezierCurveQuadratic[] Split(double t)
    {
        if (t is < 0.0 or > 1.0)
        {
            throw new ArgumentOutOfRangeException(nameof(t), t, "The parameter t must be between 0.0 and 1.0.");
        }

        Vector3 p12 = (ControlPoint - StartPoint) * t + StartPoint;
        Vector3 p23 = (EndPoint - ControlPoint) * t + ControlPoint;
        Vector3 breakPoint = (p23 - p12) * t + p12;

        return
        [
            new BezierCurveQuadratic(StartPoint, p12, breakPoint),
            new BezierCurveQuadratic(breakPoint, p23, EndPoint)
        ];
    }

    /// <summary>
    /// Switch the Bézier curve direction.
    /// </summary>
    public void Reverse()
    {
        Array.Reverse(controlPoints);
    }

    /// <summary>
    /// Converts the Bézier curve to a list of vertexes.
    /// </summary>
    /// <param name="precision">Number of vertexes generated.</param>
    /// <returns>A list vertexes that represents the Bézier curve.</returns>
    public List<Vector3> PolygonalVertexes(int precision)
    {
        if (precision < 2)
        {
            throw new ArgumentOutOfRangeException(nameof(precision), precision,
                "The precision must be equal or greater than two.");
        }

        List<Vector3> vertexes = [];
        double delta = 1.0 / (precision - 1);

        for (int i = 0; i < precision; i++)
        {
            double t = delta * i;
            vertexes.Add(CalculatePoint(t));
        }

        return vertexes;
    }
}
