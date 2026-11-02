using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Numerics;
using Core.Algorithms;
using Core.Geometry;
using Core.Model;

namespace App.Services;

public static class SurfaceLoader
{
    public static IReadOnlyList<SurfaceObject> Load(string filePath, int resolution)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
        
        string[] lines = File.ReadAllLines(filePath);
        List<SurfaceObject> surfaces = [];

        var index = 0;
        var lineNumber = 0;
        var hasMoreContent = true;

        while (index < lines.Length)
        {
            var controlPoints = new Vector3[4, 4];
            
            for (var row = 0; row < 4; row ++)
            {
                for (var col = 0; col < 4; col++)
                {
                    string? pointLine = ReadNextContentLine(lines, ref index, ref lineNumber);

                    if (pointLine == null)
                    {
                        if (row != 0 || col != 0)
                            throw new FormatException("Unexpected end of file while reading surface.");

                        hasMoreContent = false;
                        break;
                    }

                    string[] values = pointLine.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);

                    if (values.Length != 3)
                        throw new FormatException($"Invalid control point at line {lineNumber}. " +
                                                  $"Expected exactly three coordinates.");

                    float x = ParseCoordinate(values[0], lineNumber);
                    float y = ParseCoordinate(values[1], lineNumber);
                    float z = ParseCoordinate(values[2], lineNumber);

                    controlPoints[row, col] = new Vector3(x, y, z);
                }

                if (!hasMoreContent) break;
            }

            if (!hasMoreContent)
                break;
            
            var surface = new BezierSurface(controlPoints);
            
            var surfaceObject = new SurfaceObject(surface)
            {
                Mesh = SurfaceTriangulator.Triangulate(surface, resolution)
            };
            
            surfaces.Add(surfaceObject);
        }

        if (surfaces.Count == 0)
            throw new FormatException("The file does not contain any surfaces.");

        return surfaces;
    }
    
    // ---

    private static string? ReadNextContentLine(string[] lines, ref int index, ref int lineNumber)
    {
        while (index < lines.Length)
        {
            string line = lines[index].Trim();

            index++;
            lineNumber++;
            
            if (string.IsNullOrWhiteSpace(line))
                continue;
            
            if (line.StartsWith('#'))
                continue;

            return line;
        }

        return null;
    }

    private static float ParseCoordinate(string value, int lineNumber)
    {
        if (!float.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out float result))
            throw new FormatException($"Invalid coordinate '{value}' at line {lineNumber}.");

        return result;
    }
}