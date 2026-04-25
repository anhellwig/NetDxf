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

namespace netDxf.Tables;

/// <summary>
/// Represents the event arguments for the linetype segment change event, which is raised when a linetype segment is added or removed from the line type segment list.
/// </summary>
public class LinetypeSegmentChangeEventArgs :
    EventArgs
{
    /// <summary>
    /// Initializes a new instance of the <see cref="LinetypeSegmentChangeEventArgs"/> class.
    /// </summary>
    /// <param name="item">The item that is being added or removed from the line type segment list.</param>
    public LinetypeSegmentChangeEventArgs(LinetypeSegment item)
    {
        Item = item;
    }

    /// <summary>
    /// Gets the item that is being added or removed from the line type segment list.
    /// </summary>
    public LinetypeSegment Item { get; }
}
