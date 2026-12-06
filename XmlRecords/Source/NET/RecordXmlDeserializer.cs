using System;
using System.Collections;
using System.Collections.Generic;
using OutSystems.HubEdition.RuntimePlatform.Db;
using System.Reflection;
using System.Xml;
using OutSystems.HubEdition.RuntimePlatform;

namespace OutSystems.NssXmlRecords
{
    class RecordXmlDeserializer
    {
        XmlSerializerConfig _config = null;
        private RecordList _rl;
        // ShowXmlInLogs: when false, an error names the element and its type, never its value
        private readonly bool _showValues;
        // IgnoreXmlDeclarationAndNS: names are matched by their local name (XmlNames)
        private readonly bool _localNames;


        public RecordXmlDeserializer(RecordList rl, XmlSerializerConfig config, bool showValues, bool localNames)
        {
            this._rl = rl;
            this._config = config;
            this._showValues = showValues;
            this._localNames = localNames;
        }

        public void Deserialize(IEnumerable nodes)
        {
            RecordMap wrapper = _config.TypeMapper.AllStructures ? _config.TypeMapper.Wrapper(_rl.Current.GetType()) : null;
            if (wrapper != null)
                DeserializeWrapped(nodes, wrapper);
            else
                this.Deserialize(nodes, _rl, string.Empty, true);
        }

        // DefaultConfig AllStructures True and records with two or more structures or entities (FEAT-07):
        // each record element is the wrapper the writer writes (named after the record, RCOrderCustomerRecord:
        // OrderCustomer, or its EffectiveName), and each structure is read from the wrapper's first child
        // element named after it (its EffectiveName, or Order for ssSTOrder), with the config keys
        // OrderCustomer/Order, Order. A structure without an element keeps its default; other child
        // elements are not read.
        private void DeserializeWrapped(IEnumerable nodes, RecordMap wrapper)
        {
            string hierarchy = "/" + wrapper.RecordName;
            RecordNames names = Names(wrapper.RecordName, _config.GetConfig(hierarchy));
            RecordNames[] structureNames = new RecordNames[wrapper.Structures.Length];
            for (int i = 0; i < structureNames.Length; i++)
            {
                string structureName = wrapper.Structures[i].Name;
                structureNames[i] = Names(structureName, _config.GetConfig(hierarchy + "/" + structureName));
            }

            foreach (XmlNode node in nodes)
            {
                if (!names.Match(node, _localNames))
                    throw new ApplicationException("The current node (" + node.Name + ") does not match the record definition (" + wrapper.RecordName + ")"
                        + (names.Name != wrapper.RecordName ? ", whose EffectiveName is " + names.Name : string.Empty)
                        + ": with DefaultConfig AllStructures True, a record with several structures is read from an element named after the record");

                IRecord rec = _config.TypeMapper.GetEmptyRecord(_rl);
                for (int i = 0; i < structureNames.Length; i++)
                {
                    XmlNode elem = structureNames[i].FirstChild(node, _localNames);
                    if (elem == null)
                        continue;
                    StructureMember structure = wrapper.Structures[i];
                    ISimpleRecord structValue = (ISimpleRecord)structure.Field.GetValue(rec);
                    LoadStructure(structure.Name, structValue, elem, hierarchy);
                    structure.Field.SetValue(rec, structValue);
                }
                _rl.Append(rec);
            }
        }

        private void Deserialize(IEnumerable nodes, RecordList rl, string parentHierarchy, bool validateRecordName)
        {
            _config.TypeMapper.GetSimpleRecordInfo((IRecord)rl.Current, out string recName, out ISimpleRecord dummyStructure);


            foreach (XmlNode node in nodes)
            {
                if (validateRecordName)
                {
                    RecordNames names = Names(recName, _config.GetConfig(parentHierarchy + "/" + recName));
                    if (!names.Match(node, _localNames))
                        throw new ApplicationException("The current node (" + node.Name + ") does not match the record definition (" + recName + ")"
                            + (names.Name != recName ? ", whose EffectiveName is " + names.Name
                                : names.EntityName != null ? ", or its entity's name " + names.EntityName : string.Empty));
                }
                IRecord rec = _config.TypeMapper.GetEmptyRecord(rl);
                LoadRecord(rec, node, parentHierarchy);
                rl.Append(rec);

            }

        }

