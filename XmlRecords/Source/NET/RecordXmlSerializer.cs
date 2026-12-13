using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Text;
using System.Xml;
using OutSystems.HubEdition.RuntimePlatform.Db;
using OutSystems.HubEdition.RuntimePlatform;

namespace OutSystems.NssXmlRecords
{
    /// <summary>
    /// Record -> XML in one pass. A record's XML attributes are collected before its start tag is
    /// written, so each one goes on its own element. A value, record or list is left out while it is
    /// written when its ExcludeIfNull says so and it is empty; an element that ends empty is taken back.
    /// The layout is that of the earlier versions: DefaultConfig ExcludeIfNull False gives the
    /// serializer's own text (tabs, CRLF, every special character escaped); True gives the layout of the
    /// ExcludeIfNull clean-up those versions ran (XDocument.ToString(): XmlWriter's indentation and new
    /// lines), without the clean-up.
    /// </summary>
    class RecordXmlSerializer
    {
        private readonly XmlSerializerConfig _config;
        private readonly TypeMapper _mapper;
        private readonly XmlOutput _out;
        // DefaultConfig ExcludeIfNull True: a value element or content of only white space is empty too,
        // as the clean-up of the earlier versions treated it
        private readonly bool _blankIsEmpty;
        private readonly bool _indent;
        private readonly HashSet<string> _validNames = new HashSet<string>(StringComparer.Ordinal);
        // where an Integer, Long Integer or date is written before it goes to the output (PERF-02)
        private readonly char[] _chars = new char[24];

        public RecordXmlSerializer(XmlSerializerConfig config)
        {
            _config = config;
            _mapper = config.TypeMapper;
            STDefaultXmlConfigStructure defaults = config.GetDefaultConfig();
            _blankIsEmpty = defaults.ssExcludeIfNull;
            _indent = defaults.ssIndentation;
            _out = new XmlOutput(defaults.ssExcludeIfNull, defaults.ssIndentation);
        }

        /// <summary>The XML of one record (RecordToXml).</summary>
        public string SerializeRecord(IRecord rec)
        {
            WriteGivenRecord(rec);
            return _out.ToString();
        }

        /// <summary>
        /// The XML of a list's records (RecordListToXml): inside a &lt;RecordList&gt; element, or side by
        /// side. Every record is written, also an empty one.
        /// </summary>
        public string SerializeList(RecordList recordList, bool addRootNode)
        {
            if (addRootNode)
            {
                if (_out.Formatted)
                    _out.StartElement("RecordList", null);
                else
                {
                    // the serializer's own layout has the root node's lines end with Environment.NewLine
                    _out.Append(_indent ? "<RecordList>" + Environment.NewLine : "<RecordList>");
                    _out.BaseDepth = 1;
                }
            }

            recordList.Reset();
            recordList.StartIteration();
            try
            {
                bool first = true;
                while (!recordList.Eof)
                {
                    // records side by side in the formatted layout: one formatted record per line (KI-01)
                    if (!first && !addRootNode && _out.Formatted && _indent)
                        _out.Append(Environment.NewLine);
                    WriteGivenRecord(recordList.Current as IRecord);
                    first = false;
                    recordList.Advance();
                }
            }
            finally
            {
                recordList.EndIteration();
            }

            if (addRootNode)
            {
                if (_out.Formatted)
                    _out.EndElement(false);
                else
                    _out.Append(_indent ? "</RecordList>" + Environment.NewLine : "</RecordList>");
            }
            return _out.ToString();
        }

        // ------------------------------------------------------------------ records

        /// <summary>A record about to be written, with its configuration.</summary>
        private sealed class OpenRecord
        {
            public string Name;            // the structure's or entity's name
            // the name of its element without an EffectiveName: Name, or the entity's name (Invoice) of an
            // entity-typed record (EN<Name>EntityRecord, named InvoiceEntityRecord) (KI-60)
            public string ElementName;
            public string Hierarchy;       // "/Parent/Name": the parent part of its nested records' config keys
            public ISimpleRecord Structure;
            public XmlSerializerAttributeConfig Config;
            // its attributes, with how each one is written (FieldLayout: the attribute's name, the WriteTag
            // of its element or XML attribute, and its Shape)
            public FieldLayout[] Fields;
        }

