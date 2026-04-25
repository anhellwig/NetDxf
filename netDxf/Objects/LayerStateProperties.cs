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
/// Represents the state of the properties of a layer.
/// </summary>
public class LayerStateProperties :
    ICloneable
{
    private string linetype;

    //private string plotStyle;

    /// <summary>
    /// Initializes a new instance of the <see cref="LayerStateProperties"/> class.
    /// </summary>
    /// <param name="name">Name of the layer state properties.</param>
    public LayerStateProperties(string name)
    {
        if (string.IsNullOrEmpty(name))
        {
            throw new ArgumentNullException(nameof(name));
        }

        Name = name;
        Flags = LayerPropertiesFlags.Plot;
        linetype = Linetype.DefaultName;
        Color = AciColor.Default;
        Lineweight = Lineweight.Default;
        Transparency = new Transparency(0);
        //this.plotStyle = "Color_7";
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="LayerStateProperties"/> class.
    /// </summary>
    /// <param name="layer">Layer from which copy the properties.</param>
    public LayerStateProperties(Layer layer)
    {
        Name = layer.Name;
        if (!layer.IsVisible) Flags |= LayerPropertiesFlags.Hidden;
        if (layer.IsFrozen) Flags |= LayerPropertiesFlags.Frozen;
        if (layer.IsLocked) Flags |= LayerPropertiesFlags.Locked;
        if (layer.Plot) Flags |= LayerPropertiesFlags.Plot;
        linetype = layer.Linetype.Name;
        Color = (AciColor)layer.Color.Clone();
        Lineweight = layer.Lineweight;
        Transparency = (Transparency)layer.Transparency.Clone();
        //this.plotStyle = "Color_" + layer.Color.Index;
    }

    /// <summary>
    /// Gets the layer properties name.
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// Layer properties flags.
    /// </summary>
    public LayerPropertiesFlags Flags { get; set; }

    /// <summary>
    /// Layer properties linetype name.
    /// </summary>
    public string LinetypeName
    {
        get => linetype;
        set
        {
            if (string.IsNullOrEmpty(value))
            {
                throw new ArgumentNullException(nameof(value));
            }

            linetype = value;
        }
    }

    /// <summary>
    /// Layer properties color.
    /// </summary>
    public AciColor Color { get; set; }

    /// <summary>
    /// Layer properties lineweight.
    /// </summary>
    public Lineweight Lineweight { get; set; }

    /// <summary>
    /// Layer properties transparency.
    /// </summary>
    public Transparency Transparency { get; set; }

    ///// <summary>
    ///// Layer properties plot style name.
    ///// </summary>
    //public string PlotStyleName
    //{
    //    get { return this.plotStyle; }
    //    set { this.plotStyle = value; }
    //}

    /// <summary>
    /// Copy the layer to the current layer state properties.
    /// </summary>
    /// <param name="layer">Layer from which copy the properties.</param>
    /// <param name="options">Layer properties to copy.</param>
    public void CopyFrom(Layer layer, LayerPropertiesRestoreFlags options)
    {
        if (!string.Equals(Name, layer.Name, StringComparison.OrdinalIgnoreCase))
        {
            throw new ArgumentException("Only a layer with the same name can be copied.", nameof(layer));
        }

        Flags = LayerPropertiesFlags.None;

        if (options.HasFlag(LayerPropertiesRestoreFlags.Hidden))
        {
            if (!layer.IsVisible) Flags |= LayerPropertiesFlags.Hidden;
        }

        if (options.HasFlag(LayerPropertiesRestoreFlags.Frozen))
        {
            if (layer.IsFrozen) Flags |= LayerPropertiesFlags.Frozen;
        }

        if (options.HasFlag(LayerPropertiesRestoreFlags.Locked))
        {
            if (layer.IsLocked) Flags |= LayerPropertiesFlags.Locked;
        }

        if (options.HasFlag(LayerPropertiesRestoreFlags.Plot))
        {
            if (layer.Plot) Flags |= LayerPropertiesFlags.Plot;
        }

        if (options.HasFlag(LayerPropertiesRestoreFlags.Linetype))
        {
            linetype = layer.Linetype.Name;
        }

        if (options.HasFlag(LayerPropertiesRestoreFlags.Color))
        {
            Color = (AciColor)layer.Color.Clone();
        }

        if (options.HasFlag(LayerPropertiesRestoreFlags.Lineweight))
        {
            Lineweight = layer.Lineweight;
        }

        if (options.HasFlag(LayerPropertiesRestoreFlags.Transparency))
        {
            Transparency = (Transparency)layer.Transparency.Clone();
        }
    }

    /// <summary>
    /// Copy the current layer state properties to a layer.
    /// </summary>
    /// <param name="layer">Layer to which copy the properties.</param>
    /// <param name="options">Layer properties to copy.</param>
    public void CopyTo(Layer layer, LayerPropertiesRestoreFlags options)
    {
        if (!string.Equals(Name, layer.Name, StringComparison.OrdinalIgnoreCase))
        {
            throw new ArgumentException("Only a layer with the same name can be copied.", nameof(layer));
        }

        if (options.HasFlag(LayerPropertiesRestoreFlags.Hidden))
        {
            layer.IsVisible = !Flags.HasFlag(LayerPropertiesFlags.Hidden);
        }

        if (options.HasFlag(LayerPropertiesRestoreFlags.Frozen))
        {
            layer.IsFrozen = Flags.HasFlag(LayerPropertiesFlags.Frozen);
        }

        if (options.HasFlag(LayerPropertiesRestoreFlags.Locked))
        {
            layer.IsLocked = Flags.HasFlag(LayerPropertiesFlags.Locked);
        }

        if (options.HasFlag(LayerPropertiesRestoreFlags.Plot))
        {
            layer.Plot = Flags.HasFlag(LayerPropertiesFlags.Plot);
        }

        if (options.HasFlag(LayerPropertiesRestoreFlags.Linetype))
        {
            Linetype line = null;
            if (layer.Owner != null)
            {
                DxfDocument doc = layer.Owner.Owner;
                line = doc.Linetypes[LinetypeName];
            }

            layer.Linetype = line ?? new Linetype(LinetypeName);
        }

        if (options.HasFlag(LayerPropertiesRestoreFlags.Color))
        {
            layer.Color = (AciColor)Color.Clone();
        }

        if (options.HasFlag(LayerPropertiesRestoreFlags.Lineweight))
        {
            layer.Lineweight = Lineweight;
        }

        if (options.HasFlag(LayerPropertiesRestoreFlags.Transparency))
        {
            layer.Transparency = (Transparency)Transparency.Clone();
        }
    }

    /// <summary>
    /// Compares the stored properties with the specified layer.
    /// </summary>
    /// <param name="layer">Layer to compare with.</param>
    /// <returns>If the stored properties are the same as the specified layer it returns true, false otherwise.</returns>
    public bool CompareWith(Layer layer)
    {
        if (!string.Equals(layer.Name, Name, StringComparison.InvariantCultureIgnoreCase))
        {
            return false;
        }

        if (layer.IsVisible != !Flags.HasFlag(LayerPropertiesFlags.Hidden))
        {
            return false;
        }

        if (layer.IsFrozen != Flags.HasFlag(LayerPropertiesFlags.Frozen))
        {
            return false;
        }

        if (layer.IsLocked != Flags.HasFlag(LayerPropertiesFlags.Locked))
        {
            return false;
        }

        if (layer.Plot != Flags.HasFlag(LayerPropertiesFlags.Plot))
        {
            return false;
        }

        if (!string.Equals(layer.Linetype.Name, LinetypeName, StringComparison.InvariantCultureIgnoreCase))
        {
            return false;
        }

        if (!layer.Color.Equals(Color))
        {
            return false;
        }

        if (layer.Lineweight != Lineweight)
        {
            return false;
        }

        if (!layer.Transparency.Equals(Transparency))
        {
            return false;
        }

        return true;
    }

    /// <summary>
    /// Creates a <see cref="LayerStateProperties"/> that is a copy of the current instance.
    /// </summary>
    /// <returns>A new <see cref="LayerStateProperties"/> is a copy of this instance.</returns>
    public object Clone()
    {
        return new LayerStateProperties(Name)
        {
            Flags = Flags,
            LinetypeName = linetype,
            Color = (AciColor)Color.Clone(),
            Lineweight = Lineweight,
            Transparency = (Transparency)Transparency.Clone(),
            //PlotStyleName = this.plotStyle
        };
    }
}