        // The text of an element, as XmlNode.InnerText gives it. InnerText calls itself once per nesting
        // level, so an element nested some thousands of levels deep overflows the stack of the request
        // thread, which ends the process. This walks the same nodes without recursion.
        private static string TextOf(XmlNode node)
        {
            XmlNode first = node.FirstChild;
            if (first == null || node.NodeType != XmlNodeType.Element)
                return node.InnerText;
            if (first.NextSibling == null && first.FirstChild == null)
                return first.NodeType == XmlNodeType.Element ? string.Empty : node.InnerText;

            System.Text.StringBuilder text = new System.Text.StringBuilder();
            XmlNode current = first;
            while (true)
            {
                if (current.FirstChild != null)
                {
                    current = current.FirstChild;
                    continue;
                }
                XmlNodeType type = current.NodeType;
                if (type == XmlNodeType.Text || type == XmlNodeType.CDATA || type == XmlNodeType.Whitespace || type == XmlNodeType.SignificantWhitespace)
                    text.Append(current.Value);
                while (current != node && current.NextSibling == null)
                    current = current.ParentNode;
                if (current == node)
                    break;
                current = current.NextSibling;
            }
            return text.ToString();
        }

        // How LoadRecord finds the value of each attribute of a record read from the element `node`. The
        // same rules are in tests/README.md ("How XmlToRecordList finds values").
        //
        // | Attribute                    | Read from                                                              |
        // |------------------------------|------------------------------------------------------------------------|
        // | Cont_ (ContentPrefix)        | All the text and CDATA directly in `node`, trimmed                     |
        // | Attr_ (AttributePrefix)      | The XML attribute of `node`, named without the prefix                  |
        // | Basic, `node` has child      | The first child element with the name; if it has no value, the XML     |
        // | elements or a Cont_ attribute| attribute of `node` with that name                                     |
        // | Basic, `node` holds only text| The XML attribute of `node` with the name, if it has a value; if not,  |
        // | and the record has no Cont_  | the text of `node` (a single-value record)                             |
        // | Record                       | Only its own element: the first child element with the name. No       |
        // |                              | element: the default. Its element is unwrapped (the record is read     |
        // |                              | from the element inside) when RecordMode is Child and it holds one     |
        // |                              | element named after the record; with RecordMode Sequence only when it  |
        // |                              | also has no XML attributes and no text, and the name is not one of the |
        // |                              | record's own elements                                                  |
        // | List                         | 1. Its own element (the first child element with the name) holds       |
        // |                              |    items: its child elements named after the item.                     |
        // |                              | 2. Its own element holds no item: every child element of `node` with   |
        // |                              |    the list's name that holds a value of the item is an item           |
        // |                              |    (repeated elements). A wrapper with nothing else gives no item.     |
        // | (in this order)              | 3. No own element: the child elements of `node` named after the item   |
        // |                              |    (items without a wrapper), unless RecordListMode is Child and the   |
        // |                              |    item's name is the element of another attribute of the record.      |
        // | List of a basic type (a Text | RecordListMode Child: every child element of its own element (the      |
        // | List)                        | first child element with the name), whatever its name. Sequence: every |
        // |                              | child element of `node` with the name. Each item is the element's text;|
        // |                              | a blank one is the item type's default. No item: the list stays empty  |
        //
        // Named after the record or the item: its EffectiveName, or without one its name; the record of an
        // entity-typed variable or list (EN<Name>EntityRecord) by <Name>EntityRecord or by <Name>.
        // A value is blank when it is empty or, for any type but Text, only white space: a blank value
        // keeps the attribute's default. Names are compared by XmlNames. Config keys are built as the writer
        // builds them: Parent/Record for a record, Parent/Record/Child for a nested record or list item.
        internal void LoadRecord(IRecord rec, XmlNode node, string parentHierarchy)
        {

            _config.TypeMapper.GetSimpleRecordInfo(rec, out string recName, out ISimpleRecord structValue, out FieldInfo recordTypeSubfield);
            LoadStructure(recName, structValue, node, parentHierarchy);
            if (recordTypeSubfield != null) {
                recordTypeSubfield.SetValue(rec, structValue);
            }
        }

