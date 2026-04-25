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
using netDxf.Tables;

namespace netDxf.Entities;

/// <summary>
/// Represents a generic polyline <see cref="EntityObject">entity</see>.
/// </summary>
public class Polyline3D :
    EntityObject
{
    private static short defaultSplineSegs = 8;
    private PolylineSmoothType smoothType;

    /// <summary>
    /// Initializes a new instance of the <see cref="Polyline3D"/> class.
    /// </summary>
    public Polyline3D()
        : this(new List<Vector3>(), false)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Polyline3D"/> class.
    /// </summary>
    /// <param name="vertexes">3d polyline <see cref="Vector3">vertex</see> list.</param>
    public Polyline3D(IEnumerable<Vector3> vertexes)
        : this(vertexes, false)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Polyline3D"/> class.
    /// </summary>
    /// <param name="vertexes">3d polyline <see cref="Vector3">vertex</see> list.</param>
    /// <param name="isClosed">Sets if the polyline is closed, by default it will create an open polyline.</param>
    public Polyline3D(IEnumerable<Vector3> vertexes, bool isClosed)
        : base(EntityType.Polyline3D, DxfObjectCode.Polyline)
    {
        if (vertexes == null)
        {
            throw new ArgumentNullException(nameof(vertexes));
        }

        Vertexes = new List<Vector3>(vertexes);
        Flags = isClosed
            ? PolylineTypeFlags.ClosedPolylineOrClosedPolygonMeshInM | PolylineTypeFlags.Polyline3D
            : PolylineTypeFlags.Polyline3D;
        smoothType = PolylineSmoothType.NoSmooth;
    }

    /// <summary>
    /// Gets or sets if the default SplineSegs value, this value is used by the Explode method when the current Polyline2D does not belong to a DXF document.
    /// </summary>
    public static short DefaultSplineSegs
    {
        get => defaultSplineSegs;
        set
        {
            if (value <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(value), value, "Values must be greater than 0.");
            }

            defaultSplineSegs = value;
        }
    }

    /// <summary>
    /// Gets the polyline <see cref="Vector3">vertex</see> list.
    /// </summary>
    public List<Vector3> Vertexes { get; }

    /// <summary>
    /// Gets or sets if the polyline is closed.
    /// </summary>
    public bool IsClosed
    {
        get => Flags.HasFlag(PolylineTypeFlags.ClosedPolylineOrClosedPolygonMeshInM);
        set
        {
            if (value)
            {
                Flags |= PolylineTypeFlags.ClosedPolylineOrClosedPolygonMeshInM;
            }
            else
            {
                Flags &= ~PolylineTypeFlags.ClosedPolylineOrClosedPolygonMeshInM;
            }
        }
    }

    /// <summary>
    /// Enable or disable if the line type pattern is generated continuously around the vertexes of the polyline.
    /// </summary>
    public bool LinetypeGeneration
    {
        get => Flags.HasFlag(PolylineTypeFlags.ContinuousLinetypePattern);
        set
        {
            if (value)
            {
                Flags |= PolylineTypeFlags.ContinuousLinetypePattern;
            }
            else
            {
                Flags &= ~PolylineTypeFlags.ContinuousLinetypePattern;
            }
        }
    }

    /// <summary>
    /// Gets or sets the curve smooth type.
    /// </summary>
    /// <remarks>
    /// The additional polyline vertexes corresponding to the SplineFit will be created when writing the DXF file.
    /// </remarks>
    public PolylineSmoothType SmoothType
    {
        get => smoothType;
        set
        {
            if (value == PolylineSmoothType.NoSmooth)
            {
                Flags &= ~PolylineTypeFlags.SplineFit;
            }
            else
            {
                Flags |= PolylineTypeFlags.SplineFit;
            }

            smoothType = value;
        }
    }

    /// <summary>
    /// Gets the Polyline3D flags.
    /// </summary>
    internal PolylineTypeFlags Flags { get; set; }

    /// <summary>
    /// Switch the polyline direction.
    /// </summary>
    public void Reverse()
    {
        if (Vertexes.Count < 2)
        {
            return;
        }

        Vertexes.Reverse();
    }

    /// <summary>
    /// Decompose the actual polyline in a list of <see cref="Line">lines</see>.
    /// </summary>
    /// <returns>A list of <see cref="Line">lines</see> that made up the polyline.</returns>
    public List<EntityObject> Explode()
    {
        List<EntityObject> entities = [];

        if (smoothType == PolylineSmoothType.NoSmooth)
        {
            int index = 0;
            foreach (Vector3 vertex in Vertexes)
            {
                Vector3 start;
                Vector3 end;

                if (index == Vertexes.Count - 1)
                {
                    if (!IsClosed)
                    {
                        break;
                    }

                    start = vertex;
                    end = Vertexes[0];
                }
                else
                {
                    start = vertex;
                    end = Vertexes[index + 1];
                }

                entities.Add(new Line
                {
                    Layer = (Layer)Layer.Clone(),
                    Linetype = (Linetype)Linetype.Clone(),
                    Color = (AciColor)Color.Clone(),
                    Lineweight = Lineweight,
                    Transparency = (Transparency)Transparency.Clone(),
                    LinetypeScale = LinetypeScale,
                    Normal = Normal,
                    StartPoint = start,
                    EndPoint = end,
                });

                index++;
            }

            return entities;
        }

        int degree = smoothType == PolylineSmoothType.Quadratic ? 2 : 3;
        int splineSegs = Owner == null ? DefaultSplineSegs : Owner.Record.Owner.Owner.DrawingVariables.SplineSegs;
        int precision = IsClosed ? splineSegs * Vertexes.Count : splineSegs * (Vertexes.Count - 1);
        List<Vector3> splinePoints =
            Spline.NurbsEvaluator(Vertexes.ToArray(), null, null, degree, false, IsClosed, precision);

        for (int i = 1; i < splinePoints.Count; i++)
        {
            Vector3 start = splinePoints[i - 1];
            Vector3 end = splinePoints[i];
            entities.Add(new Line
            {
                Layer = (Layer)Layer.Clone(),
                Linetype = (Linetype)Linetype.Clone(),
                Color = (AciColor)Color.Clone(),
                Lineweight = Lineweight,
                Transparency = (Transparency)Transparency.Clone(),
                LinetypeScale = LinetypeScale,
                Normal = Normal,
                StartPoint = start,
                EndPoint = end
            });
        }

        if (IsClosed)
        {
            entities.Add(new Line
            {
                Layer = (Layer)Layer.Clone(),
                Linetype = (Linetype)Linetype.Clone(),
                Color = (AciColor)Color.Clone(),
                Lineweight = Lineweight,
                Transparency = (Transparency)Transparency.Clone(),
                LinetypeScale = LinetypeScale,
                Normal = Normal,
                StartPoint = splinePoints[splinePoints.Count - 1],
                EndPoint = splinePoints[0]
            });
        }

        return entities;
    }

    /// <summary>
    /// Converts the polyline in a list of vertexes.
    /// </summary>
    /// <param name="precision">Number of vertexes generated, only applicable for smoothed polylines.</param>
    /// <returns>A list vertexes that represents the polyline.</returns>
    public List<Vector3> PolygonalVertexes(int precision)
    {
        if (precision < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(precision), precision,
                "The precision must be equal or greater than zero.");
        }

        int degree;
        if (smoothType == PolylineSmoothType.Quadratic)
        {
            degree = 2;
        }
        else if (smoothType == PolylineSmoothType.Cubic)
        {
            degree = 3;
        }
        else
        {
            List<Vector3> points = new(Vertexes);
            return points;
        }

        // the minimum number of vertexes generated for smoothed polylines is 2
        if (precision < 2)
        {
            precision = 2;
        }

        // closed polylines will be considered as closed and periodic
        return Spline.NurbsEvaluator(Vertexes.ToArray(), null, null, degree, false, IsClosed, precision);
    }

    /// <summary>
    /// Converts the actual Polyline3D in a Polyline2D.
    /// </summary>
    /// <param name="precision">Number of vertexes generated, only applicable for smoothed polylines.</param>
    /// <returns>A Polyline2D that represents the polyline.</returns>
    /// <remarks>
    /// The resulting Polyline2D will be a projection of the actual polyline into the plane defined by its normal vector.
    /// </remarks>
    public Polyline2D ToPolyline2D(int precision)
    {
        List<Vector3> vertexes3D = PolygonalVertexes(precision);
        List<Vector2> vertexes2D = MathHelper.Transform(vertexes3D, Normal, out double _);
        Polyline2D polyline2D = new(vertexes2D)
        {
            Layer = (Layer)Layer.Clone(),
            Linetype = (Linetype)Linetype.Clone(),
            Color = (AciColor)Color.Clone(),
            Lineweight = Lineweight,
            Transparency = (Transparency)Transparency.Clone(),
            LinetypeScale = LinetypeScale,
            Normal = Normal,
            IsClosed = IsClosed
        };

        return polyline2D;
    }

    /// <summary>
    /// Moves, scales, and/or rotates the current entity given a 3x3 transformation matrix and a translation vector.
    /// </summary>
    /// <param name="transformation">Transformation matrix.</param>
    /// <param name="translation">Translation vector.</param>
    /// <remarks>Matrix3 adopts the convention of using column vectors to represent a transformation matrix.</remarks>
    public override void TransformBy(Matrix3 transformation, Vector3 translation)
    {
        for (int i = 0; i < Vertexes.Count; i++)
        {
            Vertexes[i] = transformation * Vertexes[i] + translation;
        }

        Vector3 newNormal = transformation * Normal;
        if (Vector3.Equals(Vector3.Zero, newNormal))
        {
            newNormal = Normal;
        }

        Normal = newNormal;
    }

    /// <summary>
    /// Creates a new Polyline3D that is a copy of the current instance.
    /// </summary>
    /// <returns>A new Polyline3D that is a copy of this instance.</returns>
    public override object Clone()
    {
        Polyline3D entity = new(Vertexes)
        {
            //EntityObject properties
            Layer = (Layer)Layer.Clone(),
            Linetype = (Linetype)Linetype.Clone(),
            Color = (AciColor)Color.Clone(),
            Lineweight = Lineweight,
            Transparency = (Transparency)Transparency.Clone(),
            LinetypeScale = LinetypeScale,
            Normal = Normal,
            IsVisible = IsVisible,
            //Polyline3D properties
            Flags = Flags
        };

        foreach (XData data in XData.Values)
        {
            entity.XData.Add((XData)data.Clone());
        }

        return entity;
    }
}
