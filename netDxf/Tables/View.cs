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

public class View :
    TableObject
{
    /// <summary>
    /// Initializes a new instance of the <c>View</c> class.
    /// </summary>
    public View(string name)
        : this(name, true)
    {
    }

    internal View(string name, bool checkName)
        : base(name, DxfObjectCode.View, checkName)
    {
        if (string.IsNullOrEmpty(name))
        {
            throw new ArgumentNullException(nameof(name), "The view name should be at least one character long.");
        }

        IsReserved = false;
        Target = Vector3.Zero;
        Camera = Vector3.UnitZ;
        Height = 1.0;
        Width = 1.0;
        Rotation = 0.0;
        Viewmode = ViewModeFlags.Off;
        Fov = 40.0;
        FrontClippingPlane = 0.0;
        BackClippingPlane = 0.0;
    }

    public Vector3 Target { get; set; }

    public Vector3 Camera { get; set; }

    public double Height { get; set; }

    public double Width { get; set; }

    public double Rotation { get; set; }

    public ViewModeFlags Viewmode { get; set; }

    public double Fov { get; set; }

    public double FrontClippingPlane { get; set; }

    public double BackClippingPlane { get; set; }

    /// <summary>
    /// Gets the owner of the actual view.
    /// </summary>
    public new Views Owner
    {
        get => (Views)base.Owner;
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
    /// This method returns the same value as the HasReferences method that can be found in the TableObjects class.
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
    /// This method returns the same list as the GetReferences method that can be found in the TableObjects class.
    /// </remarks>
    public override List<DxfObjectReference> GetReferences()
    {
        return Owner?.GetReferences(Name);
    }

    /// <summary>
    /// Creates a new View that is a copy of the current instance.
    /// </summary>
    /// <param name="newName">View name of the copy.</param>
    /// <returns>A new View that is a copy of this instance.</returns>
    public override TableObject Clone(string newName)
    {
        View copy = new(newName)
        {
            Target = Target,
            Camera = Camera,
            Height = Height,
            Width = Width,
            Rotation = Rotation,
            Viewmode = Viewmode,
            Fov = Fov,
            FrontClippingPlane = FrontClippingPlane,
            BackClippingPlane = BackClippingPlane
        };

        foreach (XData data in XData.Values)
        {
            copy.XData.Add((XData)data.Clone());
        }

        return copy;
    }

    /// <summary>
    /// Creates a new View that is a copy of the current instance.
    /// </summary>
    /// <returns>A new View that is a copy of this instance.</returns>
    public override object Clone()
    {
        return Clone(Name);
    }
}