        private OpenRecord Open(IRecord rec, string parentHierarchy)
        {
            // Required for database entities
            rec = rec.Duplicate();

            string recName;
            ISimpleRecord structValue;
            _mapper.GetSimpleRecordInfo(rec, out recName, out structValue);
            OpenRecord r = Open(recName, structValue, parentHierarchy);
            // an entity-typed variable or list is written with its entity's name; its config is still
            // looked up under both names (KI-80)
            string entityName = RecordMaps.Record(rec.GetType()).EntityName;
            if (entityName != null)
                r.ElementName = entityName;
            return r;
        }

        private OpenRecord Open(string recName, ISimpleRecord structValue, string parentHierarchy)
        {
            OpenRecord r = new OpenRecord();
            r.Name = recName;
            r.ElementName = recName;
            r.Structure = structValue;
            r.Hierarchy = parentHierarchy + "/" + recName;
            r.Config = _config.GetConfig(r.Hierarchy);
            // the structure's attributes are known once per type, their layout once per config (PERF-01)
            r.Fields = r.Config.Layout(RecordMaps.Structure(structValue.GetType())).Fields;
            return r;
        }

        /// <summary>
        /// Writes a record as its own element (named by EffectiveName, with its Namespace). False when it
        /// was left out: empty, and leaveOutIfEmpty.
        /// </summary>
        private bool WriteRecordElement(IRecord rec, string parentHierarchy, bool leaveOutIfEmpty)
        {
            return WriteRecordElement(Open(rec, parentHierarchy), leaveOutIfEmpty);
        }

        private bool WriteRecordElement(OpenRecord r, bool leaveOutIfEmpty)
        {
            string name = string.IsNullOrEmpty(r.Config.EffectiveName) ? r.ElementName : r.Config.EffectiveName;
            CheckName(name, "the element of record '" + r.Name + "' (its EffectiveName in XmlConfig, or the structure's name)");

            List<KeyValuePair<string, string>> attributes = new List<KeyValuePair<string, string>>();
            if (!string.IsNullOrEmpty(r.Config.Namespace))
            {
                CheckCharacters(r.Config.Namespace, "The Namespace of record '" + r.Name + "'");
                attributes.Add(new KeyValuePair<string, string>("xmlns", r.Config.Namespace));
            }
            CollectXmlAttributes(r, name, attributes);

            _out.StartElement(name, attributes);
            WriteElements(r);
            return _out.EndElement(leaveOutIfEmpty);
        }

        /// <summary>
        /// A record given to the action (RecordToXml, or an item of RecordListToXml's list): always written.
        /// With DefaultConfig AllStructures True, a record with two or more structures or entities is
        /// written as one element named after the record (RCOrderCustomerRecord: OrderCustomer, or its
        /// EffectiveName, with its Namespace) that holds each structure's element, in the order of the
        /// record's fields, written as the structure alone would be, with the config keys
        /// OrderCustomer/Order, Order (FEAT-07). An empty structure is left out when the ExcludeIfNull of
        /// the wrapper's AttributeXmlConfig named after it (without one, DefaultConfig's) is True, as an
        /// empty nested record is.
        /// </summary>
        private void WriteGivenRecord(IRecord rec)
        {
            RecordMap wrapper = rec == null ? null : _mapper.Wrapper(rec.GetType());
            if (wrapper == null)
            {
                WriteRecordElement(rec, string.Empty, false);
                return;
            }

            // Required for database entities
            rec = rec.Duplicate();
            string hierarchy = "/" + wrapper.RecordName;
            XmlSerializerAttributeConfig config = _config.GetConfig(hierarchy);
            string name = string.IsNullOrEmpty(config.EffectiveName) ? wrapper.RecordName : config.EffectiveName;
            CheckName(name, "the element of record '" + wrapper.RecordName + "' (its EffectiveName in XmlConfig, or the record's name)");

            List<KeyValuePair<string, string>> attributes = null;
            if (!string.IsNullOrEmpty(config.Namespace))
            {
                CheckCharacters(config.Namespace, "The Namespace of record '" + wrapper.RecordName + "'");
                attributes = new List<KeyValuePair<string, string>>();
                attributes.Add(new KeyValuePair<string, string>("xmlns", config.Namespace));
            }

            _out.StartElement(name, attributes);
            foreach (StructureMember structure in wrapper.Structures)
            {
                ISimpleRecord value = (ISimpleRecord)structure.Field.GetValue(rec);
                WriteRecordElement(Open(structure.Name, value, hierarchy), config.ExcludeIfNull(structure.Name));
            }
            _out.EndElement(false);
        }

