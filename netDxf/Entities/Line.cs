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

using netDxf.Tables;

namespace netDxf.Entities;

/// <summary>
/// Represents a line <see cref="EntityObject">entity</see>.
/// </summary>
public class Line :
    EntityObject
{
    /// <summary>
    /// Initializes a new instance of the <see cref="Line"/> class.
    /// </summary>
    public Line()
        : this(Vector3.Zero, Vector3.Zero)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Line"/> class.
    /// </summary>
    /// <param name="startPoint">Line <see cref="Vector2">start point.</see></param>
    /// <param name="endPoint">Line <see cref="Vector2">end point.</see></param>
    public Line(Vector2 startPoint, Vector2 endPoint)
        : this(new Vector3(startPoint.X, startPoint.Y, 0.0), new Vector3(endPoint.X, endPoint.Y, 0.0))
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Line"/> class.
    /// </summary>
    /// <param name="startPoint">Line start <see cref="Vector3">point.</see></param>
    /// <param name="endPoint">Line end <see cref="Vector3">point.</see></param>
    public Line(Vector3 startPoint, Vector3 endPoint)
        : base(EntityType.Line, DxfObjectCode.Line)
    {
        StartPoint = startPoint;
        EndPoint = endPoint;
        Thickness = 0.0;
    }

    /// <summary>
    /// Gets or sets the line <see cref="Vector3">start point</see>.
    /// </summary>
    public Vector3 StartPoint { get; set; }

    /// <summary>
    /// Gets or sets the line <see cref="Vector3">end point</see>.
    /// </summary>
    public Vector3 EndPoint { get; set; }

    /// <summary>
    /// Gets the direction of the line.
    /// </summary>
    public Vector3 Direction => EndPoint - StartPoint;

    /// <summary>
    /// Gets or sets the line thickness.
    /// </summary>
    public double Thickness { get; set; }

    /// <summary>
    /// Switch the line direction.
    /// </summary>
    public void Reverse()
    {
        Vector3 tmp = StartPoint;
        StartPoint = EndPoint;
        EndPoint = tmp;
    }

    /// <summary>
    /// Moves, scales, and/or rotates the current entity given a 3x3 transformation matrix and a translation vector.
    /// </summary>
    /// <param name="transformation">Transformation matrix.</param>
    /// <param name="translation">Translation vector.</param>
    /// <remarks>Matrix3 adopts the convention of using column vectors to represent a transformation matrix.</remarks>
    public override void TransformBy(Matrix3 transformation, Vector3 translation)
    {
        Vector3 newNormal = transformation * Normal;
        if (Vector3.Equals(Vector3.Zero, newNormal))
        {
            newNormal = Normal;
        }

        StartPoint = transformation * StartPoint + translation;
        EndPoint = transformation * EndPoint + translation;
        Normal = newNormal;
    }

    /// <summary>
    /// Creates a new <see cref="Line"/> that is a copy of the current instance.
    /// </summary>
    /// <returns>A new <see cref="Line"/> that is a copy of this instance.</returns>
    public override object Clone()
    {
        Line entity = new()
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
            //Line properties
            StartPoint = StartPoint,
            EndPoint = EndPoint,
            Thickness = Thickness
        };

        foreach (XData data in XData.Values)
        {
            entity.XData.Add((XData)data.Clone());
        }

        return entity;
    }
}
