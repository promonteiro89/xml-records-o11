using System;

using OutSystems.HubEdition.RuntimePlatform.Db;
using System.Xml;
using System.Text;
using System.Text.RegularExpressions;
using System.Collections.Generic;

namespace OutSystems.NssXmlRecords
{

    public class CssXmlRecords: IssXmlRecords {

        /// <summary>
        /// Obtains the Xml Declaration to add befre the Xml serialization, based on the setting in the config.
        /// A blank Encoding or Standalone is left out, a blank Version is 1.0 (the declaration can't be
        /// without it), and a value the XML specification doesn't allow there is an ApplicationException.
        /// </summary>
        private static string GetXmlDeclaration(RCDefaultXmlConfigRecord ssDefaultConfig)
        {
            STXmlDeclarationStructure config = ssDefaultConfig.ssSTDefaultXmlConfig.ssXmlDeclaration.ssSTXmlDeclaration;
            if (!config.ssAddDeclaration)
                return string.Empty;

            string version = DeclarationPart(config.ssVersion, "Version", "^1\\.[0-9]+$", "1.0, 1.1 or another 1.n");
            string encoding = DeclarationPart(config.ssEncoding, "Encoding", "^[A-Za-z][A-Za-z0-9._-]*$", "an encoding name such as UTF-8");
            string standalone = DeclarationPart(config.ssStandalone, "Standalone", "^(yes|no)$", "yes or no");

            StringBuilder declaration = new StringBuilder("<?xml version=\"");
            declaration.Append(version.Length == 0 ? "1.0" : version).Append('"');
            if (encoding.Length > 0)
                declaration.Append(" encoding=\"").Append(encoding).Append('"');
            if (standalone.Length > 0)
                declaration.Append(" standalone=\"").Append(standalone).Append('"');
            return declaration.Append("?>").Append(Environment.NewLine).ToString();
        }

        /// <summary>A part of the XML declaration, trimmed; empty when blank.</summary>
        private static string DeclarationPart(string value, string name, string pattern, string allowed)
        {
            value = value == null ? string.Empty : value.Trim();
            if (value.Length > 0 && !Regex.IsMatch(value, pattern, RegexOptions.CultureInvariant))
                throw new ApplicationException("The XML declaration's " + name + " '" + value + "' is not valid: it must be " + allowed + ", or empty.");
            return value;
        }

        /// <summary>
        /// Exports a record list to an xml document that matches the hierarchy of the records underneath
        /// </summary>
        /// <param name="ssRecordList">The record to serialize to XML</param>
        /// <param name="ssXmlConfig">An hash of properties given to each record that allow configuring the exact format of export</param>
        /// <param name="ssDefaultConfig"></param>
        /// <param name="ssAddRootNode"></param>
        /// <param name="ssXml"></param>
        public void MssRecordListToXml(object ssRecordList, RLRecordXmlConfigRecordList ssXmlConfig, RCDefaultXmlConfigRecord ssDefaultConfig, bool ssAddRootNode, out string ssXml) {
            
            RecordList recordList = ssRecordList as RecordList;
            if (recordList == null)
                throw new ApplicationException("Parameter 'RecordList' must be a valid RecordList of Records of the type that you want to serialize.");

            if (recordList.Empty)
                throw new ApplicationException("RecordList has no records.");

            string declaration = GetXmlDeclaration(ssDefaultConfig);
            // Without a root node the records are side by side, which is not one XML document (KI-01).
            RecordXmlSerializer serializer = new RecordXmlSerializer(new XmlSerializerConfig(ssXmlConfig, ssDefaultConfig));
            ssXml = declaration + serializer.SerializeList(recordList, ssAddRootNode);
        } // MssRecordListToXml

        /// <summary>
        /// Exports a record to an xml document that matches the hierarchy of the structure
        /// </summary>
        /// <param name="ssRecord">The record to serialize to XML</param>
        /// <param name="ssXmlConfig">An hash of properties given to each record that allow configuring the exact format of export</param>
        /// <param name="ssDefaultConfig"></param>/
        /// <param name="ssXml"></param>
        public void MssRecordToXml(object ssRecord, RLRecordXmlConfigRecordList ssXmlConfig, RCDefaultXmlConfigRecord ssDefaultConfig, out string ssXml) {

            IRecord record = ssRecord as IRecord;
            if (record == null)
                throw new ApplicationException("Parameter 'Record' must be a valid IRecord.");

            string declaration = GetXmlDeclaration(ssDefaultConfig);
            RecordXmlSerializer serializer = new RecordXmlSerializer(new XmlSerializerConfig(ssXmlConfig, ssDefaultConfig.ssSTDefaultXmlConfig));
            ssXml = declaration + serializer.SerializeRecord(record);
        } // MssRecordToXml