        /// <summary>
        /// Writes a nested record in Sequence mode: its attributes go straight into the element of the
        /// attribute that holds it, and its own XML attributes on that element. Its EffectiveName and
        /// Namespace are not used.
        /// </summary>
        private bool WriteRecordInSequence(string tag, IRecord rec, string parentHierarchy, bool leaveOutIfEmpty)
        {
            OpenRecord r = Open(rec, parentHierarchy);
            List<KeyValuePair<string, string>> attributes = new List<KeyValuePair<string, string>>();
            CollectXmlAttributes(r, tag, attributes);

            _out.StartElement(tag, attributes);
            WriteElements(r);
            return _out.EndElement(leaveOutIfEmpty);
        }

        /// <summary>The record's attributes written as XML attributes, in the order of the structure.</summary>
        private void CollectXmlAttributes(OpenRecord r, string elementName, List<KeyValuePair<string, string>> attributes)
        {
            foreach (FieldLayout f in r.Fields)
            {
                if (f.Shape != FieldShape.XmlAttribute)
                    continue;
                string text;
                if (Value(r, f, out text) != Outcome.Write)
                    continue;
                CheckName(f.WriteTag, "the XML attribute of attribute '" + f.Name + "' of record '" + r.Name + "' (its AttributeName in XmlConfig, without the AttributePrefix)");

                int at = attributes.Count;
                for (int i = 0; i < attributes.Count; i++)
                {
                    if (attributes[i].Key == f.WriteTag)
                        throw new ApplicationException("Record '" + r.Name + "' would write the XML attribute '" + f.WriteTag + "' twice on element '" + elementName + "'. Check the AttributeName of attribute '" + f.Name + "' in XmlConfig.");
                    // before the namespace declaration, where the earlier versions put it
                    if (at == attributes.Count && attributes[i].Key == "xmlns")
                        at = i;
                }
                attributes.Insert(at, new KeyValuePair<string, string>(f.WriteTag, text));
            }
        }

