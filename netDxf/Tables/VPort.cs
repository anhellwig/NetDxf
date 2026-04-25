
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
using netDxf.Collections;

namespace netDxf.Tables;

/// <summary>
/// Represents a document viewport.
/// </summary>
public class VPort :
    TableObject
{
    private Vector3 direction;
    private double aspectRatio;

    /// <summary>
    /// Default VPort name.
    /// </summary>
    public const string DefaultName = "*Active";

    /// <summary>
    /// Gets the active viewport.
    /// </summary>
    public static VPort Active => new(DefaultName, false);

    /// <summary>
    /// Initializes a new instance of the <see cref="VPort"/> class.
    /// </summary>
    /// <param name="name">Viewport name.</param>
    public VPort(string name)
        : this(name, true)
    {
    }

    internal VPort(string name, bool checkName)
        : base(name, DxfObjectCode.VPort, checkName)
    {
        if (string.IsNullOrEmpty(name))
        {
            throw new ArgumentNullException(nameof(name), "The viewport name should be at least one character long.");
        }

        IsReserved = name.Equals("*Active", StringComparison.OrdinalIgnoreCase);
        ViewCenter = Vector2.Zero;
        SnapBasePoint = Vector2.Zero;
        SnapSpacing = new Vector2(0.5);
        GridSpacing = new Vector2(10.0);
        ViewTarget = Vector3.Zero;
        direction = Vector3.UnitZ;
        ViewHeight = 10;
        aspectRatio = 1.0;
        ShowGrid = true;
        SnapMode = false;
    }

    /// <summary>
    /// Gets or sets the view center point in DCS (Display Coordinate System)
    /// </summary>
    public Vector2 ViewCenter { get; set; }

    /// <summary>
    /// Gets or sets the snap base point in DCS (Display Coordinate System)
    /// </summary>
    public Vector2 SnapBasePoint { get; set; }

    /// <summary>
    /// Gets or sets the snap spacing X and Y.
    /// </summary>
    public Vector2 SnapSpacing { get; set; }

    /// <summary>
    /// Gets or sets the grid spacing X and Y.
    /// </summary>
    public Vector2 GridSpacing { get; set; }

    /// <summary>
    /// Gets or sets the view direction from target point in WCS (World Coordinate System).
    /// </summary>
    public Vector3 ViewDirection
    {
        get => direction;
        set
        {
            direction = Vector3.Normalize(value);
            if (Vector3.IsZero(direction))
            {
                throw new ArgumentException("The direction can not be the zero vector.", nameof(value));
            }
        }
    }

    /// <summary>
    /// Gets or sets the view target point in WCS (World Coordinate System).
    /// </summary>
    public Vector3 ViewTarget { get; set; }

    /// <summary>
    /// Gets or sets the view height.
    /// </summary>
    public double ViewHeight { get; set; }

    /// <summary>
    /// Gets or sets the view aspect ratio (view width/view height).
    /// </summary>
    public double ViewAspectRatio
    {
        get => aspectRatio;
        set
        {
            if (value <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(value), value,
                    "The VPort aspect ratio must be greater than zero.");
            }

            aspectRatio = value;
        }
    }

    /// <summary>
    /// Gets or sets the grid on/off.
    /// </summary>
    public bool ShowGrid { get; set; }

    /// <summary>
    /// Gets or sets the snap mode on/off.
    /// </summary>
    public bool SnapMode { get; set; }

    /// <summary>
    /// Gets the owner of the actual viewport.
    /// </summary>
    public new VPorts Owner
    {
        get => (VPorts)base.Owner;
        internal set => base.Owner = value;
    }

    /// <summary>
    /// Checks if this instance has been referenced by other DxfObjects. 
    /// </summary>
    /// <returns>
    /// Returns true if this instance has been referenced by other DxfObjects, false otherwise.
    /// It will always return false if this instance does not belong to a document.
    /// </returns>
    /// <remarks>
    /// This method returns the same value as the HasReferences method that can be found in the <see cref="TableObjects{T}"/> class.
    /// </remarks>
    public override bool HasReferences()
    {
        return Owner != null && Owner.HasReferences(Name);
    }

    /// <summary>
    /// Gets the list of DxfObjects referenced by this instance.
    /// </summary>
    /// <returns>
    /// A list of DxfObjectReference that contains the DxfObject referenced by this instance and the number of times it does.
    /// It will return null if this instance does not belong to a document.
    /// </returns>
    /// <remarks>
    /// This method returns the same list as the GetReferences method that can be found in the <see cref="TableObjects{T}"/> class.
    /// </remarks>
    public override List<DxfObjectReference> GetReferences()
    {
        return Owner?.GetReferences(Name);
    }

    /// <summary>
    /// Creates a new <see cref="VPort"/> that is a copy of the current instance.
    /// </summary>
    /// <param name="newName">The <see cref="VPort"/> name of the copy.</param>
    /// <returns>A new <see cref="VPort"/> that is a copy of this instance.</returns>
    public override TableObject Clone(string newName)
    {
        VPort copy = new(newName)
        {
            ViewCenter = ViewCenter,
            SnapBasePoint = SnapBasePoint,
            SnapSpacing = SnapSpacing,
            GridSpacing = GridSpacing,
            ViewTarget = ViewTarget,
            ViewDirection = direction,
            ViewHeight = ViewHeight,
            ViewAspectRatio = aspectRatio,
            ShowGrid = ShowGrid
        };

        foreach (XData data in XData.Values)
        {
            copy.XData.Add((XData)data.Clone());
        }

        return copy;
    }

    /// <summary>
    /// Creates a new <see cref="VPort"/> that is a copy of the current instance.
    /// </summary>
    /// <returns>A new <see cref="VPort"/> that is a copy of this instance.</returns>
    public override object Clone()
    {
        return Clone(Name);
    }
}