        // The attributes of the structure (boxed: they are set in structValue) named recName, read from `node`
        private void LoadStructure(string recName, ISimpleRecord structValue, XmlNode node, string parentHierarchy)
        {
            string hierarchy = parentHierarchy + "/" + recName;
            XmlSerializerAttributeConfig config = _config.GetConfig(hierarchy);
            // the structure's attributes are known once per type, their layout once per config (PERF-01)
            RecordLayout layout = Layout(structValue, config);
            RecordShape shape = layout.ReaderShape;

            // a record element that holds only text gives it to every basic attribute, unless the record
            // has a content attribute, which then takes the text alone
            bool textOnly = !XmlNames.HasChildElement(node) && !shape.HasContent;

            foreach (FieldLayout field in layout.Fields)
            {
                FieldInfo curField = field.Map.Field;
                bool isRecordList = field.Map.IsRecordList;
                bool isRecord = field.Map.IsRecord;
                Type itemType = field.Map.BasicItemType;

                string attName = field.Name;
                string tagName = field.Tag;

                // a record or list named with the AttributePrefix or the ContentPrefix is not read (the
                // prefixes have a meaning for basic attributes only)
                if ((isRecord || isRecordList || itemType != null) && (field.IsContent || field.IsXmlAttribute))
                    continue;
                if (isRecord)
                {
                    LoadNestedRecord(structValue, curField, node, config, attName, tagName, hierarchy);
                    continue;
                }
                if (isRecordList)
                {
                    LoadNestedList(structValue, curField, node, config, shape, attName, tagName, hierarchy);
                    continue;
                }
                if (itemType != null)
                {
                    LoadBasicList(structValue, curField, itemType, node, config, attName, tagName);
                    continue;
                }

                string textVal;
                if (field.IsContent)
                {
                    textVal = XmlNames.DirectText(node).Trim();
                }
                else if (field.IsXmlAttribute)
                {
                    XmlAttribute xmlAttribute = XmlNames.Attribute(node, field.WriteTag, _localNames); // the name without the AttributePrefix
                    textVal = xmlAttribute == null ? null : xmlAttribute.Value;
                }
                else if (textOnly)
                {
                    XmlAttribute xmlAttribute = XmlNames.Attribute(node, tagName, _localNames);
                    textVal = xmlAttribute != null && !IsBlank(xmlAttribute.Value, curField.FieldType) ? xmlAttribute.Value : TextOf(node);
                }
                else
                {
                    XmlNode elem = XmlNames.FirstChild(node, tagName, _localNames);
                    textVal = elem == null ? null : TextOf(elem);
                    if (IsBlank(textVal, curField.FieldType))
                    {   // no element, or one without a value: an XML attribute of the record with the name
                        XmlAttribute xmlAttribute = XmlNames.Attribute(node, tagName, _localNames);
                        if (xmlAttribute != null)
                            textVal = xmlAttribute.Value;
                    }
                }

                if (IsBlank(textVal, curField.FieldType))
                    continue;

                object val = null;
                try {
                    val = _config.TypeMapper.StringToType(textVal, curField.FieldType) ;
                } catch (Exception ex) {
                    if (!_showValues)
                        // the inner exception's message can hold the value too, so it is left out
                        throw new ApplicationException("Unable to convert xml value to structure type. Element: " + attName + "; Type: " + TypeName(curField.FieldType)
                            + " - set the ShowXmlInLogs input to True for more details");
                    throw new ApplicationException("Unable to convert xml value to structure type. Element: " + attName + "; Value: " + XmlDateTimeConverter.EchoValue(textVal) + "; Error:" + ex.Message, ex);
                }

                curField.SetValue(structValue, val);
            }
        }