        /// <summary>The record's attributes written inside its element, in the order of the structure.</summary>
        private void WriteElements(OpenRecord r)
        {
            foreach (FieldLayout f in r.Fields)
            {
                switch (f.Shape)
                {
                    case FieldShape.XmlAttribute:
                        break;

                    case FieldShape.Content:
                    {
                        string text;
                        Outcome outcome = Value(r, f, out text);
                        // Formatted, content of only XML white space is kept only next to other text,
                        // as a parser kept it from the earlier versions' text. Blank content is written,
                        // but doesn't make the element non-empty.
                        if (outcome != Outcome.Null)
                            _out.Content(text, outcome == Outcome.Write, !IsXmlWhiteSpace(text));
                        break;
                    }

                    case FieldShape.Element:
                    {
                        object val = f.Map.Field.GetValue(r.Structure);
                        // An Integer, a Long Integer, or a date in a default format, with no NullableValue
                        // (or an empty one, which none of them matches): its characters, without a string
                        // (PERF-02). They are never blank and need no check or escaping.
                        if (string.IsNullOrEmpty(f.NullValue))
                        {
                            int length = _mapper.ValueChars(val, _chars);
                            if (length > 0)
                            {
                                CheckName(f.WriteTag, "the element of attribute '" + f.Name + "' of record '" + r.Name + "' (its AttributeName in XmlConfig)");
                                _out.ValueElement(f.WriteTag, _chars, length);
                                break;
                            }
                        }
                        string text;
                        Outcome outcome = Value(r, f, val, out text);
                        if (outcome == Outcome.Write)
                        {
                            CheckName(f.WriteTag, "the element of attribute '" + f.Name + "' of record '" + r.Name + "' (its AttributeName in XmlConfig)");
                            _out.ValueElement(f.WriteTag, text);
                        }
                        else if (outcome == Outcome.Blank)
                            _out.LeftOutEmptyElement();
                        break;
                    }

                    case FieldShape.Record:
                    {
                        CheckName(f.WriteTag, "the element of attribute '" + f.Name + "' of record '" + r.Name + "' (its AttributeName in XmlConfig)");
                        IRecord nested = f.Map.Field.GetValue(r.Structure) as IRecord;
                        bool exclude = f.ExcludeIfNull;
                        if (f.RecordMode == ERecordMode.Sequence)
                        {
                            WriteRecordInSequence(f.WriteTag, nested, r.Hierarchy, exclude);
                        }
                        else
                        {
                            _out.StartElement(f.WriteTag, null);
                            WriteRecordElement(nested, r.Hierarchy, exclude);
                            _out.EndElement(exclude);
                        }
                        break;
                    }

                    case FieldShape.RecordList:
                    {
                        RecordList rl = f.Map.Field.GetValue(r.Structure) as RecordList;
                        bool exclude = f.ExcludeIfNull;
                        if (rl.Empty && exclude)
                            break;

                        bool wrapper = f.RecordListMode == ERecordListMode.Child;
                        if (wrapper)
                        {
                            CheckName(f.WriteTag, "the element of attribute '" + f.Name + "' of record '" + r.Name + "' (its AttributeName in XmlConfig)");
                            _out.StartElement(f.WriteTag, null);
                        }

                        rl.Reset();
                        rl.StartIteration();
                        try
                        {
                            while (!rl.Eof)
                            {
                                // an item that is empty is left out like the list it is in
                                WriteRecordElement((IRecord)rl.Current, r.Hierarchy, exclude);
                                rl.Advance();
                            }
                        }
                        finally
                        {
                            rl.EndIteration();
                        }

                        if (wrapper)
                            _out.EndElement(exclude);
                        break;
                    }

                    case FieldShape.BasicList:
                        WriteBasicList(r, f);
                        break;
                }
            }
        }

        /// <summary>
        /// A list of a basic type (a Text List). RecordListMode Child: an &lt;Item&gt; element per item inside
        /// the attribute's element; Sequence: the attribute's element once per item. Each item is written
        /// with its value's text, also when it is empty. An empty list is left out like an empty record
        /// list: when its ExcludeIfNull is True.
        /// </summary>
        private void WriteBasicList(OpenRecord r, FieldLayout f)
        {
            IOSList list = f.Map.Field.GetValue(r.Structure) as IOSList;
            bool empty = list == null || list.Empty;
            bool exclude = f.ExcludeIfNull;
            if (empty && exclude)
                return;

            CheckName(f.WriteTag, "the element of attribute '" + f.Name + "' of record '" + r.Name + "' (its AttributeName in XmlConfig)");
            bool wrapper = f.RecordListMode == ERecordListMode.Child;
            if (wrapper)
                _out.StartElement(f.WriteTag, null);

            if (!empty)
            {
                IEnumerator items = list;
                items.Reset();
                list.StartIteration();
                try
                {
                    int index = 0;
                    while (!list.Eof)
                    {
                        index++;
                        string text = _mapper.ValueText(items.Current);
                        CheckCharacters(text, "Item " + index.ToString(CultureInfo.InvariantCulture) + " of attribute '" + f.Name + "' of record '" + r.Name + "'");
                        _out.ValueElement(wrapper ? ItemElement : f.WriteTag, text);
                        list.Advance();
                    }
                }
                finally
                {
                    list.EndIteration();
                }
            }

            if (wrapper)
                _out.EndElement(exclude);
        }

