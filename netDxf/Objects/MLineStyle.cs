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
using netDxf.Tables;

namespace netDxf.Objects;

/// <summary>
/// Represents as MLine style.
/// </summary>
public class MLineStyle :
    TableObject
{
    public delegate void MLineStyleElementAddedEventHandler(MLineStyle sender, MLineStyleElementChangeEventArgs e);

    public event MLineStyleElementAddedEventHandler MLineStyleElementAdded;

    protected virtual void OnMLineStyleElementAddedEvent(MLineStyleElement item)
    {
        MLineStyleElementAddedEventHandler ae = MLineStyleElementAdded;
        ae?.Invoke(this, new MLineStyleElementChangeEventArgs(item));
    }

    public delegate void MLineStyleElementRemovedEventHandler(MLineStyle sender, MLineStyleElementChangeEventArgs e);

    public event MLineStyleElementRemovedEventHandler MLineStyleElementRemoved;

    protected virtual void OnMLineStyleElementRemovedEvent(MLineStyleElement item)
    {
        MLineStyleElementRemovedEventHandler ae = MLineStyleElementRemoved;
        ae?.Invoke(this, new MLineStyleElementChangeEventArgs(item));
    }

    public delegate void MLineStyleElementLinetypeChangedEventHandler(MLineStyle sender,
        TableObjectChangedEventArgs<Linetype> e);

    public event MLineStyleElementLinetypeChangedEventHandler MLineStyleElementLinetypeChanged;

    protected virtual Linetype OnMLineStyleElementLinetypeChangedEvent(Linetype oldLinetype, Linetype newLinetype)
    {
        MLineStyleElementLinetypeChangedEventHandler ae = MLineStyleElementLinetypeChanged;
        if (ae != null)
        {
            TableObjectChangedEventArgs<Linetype> eventArgs = new(oldLinetype, newLinetype);
            ae(this, eventArgs);
            return eventArgs.NewValue;
        }

        return newLinetype;
    }

    private string description;
    private AciColor fillColor;
    private double startAngle;
    private double endAngle;

    /// <summary>
    /// Default multiline style name.
    /// </summary>
    public const string DefaultName = "Standard";

    /// <summary>
    /// Gets the default MLine style.
    /// </summary>
    public static MLineStyle Default => new(DefaultName);

    /// <summary>
    /// Initializes a new instance of the <c>MLineStyle</c> class.
    /// </summary>
    /// <param name="name">MLine style name.</param>
    /// <remarks>By default the multiline style has to elements with offsets 0.5 y -0.5.</remarks>
    public MLineStyle(string name)
        : this(name, null, string.Empty)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <c>MLineStyle</c> class.
    /// </summary>
    /// <param name="name">MLine style name.</param>
    /// <param name="description">MLine style description.</param>
    /// <remarks>By default the multiline style has to elements with offsets 0.5 y -0.5.</remarks>
    public MLineStyle(string name, string description)
        : this(name, null, description)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <c>MLineStyle</c> class.
    /// </summary>
    /// <param name="name">MLine style name.</param>
    /// <param name="elements">Elements of the multiline, if null two default elements will be added.</param>
    public MLineStyle(string name, IEnumerable<MLineStyleElement> elements)
        : this(name, elements, string.Empty)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <c>MLineStyle</c> class.
    /// </summary>
    /// <param name="name">MLine style name.</param>
    /// <param name="elements">Elements of the multiline, if null two default elements will be added.</param>
    /// <param name="description">MLine style description (optional).</param>
    public MLineStyle(string name, IEnumerable<MLineStyleElement> elements, string description)
        : base(name, DxfObjectCode.MLineStyle, true)
    {
        if (string.IsNullOrEmpty(name))
        {
            throw new ArgumentNullException(nameof(name),
                "The multiline style name should be at least one character long.");
        }

        Flags = MLineStyleFlags.None;
        this.description = string.IsNullOrEmpty(description) ? string.Empty : description;
        fillColor = AciColor.ByLayer;
        startAngle = 90.0;
        endAngle = 90.0;

        Elements = [];
        Elements.BeforeAddItem += Elements_BeforeAddItem;
        Elements.AddItem += Elements_AddItem;
        Elements.BeforeRemoveItem += Elements_BeforeRemoveItem;
        Elements.RemoveItem += Elements_RemoveItem;
        Elements.AddRange(elements ?? [new MLineStyleElement(0.5), new MLineStyleElement(-0.5)]);
        Elements.Sort(); // the elements list must be ordered

        if (Elements.Count < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(elements), Elements.Count,
                "The elements list must have at least one element.");
        }
    }

    /// <summary>
    /// Gets or sets the MLine style flags.
    /// </summary>
    public MLineStyleFlags Flags { get; set; }

    /// <summary>
    /// Gets or sets the line type description (optional).
    /// </summary>
    public string Description
    {
        get => description;
        set => description = string.IsNullOrEmpty(value) ? string.Empty : value;
    }

    /// <summary>
    /// Gets or sets the MLine fill color.
    /// </summary>
    /// <remarks>
    /// AutoCad2000 DXF version does not support true colors for MLineStyle fill color.
    /// </remarks>
    public AciColor FillColor
    {
        get => fillColor;
        set => fillColor = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Gets or sets the MLine start angle in degrees.
    /// </summary>
    /// <remarks>Valid values range from 10.0 to 170.0 degrees. Default: 90.0.</remarks>
    public double StartAngle
    {
        get => startAngle;
        set
        {
            if (value is < 10.0 or > 170.0)
            {
                throw new ArgumentOutOfRangeException(nameof(value), value,
                    "The MLine style start angle valid values range from 10 to 170 degrees.");
            }

            startAngle = value;
        }
    }

    /// <summary>
    /// Gets or sets the MLine end angle in degrees.
    /// </summary>
    /// <remarks>Valid values range from 10.0 to 170.0 degrees. Default: 90.0.</remarks>
    public double EndAngle
    {
        get => endAngle;
        set
        {
            if (value is < 10.0 or > 170.0)
            {
                throw new ArgumentOutOfRangeException(nameof(value), value,
                    "The MLine style end angle valid values range from 10 to 170 degrees.");
            }

            endAngle = value;
        }
    }

    /// <summary>
    /// Gets the list of elements that make up the multiline.
    /// </summary>
    /// <remarks>
    /// The elements list must be ordered from larger to smaller <see cref="MLineStyleElement.Offset">offset</see> values.
    /// During the initialization process the list will be sorted automatically,
    /// but if new elements are added individually to the list or the offset values of individual elements are modified,
    /// it will have to be sorted manually calling the Sort() method.
    /// </remarks>
    public ObservableCollection<MLineStyleElement> Elements { get; }

    /// <summary>
    /// Gets the owner of the actual multi line style.
    /// </summary>
    public new MLineStyles Owner
    {
        get => (MLineStyles)base.Owner;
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
        if (Owner == null)
        {
            return null;
        }

        return Owner.GetReferences(Name);
    }

    /// <summary>
    /// Creates a new MLineStyle that is a copy of the current instance.
    /// </summary>
    /// <param name="newName">MLineStyle name of the copy.</param>
    /// <returns>A new MLineStyle that is a copy of this instance.</returns>
    public override TableObject Clone(string newName)
    {
        List<MLineStyleElement> copyElements = [];
        foreach (MLineStyleElement e in Elements)
        {
            copyElements.Add((MLineStyleElement)e.Clone());
        }

        MLineStyle copy = new(newName, copyElements)
        {
            Flags = Flags,
            Description = description,
            FillColor = (AciColor)fillColor.Clone(),
            StartAngle = startAngle,
            EndAngle = endAngle,
        };

        foreach (XData data in XData.Values)
        {
            copy.XData.Add((XData)data.Clone());
        }

        return copy;
    }

    /// <summary>
    /// Creates a new MLineStyle that is a copy of the current instance.
    /// </summary>
    /// <returns>A new MLineStyle that is a copy of this instance.</returns>
    public override object Clone()
    {
        return Clone(Name);
    }

    private void Elements_BeforeAddItem(ObservableCollection<MLineStyleElement> sender,
        ObservableCollectionEventArgs<MLineStyleElement> e)
    {
        // null items are not allowed
        if (e.Item == null)
        {
            e.Cancel = true;
        }
        else
        {
            e.Cancel = false;
        }
    }

    private void Elements_AddItem(ObservableCollection<MLineStyleElement> sender,
        ObservableCollectionEventArgs<MLineStyleElement> e)
    {
        OnMLineStyleElementAddedEvent(e.Item);
        e.Item.LinetypeChanged += MLineStyleElement_LinetypeChanged;
    }

    private void Elements_BeforeRemoveItem(ObservableCollection<MLineStyleElement> sender,
        ObservableCollectionEventArgs<MLineStyleElement> e)
    {
    }

    private void Elements_RemoveItem(ObservableCollection<MLineStyleElement> sender,
        ObservableCollectionEventArgs<MLineStyleElement> e)
    {
        OnMLineStyleElementRemovedEvent(e.Item);
        e.Item.LinetypeChanged -= MLineStyleElement_LinetypeChanged;
    }

    private void MLineStyleElement_LinetypeChanged(MLineStyleElement sender, TableObjectChangedEventArgs<Linetype> e)
    {
        e.NewValue = OnMLineStyleElementLinetypeChangedEvent(e.OldValue, e.NewValue);
    }
}
