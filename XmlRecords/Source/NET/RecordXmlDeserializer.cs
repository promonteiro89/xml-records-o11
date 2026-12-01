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
            this.Deserialize(nodes, _rl, string.Empty, true);
        }

        private void Deserialize(IEnumerable nodes, RecordList rl, string parentHierarchy, bool validateRecordName)
        {
            if (!(rl.Current is IRecord)) {
                throw new NotImplementedException("Lists of basic types are not supported. Use lists of structures instead.");
            }


            _config.TypeMapper.GetSimpleRecordInfo((IRecord)rl.Current, out string recName, out ISimpleRecord dummyStructure);


            foreach (XmlNode node in nodes)
            {
                if (validateRecordName)
                {
                    string effectiveName = _config.GetConfig(parentHierarchy + "/" + recName).EffectiveName;
                    if (string.IsNullOrEmpty(effectiveName)) effectiveName = recName;
                    if (!XmlNames.Matches(node, effectiveName, _localNames))
                        throw new ApplicationException("The current node (" + node.Name + ") does not match the record definition (" + recName + ")"
                            + (effectiveName != recName ? ", whose EffectiveName is " + effectiveName : string.Empty));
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

        internal void LoadRecord(IRecord rec, XmlNode node, string parentHierarchy)
        {

            _config.TypeMapper.GetSimpleRecordInfo(rec, out string recName, out ISimpleRecord structValue, out FieldInfo recordTypeSubfield);

            FieldInfo[] attributes = structValue.GetType().GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);


            XmlSerializerAttributeConfig config = _config.GetConfig(parentHierarchy + "/" + recName);

            foreach (FieldInfo curField in attributes)
            {
                if (!curField.FieldType.IsSerializable || !curField.Name.TrimStart('_').StartsWith("ss", StringComparison.Ordinal))
                    continue;

                bool isRecordList = typeof(RecordList).IsAssignableFrom(curField.FieldType);
                bool isRecord = curField.FieldType.GetInterface("IRecord") != null;

                // Remove platform ss prefix
                string attName = curField.Name.TrimStart('_');
                if (attName.StartsWith("ss", StringComparison.Ordinal))
                    attName = attName.Substring(2);

                string tagName = config.AttributeName(attName);

                XmlNode elem;
                bool useContent = false;

                if (!string.IsNullOrEmpty(config.ContentPrefix) && tagName.StartsWith(config.ContentPrefix, StringComparison.Ordinal))
                {
                    elem = node != null ? node.SelectSingleNode("./text()") : node;
                    if (elem != null && elem.Value != null && elem.Value.Trim().Length > 0)
                        useContent = true;
                } 
                else if (!string.IsNullOrEmpty(config.AttributePrefix) && tagName.StartsWith(config.AttributePrefix, StringComparison.Ordinal))
                {
                    //remove attribute prefix
                    tagName = tagName.Substring(config.AttributePrefix.Length);

                    elem = XmlNames.Attribute(node, tagName, _localNames);
                }
                else if (node.ChildNodes.Count > 1 || (node.ChildNodes.Count == 1 && node.ChildNodes[0].NodeType != XmlNodeType.Text))
                {
                    elem = XmlNames.FirstChild(node, tagName, _localNames);
                    if (elem == null && isRecordList) 
                    {   // allow searching in sequence mode for recordlists
                        elem = node;
                    }
                }
                else
                {   //if node does not contain any child elements or just contains text, this means that we are not searching for
                    //a child but for the value of the element itself, this condition allow us to do this
                    elem = node;

                    // an XML attribute is the value of a basic attribute only, never a record or a list
                    XmlAttribute xmlAttribute = isRecord || isRecordList ? null : XmlNames.Attribute(node, tagName, _localNames);
                    if (xmlAttribute != null && !string.IsNullOrEmpty(xmlAttribute.InnerXml))
                    {
                        elem = xmlAttribute;
                    }
                }

                // Check for node not found or empty
                if (!useContent)
                {
                    if (elem == null || string.IsNullOrEmpty(elem.InnerXml))
                    {
                        if (isRecord || isRecordList)
                        {
                            if (elem == null || XmlNames.AttributeCount(elem, _localNames) == 0)
                                continue;
                        }
                        else
                        {
                            //Try to look into the attributes, if there is no node
                            XmlAttribute xmlAttribute = XmlNames.Attribute(node, tagName, _localNames);
                            if (xmlAttribute != null && !string.IsNullOrEmpty(xmlAttribute.InnerXml))
                            {
                                elem = xmlAttribute;
                            }
                            else
                            {
                                continue;
                            }
                        }
                    }
                }

                if (isRecord)
                {
                    _config.TypeMapper.GetSimpleRecordInfo(curField.GetValue(structValue) as IRecord, out string childRecName, out ISimpleRecord childActualRecordType);

                    XmlSerializerAttributeConfig childConfig = _config.GetConfig(parentHierarchy + "/" + childRecName);
                    childRecName = string.IsNullOrEmpty(childConfig.EffectiveName) ? childRecName : childConfig.EffectiveName;

                    if (elem.ChildNodes.Count == 1 && XmlNames.Matches(elem.ChildNodes[0], childRecName, _localNames))
                        elem = elem.ChildNodes[0];

                    IRecord curRec = _config.TypeMapper.GetEmptyRecord(curField.FieldType);
                    LoadRecord(curRec, elem, parentHierarchy + "/" + recName);
                    curField.SetValue(structValue, curRec);
                }
                else if (isRecordList)
                {
                    object rlValue = curField.GetValue(structValue);

                    IRecord childEmptyRec = _config.TypeMapper.GetEmptyRecord((RecordList)rlValue);

                    _config.TypeMapper.GetSimpleRecordInfo(childEmptyRec, out string childRecName, out ISimpleRecord childActualRecordType);


                    XmlSerializerAttributeConfig childConfig = _config.GetConfig(parentHierarchy + "/" + childRecName);
                    childRecName = string.IsNullOrEmpty(childConfig.EffectiveName) ? childRecName : childConfig.EffectiveName;

                    this.Deserialize(XmlNames.ChildElements(elem, childRecName, _localNames), rlValue as RecordList, parentHierarchy + "/" + recName, true);
                    RecordList resultList = (RecordList)rlValue;
                    if (resultList.Empty) //if the resultList is empty maybe the records are in sequence, lets try to retreive them by tagName
                    {                     //like the case of records, therefore we cannot validate record the name
                        this.Deserialize(XmlNames.ChildElements(elem.ParentNode, tagName, _localNames), rlValue as RecordList, parentHierarchy, false);
                    }
                }
                else
                {
                    object val = null;
                    string textVal = useContent ? elem.Value.Trim() : TextOf(elem);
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

            if (recordTypeSubfield != null) {
                recordTypeSubfield.SetValue(rec, structValue);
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
            for (XmlNode child = node.FirstChild; child != null; child = child.NextSibling)
            {
                if (child.NodeType == XmlNodeType.Element && Matches(child, name, localNames))
                    return child;
            }
            return null;
        }

        // The child elements with the name, in document order
        internal static List<XmlNode> ChildElements(XmlNode node, string name, bool localNames)
        {
            List<XmlNode> elements = new List<XmlNode>();
            for (XmlNode child = node.FirstChild; child != null; child = child.NextSibling)
            {
                if (child.NodeType == XmlNodeType.Element && Matches(child, name, localNames))
                    elements.Add(child);
            }
            return elements;
        }
    }
}
