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

namespace netDxf;

/// <summary>
/// Represents the extended data information.
/// </summary>
/// <remarks>
/// Do not store your own data under the ACAD application registry. It is used by some entities to store special data.
/// It might be overwritten when the file is saved. Instead, create a new application registry and store your data there.
/// </remarks>
public class XData :
    ICloneable
{
    /// <summary>
    /// Initialize a new instance of the <c>XData</c> class .
    /// </summary>
    /// <param name="appReg">Name of the application associated with the list of extended data records.</param>
    public XData(ApplicationRegistry appReg)
    {
        ApplicationRegistry = appReg ?? throw new ArgumentNullException(nameof(appReg));
        XDataRecord = [];
    }

    /// <summary>
    /// Gets or sets the name of the application associated with the list of extended data records.
    /// </summary>
    public ApplicationRegistry ApplicationRegistry { get; internal set; }

    /// <summary>
    /// Gets or sets the list of extended data records.
    /// </summary>
    /// <remarks>
    /// This list cannot contain a <see cref="XDataRecord"/> with a <see cref="XDataCode"/> of AppReg, this code is reserved to register the name of the application.
    /// Any record with this code will be omitted.
    /// </remarks>
    public List<XDataRecord> XDataRecord { get; }

    /// <summary>
    /// Converts the value of this instance to its equivalent string representation.
    /// </summary>
    /// <returns>The string representation.</returns>
    public override string ToString()
    {
        return ApplicationRegistry.Name;
    }

    /// <summary>
    /// Creates a new <see cref="XData"/> object that is a copy of the current instance.
    /// </summary>
    /// <returns>A new <see cref="XData"/> object that is a copy of this instance.</returns>
    public object Clone()
    {
        XData xdata = new((ApplicationRegistry)ApplicationRegistry.Clone());
        foreach (XDataRecord record in XDataRecord)
        {
            xdata.XDataRecord.Add(new XDataRecord(record.Code, record.Value));
        }

        return xdata;
    }
}