        /// <summary>The element of an item of a basic-type list in RecordListMode Child.</summary>
        internal const string ItemElement = "Item";

        // ------------------------------------------------------------------ values

        private enum Outcome
        {
            Write,
            /// <summary>Left out: equal to its NullableValue, and its ExcludeIfNull is True.</summary>
            Null,
            /// <summary>
            /// Only white space (DefaultConfig ExcludeIfNull True), and its ExcludeIfNull is True: an element
            /// is left out; content is written but doesn't make its element non-empty.
            /// </summary>
            Blank
        }

        /// <summary>A basic attribute's text, and whether it is written.</summary>
        private Outcome Value(OpenRecord r, FieldLayout f, out string text)
        {
            return Value(r, f, f.Map.Field.GetValue(r.Structure), out text);
        }

        private Outcome Value(OpenRecord r, FieldLayout f, object val, out string text)
        {
            text = _mapper.ValueText(val);

            if (f.ExcludeIfNull)
            {
                if (IsNullableValue(val, text, f.NullValue))
                    return Outcome.Null;
                if (_blankIsEmpty && f.Shape == FieldShape.Element && IsBlank(text))
                    return Outcome.Blank;
                if (_blankIsEmpty && f.Shape == FieldShape.Content && IsBlank(text))
                {
                    CheckCharacters(text, "The value of attribute '" + f.Name + "' of record '" + r.Name + "'");
                    return Outcome.Blank;
                }
            }

            CheckCharacters(text, "The value of attribute '" + f.Name + "' of record '" + r.Name + "'");
            return Outcome.Write;
        }

        /// <summary>
        /// The NullableValue matches the text written, the value's invariant .NET text (False, True,
        /// System.Byte[]), or, for a number, its value (0 matches 0.0).
        /// </summary>
        private static bool IsNullableValue(object val, string text, string nullValue)
        {
            if (nullValue == null)
                return false;
            if (text == nullValue)
                return true;
            // An empty NullableValue (the default) matches only empty text: the escaped text and the invariant
            // text of a basic value aren't empty when its text isn't, and an empty number is no number
            if (nullValue.Length == 0 && (val is string || val is int || val is long || val is decimal
                || val is bool || val is DateTime || val is byte[]))
                return false;
            // the text as the ExcludeIfNull False layout writes it (an earlier version compared with it)
            if (text.IndexOfAny(EscapedCharacters) >= 0 && System.Security.SecurityElement.Escape(text) == nullValue)
                return true;
            if (Convert.ToString(val, CultureInfo.InvariantCulture) == nullValue)
                return true;
            if (val is int || val is long || val is decimal)
            {
                decimal number;
                if (decimal.TryParse(nullValue, NumberStyles.Float, CultureInfo.InvariantCulture, out number)
                    && number == Convert.ToDecimal(val, CultureInfo.InvariantCulture))
                    return true;
            }
            return false;
        }

        private static readonly char[] EscapedCharacters = new char[] { '<', '>', '"', '\'', '&' };

        private static bool IsBlank(string text)
        {
            for (int i = 0; i < text.Length; i++)
                if (!char.IsWhiteSpace(text[i])) return false;
            return true;
        }

        /// <summary>Only the white space of XML (space, tab, CR, LF), or empty.</summary>
        private static bool IsXmlWhiteSpace(string text)
        {
            for (int i = 0; i < text.Length; i++)
                if (text[i] != ' ' && text[i] != '\t' && text[i] != '\r' && text[i] != '\n') return false;
            return true;
        }

        /// <summary>An ApplicationException for a character XML 1.0 can't hold (a control character, an unpaired surrogate, U+FFFE, U+FFFF).</summary>
        private static void CheckCharacters(string text, string what)
        {
            for (int i = 0; i < text.Length; i++)
            {
                char c = text[i];
                if (c >= '\u0020' && c <= '\uD7FF') continue;
                if (c == '\t' || c == '\n' || c == '\r') continue;
                if (c >= '\uE000' && c <= '\uFFFD') continue;
                if (char.IsHighSurrogate(c) && i + 1 < text.Length && char.IsLowSurrogate(text[i + 1])) { i++; continue; }
                throw new ApplicationException(what + " has the character U+" + ((int)c).ToString("X4", CultureInfo.InvariantCulture)
                    + " at position " + (i + 1).ToString(CultureInfo.InvariantCulture) + ", which XML 1.0 can't hold.");
            }
        }

