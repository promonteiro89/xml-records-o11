using System;
using System.Collections;
using System.Data;
using OutSystems.HubEdition.RuntimePlatform;

namespace OutSystems.NssXmlRecords {

	public interface IssXmlRecords {

		/// <summary>
		/// Reads XML into a Record List. The list&apos;s record type decides which elements are read.
		/// </summary>
		/// <param name="ssXml">The XML to read. The records are its root element, or the elements inside a &lt;RecordList&gt; root, and must have the name of the list&apos;s record type, or the EffectiveName set for it in XmlConfig. A DOCTYPE is skipped, and the entities it declares are not expanded.</param>
		/// <param name="ssRecordList">The Record List variable to fill. Each record read from the XML is appended to it.</param>
		/// <param name="ssXmlConfig">Settings per record type. Leave it empty to use the record and attribute names.</param>
		/// <param name="ssIgnoreXmlDeclarationAndNS">When True, elements and XML attributes are matched by their name without its prefix, and xmlns and xsi attributes are not read as values. A leading XML declaration is removed. Default True.</param>
		/// <param name="ssAttributePrefix">Used only when DefaultConfig.AttributePrefix is empty. Attributes whose name starts with this prefix are read from XML attributes.</param>
		/// <param name="ssDefaultConfig">Defaults for every record, such as the prefixes and the number and date formats.</param>
		/// <param name="ssBypassRootRecordListNode">When True and the root element is &lt;RecordList&gt;, its child elements are read as the records. Default True.</param>
		/// <param name="ssBypassComments">When True, XML comments are removed before reading. Comments before, after and between the records are skipped either way. Default False.</param>
		/// <param name="ssShowXmlInLogs">When True, an error includes the XML that can&apos;t be parsed, or the value that can&apos;t be converted, cut after 100 characters. Set it to False when the XML has sensitive data: errors then name only the element and its type. Default True.</param>
		void MssXmlToRecordList(string ssXml, object ssRecordList, RLRecordXmlConfigRecordList ssXmlConfig, bool ssIgnoreXmlDeclarationAndNS, string ssAttributePrefix, RCDefaultXmlConfigRecord ssDefaultConfig, bool ssBypassRootRecordListNode, bool ssBypassComments, bool ssShowXmlInLogs);

		/// <summary>
		/// Writes a Record as XML, with its nested records and lists.
		/// </summary>
		/// <param name="ssRecord">The Record to write. Pass the record variable itself.</param>
		/// <param name="ssXmlConfig">Settings per record type. Leave it empty to use the record and attribute names.</param>
		/// <param name="ssDefaultConfig">Defaults for every record, such as null handling, indentation, the XML declaration and the number and date formats.</param>
		/// <param name="ssXml">The XML written.</param>
		void MssRecordToXml(object ssRecord, RLRecordXmlConfigRecordList ssXmlConfig, RCDefaultXmlConfigRecord ssDefaultConfig, out string ssXml);

		/// <summary>
		/// Writes each record of a Record List as XML, one after the other.
		/// </summary>
		/// <param name="ssRecordList">The Record List to write. It must have at least one record.</param>
		/// <param name="ssXmlConfig">Settings per record type. Leave it empty to use the record and attribute names.</param>
		/// <param name="ssDefaultConfig">Defaults for every record, such as null handling, indentation, the XML declaration and the number and date formats.</param>
		/// <param name="ssAddRootNode">When True, the records are wrapped in a &lt;RecordList&gt; element. Default False.</param>
		/// <param name="ssXml">The XML written.</param>
		void MssRecordListToXml(object ssRecordList, RLRecordXmlConfigRecordList ssXmlConfig, RCDefaultXmlConfigRecord ssDefaultConfig, bool ssAddRootNode, out string ssXml);

	} // IssXmlRecords

} // OutSystems.NssXmlRecords
