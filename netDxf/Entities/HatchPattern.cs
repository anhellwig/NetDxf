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
using System.Globalization;
using System.IO;
using System.Text;

namespace netDxf.Entities;

/// <summary>
/// Represents a <see cref="Hatch">hatch</see> pattern style.
/// </summary>
public class HatchPattern :
    ICloneable
{
    private double angle;
    private double scale;

    /// <summary>
    /// Initializes a new instance of the <see cref="HatchPattern"/> class.
    /// </summary>
    /// <param name="name">Pattern name, always stored as uppercase.</param>
    public HatchPattern(string name)
        : this(name, null, string.Empty)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="HatchPattern"/> class.
    /// </summary>
    /// <param name="name">Pattern name, always stored as uppercase.</param>
    /// <param name="description">Description of the pattern (optional, this information is not saved in the DXF file). By default it will use the supplied name.</param>
    public HatchPattern(string name, string description)
        : this(name, null, description)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="HatchPattern"/> class.
    /// </summary>
    /// <param name="name">Pattern name, always stored as uppercase.</param>
    /// <param name="lineDefinitions">The definition of the lines that make up the pattern (not applicable in Solid fills).</param>
    public HatchPattern(string name, IEnumerable<HatchPatternLineDefinition> lineDefinitions)
        : this(name, lineDefinitions, string.Empty)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="HatchPattern"/> class.
    /// </summary>
    /// <param name="name">Pattern name, always stored as uppercase.</param>
    /// <param name="lineDefinitions">The definition of the lines that make up the pattern (not applicable in Solid fills).</param>
    /// <param name="description">Description of the pattern (optional, this information is not saved in the DXF file). By default it will use the supplied name.</param>
    public HatchPattern(string name, IEnumerable<HatchPatternLineDefinition> lineDefinitions, string description)
    {
        Name = string.IsNullOrEmpty(name) ? string.Empty : name;
        Description = string.IsNullOrEmpty(description) ? string.Empty : description;
        Style = HatchStyle.Normal;
        Fill = Name == "SOLID" ? HatchFillType.SolidFill : HatchFillType.PatternFill;
        Type = HatchType.UserDefined;
        Origin = Vector2.Zero;
        angle = 0.0;
        scale = 1.0;
        LineDefinitions = lineDefinitions == null ? [] : [..lineDefinitions];
    }

    /// <summary>
    /// Solid hatch pattern.
    /// </summary>
    /// <remarks>The predefined pattern values are based on the acad.pat file of AutoCAD.</remarks>
    public static HatchPattern Solid
    {
        get
        {
            HatchPattern pattern = new("SOLID", "Solid fill") { Type = HatchType.Predefined };
            // this is the pattern line definition for solid fills as defined in the acad.pat, but it is not needed
            //HatchPatternLineDefinition lineDefinition = new HatchPatternLineDefinition
            //                                                {
            //                                                    Angle = 45,
            //                                                    Origin = Vector2.Zero,
            //                                                    Delta = new Vector2(0.0, 0.125)
            //                                                };
            //pattern.LineDefinitions.Add(lineDefinition);
            return pattern;
        }
    }

    /// <summary>
    /// Lines hatch pattern.
    /// </summary>
    /// <remarks>The predefined pattern values are based on the acad.pat file of AutoCAD.</remarks>
    public static HatchPattern Line
    {
        get
        {
            HatchPattern pattern = new("LINE", "Parallel horizontal lines");
            HatchPatternLineDefinition lineDefinition = new()
            {
                Angle = 0,
                Origin = Vector2.Zero,
                Delta = new Vector2(0.0, 0.125)
            };
            pattern.LineDefinitions.Add(lineDefinition);
            pattern.Type = HatchType.Predefined;
            return pattern;
        }
    }

    /// <summary>
    /// Net or squares hatch pattern.
    /// </summary>
    /// <remarks>The predefined pattern values are based on the acad.pat file of AutoCAD.</remarks>
    public static HatchPattern Net
    {
        get
        {
            HatchPattern pattern = new("NET", "Horizontal / vertical grid");

            HatchPatternLineDefinition lineDefinition = new()
            {
                Angle = 0,
                Origin = Vector2.Zero,
                Delta = new Vector2(0.0, 0.125)
            };
            pattern.LineDefinitions.Add(lineDefinition);

            lineDefinition = new HatchPatternLineDefinition
            {
                Angle = 90,
                Origin = Vector2.Zero,
                Delta = new Vector2(0.0, 0.125)
            };
            pattern.LineDefinitions.Add(lineDefinition);
            pattern.Type = HatchType.Predefined;
            return pattern;
        }
    }

    /// <summary>
    /// Dots hatch pattern.
    /// </summary>
    /// <remarks>The predefined pattern values are based on the acad.pat file of AutoCAD.</remarks>
    public static HatchPattern Dots
    {
        get
        {
            HatchPattern pattern = new("DOTS", "A series of dots");
            HatchPatternLineDefinition lineDefinition = new()
            {
                Angle = 0,
                Origin = Vector2.Zero,
                Delta = new Vector2(0.03125, 0.0625),
            };
            lineDefinition.DashPattern.AddRange([0, -0.0625]);
            pattern.LineDefinitions.Add(lineDefinition);
            pattern.Type = HatchType.Predefined;
            return pattern;
        }
    }

    /// <summary>
    /// Gets or sets the hatch pattern name.
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// Gets or sets the hatch description (optional, this information is not saved in the DXF file).
    /// </summary>
    public string Description { get; set; }

    /// <summary>
    /// Gets the hatch style.
    /// </summary>
    /// <remarks>Only normal style is implemented.</remarks>
    public HatchStyle Style { get; internal set; }

    /// <summary>
    /// Gets or sets the hatch pattern type.
    /// </summary>
    public HatchType Type { get; set; }

    /// <summary>
    /// Gets the solid fill flag.
    /// </summary>
    public HatchFillType Fill { get; internal set; }

    /// <summary>
    /// Gets or sets the pattern origin.
    /// </summary>
    public Vector2 Origin { get; set; }

    /// <summary>
    /// Gets or sets the pattern angle in degrees.
    /// </summary>
    public double Angle
    {
        get => angle;
        set => angle = MathHelper.NormalizeAngle(value);
    }

    /// <summary>
    /// Gets or sets the pattern scale (not applicable in Solid fills).
    /// </summary>
    public double Scale
    {
        get => scale;
        set
        {
            if (value <= 0)
                throw new ArgumentOutOfRangeException(nameof(value), value, "The scale can not be zero or less.");
            scale = value;
        }
    }

    /// <summary>
    /// Gets the definition of the lines that make up the pattern (not applicable in Solid fills).
    /// </summary>
    public List<HatchPatternLineDefinition> LineDefinitions { get; }

    /// <summary>
    /// Gets the list of hatch pattern names defined in a PAT file.
    /// </summary>
    /// <param name="file">Hatch pattern definitions file.</param>
    /// <returns>List of hatch pattern names contained in the specified PAT file.</returns>
    public static List<string> NamesFromFile(string file)
    {
        List<string> names = [];
        using StreamReader reader = new(File.Open(file, FileMode.Open, FileAccess.Read, FileShare.ReadWrite), true);
        while (!reader.EndOfStream)
        {
            string line = reader.ReadLine();
            if (line == null)
                throw new FileLoadException("Unknown error reading PAT file.", file);

            // every line type definition starts with '*'
            if (!line.StartsWith("*"))
                continue;

            // reading line type name and description
            int endName = line.IndexOf(',');
            // the first semicolon divides the name from the description that might contain more semicolons
            names.Add(line.Substring(1, endName - 1));
        }

        return names;
    }

    /// <summary>
    /// Creates a new hatch pattern from the definition in a PAT file.
    /// </summary>
    /// <param name="file">PAT file where the definition is located.</param>
    /// <param name="patternName">Name of the pattern definition that wants to be read (ignore case).</param>
    /// <returns>A Hatch pattern as defined in the PAT file.</returns>
    public static HatchPattern Load(string file, string patternName)
    {
        HatchPattern pattern = null;

        using StreamReader reader = new(File.Open(file, FileMode.Open, FileAccess.Read, FileShare.ReadWrite), true);
        while (!reader.EndOfStream)
        {
            string line = reader.ReadLine();
            if (line == null)
            {
                throw new FileLoadException("Unknown error reading pat file.", file);
            }

            line = line.Trim();

            // every pattern definition starts with '*'
            if (!line.StartsWith("*"))
            {
                continue;
            }

            // reading pattern name and description
            int endName =
                line.IndexOf(
                    ','); // the first semicolon divides the name from the description that might contain more semicolons
            string name = line.Substring(1, endName - 1);
            string description = line.Substring(endName + 1, line.Length - endName - 1);

            // remove start and end spaces
            description = description.Trim();
            if (!name.Equals(patternName, StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            // we have found the pattern name, the next lines of the file contains the pattern definition
            line = reader.ReadLine();
            if (line == null)
            {
                throw new FileLoadException("Unknown error reading PAT file.", file);
            }

            line = line.Trim();

            pattern = new HatchPattern(name, description);

            while (!string.IsNullOrEmpty(line) && !line.StartsWith("*") && !line.StartsWith(";"))
            {
                string[] tokens = line.Split(',');
                if (tokens.Length < 5)
                {
                    throw new FileLoadException("The hatch pattern definition lines must contain at least 5 values.",
                        file);
                }

                double angle = double.Parse(tokens[0], NumberStyles.Float, CultureInfo.InvariantCulture);
                Vector2 origin = new(
                    double.Parse(tokens[1], NumberStyles.Float, CultureInfo.InvariantCulture),
                    double.Parse(tokens[2], NumberStyles.Float, CultureInfo.InvariantCulture));
                Vector2 delta = new(
                    double.Parse(tokens[3], NumberStyles.Float, CultureInfo.InvariantCulture),
                    double.Parse(tokens[4], NumberStyles.Float, CultureInfo.InvariantCulture));

                HatchPatternLineDefinition lineDefinition = new()
                {
                    Angle = angle,
                    Origin = origin,
                    Delta = delta,
                };

                // the rest of the info is optional if it exists define the dash pattern definition
                for (int i = 5; i < tokens.Length; i++)
                    lineDefinition.DashPattern.Add(double.Parse(tokens[i], NumberStyles.Float,
                        CultureInfo.InvariantCulture));

                pattern.LineDefinitions.Add(lineDefinition);
                pattern.Type = HatchType.UserDefined;

                if (reader.EndOfStream)
                {
                    break;
                }

                line = reader.ReadLine();
                if (line == null)
                {
                    throw new FileLoadException("Unknown error reading PAT file.", file);
                }

                line = line.Trim();
            }

            // there is no need to continue parsing the file, the info has been read
            break;
        }

        return pattern;
    }

    /// <summary>
    /// Saves the current linetype to the specified file, if the file does not exist it creates a new one.
    /// </summary>
    /// <param name="file">File where the current linetype will be saved.</param>
    public void Save(string file)
    {
        StringBuilder sb = new();

        sb.AppendLine($"*{Name},{Description}");

        foreach (HatchPatternLineDefinition def in LineDefinitions)
        {
            sb.Append(string.Format("{0},{1},{2},{3},{4}",
                def.Angle.ToString(CultureInfo.InvariantCulture),
                def.Origin.X.ToString(CultureInfo.InvariantCulture),
                def.Origin.Y.ToString(CultureInfo.InvariantCulture),
                def.Delta.X.ToString(CultureInfo.InvariantCulture),
                def.Delta.Y.ToString(CultureInfo.InvariantCulture)));
            foreach (double d in def.DashPattern)
            {
                sb.Append($",{d.ToString(CultureInfo.InvariantCulture)}");
            }

            sb.Append(Environment.NewLine);
        }

        File.AppendAllText(file, sb.ToString());
    }

    /// <summary>
    /// Creates a new <see cref="HatchPattern"/> that is a copy of the current instance.
    /// </summary>
    /// <returns>A new <see cref="HatchPattern"/> that is a copy of this instance.</returns>
    public virtual object Clone()
    {
        HatchPattern copy = new(Name, Description)
        {
            Style = Style,
            Fill = Fill,
            Type = Type,
            Origin = Origin,
            Angle = angle,
            Scale = scale,
        };

        foreach (HatchPatternLineDefinition def in LineDefinitions)
            copy.LineDefinitions.Add((HatchPatternLineDefinition)def.Clone());

        return copy;
    }
}