        // A nested record is read only from its own element (see the table above LoadRecord).
        private void LoadNestedRecord(ISimpleRecord structValue, FieldInfo curField, XmlNode node, XmlSerializerAttributeConfig config,
            string attName, string tagName, string hierarchy)
        {
            XmlNode elem = XmlNames.FirstChild(node, tagName, _localNames);
            if (elem == null || (!elem.HasChildNodes && XmlNames.AttributeCount(elem, _localNames) == 0))
                return;

            _config.TypeMapper.GetSimpleRecordInfo(curField.GetValue(structValue) as IRecord, out string childRecName, out ISimpleRecord childStruct);
            XmlSerializerAttributeConfig childConfig = _config.GetConfig(hierarchy + "/" + childRecName);
            RecordNames childNames = Names(childRecName, childConfig);

            XmlNode inner = XmlNames.SingleChildElement(elem);
            if (inner != null && childNames.Match(inner, _localNames))
            {
                if (config.RecordMode(attName) == ERecordMode.Child)
                    elem = inner;
                // Sequence: the element is the record, unless it is shaped like a Child-mode wrapper
                else if (XmlNames.AttributeCount(elem, _localNames) == 0 && XmlNames.DirectText(elem).Trim().Length == 0
                    && !Layout(childStruct, childConfig).ReaderShape.HasElement(inner, null, _localNames))
                    elem = inner;
            }

            IRecord curRec = _config.TypeMapper.GetEmptyRecord(curField.FieldType);
            LoadRecord(curRec, elem, hierarchy);
            curField.SetValue(structValue, curRec);
        }

        // A nested list's items (see the table above LoadRecord).
        private void LoadNestedList(ISimpleRecord structValue, FieldInfo curField, XmlNode node, XmlSerializerAttributeConfig config, RecordShape shape,
            string attName, string tagName, string hierarchy)
        {
            RecordList rlValue = (RecordList)curField.GetValue(structValue);
            IRecord childEmptyRec = _config.TypeMapper.GetEmptyRecord(rlValue);
            _config.TypeMapper.GetSimpleRecordInfo(childEmptyRec, out string childRecName, out ISimpleRecord childStruct);
            XmlSerializerAttributeConfig childConfig = _config.GetConfig(hierarchy + "/" + childRecName);
            RecordNames childNames = Names(childRecName, childConfig);

            XmlNode elem = XmlNames.FirstChild(node, tagName, _localNames);
            if (elem != null)
            {
                List<XmlNode> items = childNames.ChildElements(elem, _localNames);
                if (items.Count > 0)
                {
                    this.Deserialize(items, rlValue, hierarchy, true);
                    return;
                }
                // repeated elements named after the attribute, each one an item, if it holds a value of it
                RecordShape childShape = Layout(childStruct, childConfig).ReaderShape;
                List<XmlNode> repeated = new List<XmlNode>();
                foreach (XmlNode candidate in XmlNames.ChildElements(node, tagName, _localNames))
                {
                    if (childShape.HoldsValue(candidate, _localNames))
                        repeated.Add(candidate);
                }
                this.Deserialize(repeated, rlValue, hierarchy, false);
                return;
            }

            // items without a wrapper; in Child mode not when they are the element of another attribute
            if (config.RecordListMode(attName) == ERecordListMode.Child
                && (shape.HasElement(childNames.Name, tagName, _localNames)
                    || (childNames.EntityName != null && shape.HasElement(childNames.EntityName, tagName, _localNames))))
                return;
            this.Deserialize(childNames.ChildElements(node, _localNames), rlValue, hierarchy, true);
        }

