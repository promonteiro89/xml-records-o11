using System;
using System.Collections;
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


        public RecordXmlDeserializer(RecordList rl, XmlSerializerConfig config, bool showValues)
        {
            this._rl = rl;
            this._config = config;
            this._showValues = showValues;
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
                    if (node.Name != effectiveName)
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

                    elem = node.Attributes[tagName];
                }
                else if (node.ChildNodes.Count > 1 || (node.ChildNodes.Count == 1 && node.ChildNodes[0].NodeType != XmlNodeType.Text))
                {
                    elem = node[tagName];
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
                    if (!isRecord && !isRecordList && node.Attributes[tagName] != null && !string.IsNullOrEmpty(node.Attributes[tagName].InnerXml))
                    {
                        elem = node.Attributes[tagName];
                    }
                }

                // Check for node not found or empty
                if (!useContent)
                {
                    if (elem == null || string.IsNullOrEmpty(elem.InnerXml))
                    {
                        if (isRecord || isRecordList)
                        {
                            if (elem == null || elem.Attributes.Count == 0)
                                continue;
                        }
                        else
                        {
                            //Try to look into the attributes, if there is no node
                            if (node.Attributes[tagName] != null && !string.IsNullOrEmpty(node.Attributes[tagName].InnerXml))
                            {
                                elem = node.Attributes[tagName];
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

                    if (elem.ChildNodes.Count == 1 && elem.ChildNodes[0].Name == childRecName)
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

                    this.Deserialize(elem.SelectNodes("./" + childRecName), rlValue as RecordList, parentHierarchy + "/" + recName, true);
                    RecordList resultList = (RecordList)rlValue;
                    if (resultList.Empty) //if the resultList is empty maybe the records are in sequence, lets try to retreive them by tagName
                    {                     //like the case of records, therefore we cannot validate record the name
                        this.Deserialize(elem.ParentNode.SelectNodes("./" + tagName), rlValue as RecordList, parentHierarchy, false);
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
}