        /// <summary>An ApplicationException for a name that isn't an XML name.</summary>
        private void CheckName(string name, string what)
        {
            if (_validNames.Contains(name))
                return;
            try
            {
                XmlConvert.VerifyName(name);
            }
            catch (Exception ex)
            {
                if (!(ex is XmlException || ex is ArgumentException))
                    throw;
                throw new ApplicationException("'" + name + "' is not an XML name, so it can't be " + what + ".");
            }
            _validNames.Add(name);
        }
    }

    /// <summary>
    /// The XML text of one call, in one of the two layouts. Elements are written like an XmlWriter
    /// writes them; one that ends empty can be taken back, since it is the last thing written.
    /// Formatted (DefaultConfig ExcludeIfNull True): what XDocument.ToString() made of the serializer's
    /// text in the earlier versions: XmlWriterSettings' IndentChars and NewLineChars, no indentation
    /// inside an element once text is in it, &lt;a /&gt; for an element whose content was left out, only
    /// &amp; &lt; &gt; escaped in text. Plain (False): tabs and CRLF, the five special characters escaped.
    /// Both write tab, CR and LF in an XML attribute, and CR in text, as character references, and an LF in
    /// text as an LF (the earlier versions wrote NewLineChars, CR LF on Windows, which read back with a CR).
    /// </summary>
    sealed class XmlOutput
    {
        private sealed class Frame
        {
            public string Name;
            public int Depth;
            public int Start;          // where the element begins: taking it back cuts the text here
            public bool Written;       // something was written inside it
            public bool Substance;     // ... that makes it not empty: a value, or an element with a value or XML attributes
            public bool Attributes;    // it has XML attributes other than namespace declarations
            public bool Namespace;     // it has a namespace declaration
            public bool LeftOut;       // something written inside it was taken back
            public bool Mixed;         // formatted: text is written in it or in an element around it, so no more indentation
            public bool InText;        // formatted: the last thing written in it is text (a run of content)
            // formatted: the run of content being written: where it starts, whether it is kept (it is
            // dropped when it is only XML white space, as the clean-up's parser dropped it), and the
            // element's state before it
            public int RunStart;
            public bool RunKept;
            public bool SavedMixed, SavedWritten, SavedSubstance;
        }

        private readonly StringBuilder _sb = new StringBuilder();
        private readonly List<Frame> _open = new List<Frame>();
        private readonly bool _formatted;
        private readonly bool _indent;
        private readonly string _newLine;
        private readonly string _indentChars;

        /// <summary>The depth of a record written outside any element (plain layout inside &lt;RecordList&gt;).</summary>
        public int BaseDepth;

        public XmlOutput(bool formatted, bool indent)
        {
            _formatted = formatted;
            _indent = indent;
            if (formatted)
            {
                // what XDocument.ToString() writes with
                XmlWriterSettings settings = new XmlWriterSettings();
                _newLine = settings.NewLineChars;
                _indentChars = settings.IndentChars;
            }
            else
            {
                _newLine = "\r\n";
                _indentChars = "\t";
            }
        }

        public bool Formatted { get { return _formatted; } }

        public override string ToString()
        {
            return _sb.ToString();
        }

        public void Append(string text)
        {
            _sb.Append(text);
        }

        private Frame Top
        {
            get { return _open.Count == 0 ? null : _open[_open.Count - 1]; }
        }

        private void Indent(int depth)
        {
            for (int i = 0; i < depth; i++)
                _sb.Append(_indentChars);
        }