        /// <summary>
        /// Load an XML and fill the RecordList given as argument with Records deserialized data.
        /// </summary>
        /// <param name="ssXml">The XML to deserialize. The top set of nodes must match the definition of the RecordList records</param>
        /// <param name="ssRecordList">RecordList of objects with the expected structure to load from the XML</param>
        /// <param name="ssXmlConfig"></param>
        /// <param name="ssIgnoreXmlDeclarationAndNS"></param>
        /// <param name="ssAttributePrefix"></param>
        /// <param name="ssDefaultConfig"></param>
        /// <param name="ssBypassRootRecordListNode"></param>
        /// <param name="ssBypassComments"></param>
        /// <param name="ssShowXmlInLogs"></param>
        public void MssXmlToRecordList(string ssXml, object ssRecordList, RLRecordXmlConfigRecordList ssXmlConfig, bool ssIgnoreXmlDeclarationAndNS, string ssAttributePrefix, RCDefaultXmlConfigRecord ssDefaultConfig, bool ssBypassRootRecordListNode, bool ssBypassComments, bool ssShowXmlInLogs) {
            
            RecordList recordList = ssRecordList as RecordList;
            if ((object)recordList == null)
                throw new ApplicationException("Parameter 'RecordList' must be a valid RecordList of Records of the type that you want to deserialize.");

            XmlDocument doc;
            try
            {
                doc = new XmlDocument();
                if (ssIgnoreXmlDeclarationAndNS)
                {
                    // only an XML declaration at the start is removed: a "?>" elsewhere is text
                    int declarationEnd = StartsWithXmlDeclaration(ssXml) ? ssXml.IndexOf("?>", StringComparison.Ordinal) : -1;
                    if (declarationEnd > 0)
                    {
                        ssXml = ssXml.Substring(declarationEnd + 2);
                    }
                    // namespaces are not removed from the text: names are matched by their local name
                    // (XmlNames in RecordXmlDeserializer.cs)
                }
                LoadWithoutDtd(doc, ssXml);

                if (ssBypassComments)
                {
                    XmlNodeList allComments = doc.SelectNodes("//comment()");
                    foreach (XmlNode n in allComments)
                    {
                        n.ParentNode.RemoveChild(n);
                    }
                }
            }
            catch (Exception ex)
            {
                if (ssShowXmlInLogs) { 
                    throw new ApplicationException("Unable to load xml document: " + ssXml, ex); 
                } else {
                    throw new ApplicationException("Unable to load xml document - set the ShowXmlInLogs input to True for more details");
                }
                
            }

            XmlElement root = doc.DocumentElement;
            if (root == null)
                throw new ApplicationException("The XML does not have a list of records (child nodes)");

            // The records are the root element, or the elements inside a <RecordList> root. The XML
            // declaration, comments, processing instructions and text around them are not records.
            List<XmlNode> nodes = new List<XmlNode>();
            if (ssBypassRootRecordListNode && XmlNames.Matches(root, "RecordList", ssIgnoreXmlDeclarationAndNS))
            {
                foreach (XmlNode child in root.ChildNodes)
                {
                    if (child.NodeType == XmlNodeType.Element)
                        nodes.Add(child);
                }
            }
            else
            {
                nodes.Add(root);
            }

            if (string.IsNullOrEmpty(ssDefaultConfig.ssSTDefaultXmlConfig.ssAttributePrefix))
                ssDefaultConfig.ssSTDefaultXmlConfig.ssAttributePrefix = ssAttributePrefix;

            RecordXmlDeserializer serializer = new RecordXmlDeserializer(recordList, new XmlSerializerConfig(ssXmlConfig, ssDefaultConfig), ssShowXmlInLogs, ssIgnoreXmlDeclarationAndNS);
            serializer.Deserialize(nodes);

		} // MssXmlToRecordList

        // XmlDocument.LoadXml, except that a DOCTYPE is skipped: no entity it declares is expanded and no
        // external DTD is fetched, so a reference to such an entity is an error. The rest is read as
        // LoadXml reads it (XmlTextReader, no normalization of line breaks or attribute values).
        private static void LoadWithoutDtd(XmlDocument doc, string xml)
        {
            if (xml == null)
                throw new ArgumentNullException("xml");
            doc.XmlResolver = null;
            using (XmlTextReader reader = new XmlTextReader(new System.IO.StringReader(xml), doc.NameTable))
            {
                reader.DtdProcessing = DtdProcessing.Ignore;
                reader.XmlResolver = null;
                reader.EntityHandling = EntityHandling.ExpandCharEntities;
                doc.Load(reader);
            }
        }

        private static bool StartsWithXmlDeclaration(string xml)
        {
            int i = 0;
            while (i < xml.Length && char.IsWhiteSpace(xml[i]))
                i++;
            return string.CompareOrdinal(xml, i, "<?xml", 0, 5) == 0
                && i + 5 < xml.Length && char.IsWhiteSpace(xml[i + 5]);
        }

    } // CssXmlRecords

} // OutSystems.NssXmlRecords

