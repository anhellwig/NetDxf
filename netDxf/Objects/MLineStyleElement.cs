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
using netDxf.Tables;

namespace netDxf.Objects;

/// <summary>
/// Represent each of the elements that make up a MLineStyle.
/// </summary>
public class MLineStyleElement :
    IComparable<MLineStyleElement>,
    ICloneable
{
    /// <summary>
    /// Represents the method that will handle linetype change notifications for an <see cref="MLineStyleElement"/>.
    /// </summary>
    /// <param name="sender">The multiline style element whose linetype changed.</param>
    /// <param name="e">The event data containing the old and new linetypes.</param>
    public delegate void LinetypeChangedEventHandler(MLineStyleElement sender, TableObjectChangedEventArgs<Linetype> e);

    /// <summary>
    /// Occurs when the multiline style element linetype changes.
    /// </summary>
    public event LinetypeChangedEventHandler LinetypeChanged;

    /// <summary>
    /// Raises the <see cref="LinetypeChanged"/> event.
    /// </summary>
    /// <param name="oldLinetype">The previous linetype assigned to the element.</param>
    /// <param name="newLinetype">The new linetype assigned to the element.</param>
    /// <returns>The linetype to assign after the event has been handled.</returns>
    protected virtual Linetype OnLinetypeChangedEvent(Linetype oldLinetype, Linetype newLinetype)
    {
        LinetypeChangedEventHandler ae = LinetypeChanged;
        if (ae != null)
        {
            TableObjectChangedEventArgs<Linetype> eventArgs = new(oldLinetype, newLinetype);
            ae(this, eventArgs);
            return eventArgs.NewValue;
        }

        return newLinetype;
    }

    private AciColor color;
    private Linetype linetype;

    /// <summary>
    /// Initializes a new instance of the <see cref="MLineStyleElement"/> class.
    /// </summary>
    /// <param name="offset">Element offset.</param>
    public MLineStyleElement(double offset)
        : this(offset, AciColor.ByLayer, Linetype.ByLayer)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="MLineStyleElement"/> class.
    /// </summary>
    /// <param name="offset">Element offset.</param>
    /// <param name="color">Element color.</param>
    /// <param name="linetype">Element line type.</param>
    public MLineStyleElement(double offset, AciColor color, Linetype linetype)
    {
        Offset = offset;
        this.color = color;
        this.linetype = linetype;
    }

    /// <summary>
    /// Gets or sets the element offset.
    /// </summary>
    public double Offset { get; set; }

    /// <summary>
    /// Gets or sets the element color.
    /// </summary>
    /// <remarks>
    /// AutoCad2000 DXF version does not support true colors for <see cref="MLineStyleElement"/> color.
    /// </remarks>
    public AciColor Color
    {
        get => color;
        set => color = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Gets or sets the element line type.
    /// </summary>
    public Linetype Linetype
    {
        get => linetype;
        set
        {
            if (value == null)
            {
                throw new ArgumentNullException(nameof(value));
            }

            linetype = OnLinetypeChangedEvent(linetype, value);
        }
    }

    /// <summary>
    /// Compares the current object with another object of the same type.
    /// </summary>
    /// <param name="other">An object to compare with this object.</param>
    /// <returns>
    /// The MLineStyleElements are ordered from larger to smaller offset values.
    /// A 32-bit signed integer that indicates the relative order of the objects being compared.
    /// The return value has the following meanings: Value Meaning Less than zero This object is less than the other parameter.
    /// Zero This object is equal to other. Greater than zero This object is greater than other.
    /// </returns>
    public int CompareTo(MLineStyleElement other)
    {
        if (other == null)
        {
            throw new ArgumentNullException(nameof(other));
        }

        return -Offset.CompareTo(other.Offset);
    }

    /// <summary>
    /// Check if two <see cref="MLineStyleElement"/> are equal.
    /// </summary>
    /// <param name="other">Another <see cref="MLineStyleElement"/> to compare with.</param>
    /// <returns>True if two <see cref="MLineStyleElement"/> are equal or false in any other case.</returns>
    /// <remarks>
    /// Two MLineStyleElement are considered equals if their offsets are the same.
    /// </remarks>
    public override bool Equals(object other)
    {
        if (other == null)
        {
            return false;
        }

        if (GetType() != other.GetType())
        {
            return false;
        }

        return Equals((MLineStyleElement)other);
    }

    /// <summary>
    /// Check if two MLineStyleElement are equal.
    /// </summary>
    /// <param name="other">Another <see cref="MLineStyleElement"/> to compare with.</param>
    /// <returns>True if two MLineStyleElement are equal or false in any other case.</returns>
    /// <remarks>
    /// Two MLineStyleElement are considered equals if their offsets are the same.
    /// </remarks>
    public bool Equals(MLineStyleElement other)
    {
        if (other == null)
        {
            return false;
        }

        return MathHelper.IsEqual(Offset, other.Offset);
    }

    /// <summary>
    /// Returns the hash code for this instance.
    /// </summary>
    /// <returns>A 32-bit signed integer that is the hash code for this instance.</returns>
    public override int GetHashCode()
    {
        return Offset.GetHashCode();
    }

    /// <summary>
    /// Creates a <see cref="MLineStyleElement"/> that is a copy of the current instance.
    /// </summary>
    /// <returns>A new <see cref="MLineStyleElement"/> is a copy of this instance.</returns>
    public object Clone()
    {
        return new MLineStyleElement(Offset)
        {
            Color = (AciColor)Color.Clone(),
            Linetype = (Linetype)linetype.Clone()
        };
    }

    /// <summary>
    /// Converts the value of this instance to its equivalent string representation.
    /// </summary>
    /// <returns>The string representation.</returns>
    public override string ToString()
    {
        return $"{Offset}, color:{color}, line type:{linetype}";
    }
}
