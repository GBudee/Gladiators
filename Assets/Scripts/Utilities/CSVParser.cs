using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text.RegularExpressions;
using UnityEngine;

using static System.Array;

namespace Utilities
{
    public static class CSVParser
    {
        public static bool Parse<T>(string sourcePath, out List<T> target) where T : class, new()
        {
            target = new List<T>();
            
            // Load .csv file
            var textAsset = Resources.Load<TextAsset>(sourcePath);
            if (textAsset == null)
            {
                Debug.LogError($"Can't read TextAsset at path {sourcePath} in Resources.");
                return false;
            }
            
            // Split rows and headers
            string[] rows = textAsset.text.Split("\r\n");
            if (rows.Length == 1) rows = textAsset.text.Split("\n");
            if (rows.Length == 0) return false;
            string[] headers = rows[0].Split(',');
            
            // Prepare setter actions based on property-header name match
            Dictionary<string, System.Action<T, string>> targetSetters = new();
            foreach (var fieldInfo in typeof(T).GetFields())
            {
                int headerIndex = IndexOf(headers, fieldInfo.Name);
                if (headerIndex < 0) continue;
                if (fieldInfo.FieldType == typeof(string))
                {
                    targetSetters.Add(fieldInfo.Name, (t, value) => fieldInfo.SetValue(t, value));
                }
                else if (fieldInfo.FieldType == typeof(int))
                {
                    targetSetters.Add(fieldInfo.Name, (t, value) =>
                    {
                        // Parse int
                        if (string.IsNullOrEmpty(value)) fieldInfo.SetValue(t, 0);
                        else if (int.TryParse(value, out int parsedInt)) fieldInfo.SetValue(t, parsedInt);
                        else Debug.LogError($"Failed to interpret \"{value}\" as int for category: {fieldInfo.Name}.");
                    });
                }
                else if (fieldInfo.FieldType.IsEnum)
                {
                    targetSetters.Add(fieldInfo.Name, (t, value) =>
                    {
                        // Parse enum
                        if (string.IsNullOrEmpty(value)) return;
                        else if (Enum.TryParse(fieldInfo.FieldType, value, out var parsedEnum)) fieldInfo.SetValue(t, parsedEnum);
                        else Debug.LogError($"Failed to interpret \"{value}\" as enum \"{fieldInfo.FieldType}\" for category: {fieldInfo.Name}.");
                    });
                }
                else if (fieldInfo.FieldType == typeof(List<int>))
                {
                    targetSetters.Add(fieldInfo.Name, (t, value) =>
                    {
                        // Parse list of ints
                        List<int> result = new();
                        if (!string.IsNullOrEmpty(value))
                        {
                            if (int.TryParse(value, out int parsedInt)) result.Add(parsedInt);
                            else if (value.StartsWith('\"'))
                            {
                                string[] values = value.Substring(1, value.Length - 2).Split(',');
                                foreach (var element in values)
                                {
                                    if (int.TryParse(element, out parsedInt)) result.Add(parsedInt);
                                    else Debug.LogError($"Failed to interpret \"{value}\" as int inside List for category: {fieldInfo.Name}.");
                                }
                            }
                            else
                            {
                                Debug.LogError($"Failed to interpret \"{value}\" as List<int> for category: {fieldInfo.Name}.");
                            }
                        }
                        
                        fieldInfo.SetValue(t, result);
                    });
                }
                else
                {
                    Debug.LogError($"Field {fieldInfo.Name} matches csv header but is not of type int or string.");
                }
            }
            
            // Parse rows
            int rowIndex = 0;
            foreach (var row in rows)
            {
                if (rowIndex > 0)
                {
                    // Create new target struct
                    T currentTarget = new();
                    target.Add(currentTarget);
                    
                    // Use setters to populate struct
                    string[] rowContents = Regex.Split(row, "[,]{1}(?=(?:[^\"]*\"[^\"]*\")*(?![^\"]*\"))"); // Split on commas not inside quote blocks
                    int columnIndex = 0;
                    foreach (var value in rowContents)
                    {
                        if (targetSetters.TryGetValue(headers[columnIndex], out var setter))
                        {
                            setter(currentTarget, value);
                        }
                        columnIndex++;
                    }
                }
                rowIndex++;
            }
            
            return true;
        }
    }
}