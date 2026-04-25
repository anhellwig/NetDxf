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
using System.Linq;
using netDxf.Tables;

namespace netDxf.Entities;

/// <summary>
/// Represents a polyface mesh <see cref="EntityObject">entity</see>.
/// </summary>
public class PolyfaceMesh :
    EntityObject
{
    /// <summary>
    /// Represents the method that will handle face layer change notifications for a <see cref="PolyfaceMesh"/>.
    /// </summary>
    /// <param name="sender">The polyface mesh whose face layer changed.</param>
    /// <param name="e">The event data containing the old and new layers.</param>
    public delegate void PolyfaceMeshFaceLayerChangedEventHandler(PolyfaceMesh sender,
        TableObjectChangedEventArgs<Layer> e);

    /// <summary>
    /// Occurs when the layer of a polyface mesh face changes.
    /// </summary>
    public event PolyfaceMeshFaceLayerChangedEventHandler PolyfaceMeshFaceLayerChanged;

    /// <summary>
    /// Raises the <see cref="PolyfaceMeshFaceLayerChanged"/> event.
    /// </summary>
    /// <param name="oldLayer">The previous face layer.</param>
    /// <param name="newLayer">The new face layer.</param>
    /// <returns>The layer to assign after the event has been handled.</returns>
    protected virtual Layer OnPolyfaceMeshFaceLayerChangedEvent(Layer oldLayer, Layer newLayer)
    {
        PolyfaceMeshFaceLayerChangedEventHandler ae = PolyfaceMeshFaceLayerChanged;
        if (ae != null)
        {
            TableObjectChangedEventArgs<Layer> eventArgs = new(oldLayer, newLayer);
            ae(this, eventArgs);
            return eventArgs.NewValue;
        }

        return newLayer;
    }

    private readonly PolyfaceMeshFace[] faces;

    /// <summary>
    /// Initializes a new instance of the <see cref="PolyfaceMesh"/> class.
    /// </summary>
    /// <param name="vertexes">Polyface mesh <see cref="Vector3">vertex</see> list.</param>
    /// <param name="faces">Polyface mesh faces list, a maximum of 4 indexes per face.</param>
    public PolyfaceMesh(IEnumerable<Vector3> vertexes, IEnumerable<short[]> faces)
        : base(EntityType.PolyfaceMesh, DxfObjectCode.Polyline)
    {
        Flags = PolylineTypeFlags.PolyfaceMesh;
        if (vertexes == null)
        {
            throw new ArgumentNullException(nameof(vertexes));
        }

        Vertexes = vertexes.ToArray();
        if (Vertexes.Length < 3)
        {
            throw new ArgumentOutOfRangeException(nameof(vertexes), Vertexes.Length,
                "The polyface mesh faces list requires at least three points.");
        }

        if (faces == null)
        {
            throw new ArgumentNullException(nameof(faces));
        }

        int numFaces = faces.Count();
        this.faces = new PolyfaceMeshFace[numFaces];
        for (int i = 0; i < numFaces; i++)
        {
            this.faces[i] = new PolyfaceMeshFace(faces.ElementAt(i));
        }

        if (this.faces.Length < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(vertexes), this.faces.Length,
                "The polyface mesh faces list requires at least one face.");
        }

        foreach (PolyfaceMeshFace face in this.faces)
        {
            face.LayerChanged += PolyfaceMeshFace_LayerChanged;
        }
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="PolyfaceMesh"/> class.
    /// </summary>
    /// <param name="vertexes">Polyface mesh <see cref="Vector3">vertex</see> list.</param>
    /// <param name="faces">Polyface mesh faces list, a maximum of 4 indexes per face.</param>
    public PolyfaceMesh(IEnumerable<Vector3> vertexes, IEnumerable<PolyfaceMeshFace> faces)
        : base(EntityType.PolyfaceMesh, DxfObjectCode.Polyline)
    {
        Flags = PolylineTypeFlags.PolyfaceMesh;
        if (vertexes == null)
        {
            throw new ArgumentNullException(nameof(vertexes));
        }

        Vertexes = vertexes.ToArray();
        if (Vertexes.Length < 3)
        {
            throw new ArgumentOutOfRangeException(nameof(vertexes), Vertexes.Length,
                "The polyface mesh faces list requires at least three points.");
        }

        if (faces == null)
        {
            throw new ArgumentNullException(nameof(faces));
        }

        this.faces = faces.ToArray();
        if (this.faces.Length < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(vertexes), this.faces.Length,
                "The polyface mesh faces list requires at least one face.");
        }

        foreach (PolyfaceMeshFace face in this.faces)
        {
            face.LayerChanged += PolyfaceMeshFace_LayerChanged;
        }
    }

    /// <summary>
    /// Gets or sets the polyface mesh <see cref="Vector3">vertexes</see>.
    /// </summary>
    public Vector3[] Vertexes { get; }

    /// <summary>
    /// Gets or sets the polyface mesh <see cref="PolyfaceMeshFace">faces</see>.
    /// </summary>
    public IReadOnlyList<PolyfaceMeshFace> Faces => faces;

    /// <summary>
    /// Gets the polyface mesh flags.
    /// </summary>
    internal PolylineTypeFlags Flags { get; set; }

    /// <summary>
    /// Decompose the actual polyface mesh faces in <see cref="Point">points</see> (one vertex polyface mesh face),
    /// <see cref="Line">lines</see> (two vertexes polyface mesh face) and <see cref="Face3D">3d faces</see> (three or four vertexes polyface mesh face).
    /// </summary>
    /// <returns>A list of <see cref="Face3D">3d faces</see> that made up the polyface mesh.</returns>
    public List<EntityObject> Explode()
    {
        List<EntityObject> entities = [];

        foreach (PolyfaceMeshFace face in faces)
        {
            AciColor faceColor = face.Color == null ? Color : face.Color;
            Layer faceLayer = face.Layer == null ? Layer : face.Layer;

            if (face.VertexIndexes.Length == 1)
            {
                Point point = new()
                {
                    Layer = (Layer)faceLayer.Clone(),
                    Linetype = (Linetype)Linetype.Clone(),
                    Color = (AciColor)faceColor.Clone(),
                    Lineweight = Lineweight,
                    Transparency = (Transparency)Transparency.Clone(),
                    LinetypeScale = LinetypeScale,
                    Normal = Normal,
                    Position = Vertexes[Math.Abs(face.VertexIndexes[0]) - 1],
                };
                entities.Add(point);
                continue;
            }

            if (face.VertexIndexes.Length == 2)
            {
                Line line = new()
                {
                    Layer = (Layer)faceLayer.Clone(),
                    Linetype = (Linetype)Linetype.Clone(),
                    Color = (AciColor)faceColor.Clone(),
                    Lineweight = Lineweight,
                    Transparency = (Transparency)Transparency.Clone(),
                    LinetypeScale = LinetypeScale,
                    Normal = Normal,
                    StartPoint = Vertexes[Math.Abs(face.VertexIndexes[0]) - 1],
                    EndPoint = Vertexes[Math.Abs(face.VertexIndexes[1]) - 1],
                };
                entities.Add(line);
                continue;
            }

            Face3DEdgeFlags edgeVisibility = Face3DEdgeFlags.None;

            short indexV1 = face.VertexIndexes[0];
            short indexV2 = face.VertexIndexes[1];
            short indexV3 = face.VertexIndexes[2];
            // Polyface mesh faces are made of 3 or 4 vertexes, we will repeat the third vertex if the number of face vertexes is three
            int indexV4 = face.VertexIndexes.Length == 3 ? face.VertexIndexes[2] : face.VertexIndexes[3];

            if (indexV1 < 0)
            {
                edgeVisibility |= Face3DEdgeFlags.First;
            }

            if (indexV2 < 0)
            {
                edgeVisibility |= Face3DEdgeFlags.Second;
            }

            if (indexV3 < 0)
            {
                edgeVisibility |= Face3DEdgeFlags.Third;
            }

            if (indexV4 < 0)
            {
                edgeVisibility |= Face3DEdgeFlags.Fourth;
            }

            Vector3 v1 = Vertexes[Math.Abs(indexV1) - 1];
            Vector3 v2 = Vertexes[Math.Abs(indexV2) - 1];
            Vector3 v3 = Vertexes[Math.Abs(indexV3) - 1];
            Vector3 v4 = Vertexes[Math.Abs(indexV4) - 1];

            Face3D face3D = new()
            {
                Layer = (Layer)faceLayer.Clone(),
                Linetype = (Linetype)Linetype.Clone(),
                Color = (AciColor)faceColor.Clone(),
                Lineweight = Lineweight,
                Transparency = (Transparency)Transparency.Clone(),
                LinetypeScale = LinetypeScale,
                Normal = Normal,
                FirstVertex = v1,
                SecondVertex = v2,
                ThirdVertex = v3,
                FourthVertex = v4,
                EdgeFlags = edgeVisibility,
            };

            entities.Add(face3D);
        }

        return entities;
    }

    /// <summary>
    /// Moves, scales, and/or rotates the current entity given a 3x3 transformation matrix and a translation vector.
    /// </summary>
    /// <param name="transformation">Transformation matrix.</param>
    /// <param name="translation">Translation vector.</param>
    /// <remarks>Matrix3 adopts the convention of using column vectors to represent a transformation matrix.</remarks>
    public override void TransformBy(Matrix3 transformation, Vector3 translation)
    {
        for (int i = 0; i < Vertexes.Length; i++)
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
    /// Creates a new <see cref="PolyfaceMesh"/> that is a copy of the current instance.
    /// </summary>
    /// <returns>A new <see cref="PolyfaceMesh"/> that is a copy of this instance.</returns>
    public override object Clone()
    {
        PolyfaceMesh entity = new(Vertexes, faces)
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
            //PolyfaceMesh properties
            Flags = Flags
        };

        foreach (XData data in XData.Values)
        {
            entity.XData.Add((XData)data.Clone());
        }

        return entity;
    }

    private void PolyfaceMeshFace_LayerChanged(PolyfaceMeshFace sender, TableObjectChangedEventArgs<Layer> e)
    {
        e.NewValue = OnPolyfaceMeshFaceLayerChangedEvent(e.OldValue, e.NewValue);
    }
}
