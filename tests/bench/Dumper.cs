// Exact, readable dump of any OutSystems record or record list, used by the benchmark and by the
// differential check to prove that two builds of the extension return the same values. It does not use
// the extension: it walks the generated types by reflection and prints every field, including what the
// extension's own XML would hide (decimal scale, DateTime ticks and Kind, null vs empty text, and the
// iteration state of every list: Length, CurrentRowNumber, Bof, Eof, Empty). C# 5.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using OutSystems.HubEdition.RuntimePlatform;
using OutSystems.HubEdition.RuntimePlatform.Db;

public static class Dumper
{
    private static readonly Dictionary<Type, FieldInfo[]> Fields = new Dictionary<Type, FieldInfo[]>();

    public static string Dump(object value)
    {
        StringBuilder sb = new StringBuilder();
        Dump(value, sb, 0);
        return sb.ToString();
    }

    public static void Dump(object value, StringBuilder sb, int depth)
    {
        if (value == null) { sb.Append("null"); return; }
        string s = value as string;
        if (s != null) { Text(s, sb); return; }
        if (value is int) { sb.Append("i:").Append(((int)value).ToString(CultureInfo.InvariantCulture)); return; }
        if (value is long) { sb.Append("l:").Append(((long)value).ToString(CultureInfo.InvariantCulture)); return; }
        if (value is bool) { sb.Append((bool)value ? "b:1" : "b:0"); return; }
        if (value is decimal)
        {
            int[] bits = decimal.GetBits((decimal)value);
            sb.Append("d:").Append(((decimal)value).ToString(CultureInfo.InvariantCulture)).Append("/s").Append((bits[3] >> 16) & 0xFF);
            return;
        }
        if (value is DateTime)
        {
            DateTime d = (DateTime)value;
            sb.Append("t:").Append(d.Ticks.ToString(CultureInfo.InvariantCulture)).Append('/').Append((int)d.Kind);
            return;
        }
        byte[] bytes = value as byte[];
        if (bytes != null) { sb.Append("x:").Append(BitConverter.ToString(bytes)); return; }
        BitArray bitArray = value as BitArray;
        if (bitArray != null) { sb.Append("bits:").Append(bitArray.Length); return; }

        IOSList list = value as IOSList;
        if (list != null)
        {
            RecordList rl = value as RecordList;
            sb.Append("list{len=").Append(list.Length).Append(" row=").Append(list.CurrentRowNumber)
              .Append(" bof=").Append(list.Bof ? 1 : 0).Append(" eof=").Append(list.Eof ? 1 : 0)
              .Append(" empty=").Append(list.Empty ? 1 : 0).Append(" iter=").Append(list.Iterating ? 1 : 0);
            if (rl != null)
            {
                IList<IRecord> data = rl.Data;
                if (data != null)
                {
                    for (int i = 0; i < data.Count; i++)
                    {
                        NewLine(sb, depth + 1);
                        sb.Append('[').Append(i).Append("]=");
                        Dump(data[i], sb, depth + 1);
                    }
                }
                NewLine(sb, depth + 1);
                sb.Append("current=");
                Dump(((IEnumerator)list).Current, sb, depth + 1);
            }
            NewLine(sb, depth);
            sb.Append('}');
            return;
        }

        Type type = value.GetType();
        if (value is IRecord || value is ISimpleRecord)
        {
            sb.Append(type.Name).Append('{');
            foreach (FieldInfo f in FieldsOf(type))
            {
                NewLine(sb, depth + 1);
                sb.Append(f.Name).Append('=');
                Dump(f.GetValue(value), sb, depth + 1);
            }
            NewLine(sb, depth);
            sb.Append('}');
            return;
        }
        sb.Append("?").Append(type.FullName).Append(':').Append(Convert.ToString(value, CultureInfo.InvariantCulture));
    }

    private static FieldInfo[] FieldsOf(Type type)
    {
        lock (Fields)
        {
            FieldInfo[] fields;
            if (!Fields.TryGetValue(type, out fields))
            {
                fields = type.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                // by name, so the dump does not depend on the order reflection returns the fields in
                Array.Sort(fields, delegate(FieldInfo a, FieldInfo b) { return string.CompareOrdinal(a.Name, b.Name); });
                Fields[type] = fields;
            }
            return fields;
        }
    }

    private static void NewLine(StringBuilder sb, int depth)
    {
        sb.Append('\n');
        sb.Append(' ', depth * 2);
    }

    private static void Text(string s, StringBuilder sb)
    {
        sb.Append('"');
        foreach (char c in s)
        {
            if (c == '"' || c == '\\') sb.Append('\\').Append(c);
            else if (c < ' ' || c > '~') sb.Append("\\u").Append(((int)c).ToString("x4", CultureInfo.InvariantCulture));
            else sb.Append(c);
        }
        sb.Append('"');
    }

    /// <summary>SHA-256 of the text (UTF-16 code units, so unpaired surrogates are kept), as hex.</summary>
    public static string Hash(string text)
    {
        if (text == null) return "(null)";
        byte[] bytes = new byte[text.Length * 2];
        for (int i = 0; i < text.Length; i++)
        {
            bytes[2 * i] = (byte)(text[i] & 0xFF);
            bytes[2 * i + 1] = (byte)(text[i] >> 8);
        }
        using (SHA256 sha = SHA256.Create())
        {
            byte[] hash = sha.ComputeHash(bytes);
            StringBuilder sb = new StringBuilder(hash.Length * 2);
            foreach (byte b in hash) sb.Append(b.ToString("x2", CultureInfo.InvariantCulture));
            return sb.ToString();
        }
    }

    /// <summary>A string as a C#-like literal on one line, so two outputs can be compared in a text diff.</summary>
    public static string Literal(string s)
    {
        if (s == null) return "null";
        StringBuilder sb = new StringBuilder(s.Length + 2);
        Text(s, sb);
        return sb.ToString();
    }
}