        // A list of a basic type (a Text List; see the table above LoadRecord). The list read replaces the
        // attribute's; with no item it keeps its default.
        private void LoadBasicList(ISimpleRecord structValue, FieldInfo curField, Type itemType, XmlNode node, XmlSerializerAttributeConfig config,
            string attName, string tagName)
        {
            List<XmlNode> items;
            if (config.RecordListMode(attName) == ERecordListMode.Child)
            {
                XmlNode elem = XmlNames.FirstChild(node, tagName, _localNames);
                if (elem == null)
                    return;
                items = XmlNames.ChildElements(elem);
            }
            else
                items = XmlNames.ChildElements(node, tagName, _localNames);
            if (items.Count == 0)
                return;

            IOSList list = (IOSList)Activator.CreateInstance(curField.FieldType);
            for (int i = 0; i < items.Count; i++)
            {
                string textVal = TextOf(items[i]);
                object val;
                if (IsBlank(textVal, itemType))
                    val = TypeMapper.DefaultItem(itemType);
                else
                {
                    string element = attName + ", item " + (i + 1).ToString(System.Globalization.CultureInfo.InvariantCulture);
                    try {
                        val = _config.TypeMapper.StringToType(textVal, itemType);
                    } catch (Exception ex) {
                        if (!_showValues)
                            throw new ApplicationException("Unable to convert xml value to structure type. Element: " + element + "; Type: " + TypeName(itemType)
                                + " - set the ShowXmlInLogs input to True for more details");
                        throw new ApplicationException("Unable to convert xml value to structure type. Element: " + element + "; Value: " + XmlDateTimeConverter.EchoValue(textVal) + "; Error:" + ex.Message, ex);
                    }
                }
                list.Insert(val, list.Length);
            }
            curField.SetValue(structValue, list);
        }

        // The names a record's element can have (see the table above LoadRecord)
        private RecordNames Names(string recName, XmlSerializerAttributeConfig config)
        {
            RecordNames names = new RecordNames();
            if (string.IsNullOrEmpty(config.EffectiveName))
            {
                names.Name = recName;
                names.EntityName = _config.TypeMapper.EntityName(recName);
            }
            else
                names.Name = config.EffectiveName;
            return names;
        }

        private sealed class RecordNames
        {
            // the EffectiveName, or without one the record's name
            public string Name;
            // without an EffectiveName, the entity's name of an entity-typed record (Invoice for
            // InvoiceEntityRecord); null for any other record
            public string EntityName;

            public bool Match(XmlNode node, bool localNames)
            {
                return XmlNames.Matches(node, Name, localNames)
                    || (EntityName != null && XmlNames.Matches(node, EntityName, localNames));
            }

            // the first child element with one of the names, in document order
            public XmlNode FirstChild(XmlNode node, bool localNames)
            {
                for (XmlNode child = node.FirstChild; child != null; child = child.NextSibling)
                {
                    if (child.NodeType == XmlNodeType.Element && Match(child, localNames))
                        return child;
                }
                return null;
            }

            // the child elements with one of the names, in document order
            public List<XmlNode> ChildElements(XmlNode node, bool localNames)
            {
                List<XmlNode> elements = new List<XmlNode>();
                for (XmlNode child = node.FirstChild; child != null; child = child.NextSibling)
                {
                    if (child.NodeType == XmlNodeType.Element && Match(child, localNames))
                        elements.Add(child);
                }
                return elements;
            }
        }

        private static bool IsBlank(string value, Type type)
        {
            return type == typeof(string) ? string.IsNullOrEmpty(value) : string.IsNullOrWhiteSpace(value);
        }

