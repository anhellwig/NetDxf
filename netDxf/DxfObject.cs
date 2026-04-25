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

using netDxf.Collections;
using netDxf.Tables;

namespace netDxf;

/// <summary>
/// Represents the base class for all DXF objects.
/// </summary>
public abstract class DxfObject
{
    /// <summary>
    /// Represents the method that handles events when an application registry name is added to a DXF object's XData
    /// collection.
    /// </summary>
    /// <param name="sender">The DXF object to which the application registry name is being added.</param>
    /// <param name="e">An event data object that contains information about the application registry name being added.</param>
    public delegate void XDataAddAppRegEventHandler(DxfObject sender,
        ObservableCollectionEventArgs<ApplicationRegistry> e);

    /// <summary>
    /// Occurs when an application registry name is added to the XData collection.
    /// </summary>
    public event XDataAddAppRegEventHandler XDataAddAppReg;

    /// <summary>
    /// Raises the <see cref="XDataAddAppReg"/> event to notify subscribers that a new application registry name has been added.
    /// </summary>
    /// <param name="item">The application registry name that was added and is associated with the event.</param>
    protected virtual void OnXDataAddAppRegEvent(ApplicationRegistry item)
    {
        XDataAddAppRegEventHandler ae = XDataAddAppReg;
        ae?.Invoke(this, new ObservableCollectionEventArgs<ApplicationRegistry>(item));
    }

    /// <summary>
    /// Represents the method that handles events when an application registry name is removed from the XData collection.
    /// </summary>
    /// <param name="sender">The source <see cref="DxfObject"/> that triggered the event.</param>
    /// <param name="e">An event data object that contains information about the removed application registry name.</param>
    public delegate void XDataRemoveAppRegEventHandler(DxfObject sender,
        ObservableCollectionEventArgs<ApplicationRegistry> e);

    /// <summary>
    /// Occurs when an application registry name is removed from the XData collection.
    /// </summary>
    public event XDataRemoveAppRegEventHandler XDataRemoveAppReg;

    /// <summary>
    /// Raises the <see cref="XDataRemoveAppReg"/> event to notify subscribers that an application registry name has been removed.
    /// </summary>
    /// <param name="item">The application registry name that was removed and is associated with the event.</param>
    protected virtual void OnXDataRemoveAppRegEvent(ApplicationRegistry item)
    {
        XDataRemoveAppRegEventHandler ae = XDataRemoveAppReg;
        ae?.Invoke(this, new ObservableCollectionEventArgs<ApplicationRegistry>(item));
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="DxfObject"/> class.
    /// </summary>
    /// <param name="codename"><see cref="DxfObjectCode">DXF object name</see>.</param>
    protected DxfObject(string codename)
    {
        CodeName = codename;
        Handle = null;
        Owner = null;
        XData = new XDataDictionary();
        XData.AddAppReg += XData_AddAppReg;
        XData.RemoveAppReg += XData_RemoveAppReg;
    }

    /// <summary>
    /// Gets the <see cref="DxfObjectCode">DXF object name</see>.
    /// </summary>
    public string CodeName { get; protected set; }

    /// <summary>
    /// Gets the handle assigned to the DXF object.
    /// </summary>
    /// <remarks>
    /// The handle is a unique hexadecimal number assigned automatically to every DXF object,
    /// that has been added to a <see cref="DxfDocument"/>.
    /// </remarks>
    public string Handle { get; internal set; }

    /// <summary>
    /// Gets the owner of the <see cref="DxfObject"/>.
    /// </summary>
    public DxfObject Owner { get; internal set; }

    /// <summary>
    /// Gets the entity <see cref="XDataDictionary">extended data</see>.
    /// </summary>
    public XDataDictionary XData { get; }

    /// <summary>
    /// Assigns a handle to the object based in a integer counter.
    /// </summary>
    /// <param name="entityNumber">Number to assign to the actual object.</param>
    /// <returns>Next available entity number.</returns>
    /// <remarks>
    /// Some objects might consume more than one handle. This is the case, for example, for polylines that will assign
    /// automatically a handle to each of its vertexes. The entity number will be converted to an hexadecimal number.
    /// </remarks>
    internal virtual long AssignHandle(long entityNumber)
    {
        Handle = entityNumber.ToString("X");
        return entityNumber + 1;
    }

    /// <summary>
    /// Obtains a string that represents the DXF object.
    /// </summary>
    /// <returns>A string representation.</returns>
    public override string ToString()
    {
        return CodeName;
    }

    private void XData_AddAppReg(XDataDictionary sender, ObservableCollectionEventArgs<ApplicationRegistry> e)
    {
        OnXDataAddAppRegEvent(e.Item);
    }

    private void XData_RemoveAppReg(XDataDictionary sender, ObservableCollectionEventArgs<ApplicationRegistry> e)
    {
        OnXDataRemoveAppRegEvent(e.Item);
    }
}
