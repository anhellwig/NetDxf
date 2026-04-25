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

namespace netDxf.Tables;

/// <summary>
/// Defines classes that can be accessed by name. They are usually part of the DXF TABLE section but can also be part of the OBJECTS section.
/// </summary>
public abstract class TableObject :
    DxfObject,
    ICloneable,
    IComparable,
    IComparable<TableObject>,
    IEquatable<TableObject>
{
    /// <summary>
    /// Represents the method that will handle name change notifications for a <see cref="TableObject"/>.
    /// </summary>
    /// <param name="sender">The table object whose name changed.</param>
    /// <param name="e">The event data containing the old and new names.</param>
    public delegate void NameChangedEventHandler(TableObject sender, TableObjectChangedEventArgs<string> e);

    /// <summary>
    /// Occurs when the name of the table object changes.
    /// </summary>
    public event NameChangedEventHandler NameChanged;

    /// <summary>
    /// Raises the <see cref="NameChanged"/> event.
    /// </summary>
    /// <param name="oldName">The previous name of the table object.</param>
    /// <param name="newName">The new name of the table object.</param>
    protected virtual void OnNameChangedEvent(string oldName, string newName)
    {
        NameChangedEventHandler ae = NameChanged;
        if (ae != null)
        {
            TableObjectChangedEventArgs<string> eventArgs = new(oldName, newName);
            ae(this, eventArgs);
        }
    }

    private static readonly char[] invalidCharacters =
    [
        '\\', '/', ':', '*', '?', '"', '<', '>', '|', ';', ',', '=', '`'
    ];

    private string name;

    /// <summary>
    /// Initializes a new instance of the <see cref="TableObject"/> class.
    /// </summary>
    /// <param name="name">Table name. The following characters \&lt;&gt;/?":;*|,=` are not supported for table object names.</param>
    /// <param name="codeName">Table <see cref="DxfObjectCode">code name</see>.</param>
    /// <param name="checkName">Defines if the table object name needs to be checked for invalid characters.</param>
    protected TableObject(string name, string codeName, bool checkName)
        : base(codeName)
    {
        name = name.Trim();
        if (checkName)
        {
            if (!IsValidName(name))
            {
                throw new ArgumentException(
                    "The name should be at least one character long and the following characters \\<>/?\":;*|,=` are not supported.",
                    nameof(name));
            }
        }

        this.name = name;
        IsReserved = false;
    }

    /// <summary>
    /// Gets the name of the table object.
    /// </summary>
    /// <remarks>Table object names are case insensitive.</remarks>
    public string Name
    {
        get => name;
        set => SetName(value, true);
    }

    /// <summary>
    /// Gets if the table object is reserved and cannot be deleted.
    /// </summary>
    public bool IsReserved { get; internal set; }

    /// <summary>
    /// Gets the array of characters not supported as table object names.
    /// </summary>
    public static char[] InvalidCharacters => invalidCharacters.ToArray();

    /// <summary>
    /// Checks if a string is valid as a table object name.
    /// </summary>
    /// <param name="name">String to check.</param>
    /// <returns>True if the string is valid as a table object name, or false otherwise.</returns>
    public static bool IsValidName(string name)
    {
        if (string.IsNullOrEmpty(name))
        {
            return false;
        }

        return name.IndexOfAny(invalidCharacters) == -1;
    }

    /// <summary>
    /// Checks if this instance has been referenced by other DxfObjects. 
    /// </summary>
    /// <returns>
    /// Returns true if this instance has been referenced by other DxfObjects, false otherwise.
    /// It will always return false if this instance does not belong to a document.
    /// </returns>
    /// <remarks>
    /// This method returns the same value as the HasReferences method that can be found in the <see cref="netDxf.Collections.TableObjects{T}"/> class.
    /// </remarks>
    public abstract bool HasReferences();

    /// <summary>
    /// Gets the list of DxfObjects referenced by this instance.
    /// </summary>
    /// <returns>
    /// A list of DxfObjectReference that contains the DxfObject referenced by this instance and the number of times it does.
    /// It will return null if this instance does not belong to a document.
    /// </returns>
    /// <remarks>
    /// This method returns the same list as the GetReferences method that can be found in the <see cref="netDxf.Collections.TableObjects{T}"/> class.
    /// </remarks>
    public abstract List<DxfObjectReference> GetReferences();

    internal void SetName(string newName, bool checkName)
    {
        // Hack to change the table name without having to check its name.
        // Some invalid characters are used for internal purposes only.
        if (string.IsNullOrEmpty(newName))
        {
            throw new ArgumentNullException(nameof(newName));
        }

        if (IsReserved)
        {
            throw new ArgumentException("Reserved table objects cannot be renamed.", nameof(newName));
        }

        if (string.Equals(name, newName, StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        if (checkName)
        {
            if (!IsValidName(newName))
            {
                throw new ArgumentException(
                    "The following characters \\<>/?\":;*|,=` are not supported for table object names.",
                    nameof(newName));
            }
        }

        OnNameChangedEvent(name, newName);
        name = newName;
    }

    /// <summary>
    /// Converts the value of this instance to its equivalent string representation.
    /// </summary>
    /// <returns>The string representation.</returns>
    public override string ToString()
    {
        return Name;
    }

    /// <summary>
    /// Compares the current TableObject with another TableObject of the same type.
    /// </summary>
    /// <param name="other">A TableObject to compare with this TableObject.</param>
    /// <returns>
    /// An integer that indicates the relative order of the table objects being compared.
    /// The return value has the following meanings: Less than zero: This object is less than the other parameter.
    /// Zero: This object is equal to other. Greater than zero: This object is greater than other.
    /// </returns>
    /// <remarks>If both table objects are no of the same type it will return zero. The comparison is made by their names.</remarks>
    public int CompareTo(object other)
    {
        return CompareTo((TableObject)other);
    }

    /// <summary>
    /// Compares the current <see cref="TableObject"/> with another <see cref="TableObject"/> of the same type.
    /// </summary>
    /// <param name="other">A <see cref="TableObject"/> to compare with this instance.</param>
    /// <returns>
    /// An integer that indicates the relative order of the table objects being compared.
    /// The return value has the following meanings: Less than zero: This object is less than the other parameter.
    /// Zero: This object is equal to other. Greater than zero: This object is greater than other.
    /// </returns>
    /// <remarks>If both table objects are not of the same type it will return zero. The comparison is made by their names.</remarks>
    public int CompareTo(TableObject other)
    {
        if (other == null)
        {
            throw new ArgumentNullException(nameof(other));
        }

        return GetType() == other.GetType() ? string.Compare(Name, other.Name, StringComparison.OrdinalIgnoreCase) : 0;
    }

    /// <summary>
    /// Returns the hash code for this instance.
    /// </summary>
    /// <returns>A 32-bit signed integer that is the hash code for this instance.</returns>
    public override int GetHashCode()
    {
        return Name.GetHashCode();
    }

    ///// <summary>
    ///// Check if the tables are equal.
    ///// </summary>
    ///// <param name="u">TableObject.</param>
    ///// <param name="v">TableObject.</param>
    ///// <returns>True if the two table names are equal, false in any other case.</returns>
    //public static bool operator ==(TableObject u, TableObject v)
    //{
    //    if (ReferenceEquals(u, null) && ReferenceEquals(v, null))
    //        return true;

    //    if (ReferenceEquals(u, null) || ReferenceEquals(v, null))
    //        return false;

    //    return string.Equals(u.Name, v.Name, StringComparison.OrdinalIgnoreCase);
    //}

    ///// <summary>
    ///// Check if the tables are different.
    ///// </summary>
    ///// <param name="u">TableObject.</param>
    ///// <param name="v">TableObject.</param>
    ///// <returns>True if the two table names are different, false in any other case.</returns>
    //public static bool operator !=(TableObject u, TableObject v)
    //{
    //    if (ReferenceEquals(u, null) && ReferenceEquals(v, null))
    //        return false;

    //    if (ReferenceEquals(u, null) || ReferenceEquals(v, null))
    //        return true;

    //    return !string.Equals(u.Name, v.Name, StringComparison.OrdinalIgnoreCase);
    //}

    ///// <summary>
    ///// Check if the first table is lesser than the second.
    ///// </summary>
    ///// <param name="u">TableObject.</param>
    ///// <param name="v">TableObject.</param>
    ///// <returns>True if the first table name is lesser than the second, false in any other case.</returns>
    //public static bool operator <(TableObject u, TableObject v)
    //{
    //    if (ReferenceEquals(u, null) || ReferenceEquals(v, null))
    //        return false;

    //    return string.Compare(u.Name, v.Name, StringComparison.OrdinalIgnoreCase) < 0;
    //}

    ///// <summary>
    ///// Check if first table is greater than the second.
    ///// </summary>
    ///// <param name="u">TableObject.</param>
    ///// <param name="v">TableObject.</param>
    ///// <returns>True if the first table name is greater than the second, false in any other case.</returns>
    //public static bool operator >(TableObject u, TableObject v)
    //{
    //    if (ReferenceEquals(u, null) || ReferenceEquals(v, null))
    //        return false;

    //    return string.Compare(u.Name, v.Name, StringComparison.OrdinalIgnoreCase) > 0;
    //}

    /// <summary>
    /// Check if two <see cref="TableObject"/> are equal.
    /// </summary>
    /// <param name="other">Another <see cref="TableObject"/> to compare to.</param>
    /// <returns>True if two <see cref="TableObject"/> are equal or false in any other case.</returns>
    /// <remarks>
    /// Two TableObjects are considered equals if their names are the same, regardless of their internal values.
    /// This is done this way because in a DXF two TableObjects cannot have the same name.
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

        return Equals((TableObject)other);
    }

    /// <summary>
    /// Check if two <see cref="TableObject"/> are equal.
    /// </summary>
    /// <param name="other">Another <see cref="TableObject"/> to compare to.</param>
    /// <returns>True if two <see cref="TableObject"/> are equal or false in any other case.</returns>
    /// <remarks>
    /// Two TableObjects are considered equals if their names are the same, regardless of their internal values.
    /// This is done this way because in a DXF two TableObjects cannot have the same name.
    /// </remarks>
    public bool Equals(TableObject other)
    {
        if (other == null)
        {
            return false;
        }

        return string.Equals(Name, other.Name, StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Creates a new <see cref="TableObject"/> that is a copy of the current instance.
    /// </summary>
    /// <param name="newName"><see cref="TableObject"/> name of the copy.</param>
    /// <returns>A new <see cref="TableObject"/> that is a copy of this instance.</returns>
    public abstract TableObject Clone(string newName);

    /// <summary>
    /// Creates a new <see cref="TableObject"/> that is a copy of the current instance.
    /// </summary>
    /// <returns>A new <see cref="TableObject"/> that is a copy of this instance.</returns>
    public abstract object Clone();
}