        /// <summary>Writes what goes before a child element of parent; returns where the child begins.</summary>
        private int BeforeElement(Frame parent, int depth)
        {
            if (!_formatted)
            {
                int start = _sb.Length;
                if (_indent) Indent(depth);
                return start;
            }
            if (parent != null)
                EndRun(parent, true);
            int begin = _sb.Length;
            if (_indent && parent != null && !parent.Mixed)
            {
                _sb.Append(_newLine);
                Indent(depth);
            }
            return begin;
        }

        public void StartElement(string name, List<KeyValuePair<string, string>> attributes)
        {
            Frame parent = Top;
            Frame f = new Frame();
            f.Name = name;
            f.Depth = parent == null ? BaseDepth : parent.Depth + 1;
            f.Start = BeforeElement(parent, f.Depth);
            f.Mixed = parent != null && parent.Mixed;

            _sb.Append('<').Append(name);
            if (attributes != null)
            {
                foreach (KeyValuePair<string, string> a in attributes)
                {
                    if (a.Key == "xmlns" || a.Key.StartsWith("xmlns:", StringComparison.Ordinal))
                        f.Namespace = true;
                    else
                        f.Attributes = true;
                    _sb.Append(' ').Append(a.Key).Append("=\"");
                    AppendAttributeValue(a.Value);
                    _sb.Append('"');
                }
            }
            _sb.Append('>');
            if (!_formatted && _indent)
                _sb.Append(_newLine);
            _open.Add(f);
        }

        /// <summary>
        /// Ends the element. An empty one (nothing of substance in it, no XML attributes, no namespace) is
        /// taken back when leaveOutIfEmpty; returns false then.
        /// </summary>
        public bool EndElement(bool leaveOutIfEmpty)
        {
            Frame f = Top;
            _open.RemoveAt(_open.Count - 1);
            Frame parent = Top;

            if (leaveOutIfEmpty && !f.Substance && !f.Attributes && !f.Namespace)
            {
                _sb.Length = f.Start;
                if (parent != null)
                    parent.LeftOut = true;
                return false;
            }

            bool inText = _formatted && EndRun(f, false);
            if (!_formatted)
            {
                if (_indent) Indent(f.Depth);
                _sb.Append("</").Append(f.Name).Append('>');
                if (_indent) _sb.Append(_newLine);
            }
            else if (!f.Written)
            {
                // <a />: nothing was in it, or what was is gone. An element with XML attributes whose
                // content was never written keeps its end tag, as the clean-up kept it.
                if (f.LeftOut || !(f.Attributes || f.Namespace))
                {
                    _sb.Length--;
                    _sb.Append(" />");
                }
                else
                    _sb.Append("</").Append(f.Name).Append('>');
            }
            else
            {
                if (inText)
                {
                    // the white space the serializer's text had before the end tag
                    if (_indent) _sb.Append('\t', f.Depth);
                }
                else if (!f.Mixed && _indent)
                {
                    _sb.Append(_newLine);
                    Indent(f.Depth);
                }
                _sb.Append("</").Append(f.Name).Append('>');
            }

            if (parent != null)
            {
                parent.Written = true;
                if (f.Substance || f.Attributes)
                    parent.Substance = true;
            }
            return true;
        }

        /// <summary>An element holding a value: &lt;name&gt;text&lt;/name&gt;.</summary>
        public void ValueElement(string name, string text)
        {
            Frame parent = Top;
            BeforeElement(parent, parent.Depth + 1);
            _sb.Append('<').Append(name).Append('>');
            AppendText(text);
            _sb.Append("</").Append(name).Append('>');
            if (!_formatted && _indent)
                _sb.Append(_newLine);
            parent.Written = true;
            parent.Substance = true;
        }

        /// <summary>An element holding a value whose characters need no escaping (digits, '-', 'T', ':').</summary>
        public void ValueElement(string name, char[] chars, int length)
        {
            Frame parent = Top;
            BeforeElement(parent, parent.Depth + 1);
            _sb.Append('<').Append(name).Append('>');
            _sb.Append(chars, 0, length);
            _sb.Append("</").Append(name).Append('>');
            if (!_formatted && _indent)
                _sb.Append(_newLine);
            parent.Written = true;
            parent.Substance = true;
        }

