using System;
using System.Collections.Generic;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace App.Domain;

/// <summary>
/// Value converter for LangStr to store as JSON in PostgreSQL.
/// </summary>
public class LangStrConverter : ValueConverter<LangStr, string>
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = false
    };

    public LangStrConverter() : base(
        v => SerializeLangStr(v),
        v => DeserializeLangStr(v))
    {
    }

    private static string SerializeLangStr(LangStr value)
    {
        if (value == null || value.Count == 0)
        {
            return "{}";
        }

        var dict = new Dictionary<string, string>(value);
        return JsonSerializer.Serialize(dict, JsonOptions);
    }

    private static LangStr DeserializeLangStr(string value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return new LangStr();
        }

        try
        {
            var dict = JsonSerializer.Deserialize<Dictionary<string, string>>(value, JsonOptions);
            if (dict == null)
            {
                return new LangStr();
            }

            var langStr = new LangStr();
            foreach (var kvp in dict)
            {
                langStr[kvp.Key] = kvp.Value;
            }
            return langStr;
        }
        catch
        {
            return new LangStr();
        }
    }
}

/// <summary>
/// Value comparer for LangStr to detect changes properly.
/// </summary>
public class LangStrComparer : ValueComparer<LangStr>
{
    public LangStrComparer() : base(
        (v1, v2) => CompareLangStr(v1, v2),
        v => GetHashCode(v),
        v => CopyLangStr(v))
    {
    }

    private static bool CompareLangStr(LangStr? v1, LangStr? v2)
    {
        if (v1 == null && v2 == null)
        {
            return true;
        }

        if (v1 == null || v2 == null)
        {
            return false;
        }

        if (v1.Count != v2.Count)
        {
            return false;
        }

        foreach (var kvp in v1)
        {
            if (!v2.TryGetValue(kvp.Key, out var value) || value != kvp.Value)
            {
                return false;
            }
        }

        return true;
    }

    private static new int GetHashCode(LangStr? v)
    {
        if (v == null)
        {
            return 0;
        }

        var hashCode = new HashCode();
        foreach (var kvp in v)
        {
            hashCode.Add(kvp.Key);
            hashCode.Add(kvp.Value);
        }
        return hashCode.ToHashCode();
    }

    private static LangStr CopyLangStr(LangStr value)
    {
        if (value == null)
        {
            return new LangStr();
        }

        return new LangStr(value);
    }
}