        private static RecordLayout Layout(ISimpleRecord structValue, XmlSerializerAttributeConfig config)
        {
            return config.Layout(RecordMaps.Structure(structValue.GetType()));
        }

        // The names a record is read from, with its configuration (see the table above LoadRecord)
        internal sealed class RecordShape
        {
            public RecordShape(RecordLayout layout)
            {
                foreach (FieldLayout field in layout.Fields)
                {
                    bool nested = field.Map.IsNested;
                    if (field.IsContent)
                    {
                        if (!nested)
                            HasContent = true;
                    }
                    else if (field.IsXmlAttribute)
                    {
                        if (!nested)
                            XmlAttributes.Add(field.WriteTag); // the name without the AttributePrefix
                    }
                    else
                    {
                        Elements.Add(field.Tag);
                        if (!nested)
                            XmlAttributes.Add(field.Tag);
                    }
                }
            }

            // a Cont_ attribute takes the record element's text
            public bool HasContent;
            // the elements of its attributes: basic attributes, records and lists
            public readonly List<string> Elements = new List<string>();
            // the XML attributes it reads: Attr_ attributes, and basic attributes that have no element
            public readonly List<string> XmlAttributes = new List<string>();

            // whether one of its attributes is read from an element with this name, other than `except`
            public bool HasElement(XmlNode element, string except, bool localNames)
            {
                foreach (string name in Elements)
                {
                    if (name != except && XmlNames.Matches(element, name, localNames))
                        return true;
                }
                return false;
            }

            public bool HasElement(string elementName, string except, bool localNames)
            {
                foreach (string name in Elements)
                {
                    if (name != except && (localNames ? XmlNames.LocalPart(name) == XmlNames.LocalPart(elementName) : name == elementName))
                        return true;
                }
                return false;
            }

            // whether a record read from this element would get a value: a child element or an XML attribute
            // it reads, or text that it takes
            public bool HoldsValue(XmlNode element, bool localNames)
            {
                bool hasChildElement = false;
                for (XmlNode child = element.FirstChild; child != null; child = child.NextSibling)
                {
                    if (child.NodeType != XmlNodeType.Element)
                        continue;
                    hasChildElement = true;
                    if (HasElement(child, null, localNames))
                        return true;
                }
                foreach (string name in XmlAttributes)
                {
                    XmlAttribute attribute = XmlNames.Attribute(element, name, localNames);
                    if (attribute != null && attribute.Value.Length > 0)
                        return true;
                }
                return (HasContent || !hasChildElement) && XmlNames.DirectText(element).Trim().Length > 0;
            }
        }

        // The OutSystems name of a basic attribute's .NET type, for error messages.
        private static string TypeName(Type t)
        {
            if (t == typeof(string)) return "Text";
            if (t == typeof(int)) return "Integer";
            if (t == typeof(long)) return "Long Integer";
            if (t == typeof(decimal)) return "Decimal";
            if (t == typeof(bool)) return "Boolean";
            if (t == typeof(DateTime)) return "Date, Time or Date Time";
            if (t == typeof(byte[])) return "Binary Data";
            return t.Name;
        }



    }

    // How XmlToRecordList matches a name it expects (a record's name or EffectiveName, an attribute's
    // name or AttributeName) to the XML.
    // IgnoreXmlDeclarationAndNS False: by the qualified name, as written in the XML (p:Order matches p:Order
    // only). True: by the local name, so the prefix of the XML and of the configured name are both left out
    // (Order, p:Order and q:Order match a configured Order or p:Order), and the namespace declarations
    // (xmlns, xmlns:*) and xsi:* attributes are not XML attributes of a record. The namespace URI is never
    // compared: an element in a default namespace matches by its name in both modes.
    internal static class XmlNames
    {
        internal static string LocalPart(string name)
        {
            int colon = name.LastIndexOf(':');
            return colon < 0 ? name : name.Substring(colon + 1);
        }