        /// <summary>A value element that the earlier versions wrote and their clean-up removed (only white space).</summary>
        public void LeftOutEmptyElement()
        {
            Frame parent = Top;
            if (_formatted)
                EndRun(parent, true);
            parent.LeftOut = true;
        }

        /// <summary>
        /// Formatted: ends the run of content in f, if any, before an element (beforeElement) or the end
        /// tag. A run of only XML white space is taken back. Returns whether a run is kept and open: its
        /// white space before an element is written here, before the end tag by the caller.
        /// </summary>
        private bool EndRun(Frame f, bool beforeElement)
        {
            if (!f.InText)
                return false;
            if (!f.RunKept)
            {
                _sb.Length = f.RunStart;
                f.InText = false;
                f.Mixed = f.SavedMixed;
                f.Written = f.SavedWritten;
                f.Substance = f.SavedSubstance;
                return false;
            }
            if (beforeElement)
            {
                // the white space the serializer's text had before the element: part of the text
                if (_indent) _sb.Append('\t', f.Depth + 1);
                f.InText = false;
            }
            return true;
        }

        /// <summary>
        /// Text content of the current element (a content attribute). substance: it makes the element
        /// not empty. keep (formatted): it keeps its run of text even if the rest of the run is only white
        /// space.
        /// </summary>
        public void Content(string text, bool substance, bool keep)
        {
            Frame f = Top;
            if (_formatted)
            {
                if (!f.InText)
                {
                    f.RunStart = _sb.Length;
                    f.RunKept = false;
                    f.SavedMixed = f.Mixed;
                    f.SavedWritten = f.Written;
                    f.SavedSubstance = f.Substance;
                    // the serializer's text had the content on its own line, indented with tabs; once it
                    // is text, that white space is part of it
                    if (_indent) _sb.Append(_newLine);
                    f.InText = true;
                }
                if (_indent) _sb.Append('\t', f.Depth + 1);
                AppendText(text);
                if (_indent) _sb.Append(_newLine);
                if (keep) f.RunKept = true;
                f.Mixed = true;
            }
            else
            {
                if (_indent) Indent(f.Depth + 1);
                AppendText(text);
                if (_indent) _sb.Append(_newLine);
            }
            f.Written = true;
            if (substance) f.Substance = true;
        }

        private void AppendText(string text)
        {
            for (int i = 0; i < text.Length; i++)
            {
                char c = text[i];
                switch (c)
                {
                    case '&': _sb.Append("&amp;"); break;
                    case '<': _sb.Append("&lt;"); break;
                    case '>': _sb.Append("&gt;"); break;
                    case '"': if (_formatted) _sb.Append(c); else _sb.Append("&quot;"); break;
                    case '\'': if (_formatted) _sb.Append(c); else _sb.Append("&apos;"); break;
                    // a parser reads a CR, or a CR LF, as LF: the reference keeps it
                    case '\r': _sb.Append("&#13;"); break;
                    // an LF in a value stays an LF: Environment.NewLine (CR LF on Windows) would add a CR
                    // to the value, which the reader keeps
                    case '\n': _sb.Append(c); break;
                    default: _sb.Append(c); break;
                }
            }
        }

        private void AppendAttributeValue(string text)
        {
            for (int i = 0; i < text.Length; i++)
            {
                char c = text[i];
                switch (c)
                {
                    case '&': _sb.Append("&amp;"); break;
                    case '<': _sb.Append("&lt;"); break;
                    case '>': _sb.Append("&gt;"); break;
                    case '"': _sb.Append("&quot;"); break;
                    case '\'': if (_formatted) _sb.Append(c); else _sb.Append("&apos;"); break;
                    // a parser reads a tab, CR or LF in an attribute as a space: the reference keeps it
                    case '\t': _sb.Append("&#9;"); break;
                    case '\n': _sb.Append("&#10;"); break;
                    case '\r': _sb.Append("&#13;"); break;
                    default: _sb.Append(c); break;
                }
            }
        }
    }
}