        internal static bool Matches(XmlNode node, string name, bool localNames)
        {
            return localNames ? node.LocalName == LocalPart(name) : node.Name == name;
        }

        // xmlns, xmlns:p and xsi:type are not values of the record when names are matched by local name
        private static bool IsIgnored(XmlAttribute attribute)
        {
            string prefix = attribute.Prefix;
            return prefix == "xmlns" || prefix == "xsi" || (prefix.Length == 0 && attribute.LocalName == "xmlns");
        }

        internal static XmlAttribute Attribute(XmlNode node, string name, bool localNames)
        {
            if (!localNames)
                return node.Attributes[name];
            string local = LocalPart(name);
            foreach (XmlAttribute attribute in node.Attributes)
            {
                if (attribute.LocalName == local && !IsIgnored(attribute))
                    return attribute;
            }
            return null;
        }

        internal static int AttributeCount(XmlNode node, bool localNames)
        {
            if (!localNames)
                return node.Attributes.Count;
            int count = 0;
            foreach (XmlAttribute attribute in node.Attributes)
            {
                if (!IsIgnored(attribute))
                    count++;
            }
            return count;
        }

        // The first child element with the name, as XmlNode's indexer gives it
        internal static XmlNode FirstChild(XmlNode node, string name, bool localNames)
        {
            string local = localNames ? LocalPart(name) : null;
            for (XmlNode child = node.FirstChild; child != null; child = child.NextSibling)
            {
                if (child.NodeType == XmlNodeType.Element && (localNames ? child.LocalName == local : child.Name == name))
                    return child;
            }
            return null;
        }

        // Whether the node has a child element: comments, processing instructions, text and CDATA are not
        internal static bool HasChildElement(XmlNode node)
        {
            for (XmlNode child = node.FirstChild; child != null; child = child.NextSibling)
            {
                if (child.NodeType == XmlNodeType.Element)
                    return true;
            }
            return false;
        }

        // The node's only child element, or null when it has none or more than one
        internal static XmlNode SingleChildElement(XmlNode node)
        {
            XmlNode found = null;
            for (XmlNode child = node.FirstChild; child != null; child = child.NextSibling)
            {
                if (child.NodeType != XmlNodeType.Element)
                    continue;
                if (found != null)
                    return null;
                found = child;
            }
            return found;
        }

        // The text and CDATA directly in the node, in document order (not the text of its child elements)
        internal static string DirectText(XmlNode node)
        {
            string text = string.Empty;
            System.Text.StringBuilder more = null;
            for (XmlNode child = node.FirstChild; child != null; child = child.NextSibling)
            {
                XmlNodeType type = child.NodeType;
                if (type != XmlNodeType.Text && type != XmlNodeType.CDATA && type != XmlNodeType.Whitespace && type != XmlNodeType.SignificantWhitespace)
                    continue;
                if (text.Length == 0 && more == null)
                    text = child.Value;
                else
                {
                    if (more == null)
                        more = new System.Text.StringBuilder(text);
                    more.Append(child.Value);
                }
            }
            return more == null ? text : more.ToString();
        }

        // The child elements, in document order
        internal static List<XmlNode> ChildElements(XmlNode node)
        {
            List<XmlNode> elements = new List<XmlNode>();
            for (XmlNode child = node.FirstChild; child != null; child = child.NextSibling)
            {
                if (child.NodeType == XmlNodeType.Element)
                    elements.Add(child);
            }
            return elements;
        }

        // The child elements with the name, in document order
        internal static List<XmlNode> ChildElements(XmlNode node, string name, bool localNames)
        {
            List<XmlNode> elements = new List<XmlNode>();
            string local = localNames ? LocalPart(name) : null;
            for (XmlNode child = node.FirstChild; child != null; child = child.NextSibling)
            {
                if (child.NodeType == XmlNodeType.Element && (localNames ? child.LocalName == local : child.Name == name))
                    elements.Add(child);
            }
            return elements;
        }
    }
}
