// Test-only OutSystems record types, written the way Integration Studio generates them in
// XmlRecords/Source/NET/Structures.cs, Records.cs and RecordLists.cs (ISimpleRecord structures with
// ss-prefixed fields, RC*Record wrappers with an ssST/ssEN field, RL*RecordList lists, OptimizedAttributes,
// Duplicate, the string[] constructor). The extension finds attributes by reflection, so these types
// exercise it exactly like an app's own structures, entities and aggregates do.
// Generated once by a script; edit by hand like generated code (keep every member in step). C# 5.
// ENProductEntity has public fields, which Service Studio doesn't generate. ENInvoiceEntityRecord, RCInvoiceRecord,
// RLInvoiceRecordList and RLInvoiceList are the shape it does generate for an entity (as in a module's
// Entities.EN<Name>EntityRecord.cs: private _ss fields behind properties that set ChangedAttributes), and
// STTaggedStructure has a Text List attribute (the platform's BasicTypeList<string>). Part, Assembly, Address,
// Person, Shop and MixedNote come from tests/bench/gen-types.py's functions with their own schema, and so does
// Ledger, whose Main and Invoices attributes are the bare entity record (ENInvoiceEntityRecord, RLInvoiceList),
// and Measured, whose Counts and Amounts attributes are an Integer List and a Decimal List.

using System;
using System.Collections;
using System.Data;
using System.Reflection;
using System.Runtime.Serialization;
using OutSystems.ObjectKeys;
using OutSystems.RuntimeCommon;
using OutSystems.HubEdition.RuntimePlatform;
using OutSystems.HubEdition.RuntimePlatform.Db;
using OutSystems.Internal.Db;
using OutSystems.HubEdition.RuntimePlatform.NewRuntime;

namespace XmlRecordsTestTypes {

	/// <summary>
	/// Structure <code>STAllTypesStructure</code> that represents the Service Studio structure
	///  <code>AllTypes</code> <p> Description: One attribute of every basic OutSystems data type.</p>
	/// </summary>
	[Serializable()]
	public partial struct STAllTypesStructure: ISerializable, ITypedRecord<STAllTypesStructure>, ISimpleRecord {
		internal static readonly GlobalObjectKey IdText = GlobalObjectKey.Parse("lrHFp2zdWe3cgPrRVvVkyw*yP57YD91LbOLngnKkXdG_w");
		internal static readonly GlobalObjectKey IdNumber = GlobalObjectKey.Parse("lrHFp2zdWe3cgPrRVvVkyw*pBvQR4h1xeOx3SM1W_Zt7g");
		internal static readonly GlobalObjectKey IdBigNumber = GlobalObjectKey.Parse("lrHFp2zdWe3cgPrRVvVkyw*39QFQCPwwWRCaNp9hbX9Qg");
		internal static readonly GlobalObjectKey IdAmount = GlobalObjectKey.Parse("lrHFp2zdWe3cgPrRVvVkyw*di7FTn9wDPGd8sNnpkUDGQ");
		internal static readonly GlobalObjectKey IdFlag = GlobalObjectKey.Parse("lrHFp2zdWe3cgPrRVvVkyw*e1v1nBvsl1JuZSl0PkqNjQ");
		internal static readonly GlobalObjectKey IdDay = GlobalObjectKey.Parse("lrHFp2zdWe3cgPrRVvVkyw*cDKQVsyPlXVmSrZokKV2Gg");
		internal static readonly GlobalObjectKey IdClock = GlobalObjectKey.Parse("lrHFp2zdWe3cgPrRVvVkyw*KW5nN+M6dCSKE5tN+_49QQ");
		internal static readonly GlobalObjectKey IdMoment = GlobalObjectKey.Parse("lrHFp2zdWe3cgPrRVvVkyw*cI1llxtf1VzjxAJ9B8gF7A");
		internal static readonly GlobalObjectKey IdBlob = GlobalObjectKey.Parse("lrHFp2zdWe3cgPrRVvVkyw*r5OlD2YPQ4XWWTit_3+0GA");

		public static void EnsureInitialized() {}
		[System.Xml.Serialization.XmlElement("Text")]
		public string ssText;

		[System.Xml.Serialization.XmlElement("Number")]
		public int ssNumber;

		[System.Xml.Serialization.XmlElement("BigNumber")]
		public long ssBigNumber;

		[System.Xml.Serialization.XmlElement("Amount")]
		public decimal ssAmount;

		[System.Xml.Serialization.XmlElement("Flag")]
		public bool ssFlag;

		[System.Xml.Serialization.XmlElement("Day")]
		public DateTime ssDay;

		[System.Xml.Serialization.XmlElement("Clock")]
		public DateTime ssClock;

		[System.Xml.Serialization.XmlElement("Moment")]
		public DateTime ssMoment;

		[System.Xml.Serialization.XmlElement("Blob")]
		public byte[] ssBlob;


		public BitArray OptimizedAttributes;

		public STAllTypesStructure(params string[] dummy) {
			OptimizedAttributes = null;
			ssText = "";
			ssNumber = 0;
			ssBigNumber = 0L;
			ssAmount = 0.0M;
			ssFlag = false;
			ssDay = new DateTime(1900, 1, 1, 0, 0, 0);
			ssClock = new DateTime(1900, 1, 1, 0, 0, 0);
			ssMoment = new DateTime(1900, 1, 1, 0, 0, 0);
			ssBlob = new byte[] {};
		}

		public BitArray[] GetDefaultOptimizedValues() {
			BitArray[] all = new BitArray[0];
			return all;
		}

		public BitArray[] AllOptimizedAttributes {
			set {
				if (value == null) {
				} else {
				}
			}
			get {
				BitArray[] all = new BitArray[0];
				return all;
			}
		}

		/// <summary>
		/// Read a record from database
		/// </summary>
		/// <param name="r"> Data base reader</param>
		/// <param name="index"> index</param>
		public void Read(IDataReader r, ref int index) {
			ssText = r.ReadText(index++, "AllTypes.Text", "");
			ssNumber = r.ReadInteger(index++, "AllTypes.Number", 0);
			ssBigNumber = r.ReadLongInteger(index++, "AllTypes.BigNumber", 0L);
			ssAmount = r.ReadDecimal(index++, "AllTypes.Amount", 0.0M);
			ssFlag = r.ReadBoolean(index++, "AllTypes.Flag", false);
			ssDay = r.ReadDate(index++, "AllTypes.Day", new DateTime(1900, 1, 1, 0, 0, 0));
			ssClock = r.ReadTime(index++, "AllTypes.Clock", new DateTime(1900, 1, 1, 0, 0, 0));
			ssMoment = r.ReadDateTime(index++, "AllTypes.Moment", new DateTime(1900, 1, 1, 0, 0, 0));
			ssBlob = r.ReadBinaryData(index++, "AllTypes.Blob", new byte[] {});
		}
		/// <summary>
		/// Read from database
		/// </summary>
		/// <param name="r"> Data reader</param>
		public void ReadDB(IDataReader r) {
			int index = 0;
			Read(r, ref index);
		}

		/// <summary>
		/// Read from record
		/// </summary>
		/// <param name="r"> Record</param>
		public void ReadIM(STAllTypesStructure r) {
			this = r;
		}


		public static bool operator == (STAllTypesStructure a, STAllTypesStructure b) {
			if (a.ssText != b.ssText) return false;
			if (a.ssNumber != b.ssNumber) return false;
			if (a.ssBigNumber != b.ssBigNumber) return false;
			if (a.ssAmount != b.ssAmount) return false;
			if (a.ssFlag != b.ssFlag) return false;
			if (a.ssDay != b.ssDay) return false;
			if (a.ssClock != b.ssClock) return false;
			if (a.ssMoment != b.ssMoment) return false;
			if (a.ssBlob != b.ssBlob) return false;
			return true;
		}

		public static bool operator != (STAllTypesStructure a, STAllTypesStructure b) {
			return !(a==b);
		}

		public override bool Equals(object o) {
			if (o.GetType() != typeof(STAllTypesStructure)) return false;
			return (this == (STAllTypesStructure) o);
		}

		public override int GetHashCode() {
			try {
				return base.GetHashCode()
				^ ssText.GetHashCode()
				^ ssNumber.GetHashCode()
				^ ssBigNumber.GetHashCode()
				^ ssAmount.GetHashCode()
				^ ssFlag.GetHashCode()
				^ ssDay.GetHashCode()
				^ ssClock.GetHashCode()
				^ ssMoment.GetHashCode()
				^ ssBlob.GetHashCode()
				;
			} catch {
				return base.GetHashCode();
			}
		}

		public void GetObjectData(SerializationInfo info, StreamingContext context) {
			Type objInfo = this.GetType();
			FieldInfo[] fields;
			fields = objInfo.GetFields(BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			for (int i = 0; i < fields.Length; i++)
			if (fields[i] .FieldType.IsSerializable)
			info.AddValue(fields[i] .Name, fields[i] .GetValue(this));
		}

		public STAllTypesStructure(SerializationInfo info, StreamingContext context) {
			OptimizedAttributes = null;
			ssText = "";
			ssNumber = 0;
			ssBigNumber = 0L;
			ssAmount = 0.0M;
			ssFlag = false;
			ssDay = new DateTime(1900, 1, 1, 0, 0, 0);
			ssClock = new DateTime(1900, 1, 1, 0, 0, 0);
			ssMoment = new DateTime(1900, 1, 1, 0, 0, 0);
			ssBlob = new byte[] {};
			Type objInfo = this.GetType();
			FieldInfo fieldInfo = null;
			fieldInfo = objInfo.GetField("ssText", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssText' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssText = (string) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("ssNumber", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssNumber' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssNumber = (int) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("ssBigNumber", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssBigNumber' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssBigNumber = (long) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("ssAmount", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssAmount' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssAmount = (decimal) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("ssFlag", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssFlag' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssFlag = (bool) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("ssDay", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssDay' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssDay = (DateTime) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("ssClock", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssClock' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssClock = (DateTime) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("ssMoment", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssMoment' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssMoment = (DateTime) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("ssBlob", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssBlob' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssBlob = (byte[]) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
		}

		public void RecursiveReset() {
		}

		public void InternalRecursiveSave() {
		}


		public STAllTypesStructure Duplicate() {
			STAllTypesStructure t;
			t.ssText = this.ssText;
			t.ssNumber = this.ssNumber;
			t.ssBigNumber = this.ssBigNumber;
			t.ssAmount = this.ssAmount;
			t.ssFlag = this.ssFlag;
			t.ssDay = this.ssDay;
			t.ssClock = this.ssClock;
			t.ssMoment = this.ssMoment;
			t.ssBlob = this.ssBlob;
			t.OptimizedAttributes = null;
			return t;
		}

		IRecord IRecord.Duplicate() {
			return Duplicate();
		}

		public void ToXml(Object parent, System.Xml.XmlElement baseElem, String fieldName, int detailLevel) {
			System.Xml.XmlElement recordElem = VarValue.AppendChild(baseElem, "Structure");
			if (fieldName != null) {
				VarValue.AppendAttribute(recordElem, "debug.field", fieldName);
				fieldName = fieldName.ToLowerInvariant();
			}
			if (detailLevel > 0) {
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".Text")) VarValue.AppendAttribute(recordElem, "Text", ssText, detailLevel, TypeKind.Text); else VarValue.AppendOptimizedAttribute(recordElem, "Text");
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".Number")) VarValue.AppendAttribute(recordElem, "Number", ssNumber, detailLevel, TypeKind.Integer); else VarValue.AppendOptimizedAttribute(recordElem, "Number");
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".BigNumber")) VarValue.AppendAttribute(recordElem, "BigNumber", ssBigNumber, detailLevel, TypeKind.LongInteger); else VarValue.AppendOptimizedAttribute(recordElem, "BigNumber");
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".Amount")) VarValue.AppendAttribute(recordElem, "Amount", ssAmount, detailLevel, TypeKind.Decimal); else VarValue.AppendOptimizedAttribute(recordElem, "Amount");
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".Flag")) VarValue.AppendAttribute(recordElem, "Flag", ssFlag, detailLevel, TypeKind.Boolean); else VarValue.AppendOptimizedAttribute(recordElem, "Flag");
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".Day")) VarValue.AppendAttribute(recordElem, "Day", ssDay, detailLevel, TypeKind.Date); else VarValue.AppendOptimizedAttribute(recordElem, "Day");
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".Clock")) VarValue.AppendAttribute(recordElem, "Clock", ssClock, detailLevel, TypeKind.Time); else VarValue.AppendOptimizedAttribute(recordElem, "Clock");
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".Moment")) VarValue.AppendAttribute(recordElem, "Moment", ssMoment, detailLevel, TypeKind.DateTime); else VarValue.AppendOptimizedAttribute(recordElem, "Moment");
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".Blob")) VarValue.AppendAttribute(recordElem, "Blob", ssBlob, detailLevel, TypeKind.BinaryData); else VarValue.AppendOptimizedAttribute(recordElem, "Blob");
			} else {
				VarValue.AppendDeferredEvaluationElement(recordElem);
			}
		}

		public void EvaluateFields(VarValue variable, Object parent, String baseName, String fields) {
			String head = VarValue.GetHead(fields);
			String tail = VarValue.GetTail(fields);
			variable.Found = false;
			if (head == "text") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Text")) variable.Value = ssText; else variable.Optimized = true;
			} else if (head == "number") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Number")) variable.Value = ssNumber; else variable.Optimized = true;
			} else if (head == "bignumber") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".BigNumber")) variable.Value = ssBigNumber; else variable.Optimized = true;
			} else if (head == "amount") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Amount")) variable.Value = ssAmount; else variable.Optimized = true;
			} else if (head == "flag") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Flag")) variable.Value = ssFlag; else variable.Optimized = true;
			} else if (head == "day") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Day")) variable.Value = ssDay; else variable.Optimized = true;
			} else if (head == "clock") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Clock")) variable.Value = ssClock; else variable.Optimized = true;
			} else if (head == "moment") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Moment")) variable.Value = ssMoment; else variable.Optimized = true;
			} else if (head == "blob") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Blob")) variable.Value = ssBlob; else variable.Optimized = true;
			}
			if (variable.Found && tail != null) variable.EvaluateFields(this, head, tail);
		}

		public bool ChangedAttributeGet(GlobalObjectKey key) {
			throw new Exception("Method not Supported");
		}

		public bool OptimizedAttributeGet(GlobalObjectKey key) {
			throw new Exception("Method not Supported");
		}

		public object AttributeGet(GlobalObjectKey key) {
			if (key == IdText) {
				return ssText;
			} else if (key == IdNumber) {
				return ssNumber;
			} else if (key == IdBigNumber) {
				return ssBigNumber;
			} else if (key == IdAmount) {
				return ssAmount;
			} else if (key == IdFlag) {
				return ssFlag;
			} else if (key == IdDay) {
				return ssDay;
			} else if (key == IdClock) {
				return ssClock;
			} else if (key == IdMoment) {
				return ssMoment;
			} else if (key == IdBlob) {
				return ssBlob;
			} else {
				throw new Exception("Invalid key");
			}
		}
		public void FillFromOther(IRecord other) {
			if (other == null) return;
			ssText = (string) other.AttributeGet(IdText);
			ssNumber = (int) other.AttributeGet(IdNumber);
			ssBigNumber = (long) other.AttributeGet(IdBigNumber);
			ssAmount = (decimal) other.AttributeGet(IdAmount);
			ssFlag = (bool) other.AttributeGet(IdFlag);
			ssDay = (DateTime) other.AttributeGet(IdDay);
			ssClock = (DateTime) other.AttributeGet(IdClock);
			ssMoment = (DateTime) other.AttributeGet(IdMoment);
			ssBlob = (byte[]) other.AttributeGet(IdBlob);
		}
		public bool IsDefault() {
			STAllTypesStructure defaultStruct = new STAllTypesStructure(null);
			if (this.ssText != defaultStruct.ssText) return false;
			if (this.ssNumber != defaultStruct.ssNumber) return false;
			if (this.ssBigNumber != defaultStruct.ssBigNumber) return false;
			if (this.ssAmount != defaultStruct.ssAmount) return false;
			if (this.ssFlag != defaultStruct.ssFlag) return false;
			if (this.ssDay != defaultStruct.ssDay) return false;
			if (this.ssClock != defaultStruct.ssClock) return false;
			if (this.ssMoment != defaultStruct.ssMoment) return false;
			if (this.ssBlob != defaultStruct.ssBlob) return false;
			return true;
		}
	} // STAllTypesStructure

	/// <summary>
	/// Structure <code>STCustomerStructure</code> that represents the Service Studio structure
	///  <code>Customer</code> <p> Description: A customer; Code is written as an XML attribute (Attr_ prefix).</p>
	/// </summary>
	[Serializable()]
	public partial struct STCustomerStructure: ISerializable, ITypedRecord<STCustomerStructure>, ISimpleRecord {
		internal static readonly GlobalObjectKey IdAttr_Code = GlobalObjectKey.Parse("lrHFp2zdWe3cgPrRVvVkyw*LrUULhMdeIoukx0Nx2jseg");
		internal static readonly GlobalObjectKey IdName = GlobalObjectKey.Parse("lrHFp2zdWe3cgPrRVvVkyw*hUDYEzRn9F4gilt64xYtSA");

		public static void EnsureInitialized() {}
		[System.Xml.Serialization.XmlElement("Attr_Code")]
		public string ssAttr_Code;

		[System.Xml.Serialization.XmlElement("Name")]
		public string ssName;


		public BitArray OptimizedAttributes;

		public STCustomerStructure(params string[] dummy) {
			OptimizedAttributes = null;
			ssAttr_Code = "";
			ssName = "";
		}

		public BitArray[] GetDefaultOptimizedValues() {
			BitArray[] all = new BitArray[0];
			return all;
		}

		public BitArray[] AllOptimizedAttributes {
			set {
				if (value == null) {
				} else {
				}
			}
			get {
				BitArray[] all = new BitArray[0];
				return all;
			}
		}

		/// <summary>
		/// Read a record from database
		/// </summary>
		/// <param name="r"> Data base reader</param>
		/// <param name="index"> index</param>
		public void Read(IDataReader r, ref int index) {
			ssAttr_Code = r.ReadText(index++, "Customer.Attr_Code", "");
			ssName = r.ReadText(index++, "Customer.Name", "");
		}
		/// <summary>
		/// Read from database
		/// </summary>
		/// <param name="r"> Data reader</param>
		public void ReadDB(IDataReader r) {
			int index = 0;
			Read(r, ref index);
		}

		/// <summary>
		/// Read from record
		/// </summary>
		/// <param name="r"> Record</param>
		public void ReadIM(STCustomerStructure r) {
			this = r;
		}


		public static bool operator == (STCustomerStructure a, STCustomerStructure b) {
			if (a.ssAttr_Code != b.ssAttr_Code) return false;
			if (a.ssName != b.ssName) return false;
			return true;
		}

		public static bool operator != (STCustomerStructure a, STCustomerStructure b) {
			return !(a==b);
		}

		public override bool Equals(object o) {
			if (o.GetType() != typeof(STCustomerStructure)) return false;
			return (this == (STCustomerStructure) o);
		}

		public override int GetHashCode() {
			try {
				return base.GetHashCode()
				^ ssAttr_Code.GetHashCode()
				^ ssName.GetHashCode()
				;
			} catch {
				return base.GetHashCode();
			}
		}

		public void GetObjectData(SerializationInfo info, StreamingContext context) {
			Type objInfo = this.GetType();
			FieldInfo[] fields;
			fields = objInfo.GetFields(BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			for (int i = 0; i < fields.Length; i++)
			if (fields[i] .FieldType.IsSerializable)
			info.AddValue(fields[i] .Name, fields[i] .GetValue(this));
		}

		public STCustomerStructure(SerializationInfo info, StreamingContext context) {
			OptimizedAttributes = null;
			ssAttr_Code = "";
			ssName = "";
			Type objInfo = this.GetType();
			FieldInfo fieldInfo = null;
			fieldInfo = objInfo.GetField("ssAttr_Code", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssAttr_Code' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssAttr_Code = (string) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("ssName", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssName' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssName = (string) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
		}

		public void RecursiveReset() {
		}

		public void InternalRecursiveSave() {
		}


		public STCustomerStructure Duplicate() {
			STCustomerStructure t;
			t.ssAttr_Code = this.ssAttr_Code;
			t.ssName = this.ssName;
			t.OptimizedAttributes = null;
			return t;
		}

		IRecord IRecord.Duplicate() {
			return Duplicate();
		}

		public void ToXml(Object parent, System.Xml.XmlElement baseElem, String fieldName, int detailLevel) {
			System.Xml.XmlElement recordElem = VarValue.AppendChild(baseElem, "Structure");
			if (fieldName != null) {
				VarValue.AppendAttribute(recordElem, "debug.field", fieldName);
				fieldName = fieldName.ToLowerInvariant();
			}
			if (detailLevel > 0) {
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".Attr_Code")) VarValue.AppendAttribute(recordElem, "Attr_Code", ssAttr_Code, detailLevel, TypeKind.Text); else VarValue.AppendOptimizedAttribute(recordElem, "Attr_Code");
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".Name")) VarValue.AppendAttribute(recordElem, "Name", ssName, detailLevel, TypeKind.Text); else VarValue.AppendOptimizedAttribute(recordElem, "Name");
			} else {
				VarValue.AppendDeferredEvaluationElement(recordElem);
			}
		}

		public void EvaluateFields(VarValue variable, Object parent, String baseName, String fields) {
			String head = VarValue.GetHead(fields);
			String tail = VarValue.GetTail(fields);
			variable.Found = false;
			if (head == "attr_code") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Attr_Code")) variable.Value = ssAttr_Code; else variable.Optimized = true;
			} else if (head == "name") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Name")) variable.Value = ssName; else variable.Optimized = true;
			}
			if (variable.Found && tail != null) variable.EvaluateFields(this, head, tail);
		}

		public bool ChangedAttributeGet(GlobalObjectKey key) {
			throw new Exception("Method not Supported");
		}

		public bool OptimizedAttributeGet(GlobalObjectKey key) {
			throw new Exception("Method not Supported");
		}

		public object AttributeGet(GlobalObjectKey key) {
			if (key == IdAttr_Code) {
				return ssAttr_Code;
			} else if (key == IdName) {
				return ssName;
			} else {
				throw new Exception("Invalid key");
			}
		}
		public void FillFromOther(IRecord other) {
			if (other == null) return;
			ssAttr_Code = (string) other.AttributeGet(IdAttr_Code);
			ssName = (string) other.AttributeGet(IdName);
		}
		public bool IsDefault() {
			STCustomerStructure defaultStruct = new STCustomerStructure(null);
			if (this.ssAttr_Code != defaultStruct.ssAttr_Code) return false;
			if (this.ssName != defaultStruct.ssName) return false;
			return true;
		}
	} // STCustomerStructure

	/// <summary>
	/// Structure <code>STOrderLineStructure</code> that represents the Service Studio structure
	///  <code>OrderLine</code> <p> Description: An order line.</p>
	/// </summary>
	[Serializable()]
	public partial struct STOrderLineStructure: ISerializable, ITypedRecord<STOrderLineStructure>, ISimpleRecord {
		internal static readonly GlobalObjectKey IdProduct = GlobalObjectKey.Parse("lrHFp2zdWe3cgPrRVvVkyw*FtYmNtLS5FVAUeVVtNVnRw");
		internal static readonly GlobalObjectKey IdQuantity = GlobalObjectKey.Parse("lrHFp2zdWe3cgPrRVvVkyw*UCqWY6D0wZJSfCsw_e3PJQ");
		internal static readonly GlobalObjectKey IdPrice = GlobalObjectKey.Parse("lrHFp2zdWe3cgPrRVvVkyw*vWGqI9xkXtyv79Lbfbec_g");

		public static void EnsureInitialized() {}
		[System.Xml.Serialization.XmlElement("Product")]
		public string ssProduct;

		[System.Xml.Serialization.XmlElement("Quantity")]
		public int ssQuantity;

		[System.Xml.Serialization.XmlElement("Price")]
		public decimal ssPrice;


		public BitArray OptimizedAttributes;

		public STOrderLineStructure(params string[] dummy) {
			OptimizedAttributes = null;
			ssProduct = "";
			ssQuantity = 0;
			ssPrice = 0.0M;
		}

		public BitArray[] GetDefaultOptimizedValues() {
			BitArray[] all = new BitArray[0];
			return all;
		}

		public BitArray[] AllOptimizedAttributes {
			set {
				if (value == null) {
				} else {
				}
			}
			get {
				BitArray[] all = new BitArray[0];
				return all;
			}
		}

		/// <summary>
		/// Read a record from database
		/// </summary>
		/// <param name="r"> Data base reader</param>
		/// <param name="index"> index</param>
		public void Read(IDataReader r, ref int index) {
			ssProduct = r.ReadText(index++, "OrderLine.Product", "");
			ssQuantity = r.ReadInteger(index++, "OrderLine.Quantity", 0);
			ssPrice = r.ReadDecimal(index++, "OrderLine.Price", 0.0M);
		}
		/// <summary>
		/// Read from database
		/// </summary>
		/// <param name="r"> Data reader</param>
		public void ReadDB(IDataReader r) {
			int index = 0;
			Read(r, ref index);
		}

		/// <summary>
		/// Read from record
		/// </summary>
		/// <param name="r"> Record</param>
		public void ReadIM(STOrderLineStructure r) {
			this = r;
		}


		public static bool operator == (STOrderLineStructure a, STOrderLineStructure b) {
			if (a.ssProduct != b.ssProduct) return false;
			if (a.ssQuantity != b.ssQuantity) return false;
			if (a.ssPrice != b.ssPrice) return false;
			return true;
		}

		public static bool operator != (STOrderLineStructure a, STOrderLineStructure b) {
			return !(a==b);
		}

		public override bool Equals(object o) {
			if (o.GetType() != typeof(STOrderLineStructure)) return false;
			return (this == (STOrderLineStructure) o);
		}

		public override int GetHashCode() {
			try {
				return base.GetHashCode()
				^ ssProduct.GetHashCode()
				^ ssQuantity.GetHashCode()
				^ ssPrice.GetHashCode()
				;
			} catch {
				return base.GetHashCode();
			}
		}

		public void GetObjectData(SerializationInfo info, StreamingContext context) {
			Type objInfo = this.GetType();
			FieldInfo[] fields;
			fields = objInfo.GetFields(BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			for (int i = 0; i < fields.Length; i++)
			if (fields[i] .FieldType.IsSerializable)
			info.AddValue(fields[i] .Name, fields[i] .GetValue(this));
		}

		public STOrderLineStructure(SerializationInfo info, StreamingContext context) {
			OptimizedAttributes = null;
			ssProduct = "";
			ssQuantity = 0;
			ssPrice = 0.0M;
			Type objInfo = this.GetType();
			FieldInfo fieldInfo = null;
			fieldInfo = objInfo.GetField("ssProduct", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssProduct' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssProduct = (string) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("ssQuantity", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssQuantity' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssQuantity = (int) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("ssPrice", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssPrice' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssPrice = (decimal) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
		}

		public void RecursiveReset() {
		}

		public void InternalRecursiveSave() {
		}


		public STOrderLineStructure Duplicate() {
			STOrderLineStructure t;
			t.ssProduct = this.ssProduct;
			t.ssQuantity = this.ssQuantity;
			t.ssPrice = this.ssPrice;
			t.OptimizedAttributes = null;
			return t;
		}

		IRecord IRecord.Duplicate() {
			return Duplicate();
		}

		public void ToXml(Object parent, System.Xml.XmlElement baseElem, String fieldName, int detailLevel) {
			System.Xml.XmlElement recordElem = VarValue.AppendChild(baseElem, "Structure");
			if (fieldName != null) {
				VarValue.AppendAttribute(recordElem, "debug.field", fieldName);
				fieldName = fieldName.ToLowerInvariant();
			}
			if (detailLevel > 0) {
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".Product")) VarValue.AppendAttribute(recordElem, "Product", ssProduct, detailLevel, TypeKind.Text); else VarValue.AppendOptimizedAttribute(recordElem, "Product");
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".Quantity")) VarValue.AppendAttribute(recordElem, "Quantity", ssQuantity, detailLevel, TypeKind.Integer); else VarValue.AppendOptimizedAttribute(recordElem, "Quantity");
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".Price")) VarValue.AppendAttribute(recordElem, "Price", ssPrice, detailLevel, TypeKind.Decimal); else VarValue.AppendOptimizedAttribute(recordElem, "Price");
			} else {
				VarValue.AppendDeferredEvaluationElement(recordElem);
			}
		}

		public void EvaluateFields(VarValue variable, Object parent, String baseName, String fields) {
			String head = VarValue.GetHead(fields);
			String tail = VarValue.GetTail(fields);
			variable.Found = false;
			if (head == "product") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Product")) variable.Value = ssProduct; else variable.Optimized = true;
			} else if (head == "quantity") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Quantity")) variable.Value = ssQuantity; else variable.Optimized = true;
			} else if (head == "price") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Price")) variable.Value = ssPrice; else variable.Optimized = true;
			}
			if (variable.Found && tail != null) variable.EvaluateFields(this, head, tail);
		}

		public bool ChangedAttributeGet(GlobalObjectKey key) {
			throw new Exception("Method not Supported");
		}

		public bool OptimizedAttributeGet(GlobalObjectKey key) {
			throw new Exception("Method not Supported");
		}

		public object AttributeGet(GlobalObjectKey key) {
			if (key == IdProduct) {
				return ssProduct;
			} else if (key == IdQuantity) {
				return ssQuantity;
			} else if (key == IdPrice) {
				return ssPrice;
			} else {
				throw new Exception("Invalid key");
			}
		}
		public void FillFromOther(IRecord other) {
			if (other == null) return;
			ssProduct = (string) other.AttributeGet(IdProduct);
			ssQuantity = (int) other.AttributeGet(IdQuantity);
			ssPrice = (decimal) other.AttributeGet(IdPrice);
		}
		public bool IsDefault() {
			STOrderLineStructure defaultStruct = new STOrderLineStructure(null);
			if (this.ssProduct != defaultStruct.ssProduct) return false;
			if (this.ssQuantity != defaultStruct.ssQuantity) return false;
			if (this.ssPrice != defaultStruct.ssPrice) return false;
			return true;
		}
	} // STOrderLineStructure

	/// <summary>
	/// Structure <code>STOrderStructure</code> that represents the Service Studio structure
	///  <code>Order</code> <p> Description: An order with a nested record and a nested record list; Id is an XML attribute.</p>
	/// </summary>
	[Serializable()]
	public partial struct STOrderStructure: ISerializable, ITypedRecord<STOrderStructure>, ISimpleRecord {
		internal static readonly GlobalObjectKey IdAttr_Id = GlobalObjectKey.Parse("lrHFp2zdWe3cgPrRVvVkyw*Lj2ZaaxpaFIKa24H7DNCHg");
		internal static readonly GlobalObjectKey IdNumber = GlobalObjectKey.Parse("lrHFp2zdWe3cgPrRVvVkyw*hA0r_3u4qNxDkURAOK69eg");
		internal static readonly GlobalObjectKey IdCustomer = GlobalObjectKey.Parse("lrHFp2zdWe3cgPrRVvVkyw*X4BiCLgyR2n8HB2BeVt6hQ");
		internal static readonly GlobalObjectKey IdLines = GlobalObjectKey.Parse("lrHFp2zdWe3cgPrRVvVkyw*NZJHYKM6+bY1cwTL3q6MKw");

		public static void EnsureInitialized() {}
		[System.Xml.Serialization.XmlElement("Attr_Id")]
		public long ssAttr_Id;

		[System.Xml.Serialization.XmlElement("Number")]
		public string ssNumber;

		[System.Xml.Serialization.XmlElement("Customer")]
		public RCCustomerRecord ssCustomer;

		[System.Xml.Serialization.XmlElement("Lines")]
		public RLOrderLineRecordList ssLines;


		public BitArray OptimizedAttributes;

		public STOrderStructure(params string[] dummy) {
			OptimizedAttributes = null;
			ssAttr_Id = 0L;
			ssNumber = "";
			ssCustomer = new RCCustomerRecord(null);
			ssLines = new RLOrderLineRecordList();
		}

		public BitArray[] GetDefaultOptimizedValues() {
			BitArray[] all = new BitArray[1];
			all[0] = null;
			return all;
		}

		public BitArray[] AllOptimizedAttributes {
			set {
				if (value == null) {
				} else {
					ssCustomer.OptimizedAttributes = value[0];
				}
			}
			get {
				BitArray[] all = new BitArray[1];
				all[0] = null;
				return all;
			}
		}

		/// <summary>
		/// Read a record from database
		/// </summary>
		/// <param name="r"> Data base reader</param>
		/// <param name="index"> index</param>
		public void Read(IDataReader r, ref int index) {
			ssAttr_Id = r.ReadLongInteger(index++, "Order.Attr_Id", 0L);
			ssNumber = r.ReadText(index++, "Order.Number", "");
		}
		/// <summary>
		/// Read from database
		/// </summary>
		/// <param name="r"> Data reader</param>
		public void ReadDB(IDataReader r) {
			int index = 0;
			Read(r, ref index);
		}

		/// <summary>
		/// Read from record
		/// </summary>
		/// <param name="r"> Record</param>
		public void ReadIM(STOrderStructure r) {
			this = r;
		}


		public static bool operator == (STOrderStructure a, STOrderStructure b) {
			if (a.ssAttr_Id != b.ssAttr_Id) return false;
			if (a.ssNumber != b.ssNumber) return false;
			if (a.ssCustomer != b.ssCustomer) return false;
			if (a.ssLines != b.ssLines) return false;
			return true;
		}

		public static bool operator != (STOrderStructure a, STOrderStructure b) {
			return !(a==b);
		}

		public override bool Equals(object o) {
			if (o.GetType() != typeof(STOrderStructure)) return false;
			return (this == (STOrderStructure) o);
		}

		public override int GetHashCode() {
			try {
				return base.GetHashCode()
				^ ssAttr_Id.GetHashCode()
				^ ssNumber.GetHashCode()
				^ ssCustomer.GetHashCode()
				^ ssLines.GetHashCode()
				;
			} catch {
				return base.GetHashCode();
			}
		}

		public void GetObjectData(SerializationInfo info, StreamingContext context) {
			Type objInfo = this.GetType();
			FieldInfo[] fields;
			fields = objInfo.GetFields(BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			for (int i = 0; i < fields.Length; i++)
			if (fields[i] .FieldType.IsSerializable)
			info.AddValue(fields[i] .Name, fields[i] .GetValue(this));
		}

		public STOrderStructure(SerializationInfo info, StreamingContext context) {
			OptimizedAttributes = null;
			ssAttr_Id = 0L;
			ssNumber = "";
			ssCustomer = new RCCustomerRecord(null);
			ssLines = new RLOrderLineRecordList();
			Type objInfo = this.GetType();
			FieldInfo fieldInfo = null;
			fieldInfo = objInfo.GetField("ssAttr_Id", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssAttr_Id' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssAttr_Id = (long) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("ssNumber", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssNumber' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssNumber = (string) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("ssCustomer", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssCustomer' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssCustomer = (RCCustomerRecord) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("ssLines", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssLines' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssLines = (RLOrderLineRecordList) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
		}

		public void RecursiveReset() {
			ssCustomer.RecursiveReset();
			ssLines.RecursiveReset();
		}

		public void InternalRecursiveSave() {
			ssCustomer.InternalRecursiveSave();
			ssLines.InternalRecursiveSave();
		}


		public STOrderStructure Duplicate() {
			STOrderStructure t;
			t.ssAttr_Id = this.ssAttr_Id;
			t.ssNumber = this.ssNumber;
			t.ssCustomer = (RCCustomerRecord) this.ssCustomer.Duplicate();
			t.ssLines = (RLOrderLineRecordList) this.ssLines.Duplicate();
			t.OptimizedAttributes = null;
			return t;
		}

		IRecord IRecord.Duplicate() {
			return Duplicate();
		}

		public void ToXml(Object parent, System.Xml.XmlElement baseElem, String fieldName, int detailLevel) {
			System.Xml.XmlElement recordElem = VarValue.AppendChild(baseElem, "Structure");
			if (fieldName != null) {
				VarValue.AppendAttribute(recordElem, "debug.field", fieldName);
				fieldName = fieldName.ToLowerInvariant();
			}
			if (detailLevel > 0) {
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".Attr_Id")) VarValue.AppendAttribute(recordElem, "Attr_Id", ssAttr_Id, detailLevel, TypeKind.LongInteger); else VarValue.AppendOptimizedAttribute(recordElem, "Attr_Id");
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".Number")) VarValue.AppendAttribute(recordElem, "Number", ssNumber, detailLevel, TypeKind.Text); else VarValue.AppendOptimizedAttribute(recordElem, "Number");
				ssCustomer.ToXml(this, recordElem, "Customer", detailLevel - 1);
				ssLines.ToXml(this, recordElem, "Lines", detailLevel - 1);
			} else {
				VarValue.AppendDeferredEvaluationElement(recordElem);
			}
		}

		public void EvaluateFields(VarValue variable, Object parent, String baseName, String fields) {
			String head = VarValue.GetHead(fields);
			String tail = VarValue.GetTail(fields);
			variable.Found = false;
			if (head == "attr_id") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Attr_Id")) variable.Value = ssAttr_Id; else variable.Optimized = true;
			} else if (head == "number") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Number")) variable.Value = ssNumber; else variable.Optimized = true;
			} else if (head == "customer") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Customer")) variable.Value = ssCustomer; else variable.Optimized = true;
				variable.SetFieldName("customer");
			} else if (head == "lines") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Lines")) variable.Value = ssLines; else variable.Optimized = true;
				variable.SetFieldName("lines");
			}
			if (variable.Found && tail != null) variable.EvaluateFields(this, head, tail);
		}

		public bool ChangedAttributeGet(GlobalObjectKey key) {
			throw new Exception("Method not Supported");
		}

		public bool OptimizedAttributeGet(GlobalObjectKey key) {
			throw new Exception("Method not Supported");
		}

		public object AttributeGet(GlobalObjectKey key) {
			if (key == IdAttr_Id) {
				return ssAttr_Id;
			} else if (key == IdNumber) {
				return ssNumber;
			} else if (key == IdCustomer) {
				return ssCustomer;
			} else if (key == IdLines) {
				return ssLines;
			} else {
				throw new Exception("Invalid key");
			}
		}
		public void FillFromOther(IRecord other) {
			if (other == null) return;
			ssAttr_Id = (long) other.AttributeGet(IdAttr_Id);
			ssNumber = (string) other.AttributeGet(IdNumber);
			ssCustomer.FillFromOther((IRecord) other.AttributeGet(IdCustomer));
			ssLines = new RLOrderLineRecordList();
			ssLines.FillFromOther((IOSList) other.AttributeGet(IdLines));
		}
		public bool IsDefault() {
			STOrderStructure defaultStruct = new STOrderStructure(null);
			if (this.ssAttr_Id != defaultStruct.ssAttr_Id) return false;
			if (this.ssNumber != defaultStruct.ssNumber) return false;
			if (this.ssCustomer != defaultStruct.ssCustomer) return false;
			if (this.ssLines != null && this.ssLines.Length != 0) return false;
			return true;
		}
	} // STOrderStructure

	/// <summary>
	/// Structure <code>STKitStructure</code> that represents the Service Studio structure
	///  <code>Kit</code> <p> Description: An order whose XML attribute (Attr_Id) is declared after its nested record and list.</p>
	/// </summary>
	[Serializable()]
	public partial struct STKitStructure: ISerializable, ITypedRecord<STKitStructure>, ISimpleRecord {
		internal static readonly GlobalObjectKey IdAttr_Id = GlobalObjectKey.Parse("kItFp2zdWe3cgPrRVvVkyw*Lj2ZaaxpaFIKa24H7DNCHg");
		internal static readonly GlobalObjectKey IdNumber = GlobalObjectKey.Parse("kItFp2zdWe3cgPrRVvVkyw*hA0r_3u4qNxDkURAOK69eg");
		internal static readonly GlobalObjectKey IdCustomer = GlobalObjectKey.Parse("kItFp2zdWe3cgPrRVvVkyw*X4BiCLgyR2n8HB2BeVt6hQ");
		internal static readonly GlobalObjectKey IdLines = GlobalObjectKey.Parse("kItFp2zdWe3cgPrRVvVkyw*NZJHYKM6+bY1cwTL3q6MKw");

		public static void EnsureInitialized() {}
		[System.Xml.Serialization.XmlElement("Number")]
		public string ssNumber;

		[System.Xml.Serialization.XmlElement("Customer")]
		public RCCustomerRecord ssCustomer;

		[System.Xml.Serialization.XmlElement("Lines")]
		public RLOrderLineRecordList ssLines;

		[System.Xml.Serialization.XmlElement("Attr_Id")]
		public long ssAttr_Id;


		public BitArray OptimizedAttributes;

		public STKitStructure(params string[] dummy) {
			OptimizedAttributes = null;
			ssAttr_Id = 0L;
			ssNumber = "";
			ssCustomer = new RCCustomerRecord(null);
			ssLines = new RLOrderLineRecordList();
		}

		public BitArray[] GetDefaultOptimizedValues() {
			BitArray[] all = new BitArray[1];
			all[0] = null;
			return all;
		}

		public BitArray[] AllOptimizedAttributes {
			set {
				if (value == null) {
				} else {
					ssCustomer.OptimizedAttributes = value[0];
				}
			}
			get {
				BitArray[] all = new BitArray[1];
				all[0] = null;
				return all;
			}
		}

		/// <summary>
		/// Read a record from database
		/// </summary>
		/// <param name="r"> Data base reader</param>
		/// <param name="index"> index</param>
		public void Read(IDataReader r, ref int index) {
			ssAttr_Id = r.ReadLongInteger(index++, "Kit.Attr_Id", 0L);
			ssNumber = r.ReadText(index++, "Kit.Number", "");
		}
		/// <summary>
		/// Read from database
		/// </summary>
		/// <param name="r"> Data reader</param>
		public void ReadDB(IDataReader r) {
			int index = 0;
			Read(r, ref index);
		}

		/// <summary>
		/// Read from record
		/// </summary>
		/// <param name="r"> Record</param>
		public void ReadIM(STKitStructure r) {
			this = r;
		}


		public static bool operator == (STKitStructure a, STKitStructure b) {
			if (a.ssAttr_Id != b.ssAttr_Id) return false;
			if (a.ssNumber != b.ssNumber) return false;
			if (a.ssCustomer != b.ssCustomer) return false;
			if (a.ssLines != b.ssLines) return false;
			return true;
		}

		public static bool operator != (STKitStructure a, STKitStructure b) {
			return !(a==b);
		}

		public override bool Equals(object o) {
			if (o.GetType() != typeof(STKitStructure)) return false;
			return (this == (STKitStructure) o);
		}

		public override int GetHashCode() {
			try {
				return base.GetHashCode()
				^ ssAttr_Id.GetHashCode()
				^ ssNumber.GetHashCode()
				^ ssCustomer.GetHashCode()
				^ ssLines.GetHashCode()
				;
			} catch {
				return base.GetHashCode();
			}
		}

		public void GetObjectData(SerializationInfo info, StreamingContext context) {
			Type objInfo = this.GetType();
			FieldInfo[] fields;
			fields = objInfo.GetFields(BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			for (int i = 0; i < fields.Length; i++)
			if (fields[i] .FieldType.IsSerializable)
			info.AddValue(fields[i] .Name, fields[i] .GetValue(this));
		}

		public STKitStructure(SerializationInfo info, StreamingContext context) {
			OptimizedAttributes = null;
			ssAttr_Id = 0L;
			ssNumber = "";
			ssCustomer = new RCCustomerRecord(null);
			ssLines = new RLOrderLineRecordList();
			Type objInfo = this.GetType();
			FieldInfo fieldInfo = null;
			fieldInfo = objInfo.GetField("ssAttr_Id", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssAttr_Id' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssAttr_Id = (long) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("ssNumber", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssNumber' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssNumber = (string) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("ssCustomer", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssCustomer' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssCustomer = (RCCustomerRecord) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("ssLines", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssLines' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssLines = (RLOrderLineRecordList) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
		}

		public void RecursiveReset() {
			ssCustomer.RecursiveReset();
			ssLines.RecursiveReset();
		}

		public void InternalRecursiveSave() {
			ssCustomer.InternalRecursiveSave();
			ssLines.InternalRecursiveSave();
		}


		public STKitStructure Duplicate() {
			STKitStructure t;
			t.ssAttr_Id = this.ssAttr_Id;
			t.ssNumber = this.ssNumber;
			t.ssCustomer = (RCCustomerRecord) this.ssCustomer.Duplicate();
			t.ssLines = (RLOrderLineRecordList) this.ssLines.Duplicate();
			t.OptimizedAttributes = null;
			return t;
		}

		IRecord IRecord.Duplicate() {
			return Duplicate();
		}

		public void ToXml(Object parent, System.Xml.XmlElement baseElem, String fieldName, int detailLevel) {
			System.Xml.XmlElement recordElem = VarValue.AppendChild(baseElem, "Structure");
			if (fieldName != null) {
				VarValue.AppendAttribute(recordElem, "debug.field", fieldName);
				fieldName = fieldName.ToLowerInvariant();
			}
			if (detailLevel > 0) {
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".Attr_Id")) VarValue.AppendAttribute(recordElem, "Attr_Id", ssAttr_Id, detailLevel, TypeKind.LongInteger); else VarValue.AppendOptimizedAttribute(recordElem, "Attr_Id");
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".Number")) VarValue.AppendAttribute(recordElem, "Number", ssNumber, detailLevel, TypeKind.Text); else VarValue.AppendOptimizedAttribute(recordElem, "Number");
				ssCustomer.ToXml(this, recordElem, "Customer", detailLevel - 1);
				ssLines.ToXml(this, recordElem, "Lines", detailLevel - 1);
			} else {
				VarValue.AppendDeferredEvaluationElement(recordElem);
			}
		}

		public void EvaluateFields(VarValue variable, Object parent, String baseName, String fields) {
			String head = VarValue.GetHead(fields);
			String tail = VarValue.GetTail(fields);
			variable.Found = false;
			if (head == "attr_id") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Attr_Id")) variable.Value = ssAttr_Id; else variable.Optimized = true;
			} else if (head == "number") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Number")) variable.Value = ssNumber; else variable.Optimized = true;
			} else if (head == "customer") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Customer")) variable.Value = ssCustomer; else variable.Optimized = true;
				variable.SetFieldName("customer");
			} else if (head == "lines") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Lines")) variable.Value = ssLines; else variable.Optimized = true;
				variable.SetFieldName("lines");
			}
			if (variable.Found && tail != null) variable.EvaluateFields(this, head, tail);
		}

		public bool ChangedAttributeGet(GlobalObjectKey key) {
			throw new Exception("Method not Supported");
		}

		public bool OptimizedAttributeGet(GlobalObjectKey key) {
			throw new Exception("Method not Supported");
		}

		public object AttributeGet(GlobalObjectKey key) {
			if (key == IdAttr_Id) {
				return ssAttr_Id;
			} else if (key == IdNumber) {
				return ssNumber;
			} else if (key == IdCustomer) {
				return ssCustomer;
			} else if (key == IdLines) {
				return ssLines;
			} else {
				throw new Exception("Invalid key");
			}
		}
		public void FillFromOther(IRecord other) {
			if (other == null) return;
			ssAttr_Id = (long) other.AttributeGet(IdAttr_Id);
			ssNumber = (string) other.AttributeGet(IdNumber);
			ssCustomer.FillFromOther((IRecord) other.AttributeGet(IdCustomer));
			ssLines = new RLOrderLineRecordList();
			ssLines.FillFromOther((IOSList) other.AttributeGet(IdLines));
		}
		public bool IsDefault() {
			STKitStructure defaultStruct = new STKitStructure(null);
			if (this.ssAttr_Id != defaultStruct.ssAttr_Id) return false;
			if (this.ssNumber != defaultStruct.ssNumber) return false;
			if (this.ssCustomer != defaultStruct.ssCustomer) return false;
			if (this.ssLines != null && this.ssLines.Length != 0) return false;
			return true;
		}
	} // STKitStructure

	/// <summary>
	/// Structure <code>STNoteStructure</code> that represents the Service Studio structure
	///  <code>Note</code> <p> Description: An element with an attribute (Attr_ prefix) and text content (Cont_ prefix).</p>
	/// </summary>
	[Serializable()]
	public partial struct STNoteStructure: ISerializable, ITypedRecord<STNoteStructure>, ISimpleRecord {
		internal static readonly GlobalObjectKey IdAttr_Lang = GlobalObjectKey.Parse("lrHFp2zdWe3cgPrRVvVkyw*XCnxZDBOI9+K_0szZQB4vw");
		internal static readonly GlobalObjectKey IdCont_Text = GlobalObjectKey.Parse("lrHFp2zdWe3cgPrRVvVkyw*XztAZNHu5bEoxJM+8IYszg");

		public static void EnsureInitialized() {}
		[System.Xml.Serialization.XmlElement("Attr_Lang")]
		public string ssAttr_Lang;

		[System.Xml.Serialization.XmlElement("Cont_Text")]
		public string ssCont_Text;


		public BitArray OptimizedAttributes;

		public STNoteStructure(params string[] dummy) {
			OptimizedAttributes = null;
			ssAttr_Lang = "";
			ssCont_Text = "";
		}

		public BitArray[] GetDefaultOptimizedValues() {
			BitArray[] all = new BitArray[0];
			return all;
		}

		public BitArray[] AllOptimizedAttributes {
			set {
				if (value == null) {
				} else {
				}
			}
			get {
				BitArray[] all = new BitArray[0];
				return all;
			}
		}

		/// <summary>
		/// Read a record from database
		/// </summary>
		/// <param name="r"> Data base reader</param>
		/// <param name="index"> index</param>
		public void Read(IDataReader r, ref int index) {
			ssAttr_Lang = r.ReadText(index++, "Note.Attr_Lang", "");
			ssCont_Text = r.ReadText(index++, "Note.Cont_Text", "");
		}
		/// <summary>
		/// Read from database
		/// </summary>
		/// <param name="r"> Data reader</param>
		public void ReadDB(IDataReader r) {
			int index = 0;
			Read(r, ref index);
		}

		/// <summary>
		/// Read from record
		/// </summary>
		/// <param name="r"> Record</param>
		public void ReadIM(STNoteStructure r) {
			this = r;
		}


		public static bool operator == (STNoteStructure a, STNoteStructure b) {
			if (a.ssAttr_Lang != b.ssAttr_Lang) return false;
			if (a.ssCont_Text != b.ssCont_Text) return false;
			return true;
		}

		public static bool operator != (STNoteStructure a, STNoteStructure b) {
			return !(a==b);
		}

		public override bool Equals(object o) {
			if (o.GetType() != typeof(STNoteStructure)) return false;
			return (this == (STNoteStructure) o);
		}

		public override int GetHashCode() {
			try {
				return base.GetHashCode()
				^ ssAttr_Lang.GetHashCode()
				^ ssCont_Text.GetHashCode()
				;
			} catch {
				return base.GetHashCode();
			}
		}

		public void GetObjectData(SerializationInfo info, StreamingContext context) {
			Type objInfo = this.GetType();
			FieldInfo[] fields;
			fields = objInfo.GetFields(BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			for (int i = 0; i < fields.Length; i++)
			if (fields[i] .FieldType.IsSerializable)
			info.AddValue(fields[i] .Name, fields[i] .GetValue(this));
		}

		public STNoteStructure(SerializationInfo info, StreamingContext context) {
			OptimizedAttributes = null;
			ssAttr_Lang = "";
			ssCont_Text = "";
			Type objInfo = this.GetType();
			FieldInfo fieldInfo = null;
			fieldInfo = objInfo.GetField("ssAttr_Lang", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssAttr_Lang' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssAttr_Lang = (string) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("ssCont_Text", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssCont_Text' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssCont_Text = (string) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
		}

		public void RecursiveReset() {
		}

		public void InternalRecursiveSave() {
		}


		public STNoteStructure Duplicate() {
			STNoteStructure t;
			t.ssAttr_Lang = this.ssAttr_Lang;
			t.ssCont_Text = this.ssCont_Text;
			t.OptimizedAttributes = null;
			return t;
		}

		IRecord IRecord.Duplicate() {
			return Duplicate();
		}

		public void ToXml(Object parent, System.Xml.XmlElement baseElem, String fieldName, int detailLevel) {
			System.Xml.XmlElement recordElem = VarValue.AppendChild(baseElem, "Structure");
			if (fieldName != null) {
				VarValue.AppendAttribute(recordElem, "debug.field", fieldName);
				fieldName = fieldName.ToLowerInvariant();
			}
			if (detailLevel > 0) {
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".Attr_Lang")) VarValue.AppendAttribute(recordElem, "Attr_Lang", ssAttr_Lang, detailLevel, TypeKind.Text); else VarValue.AppendOptimizedAttribute(recordElem, "Attr_Lang");
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".Cont_Text")) VarValue.AppendAttribute(recordElem, "Cont_Text", ssCont_Text, detailLevel, TypeKind.Text); else VarValue.AppendOptimizedAttribute(recordElem, "Cont_Text");
			} else {
				VarValue.AppendDeferredEvaluationElement(recordElem);
			}
		}

		public void EvaluateFields(VarValue variable, Object parent, String baseName, String fields) {
			String head = VarValue.GetHead(fields);
			String tail = VarValue.GetTail(fields);
			variable.Found = false;
			if (head == "attr_lang") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Attr_Lang")) variable.Value = ssAttr_Lang; else variable.Optimized = true;
			} else if (head == "cont_text") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Cont_Text")) variable.Value = ssCont_Text; else variable.Optimized = true;
			}
			if (variable.Found && tail != null) variable.EvaluateFields(this, head, tail);
		}

		public bool ChangedAttributeGet(GlobalObjectKey key) {
			throw new Exception("Method not Supported");
		}

		public bool OptimizedAttributeGet(GlobalObjectKey key) {
			throw new Exception("Method not Supported");
		}

		public object AttributeGet(GlobalObjectKey key) {
			if (key == IdAttr_Lang) {
				return ssAttr_Lang;
			} else if (key == IdCont_Text) {
				return ssCont_Text;
			} else {
				throw new Exception("Invalid key");
			}
		}
		public void FillFromOther(IRecord other) {
			if (other == null) return;
			ssAttr_Lang = (string) other.AttributeGet(IdAttr_Lang);
			ssCont_Text = (string) other.AttributeGet(IdCont_Text);
		}
		public bool IsDefault() {
			STNoteStructure defaultStruct = new STNoteStructure(null);
			if (this.ssAttr_Lang != defaultStruct.ssAttr_Lang) return false;
			if (this.ssCont_Text != defaultStruct.ssCont_Text) return false;
			return true;
		}
	} // STNoteStructure

	/// <summary>
	/// Structure <code>STLevel3Structure</code> that represents the Service Studio structure
	///  <code>Level3</code> <p> Description: Innermost of three nesting levels.</p>
	/// </summary>
	[Serializable()]
	public partial struct STLevel3Structure: ISerializable, ITypedRecord<STLevel3Structure>, ISimpleRecord {
		internal static readonly GlobalObjectKey IdName = GlobalObjectKey.Parse("lrHFp2zdWe3cgPrRVvVkyw*3LYo4qrWRFpNoIYCrYzuTA");

		public static void EnsureInitialized() {}
		[System.Xml.Serialization.XmlElement("Name")]
		public string ssName;


		public BitArray OptimizedAttributes;

		public STLevel3Structure(params string[] dummy) {
			OptimizedAttributes = null;
			ssName = "";
		}

		public BitArray[] GetDefaultOptimizedValues() {
			BitArray[] all = new BitArray[0];
			return all;
		}

		public BitArray[] AllOptimizedAttributes {
			set {
				if (value == null) {
				} else {
				}
			}
			get {
				BitArray[] all = new BitArray[0];
				return all;
			}
		}

		/// <summary>
		/// Read a record from database
		/// </summary>
		/// <param name="r"> Data base reader</param>
		/// <param name="index"> index</param>
		public void Read(IDataReader r, ref int index) {
			ssName = r.ReadText(index++, "Level3.Name", "");
		}
		/// <summary>
		/// Read from database
		/// </summary>
		/// <param name="r"> Data reader</param>
		public void ReadDB(IDataReader r) {
			int index = 0;
			Read(r, ref index);
		}

		/// <summary>
		/// Read from record
		/// </summary>
		/// <param name="r"> Record</param>
		public void ReadIM(STLevel3Structure r) {
			this = r;
		}


		public static bool operator == (STLevel3Structure a, STLevel3Structure b) {
			if (a.ssName != b.ssName) return false;
			return true;
		}

		public static bool operator != (STLevel3Structure a, STLevel3Structure b) {
			return !(a==b);
		}

		public override bool Equals(object o) {
			if (o.GetType() != typeof(STLevel3Structure)) return false;
			return (this == (STLevel3Structure) o);
		}

		public override int GetHashCode() {
			try {
				return base.GetHashCode()
				^ ssName.GetHashCode()
				;
			} catch {
				return base.GetHashCode();
			}
		}

		public void GetObjectData(SerializationInfo info, StreamingContext context) {
			Type objInfo = this.GetType();
			FieldInfo[] fields;
			fields = objInfo.GetFields(BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			for (int i = 0; i < fields.Length; i++)
			if (fields[i] .FieldType.IsSerializable)
			info.AddValue(fields[i] .Name, fields[i] .GetValue(this));
		}

		public STLevel3Structure(SerializationInfo info, StreamingContext context) {
			OptimizedAttributes = null;
			ssName = "";
			Type objInfo = this.GetType();
			FieldInfo fieldInfo = null;
			fieldInfo = objInfo.GetField("ssName", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssName' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssName = (string) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
		}

		public void RecursiveReset() {
		}

		public void InternalRecursiveSave() {
		}


		public STLevel3Structure Duplicate() {
			STLevel3Structure t;
			t.ssName = this.ssName;
			t.OptimizedAttributes = null;
			return t;
		}

		IRecord IRecord.Duplicate() {
			return Duplicate();
		}

		public void ToXml(Object parent, System.Xml.XmlElement baseElem, String fieldName, int detailLevel) {
			System.Xml.XmlElement recordElem = VarValue.AppendChild(baseElem, "Structure");
			if (fieldName != null) {
				VarValue.AppendAttribute(recordElem, "debug.field", fieldName);
				fieldName = fieldName.ToLowerInvariant();
			}
			if (detailLevel > 0) {
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".Name")) VarValue.AppendAttribute(recordElem, "Name", ssName, detailLevel, TypeKind.Text); else VarValue.AppendOptimizedAttribute(recordElem, "Name");
			} else {
				VarValue.AppendDeferredEvaluationElement(recordElem);
			}
		}

		public void EvaluateFields(VarValue variable, Object parent, String baseName, String fields) {
			String head = VarValue.GetHead(fields);
			String tail = VarValue.GetTail(fields);
			variable.Found = false;
			if (head == "name") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Name")) variable.Value = ssName; else variable.Optimized = true;
			}
			if (variable.Found && tail != null) variable.EvaluateFields(this, head, tail);
		}

		public bool ChangedAttributeGet(GlobalObjectKey key) {
			throw new Exception("Method not Supported");
		}

		public bool OptimizedAttributeGet(GlobalObjectKey key) {
			throw new Exception("Method not Supported");
		}

		public object AttributeGet(GlobalObjectKey key) {
			if (key == IdName) {
				return ssName;
			} else {
				throw new Exception("Invalid key");
			}
		}
		public void FillFromOther(IRecord other) {
			if (other == null) return;
			ssName = (string) other.AttributeGet(IdName);
		}
		public bool IsDefault() {
			STLevel3Structure defaultStruct = new STLevel3Structure(null);
			if (this.ssName != defaultStruct.ssName) return false;
			return true;
		}
	} // STLevel3Structure

	/// <summary>
	/// Structure <code>STLevel2Structure</code> that represents the Service Studio structure
	///  <code>Level2</code> <p> Description: Middle of three nesting levels.</p>
	/// </summary>
	[Serializable()]
	public partial struct STLevel2Structure: ISerializable, ITypedRecord<STLevel2Structure>, ISimpleRecord {
		internal static readonly GlobalObjectKey IdName = GlobalObjectKey.Parse("lrHFp2zdWe3cgPrRVvVkyw*I5EHDiCRonq98SZkLBi7fA");
		internal static readonly GlobalObjectKey IdChild = GlobalObjectKey.Parse("lrHFp2zdWe3cgPrRVvVkyw*s8Be3B1bkv1lGZZWl8knFg");

		public static void EnsureInitialized() {}
		[System.Xml.Serialization.XmlElement("Name")]
		public string ssName;

		[System.Xml.Serialization.XmlElement("Child")]
		public RCLevel3Record ssChild;


		public BitArray OptimizedAttributes;

		public STLevel2Structure(params string[] dummy) {
			OptimizedAttributes = null;
			ssName = "";
			ssChild = new RCLevel3Record(null);
		}

		public BitArray[] GetDefaultOptimizedValues() {
			BitArray[] all = new BitArray[1];
			all[0] = null;
			return all;
		}

		public BitArray[] AllOptimizedAttributes {
			set {
				if (value == null) {
				} else {
					ssChild.OptimizedAttributes = value[0];
				}
			}
			get {
				BitArray[] all = new BitArray[1];
				all[0] = null;
				return all;
			}
		}

		/// <summary>
		/// Read a record from database
		/// </summary>
		/// <param name="r"> Data base reader</param>
		/// <param name="index"> index</param>
		public void Read(IDataReader r, ref int index) {
			ssName = r.ReadText(index++, "Level2.Name", "");
		}
		/// <summary>
		/// Read from database
		/// </summary>
		/// <param name="r"> Data reader</param>
		public void ReadDB(IDataReader r) {
			int index = 0;
			Read(r, ref index);
		}

		/// <summary>
		/// Read from record
		/// </summary>
		/// <param name="r"> Record</param>
		public void ReadIM(STLevel2Structure r) {
			this = r;
		}


		public static bool operator == (STLevel2Structure a, STLevel2Structure b) {
			if (a.ssName != b.ssName) return false;
			if (a.ssChild != b.ssChild) return false;
			return true;
		}

		public static bool operator != (STLevel2Structure a, STLevel2Structure b) {
			return !(a==b);
		}

		public override bool Equals(object o) {
			if (o.GetType() != typeof(STLevel2Structure)) return false;
			return (this == (STLevel2Structure) o);
		}

		public override int GetHashCode() {
			try {
				return base.GetHashCode()
				^ ssName.GetHashCode()
				^ ssChild.GetHashCode()
				;
			} catch {
				return base.GetHashCode();
			}
		}

		public void GetObjectData(SerializationInfo info, StreamingContext context) {
			Type objInfo = this.GetType();
			FieldInfo[] fields;
			fields = objInfo.GetFields(BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			for (int i = 0; i < fields.Length; i++)
			if (fields[i] .FieldType.IsSerializable)
			info.AddValue(fields[i] .Name, fields[i] .GetValue(this));
		}

		public STLevel2Structure(SerializationInfo info, StreamingContext context) {
			OptimizedAttributes = null;
			ssName = "";
			ssChild = new RCLevel3Record(null);
			Type objInfo = this.GetType();
			FieldInfo fieldInfo = null;
			fieldInfo = objInfo.GetField("ssName", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssName' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssName = (string) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("ssChild", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssChild' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssChild = (RCLevel3Record) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
		}

		public void RecursiveReset() {
			ssChild.RecursiveReset();
		}

		public void InternalRecursiveSave() {
			ssChild.InternalRecursiveSave();
		}


		public STLevel2Structure Duplicate() {
			STLevel2Structure t;
			t.ssName = this.ssName;
			t.ssChild = (RCLevel3Record) this.ssChild.Duplicate();
			t.OptimizedAttributes = null;
			return t;
		}

		IRecord IRecord.Duplicate() {
			return Duplicate();
		}

		public void ToXml(Object parent, System.Xml.XmlElement baseElem, String fieldName, int detailLevel) {
			System.Xml.XmlElement recordElem = VarValue.AppendChild(baseElem, "Structure");
			if (fieldName != null) {
				VarValue.AppendAttribute(recordElem, "debug.field", fieldName);
				fieldName = fieldName.ToLowerInvariant();
			}
			if (detailLevel > 0) {
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".Name")) VarValue.AppendAttribute(recordElem, "Name", ssName, detailLevel, TypeKind.Text); else VarValue.AppendOptimizedAttribute(recordElem, "Name");
				ssChild.ToXml(this, recordElem, "Child", detailLevel - 1);
			} else {
				VarValue.AppendDeferredEvaluationElement(recordElem);
			}
		}

		public void EvaluateFields(VarValue variable, Object parent, String baseName, String fields) {
			String head = VarValue.GetHead(fields);
			String tail = VarValue.GetTail(fields);
			variable.Found = false;
			if (head == "name") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Name")) variable.Value = ssName; else variable.Optimized = true;
			} else if (head == "child") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Child")) variable.Value = ssChild; else variable.Optimized = true;
				variable.SetFieldName("child");
			}
			if (variable.Found && tail != null) variable.EvaluateFields(this, head, tail);
		}

		public bool ChangedAttributeGet(GlobalObjectKey key) {
			throw new Exception("Method not Supported");
		}

		public bool OptimizedAttributeGet(GlobalObjectKey key) {
			throw new Exception("Method not Supported");
		}

		public object AttributeGet(GlobalObjectKey key) {
			if (key == IdName) {
				return ssName;
			} else if (key == IdChild) {
				return ssChild;
			} else {
				throw new Exception("Invalid key");
			}
		}
		public void FillFromOther(IRecord other) {
			if (other == null) return;
			ssName = (string) other.AttributeGet(IdName);
			ssChild.FillFromOther((IRecord) other.AttributeGet(IdChild));
		}
		public bool IsDefault() {
			STLevel2Structure defaultStruct = new STLevel2Structure(null);
			if (this.ssName != defaultStruct.ssName) return false;
			if (this.ssChild != defaultStruct.ssChild) return false;
			return true;
		}
	} // STLevel2Structure

	/// <summary>
	/// Structure <code>STLevel1Structure</code> that represents the Service Studio structure
	///  <code>Level1</code> <p> Description: Outermost of three nesting levels.</p>
	/// </summary>
	[Serializable()]
	public partial struct STLevel1Structure: ISerializable, ITypedRecord<STLevel1Structure>, ISimpleRecord {
		internal static readonly GlobalObjectKey IdName = GlobalObjectKey.Parse("lrHFp2zdWe3cgPrRVvVkyw*D8Mnwzbt6PFmzDgSgc6ZpQ");
		internal static readonly GlobalObjectKey IdChild = GlobalObjectKey.Parse("lrHFp2zdWe3cgPrRVvVkyw*daEZZ2R++5CAscTl2XfquA");

		public static void EnsureInitialized() {}
		[System.Xml.Serialization.XmlElement("Name")]
		public string ssName;

		[System.Xml.Serialization.XmlElement("Child")]
		public RCLevel2Record ssChild;


		public BitArray OptimizedAttributes;

		public STLevel1Structure(params string[] dummy) {
			OptimizedAttributes = null;
			ssName = "";
			ssChild = new RCLevel2Record(null);
		}

		public BitArray[] GetDefaultOptimizedValues() {
			BitArray[] all = new BitArray[1];
			all[0] = null;
			return all;
		}

		public BitArray[] AllOptimizedAttributes {
			set {
				if (value == null) {
				} else {
					ssChild.OptimizedAttributes = value[0];
				}
			}
			get {
				BitArray[] all = new BitArray[1];
				all[0] = null;
				return all;
			}
		}

		/// <summary>
		/// Read a record from database
		/// </summary>
		/// <param name="r"> Data base reader</param>
		/// <param name="index"> index</param>
		public void Read(IDataReader r, ref int index) {
			ssName = r.ReadText(index++, "Level1.Name", "");
		}
		/// <summary>
		/// Read from database
		/// </summary>
		/// <param name="r"> Data reader</param>
		public void ReadDB(IDataReader r) {
			int index = 0;
			Read(r, ref index);
		}

		/// <summary>
		/// Read from record
		/// </summary>
		/// <param name="r"> Record</param>
		public void ReadIM(STLevel1Structure r) {
			this = r;
		}


		public static bool operator == (STLevel1Structure a, STLevel1Structure b) {
			if (a.ssName != b.ssName) return false;
			if (a.ssChild != b.ssChild) return false;
			return true;
		}

		public static bool operator != (STLevel1Structure a, STLevel1Structure b) {
			return !(a==b);
		}

		public override bool Equals(object o) {
			if (o.GetType() != typeof(STLevel1Structure)) return false;
			return (this == (STLevel1Structure) o);
		}

		public override int GetHashCode() {
			try {
				return base.GetHashCode()
				^ ssName.GetHashCode()
				^ ssChild.GetHashCode()
				;
			} catch {
				return base.GetHashCode();
			}
		}

		public void GetObjectData(SerializationInfo info, StreamingContext context) {
			Type objInfo = this.GetType();
			FieldInfo[] fields;
			fields = objInfo.GetFields(BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			for (int i = 0; i < fields.Length; i++)
			if (fields[i] .FieldType.IsSerializable)
			info.AddValue(fields[i] .Name, fields[i] .GetValue(this));
		}

		public STLevel1Structure(SerializationInfo info, StreamingContext context) {
			OptimizedAttributes = null;
			ssName = "";
			ssChild = new RCLevel2Record(null);
			Type objInfo = this.GetType();
			FieldInfo fieldInfo = null;
			fieldInfo = objInfo.GetField("ssName", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssName' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssName = (string) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("ssChild", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssChild' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssChild = (RCLevel2Record) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
		}

		public void RecursiveReset() {
			ssChild.RecursiveReset();
		}

		public void InternalRecursiveSave() {
			ssChild.InternalRecursiveSave();
		}


		public STLevel1Structure Duplicate() {
			STLevel1Structure t;
			t.ssName = this.ssName;
			t.ssChild = (RCLevel2Record) this.ssChild.Duplicate();
			t.OptimizedAttributes = null;
			return t;
		}

		IRecord IRecord.Duplicate() {
			return Duplicate();
		}

		public void ToXml(Object parent, System.Xml.XmlElement baseElem, String fieldName, int detailLevel) {
			System.Xml.XmlElement recordElem = VarValue.AppendChild(baseElem, "Structure");
			if (fieldName != null) {
				VarValue.AppendAttribute(recordElem, "debug.field", fieldName);
				fieldName = fieldName.ToLowerInvariant();
			}
			if (detailLevel > 0) {
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".Name")) VarValue.AppendAttribute(recordElem, "Name", ssName, detailLevel, TypeKind.Text); else VarValue.AppendOptimizedAttribute(recordElem, "Name");
				ssChild.ToXml(this, recordElem, "Child", detailLevel - 1);
			} else {
				VarValue.AppendDeferredEvaluationElement(recordElem);
			}
		}

		public void EvaluateFields(VarValue variable, Object parent, String baseName, String fields) {
			String head = VarValue.GetHead(fields);
			String tail = VarValue.GetTail(fields);
			variable.Found = false;
			if (head == "name") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Name")) variable.Value = ssName; else variable.Optimized = true;
			} else if (head == "child") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Child")) variable.Value = ssChild; else variable.Optimized = true;
				variable.SetFieldName("child");
			}
			if (variable.Found && tail != null) variable.EvaluateFields(this, head, tail);
		}

		public bool ChangedAttributeGet(GlobalObjectKey key) {
			throw new Exception("Method not Supported");
		}

		public bool OptimizedAttributeGet(GlobalObjectKey key) {
			throw new Exception("Method not Supported");
		}

		public object AttributeGet(GlobalObjectKey key) {
			if (key == IdName) {
				return ssName;
			} else if (key == IdChild) {
				return ssChild;
			} else {
				throw new Exception("Invalid key");
			}
		}
		public void FillFromOther(IRecord other) {
			if (other == null) return;
			ssName = (string) other.AttributeGet(IdName);
			ssChild.FillFromOther((IRecord) other.AttributeGet(IdChild));
		}
		public bool IsDefault() {
			STLevel1Structure defaultStruct = new STLevel1Structure(null);
			if (this.ssName != defaultStruct.ssName) return false;
			if (this.ssChild != defaultStruct.ssChild) return false;
			return true;
		}
	} // STLevel1Structure

	/// <summary>
	/// Entity <code>ENProductEntity</code> that represents the Service Studio entity
	///  <code>Product</code> <p> Description: An entity (EN prefix in the generated code).</p>
	/// </summary>
	[Serializable()]
	public partial struct ENProductEntity: ISerializable, ITypedRecord<ENProductEntity>, ISimpleRecord {
		internal static readonly GlobalObjectKey IdId = GlobalObjectKey.Parse("lrHFp2zdWe3cgPrRVvVkyw*dCLZs4u+cXX0Cfrj+n5RNw");
		internal static readonly GlobalObjectKey IdName = GlobalObjectKey.Parse("lrHFp2zdWe3cgPrRVvVkyw*HA6VInmoiX6uss1yjHPR0Q");

		public static void EnsureInitialized() {}
		[System.Xml.Serialization.XmlElement("Id")]
		public long ssId;

		[System.Xml.Serialization.XmlElement("Name")]
		public string ssName;


		public BitArray OptimizedAttributes;

		public ENProductEntity(params string[] dummy) {
			OptimizedAttributes = null;
			ssId = 0L;
			ssName = "";
		}

		public BitArray[] GetDefaultOptimizedValues() {
			BitArray[] all = new BitArray[0];
			return all;
		}

		public BitArray[] AllOptimizedAttributes {
			set {
				if (value == null) {
				} else {
				}
			}
			get {
				BitArray[] all = new BitArray[0];
				return all;
			}
		}

		/// <summary>
		/// Read a record from database
		/// </summary>
		/// <param name="r"> Data base reader</param>
		/// <param name="index"> index</param>
		public void Read(IDataReader r, ref int index) {
			ssId = r.ReadLongInteger(index++, "Product.Id", 0L);
			ssName = r.ReadText(index++, "Product.Name", "");
		}
		/// <summary>
		/// Read from database
		/// </summary>
		/// <param name="r"> Data reader</param>
		public void ReadDB(IDataReader r) {
			int index = 0;
			Read(r, ref index);
		}

		/// <summary>
		/// Read from record
		/// </summary>
		/// <param name="r"> Record</param>
		public void ReadIM(ENProductEntity r) {
			this = r;
		}


		public static bool operator == (ENProductEntity a, ENProductEntity b) {
			if (a.ssId != b.ssId) return false;
			if (a.ssName != b.ssName) return false;
			return true;
		}

		public static bool operator != (ENProductEntity a, ENProductEntity b) {
			return !(a==b);
		}

		public override bool Equals(object o) {
			if (o.GetType() != typeof(ENProductEntity)) return false;
			return (this == (ENProductEntity) o);
		}

		public override int GetHashCode() {
			try {
				return base.GetHashCode()
				^ ssId.GetHashCode()
				^ ssName.GetHashCode()
				;
			} catch {
				return base.GetHashCode();
			}
		}

		public void GetObjectData(SerializationInfo info, StreamingContext context) {
			Type objInfo = this.GetType();
			FieldInfo[] fields;
			fields = objInfo.GetFields(BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			for (int i = 0; i < fields.Length; i++)
			if (fields[i] .FieldType.IsSerializable)
			info.AddValue(fields[i] .Name, fields[i] .GetValue(this));
		}

		public ENProductEntity(SerializationInfo info, StreamingContext context) {
			OptimizedAttributes = null;
			ssId = 0L;
			ssName = "";
			Type objInfo = this.GetType();
			FieldInfo fieldInfo = null;
			fieldInfo = objInfo.GetField("ssId", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssId' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssId = (long) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("ssName", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssName' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssName = (string) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
		}

		public void RecursiveReset() {
		}

		public void InternalRecursiveSave() {
		}


		public ENProductEntity Duplicate() {
			ENProductEntity t;
			t.ssId = this.ssId;
			t.ssName = this.ssName;
			t.OptimizedAttributes = null;
			return t;
		}

		IRecord IRecord.Duplicate() {
			return Duplicate();
		}

		public void ToXml(Object parent, System.Xml.XmlElement baseElem, String fieldName, int detailLevel) {
			System.Xml.XmlElement recordElem = VarValue.AppendChild(baseElem, "Entity");
			if (fieldName != null) {
				VarValue.AppendAttribute(recordElem, "debug.field", fieldName);
				fieldName = fieldName.ToLowerInvariant();
			}
			if (detailLevel > 0) {
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".Id")) VarValue.AppendAttribute(recordElem, "Id", ssId, detailLevel, TypeKind.LongInteger); else VarValue.AppendOptimizedAttribute(recordElem, "Id");
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".Name")) VarValue.AppendAttribute(recordElem, "Name", ssName, detailLevel, TypeKind.Text); else VarValue.AppendOptimizedAttribute(recordElem, "Name");
			} else {
				VarValue.AppendDeferredEvaluationElement(recordElem);
			}
		}

		public void EvaluateFields(VarValue variable, Object parent, String baseName, String fields) {
			String head = VarValue.GetHead(fields);
			String tail = VarValue.GetTail(fields);
			variable.Found = false;
			if (head == "id") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Id")) variable.Value = ssId; else variable.Optimized = true;
			} else if (head == "name") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Name")) variable.Value = ssName; else variable.Optimized = true;
			}
			if (variable.Found && tail != null) variable.EvaluateFields(this, head, tail);
		}

		public bool ChangedAttributeGet(GlobalObjectKey key) {
			throw new Exception("Method not Supported");
		}

		public bool OptimizedAttributeGet(GlobalObjectKey key) {
			throw new Exception("Method not Supported");
		}

		public object AttributeGet(GlobalObjectKey key) {
			if (key == IdId) {
				return ssId;
			} else if (key == IdName) {
				return ssName;
			} else {
				throw new Exception("Invalid key");
			}
		}
		public void FillFromOther(IRecord other) {
			if (other == null) return;
			ssId = (long) other.AttributeGet(IdId);
			ssName = (string) other.AttributeGet(IdName);
		}
		public bool IsDefault() {
			ENProductEntity defaultStruct = new ENProductEntity(null);
			if (this.ssId != defaultStruct.ssId) return false;
			if (this.ssName != defaultStruct.ssName) return false;
			return true;
		}
	} // ENProductEntity

	/// <summary>
	/// Structure <code>RCAllTypesRecord</code>
	/// </summary>
	[Serializable()]
	public partial struct RCAllTypesRecord: ISerializable, ITypedRecord<RCAllTypesRecord> {
		internal static readonly GlobalObjectKey IdAllTypes = GlobalObjectKey.Parse("ZeUn+SVFyflTkf74Qg0FUw*53MHHo_H3eBsIjPo+sFM3Q");

		public static void EnsureInitialized() {}
		[System.Xml.Serialization.XmlElement("AllTypes")]
		public STAllTypesStructure ssSTAllTypes;


		public static implicit operator STAllTypesStructure(RCAllTypesRecord r) {
			return r.ssSTAllTypes;
		}

		public static implicit operator RCAllTypesRecord(STAllTypesStructure r) {
			RCAllTypesRecord res = new RCAllTypesRecord(null);
			res.ssSTAllTypes = r;
			return res;
		}

		public BitArray OptimizedAttributes;

		public RCAllTypesRecord(params string[] dummy) {
			OptimizedAttributes = null;
			ssSTAllTypes = new STAllTypesStructure(null);
		}

		public BitArray[] GetDefaultOptimizedValues() {
			BitArray[] all = new BitArray[1];
			all[0] = null;
			return all;
		}

		public BitArray[] AllOptimizedAttributes {
			set {
				if (value == null) {
				} else {
					ssSTAllTypes.OptimizedAttributes = value[0];
				}
			}
			get {
				BitArray[] all = new BitArray[1];
				all[0] = null;
				return all;
			}
		}

		/// <summary>
		/// Read a record from database
		/// </summary>
		/// <param name="r"> Data base reader</param>
		/// <param name="index"> index</param>
		public void Read(IDataReader r, ref int index) {
			ssSTAllTypes.Read(r, ref index);
		}
		/// <summary>
		/// Read from database
		/// </summary>
		/// <param name="r"> Data reader</param>
		public void ReadDB(IDataReader r) {
			int index = 0;
			Read(r, ref index);
		}

		/// <summary>
		/// Read from record
		/// </summary>
		/// <param name="r"> Record</param>
		public void ReadIM(RCAllTypesRecord r) {
			this = r;
		}


		public static bool operator == (RCAllTypesRecord a, RCAllTypesRecord b) {
			if (a.ssSTAllTypes != b.ssSTAllTypes) return false;
			return true;
		}

		public static bool operator != (RCAllTypesRecord a, RCAllTypesRecord b) {
			return !(a==b);
		}

		public override bool Equals(object o) {
			if (o.GetType() != typeof(RCAllTypesRecord)) return false;
			return (this == (RCAllTypesRecord) o);
		}

		public override int GetHashCode() {
			try {
				return base.GetHashCode()
				^ ssSTAllTypes.GetHashCode()
				;
			} catch {
				return base.GetHashCode();
			}
		}

		public void GetObjectData(SerializationInfo info, StreamingContext context) {
			Type objInfo = this.GetType();
			FieldInfo[] fields;
			fields = objInfo.GetFields(BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			for (int i = 0; i < fields.Length; i++)
			if (fields[i] .FieldType.IsSerializable)
			info.AddValue(fields[i] .Name, fields[i] .GetValue(this));
		}

		public RCAllTypesRecord(SerializationInfo info, StreamingContext context) {
			OptimizedAttributes = null;
			ssSTAllTypes = new STAllTypesStructure(null);
			Type objInfo = this.GetType();
			FieldInfo fieldInfo = null;
			fieldInfo = objInfo.GetField("ssSTAllTypes", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssSTAllTypes' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssSTAllTypes = (STAllTypesStructure) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
		}

		public void RecursiveReset() {
			ssSTAllTypes.RecursiveReset();
		}

		public void InternalRecursiveSave() {
			ssSTAllTypes.InternalRecursiveSave();
		}


		public RCAllTypesRecord Duplicate() {
			RCAllTypesRecord t;
			t.ssSTAllTypes = (STAllTypesStructure) this.ssSTAllTypes.Duplicate();
			t.OptimizedAttributes = null;
			return t;
		}

		IRecord IRecord.Duplicate() {
			return Duplicate();
		}

		public void ToXml(Object parent, System.Xml.XmlElement baseElem, String fieldName, int detailLevel) {
			System.Xml.XmlElement recordElem = VarValue.AppendChild(baseElem, "Record");
			if (fieldName != null) {
				VarValue.AppendAttribute(recordElem, "debug.field", fieldName);
			}
			if (detailLevel > 0) {
				ssSTAllTypes.ToXml(this, recordElem, "AllTypes", detailLevel - 1);
			} else {
				VarValue.AppendDeferredEvaluationElement(recordElem);
			}
		}

		public void EvaluateFields(VarValue variable, Object parent, String baseName, String fields) {
			String head = VarValue.GetHead(fields);
			String tail = VarValue.GetTail(fields);
			variable.Found = false;
			if (head == "alltypes") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".AllTypes")) variable.Value = ssSTAllTypes; else variable.Optimized = true;
				variable.SetFieldName("alltypes");
			}
			if (variable.Found && tail != null) variable.EvaluateFields(this, head, tail);
		}

		public bool ChangedAttributeGet(GlobalObjectKey key) {
			throw new Exception("Method not Supported");
		}

		public bool OptimizedAttributeGet(GlobalObjectKey key) {
			throw new Exception("Method not Supported");
		}

		public object AttributeGet(GlobalObjectKey key) {
			if (key == IdAllTypes) {
				return ssSTAllTypes;
			} else {
				throw new Exception("Invalid key");
			}
		}
		public void FillFromOther(IRecord other) {
			if (other == null) return;
			ssSTAllTypes.FillFromOther((IRecord) other.AttributeGet(IdAllTypes));
		}
		public bool IsDefault() {
			RCAllTypesRecord defaultStruct = new RCAllTypesRecord(null);
			if (this.ssSTAllTypes != defaultStruct.ssSTAllTypes) return false;
			return true;
		}
	} // RCAllTypesRecord

	/// <summary>
	/// Structure <code>RCCustomerRecord</code>
	/// </summary>
	[Serializable()]
	public partial struct RCCustomerRecord: ISerializable, ITypedRecord<RCCustomerRecord> {
		internal static readonly GlobalObjectKey IdCustomer = GlobalObjectKey.Parse("ZeUn+SVFyflTkf74Qg0FUw*RRrIq0daUh4W5UPhEtHLRA");

		public static void EnsureInitialized() {}
		[System.Xml.Serialization.XmlElement("Customer")]
		public STCustomerStructure ssSTCustomer;


		public static implicit operator STCustomerStructure(RCCustomerRecord r) {
			return r.ssSTCustomer;
		}

		public static implicit operator RCCustomerRecord(STCustomerStructure r) {
			RCCustomerRecord res = new RCCustomerRecord(null);
			res.ssSTCustomer = r;
			return res;
		}

		public BitArray OptimizedAttributes;

		public RCCustomerRecord(params string[] dummy) {
			OptimizedAttributes = null;
			ssSTCustomer = new STCustomerStructure(null);
		}

		public BitArray[] GetDefaultOptimizedValues() {
			BitArray[] all = new BitArray[1];
			all[0] = null;
			return all;
		}

		public BitArray[] AllOptimizedAttributes {
			set {
				if (value == null) {
				} else {
					ssSTCustomer.OptimizedAttributes = value[0];
				}
			}
			get {
				BitArray[] all = new BitArray[1];
				all[0] = null;
				return all;
			}
		}

		/// <summary>
		/// Read a record from database
		/// </summary>
		/// <param name="r"> Data base reader</param>
		/// <param name="index"> index</param>
		public void Read(IDataReader r, ref int index) {
			ssSTCustomer.Read(r, ref index);
		}
		/// <summary>
		/// Read from database
		/// </summary>
		/// <param name="r"> Data reader</param>
		public void ReadDB(IDataReader r) {
			int index = 0;
			Read(r, ref index);
		}

		/// <summary>
		/// Read from record
		/// </summary>
		/// <param name="r"> Record</param>
		public void ReadIM(RCCustomerRecord r) {
			this = r;
		}


		public static bool operator == (RCCustomerRecord a, RCCustomerRecord b) {
			if (a.ssSTCustomer != b.ssSTCustomer) return false;
			return true;
		}

		public static bool operator != (RCCustomerRecord a, RCCustomerRecord b) {
			return !(a==b);
		}

		public override bool Equals(object o) {
			if (o.GetType() != typeof(RCCustomerRecord)) return false;
			return (this == (RCCustomerRecord) o);
		}

		public override int GetHashCode() {
			try {
				return base.GetHashCode()
				^ ssSTCustomer.GetHashCode()
				;
			} catch {
				return base.GetHashCode();
			}
		}

		public void GetObjectData(SerializationInfo info, StreamingContext context) {
			Type objInfo = this.GetType();
			FieldInfo[] fields;
			fields = objInfo.GetFields(BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			for (int i = 0; i < fields.Length; i++)
			if (fields[i] .FieldType.IsSerializable)
			info.AddValue(fields[i] .Name, fields[i] .GetValue(this));
		}

		public RCCustomerRecord(SerializationInfo info, StreamingContext context) {
			OptimizedAttributes = null;
			ssSTCustomer = new STCustomerStructure(null);
			Type objInfo = this.GetType();
			FieldInfo fieldInfo = null;
			fieldInfo = objInfo.GetField("ssSTCustomer", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssSTCustomer' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssSTCustomer = (STCustomerStructure) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
		}

		public void RecursiveReset() {
			ssSTCustomer.RecursiveReset();
		}

		public void InternalRecursiveSave() {
			ssSTCustomer.InternalRecursiveSave();
		}


		public RCCustomerRecord Duplicate() {
			RCCustomerRecord t;
			t.ssSTCustomer = (STCustomerStructure) this.ssSTCustomer.Duplicate();
			t.OptimizedAttributes = null;
			return t;
		}

		IRecord IRecord.Duplicate() {
			return Duplicate();
		}

		public void ToXml(Object parent, System.Xml.XmlElement baseElem, String fieldName, int detailLevel) {
			System.Xml.XmlElement recordElem = VarValue.AppendChild(baseElem, "Record");
			if (fieldName != null) {
				VarValue.AppendAttribute(recordElem, "debug.field", fieldName);
			}
			if (detailLevel > 0) {
				ssSTCustomer.ToXml(this, recordElem, "Customer", detailLevel - 1);
			} else {
				VarValue.AppendDeferredEvaluationElement(recordElem);
			}
		}

		public void EvaluateFields(VarValue variable, Object parent, String baseName, String fields) {
			String head = VarValue.GetHead(fields);
			String tail = VarValue.GetTail(fields);
			variable.Found = false;
			if (head == "customer") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Customer")) variable.Value = ssSTCustomer; else variable.Optimized = true;
				variable.SetFieldName("customer");
			}
			if (variable.Found && tail != null) variable.EvaluateFields(this, head, tail);
		}

		public bool ChangedAttributeGet(GlobalObjectKey key) {
			throw new Exception("Method not Supported");
		}

		public bool OptimizedAttributeGet(GlobalObjectKey key) {
			throw new Exception("Method not Supported");
		}

		public object AttributeGet(GlobalObjectKey key) {
			if (key == IdCustomer) {
				return ssSTCustomer;
			} else {
				throw new Exception("Invalid key");
			}
		}
		public void FillFromOther(IRecord other) {
			if (other == null) return;
			ssSTCustomer.FillFromOther((IRecord) other.AttributeGet(IdCustomer));
		}
		public bool IsDefault() {
			RCCustomerRecord defaultStruct = new RCCustomerRecord(null);
			if (this.ssSTCustomer != defaultStruct.ssSTCustomer) return false;
			return true;
		}
	} // RCCustomerRecord

	/// <summary>
	/// Structure <code>RCOrderLineRecord</code>
	/// </summary>
	[Serializable()]
	public partial struct RCOrderLineRecord: ISerializable, ITypedRecord<RCOrderLineRecord> {
		internal static readonly GlobalObjectKey IdOrderLine = GlobalObjectKey.Parse("ZeUn+SVFyflTkf74Qg0FUw*Y72qu_v0gRenfEGTOaMePQ");

		public static void EnsureInitialized() {}
		[System.Xml.Serialization.XmlElement("OrderLine")]
		public STOrderLineStructure ssSTOrderLine;


		public static implicit operator STOrderLineStructure(RCOrderLineRecord r) {
			return r.ssSTOrderLine;
		}

		public static implicit operator RCOrderLineRecord(STOrderLineStructure r) {
			RCOrderLineRecord res = new RCOrderLineRecord(null);
			res.ssSTOrderLine = r;
			return res;
		}

		public BitArray OptimizedAttributes;

		public RCOrderLineRecord(params string[] dummy) {
			OptimizedAttributes = null;
			ssSTOrderLine = new STOrderLineStructure(null);
		}

		public BitArray[] GetDefaultOptimizedValues() {
			BitArray[] all = new BitArray[1];
			all[0] = null;
			return all;
		}

		public BitArray[] AllOptimizedAttributes {
			set {
				if (value == null) {
				} else {
					ssSTOrderLine.OptimizedAttributes = value[0];
				}
			}
			get {
				BitArray[] all = new BitArray[1];
				all[0] = null;
				return all;
			}
		}

		/// <summary>
		/// Read a record from database
		/// </summary>
		/// <param name="r"> Data base reader</param>
		/// <param name="index"> index</param>
		public void Read(IDataReader r, ref int index) {
			ssSTOrderLine.Read(r, ref index);
		}
		/// <summary>
		/// Read from database
		/// </summary>
		/// <param name="r"> Data reader</param>
		public void ReadDB(IDataReader r) {
			int index = 0;
			Read(r, ref index);
		}

		/// <summary>
		/// Read from record
		/// </summary>
		/// <param name="r"> Record</param>
		public void ReadIM(RCOrderLineRecord r) {
			this = r;
		}


		public static bool operator == (RCOrderLineRecord a, RCOrderLineRecord b) {
			if (a.ssSTOrderLine != b.ssSTOrderLine) return false;
			return true;
		}

		public static bool operator != (RCOrderLineRecord a, RCOrderLineRecord b) {
			return !(a==b);
		}

		public override bool Equals(object o) {
			if (o.GetType() != typeof(RCOrderLineRecord)) return false;
			return (this == (RCOrderLineRecord) o);
		}

		public override int GetHashCode() {
			try {
				return base.GetHashCode()
				^ ssSTOrderLine.GetHashCode()
				;
			} catch {
				return base.GetHashCode();
			}
		}

		public void GetObjectData(SerializationInfo info, StreamingContext context) {
			Type objInfo = this.GetType();
			FieldInfo[] fields;
			fields = objInfo.GetFields(BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			for (int i = 0; i < fields.Length; i++)
			if (fields[i] .FieldType.IsSerializable)
			info.AddValue(fields[i] .Name, fields[i] .GetValue(this));
		}

		public RCOrderLineRecord(SerializationInfo info, StreamingContext context) {
			OptimizedAttributes = null;
			ssSTOrderLine = new STOrderLineStructure(null);
			Type objInfo = this.GetType();
			FieldInfo fieldInfo = null;
			fieldInfo = objInfo.GetField("ssSTOrderLine", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssSTOrderLine' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssSTOrderLine = (STOrderLineStructure) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
		}

		public void RecursiveReset() {
			ssSTOrderLine.RecursiveReset();
		}

		public void InternalRecursiveSave() {
			ssSTOrderLine.InternalRecursiveSave();
		}


		public RCOrderLineRecord Duplicate() {
			RCOrderLineRecord t;
			t.ssSTOrderLine = (STOrderLineStructure) this.ssSTOrderLine.Duplicate();
			t.OptimizedAttributes = null;
			return t;
		}

		IRecord IRecord.Duplicate() {
			return Duplicate();
		}

		public void ToXml(Object parent, System.Xml.XmlElement baseElem, String fieldName, int detailLevel) {
			System.Xml.XmlElement recordElem = VarValue.AppendChild(baseElem, "Record");
			if (fieldName != null) {
				VarValue.AppendAttribute(recordElem, "debug.field", fieldName);
			}
			if (detailLevel > 0) {
				ssSTOrderLine.ToXml(this, recordElem, "OrderLine", detailLevel - 1);
			} else {
				VarValue.AppendDeferredEvaluationElement(recordElem);
			}
		}

		public void EvaluateFields(VarValue variable, Object parent, String baseName, String fields) {
			String head = VarValue.GetHead(fields);
			String tail = VarValue.GetTail(fields);
			variable.Found = false;
			if (head == "orderline") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".OrderLine")) variable.Value = ssSTOrderLine; else variable.Optimized = true;
				variable.SetFieldName("orderline");
			}
			if (variable.Found && tail != null) variable.EvaluateFields(this, head, tail);
		}

		public bool ChangedAttributeGet(GlobalObjectKey key) {
			throw new Exception("Method not Supported");
		}

		public bool OptimizedAttributeGet(GlobalObjectKey key) {
			throw new Exception("Method not Supported");
		}

		public object AttributeGet(GlobalObjectKey key) {
			if (key == IdOrderLine) {
				return ssSTOrderLine;
			} else {
				throw new Exception("Invalid key");
			}
		}
		public void FillFromOther(IRecord other) {
			if (other == null) return;
			ssSTOrderLine.FillFromOther((IRecord) other.AttributeGet(IdOrderLine));
		}
		public bool IsDefault() {
			RCOrderLineRecord defaultStruct = new RCOrderLineRecord(null);
			if (this.ssSTOrderLine != defaultStruct.ssSTOrderLine) return false;
			return true;
		}
	} // RCOrderLineRecord

	/// <summary>
	/// Structure <code>RCOrderRecord</code>
	/// </summary>
	[Serializable()]
	public partial struct RCOrderRecord: ISerializable, ITypedRecord<RCOrderRecord> {
		internal static readonly GlobalObjectKey IdOrder = GlobalObjectKey.Parse("ZeUn+SVFyflTkf74Qg0FUw*SgDm9gPRnAPCGf3TIIqHVg");

		public static void EnsureInitialized() {}
		[System.Xml.Serialization.XmlElement("Order")]
		public STOrderStructure ssSTOrder;


		public static implicit operator STOrderStructure(RCOrderRecord r) {
			return r.ssSTOrder;
		}

		public static implicit operator RCOrderRecord(STOrderStructure r) {
			RCOrderRecord res = new RCOrderRecord(null);
			res.ssSTOrder = r;
			return res;
		}

		public BitArray OptimizedAttributes;

		public RCOrderRecord(params string[] dummy) {
			OptimizedAttributes = null;
			ssSTOrder = new STOrderStructure(null);
		}

		public BitArray[] GetDefaultOptimizedValues() {
			BitArray[] all = new BitArray[1];
			all[0] = null;
			return all;
		}

		public BitArray[] AllOptimizedAttributes {
			set {
				if (value == null) {
				} else {
					ssSTOrder.OptimizedAttributes = value[0];
				}
			}
			get {
				BitArray[] all = new BitArray[1];
				all[0] = null;
				return all;
			}
		}

		/// <summary>
		/// Read a record from database
		/// </summary>
		/// <param name="r"> Data base reader</param>
		/// <param name="index"> index</param>
		public void Read(IDataReader r, ref int index) {
			ssSTOrder.Read(r, ref index);
		}
		/// <summary>
		/// Read from database
		/// </summary>
		/// <param name="r"> Data reader</param>
		public void ReadDB(IDataReader r) {
			int index = 0;
			Read(r, ref index);
		}

		/// <summary>
		/// Read from record
		/// </summary>
		/// <param name="r"> Record</param>
		public void ReadIM(RCOrderRecord r) {
			this = r;
		}


		public static bool operator == (RCOrderRecord a, RCOrderRecord b) {
			if (a.ssSTOrder != b.ssSTOrder) return false;
			return true;
		}

		public static bool operator != (RCOrderRecord a, RCOrderRecord b) {
			return !(a==b);
		}

		public override bool Equals(object o) {
			if (o.GetType() != typeof(RCOrderRecord)) return false;
			return (this == (RCOrderRecord) o);
		}

		public override int GetHashCode() {
			try {
				return base.GetHashCode()
				^ ssSTOrder.GetHashCode()
				;
			} catch {
				return base.GetHashCode();
			}
		}

		public void GetObjectData(SerializationInfo info, StreamingContext context) {
			Type objInfo = this.GetType();
			FieldInfo[] fields;
			fields = objInfo.GetFields(BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			for (int i = 0; i < fields.Length; i++)
			if (fields[i] .FieldType.IsSerializable)
			info.AddValue(fields[i] .Name, fields[i] .GetValue(this));
		}

		public RCOrderRecord(SerializationInfo info, StreamingContext context) {
			OptimizedAttributes = null;
			ssSTOrder = new STOrderStructure(null);
			Type objInfo = this.GetType();
			FieldInfo fieldInfo = null;
			fieldInfo = objInfo.GetField("ssSTOrder", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssSTOrder' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssSTOrder = (STOrderStructure) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
		}

		public void RecursiveReset() {
			ssSTOrder.RecursiveReset();
		}

		public void InternalRecursiveSave() {
			ssSTOrder.InternalRecursiveSave();
		}


		public RCOrderRecord Duplicate() {
			RCOrderRecord t;
			t.ssSTOrder = (STOrderStructure) this.ssSTOrder.Duplicate();
			t.OptimizedAttributes = null;
			return t;
		}

		IRecord IRecord.Duplicate() {
			return Duplicate();
		}

		public void ToXml(Object parent, System.Xml.XmlElement baseElem, String fieldName, int detailLevel) {
			System.Xml.XmlElement recordElem = VarValue.AppendChild(baseElem, "Record");
			if (fieldName != null) {
				VarValue.AppendAttribute(recordElem, "debug.field", fieldName);
			}
			if (detailLevel > 0) {
				ssSTOrder.ToXml(this, recordElem, "Order", detailLevel - 1);
			} else {
				VarValue.AppendDeferredEvaluationElement(recordElem);
			}
		}

		public void EvaluateFields(VarValue variable, Object parent, String baseName, String fields) {
			String head = VarValue.GetHead(fields);
			String tail = VarValue.GetTail(fields);
			variable.Found = false;
			if (head == "order") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Order")) variable.Value = ssSTOrder; else variable.Optimized = true;
				variable.SetFieldName("order");
			}
			if (variable.Found && tail != null) variable.EvaluateFields(this, head, tail);
		}

		public bool ChangedAttributeGet(GlobalObjectKey key) {
			throw new Exception("Method not Supported");
		}

		public bool OptimizedAttributeGet(GlobalObjectKey key) {
			throw new Exception("Method not Supported");
		}

		public object AttributeGet(GlobalObjectKey key) {
			if (key == IdOrder) {
				return ssSTOrder;
			} else {
				throw new Exception("Invalid key");
			}
		}
		public void FillFromOther(IRecord other) {
			if (other == null) return;
			ssSTOrder.FillFromOther((IRecord) other.AttributeGet(IdOrder));
		}
		public bool IsDefault() {
			RCOrderRecord defaultStruct = new RCOrderRecord(null);
			if (this.ssSTOrder != defaultStruct.ssSTOrder) return false;
			return true;
		}
	} // RCOrderRecord

	/// <summary>
	/// Structure <code>RCKitRecord</code>
	/// </summary>
	[Serializable()]
	public partial struct RCKitRecord: ISerializable, ITypedRecord<RCKitRecord> {
		internal static readonly GlobalObjectKey IdKit = GlobalObjectKey.Parse("kItn+SVFyflTkf74Qg0FUw*SgDm9gPRnAPCGf3TIIqHVg");

		public static void EnsureInitialized() {}
		[System.Xml.Serialization.XmlElement("Kit")]
		public STKitStructure ssSTKit;


		public static implicit operator STKitStructure(RCKitRecord r) {
			return r.ssSTKit;
		}

		public static implicit operator RCKitRecord(STKitStructure r) {
			RCKitRecord res = new RCKitRecord(null);
			res.ssSTKit = r;
			return res;
		}

		public BitArray OptimizedAttributes;

		public RCKitRecord(params string[] dummy) {
			OptimizedAttributes = null;
			ssSTKit = new STKitStructure(null);
		}

		public BitArray[] GetDefaultOptimizedValues() {
			BitArray[] all = new BitArray[1];
			all[0] = null;
			return all;
		}

		public BitArray[] AllOptimizedAttributes {
			set {
				if (value == null) {
				} else {
					ssSTKit.OptimizedAttributes = value[0];
				}
			}
			get {
				BitArray[] all = new BitArray[1];
				all[0] = null;
				return all;
			}
		}

		/// <summary>
		/// Read a record from database
		/// </summary>
		/// <param name="r"> Data base reader</param>
		/// <param name="index"> index</param>
		public void Read(IDataReader r, ref int index) {
			ssSTKit.Read(r, ref index);
		}
		/// <summary>
		/// Read from database
		/// </summary>
		/// <param name="r"> Data reader</param>
		public void ReadDB(IDataReader r) {
			int index = 0;
			Read(r, ref index);
		}

		/// <summary>
		/// Read from record
		/// </summary>
		/// <param name="r"> Record</param>
		public void ReadIM(RCKitRecord r) {
			this = r;
		}


		public static bool operator == (RCKitRecord a, RCKitRecord b) {
			if (a.ssSTKit != b.ssSTKit) return false;
			return true;
		}

		public static bool operator != (RCKitRecord a, RCKitRecord b) {
			return !(a==b);
		}

		public override bool Equals(object o) {
			if (o.GetType() != typeof(RCKitRecord)) return false;
			return (this == (RCKitRecord) o);
		}

		public override int GetHashCode() {
			try {
				return base.GetHashCode()
				^ ssSTKit.GetHashCode()
				;
			} catch {
				return base.GetHashCode();
			}
		}

		public void GetObjectData(SerializationInfo info, StreamingContext context) {
			Type objInfo = this.GetType();
			FieldInfo[] fields;
			fields = objInfo.GetFields(BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			for (int i = 0; i < fields.Length; i++)
			if (fields[i] .FieldType.IsSerializable)
			info.AddValue(fields[i] .Name, fields[i] .GetValue(this));
		}

		public RCKitRecord(SerializationInfo info, StreamingContext context) {
			OptimizedAttributes = null;
			ssSTKit = new STKitStructure(null);
			Type objInfo = this.GetType();
			FieldInfo fieldInfo = null;
			fieldInfo = objInfo.GetField("ssSTKit", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssSTKit' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssSTKit = (STKitStructure) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
		}

		public void RecursiveReset() {
			ssSTKit.RecursiveReset();
		}

		public void InternalRecursiveSave() {
			ssSTKit.InternalRecursiveSave();
		}


		public RCKitRecord Duplicate() {
			RCKitRecord t;
			t.ssSTKit = (STKitStructure) this.ssSTKit.Duplicate();
			t.OptimizedAttributes = null;
			return t;
		}

		IRecord IRecord.Duplicate() {
			return Duplicate();
		}

		public void ToXml(Object parent, System.Xml.XmlElement baseElem, String fieldName, int detailLevel) {
			System.Xml.XmlElement recordElem = VarValue.AppendChild(baseElem, "Record");
			if (fieldName != null) {
				VarValue.AppendAttribute(recordElem, "debug.field", fieldName);
			}
			if (detailLevel > 0) {
				ssSTKit.ToXml(this, recordElem, "Kit", detailLevel - 1);
			} else {
				VarValue.AppendDeferredEvaluationElement(recordElem);
			}
		}

		public void EvaluateFields(VarValue variable, Object parent, String baseName, String fields) {
			String head = VarValue.GetHead(fields);
			String tail = VarValue.GetTail(fields);
			variable.Found = false;
			if (head == "order") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Kit")) variable.Value = ssSTKit; else variable.Optimized = true;
				variable.SetFieldName("order");
			}
			if (variable.Found && tail != null) variable.EvaluateFields(this, head, tail);
		}

		public bool ChangedAttributeGet(GlobalObjectKey key) {
			throw new Exception("Method not Supported");
		}

		public bool OptimizedAttributeGet(GlobalObjectKey key) {
			throw new Exception("Method not Supported");
		}

		public object AttributeGet(GlobalObjectKey key) {
			if (key == IdKit) {
				return ssSTKit;
			} else {
				throw new Exception("Invalid key");
			}
		}
		public void FillFromOther(IRecord other) {
			if (other == null) return;
			ssSTKit.FillFromOther((IRecord) other.AttributeGet(IdKit));
		}
		public bool IsDefault() {
			RCKitRecord defaultStruct = new RCKitRecord(null);
			if (this.ssSTKit != defaultStruct.ssSTKit) return false;
			return true;
		}
	} // RCKitRecord

	/// <summary>
	/// Structure <code>RCNoteRecord</code>
	/// </summary>
	[Serializable()]
	public partial struct RCNoteRecord: ISerializable, ITypedRecord<RCNoteRecord> {
		internal static readonly GlobalObjectKey IdNote = GlobalObjectKey.Parse("ZeUn+SVFyflTkf74Qg0FUw*uSrewpvqaZbaAG73c0d0Kg");

		public static void EnsureInitialized() {}
		[System.Xml.Serialization.XmlElement("Note")]
		public STNoteStructure ssSTNote;


		public static implicit operator STNoteStructure(RCNoteRecord r) {
			return r.ssSTNote;
		}

		public static implicit operator RCNoteRecord(STNoteStructure r) {
			RCNoteRecord res = new RCNoteRecord(null);
			res.ssSTNote = r;
			return res;
		}

		public BitArray OptimizedAttributes;

		public RCNoteRecord(params string[] dummy) {
			OptimizedAttributes = null;
			ssSTNote = new STNoteStructure(null);
		}

		public BitArray[] GetDefaultOptimizedValues() {
			BitArray[] all = new BitArray[1];
			all[0] = null;
			return all;
		}

		public BitArray[] AllOptimizedAttributes {
			set {
				if (value == null) {
				} else {
					ssSTNote.OptimizedAttributes = value[0];
				}
			}
			get {
				BitArray[] all = new BitArray[1];
				all[0] = null;
				return all;
			}
		}

		/// <summary>
		/// Read a record from database
		/// </summary>
		/// <param name="r"> Data base reader</param>
		/// <param name="index"> index</param>
		public void Read(IDataReader r, ref int index) {
			ssSTNote.Read(r, ref index);
		}
		/// <summary>
		/// Read from database
		/// </summary>
		/// <param name="r"> Data reader</param>
		public void ReadDB(IDataReader r) {
			int index = 0;
			Read(r, ref index);
		}

		/// <summary>
		/// Read from record
		/// </summary>
		/// <param name="r"> Record</param>
		public void ReadIM(RCNoteRecord r) {
			this = r;
		}


		public static bool operator == (RCNoteRecord a, RCNoteRecord b) {
			if (a.ssSTNote != b.ssSTNote) return false;
			return true;
		}

		public static bool operator != (RCNoteRecord a, RCNoteRecord b) {
			return !(a==b);
		}

		public override bool Equals(object o) {
			if (o.GetType() != typeof(RCNoteRecord)) return false;
			return (this == (RCNoteRecord) o);
		}

		public override int GetHashCode() {
			try {
				return base.GetHashCode()
				^ ssSTNote.GetHashCode()
				;
			} catch {
				return base.GetHashCode();
			}
		}

		public void GetObjectData(SerializationInfo info, StreamingContext context) {
			Type objInfo = this.GetType();
			FieldInfo[] fields;
			fields = objInfo.GetFields(BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			for (int i = 0; i < fields.Length; i++)
			if (fields[i] .FieldType.IsSerializable)
			info.AddValue(fields[i] .Name, fields[i] .GetValue(this));
		}

		public RCNoteRecord(SerializationInfo info, StreamingContext context) {
			OptimizedAttributes = null;
			ssSTNote = new STNoteStructure(null);
			Type objInfo = this.GetType();
			FieldInfo fieldInfo = null;
			fieldInfo = objInfo.GetField("ssSTNote", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssSTNote' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssSTNote = (STNoteStructure) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
		}

		public void RecursiveReset() {
			ssSTNote.RecursiveReset();
		}

		public void InternalRecursiveSave() {
			ssSTNote.InternalRecursiveSave();
		}


		public RCNoteRecord Duplicate() {
			RCNoteRecord t;
			t.ssSTNote = (STNoteStructure) this.ssSTNote.Duplicate();
			t.OptimizedAttributes = null;
			return t;
		}

		IRecord IRecord.Duplicate() {
			return Duplicate();
		}

		public void ToXml(Object parent, System.Xml.XmlElement baseElem, String fieldName, int detailLevel) {
			System.Xml.XmlElement recordElem = VarValue.AppendChild(baseElem, "Record");
			if (fieldName != null) {
				VarValue.AppendAttribute(recordElem, "debug.field", fieldName);
			}
			if (detailLevel > 0) {
				ssSTNote.ToXml(this, recordElem, "Note", detailLevel - 1);
			} else {
				VarValue.AppendDeferredEvaluationElement(recordElem);
			}
		}

		public void EvaluateFields(VarValue variable, Object parent, String baseName, String fields) {
			String head = VarValue.GetHead(fields);
			String tail = VarValue.GetTail(fields);
			variable.Found = false;
			if (head == "note") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Note")) variable.Value = ssSTNote; else variable.Optimized = true;
				variable.SetFieldName("note");
			}
			if (variable.Found && tail != null) variable.EvaluateFields(this, head, tail);
		}

		public bool ChangedAttributeGet(GlobalObjectKey key) {
			throw new Exception("Method not Supported");
		}

		public bool OptimizedAttributeGet(GlobalObjectKey key) {
			throw new Exception("Method not Supported");
		}

		public object AttributeGet(GlobalObjectKey key) {
			if (key == IdNote) {
				return ssSTNote;
			} else {
				throw new Exception("Invalid key");
			}
		}
		public void FillFromOther(IRecord other) {
			if (other == null) return;
			ssSTNote.FillFromOther((IRecord) other.AttributeGet(IdNote));
		}
		public bool IsDefault() {
			RCNoteRecord defaultStruct = new RCNoteRecord(null);
			if (this.ssSTNote != defaultStruct.ssSTNote) return false;
			return true;
		}
	} // RCNoteRecord

	/// <summary>
	/// Structure <code>RCLevel3Record</code>
	/// </summary>
	[Serializable()]
	public partial struct RCLevel3Record: ISerializable, ITypedRecord<RCLevel3Record> {
		internal static readonly GlobalObjectKey IdLevel3 = GlobalObjectKey.Parse("ZeUn+SVFyflTkf74Qg0FUw*GvSyIBeeIR8TLkY1hhtALQ");

		public static void EnsureInitialized() {}
		[System.Xml.Serialization.XmlElement("Level3")]
		public STLevel3Structure ssSTLevel3;


		public static implicit operator STLevel3Structure(RCLevel3Record r) {
			return r.ssSTLevel3;
		}

		public static implicit operator RCLevel3Record(STLevel3Structure r) {
			RCLevel3Record res = new RCLevel3Record(null);
			res.ssSTLevel3 = r;
			return res;
		}

		public BitArray OptimizedAttributes;

		public RCLevel3Record(params string[] dummy) {
			OptimizedAttributes = null;
			ssSTLevel3 = new STLevel3Structure(null);
		}

		public BitArray[] GetDefaultOptimizedValues() {
			BitArray[] all = new BitArray[1];
			all[0] = null;
			return all;
		}

		public BitArray[] AllOptimizedAttributes {
			set {
				if (value == null) {
				} else {
					ssSTLevel3.OptimizedAttributes = value[0];
				}
			}
			get {
				BitArray[] all = new BitArray[1];
				all[0] = null;
				return all;
			}
		}

		/// <summary>
		/// Read a record from database
		/// </summary>
		/// <param name="r"> Data base reader</param>
		/// <param name="index"> index</param>
		public void Read(IDataReader r, ref int index) {
			ssSTLevel3.Read(r, ref index);
		}
		/// <summary>
		/// Read from database
		/// </summary>
		/// <param name="r"> Data reader</param>
		public void ReadDB(IDataReader r) {
			int index = 0;
			Read(r, ref index);
		}

		/// <summary>
		/// Read from record
		/// </summary>
		/// <param name="r"> Record</param>
		public void ReadIM(RCLevel3Record r) {
			this = r;
		}


		public static bool operator == (RCLevel3Record a, RCLevel3Record b) {
			if (a.ssSTLevel3 != b.ssSTLevel3) return false;
			return true;
		}

		public static bool operator != (RCLevel3Record a, RCLevel3Record b) {
			return !(a==b);
		}

		public override bool Equals(object o) {
			if (o.GetType() != typeof(RCLevel3Record)) return false;
			return (this == (RCLevel3Record) o);
		}

		public override int GetHashCode() {
			try {
				return base.GetHashCode()
				^ ssSTLevel3.GetHashCode()
				;
			} catch {
				return base.GetHashCode();
			}
		}

		public void GetObjectData(SerializationInfo info, StreamingContext context) {
			Type objInfo = this.GetType();
			FieldInfo[] fields;
			fields = objInfo.GetFields(BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			for (int i = 0; i < fields.Length; i++)
			if (fields[i] .FieldType.IsSerializable)
			info.AddValue(fields[i] .Name, fields[i] .GetValue(this));
		}

		public RCLevel3Record(SerializationInfo info, StreamingContext context) {
			OptimizedAttributes = null;
			ssSTLevel3 = new STLevel3Structure(null);
			Type objInfo = this.GetType();
			FieldInfo fieldInfo = null;
			fieldInfo = objInfo.GetField("ssSTLevel3", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssSTLevel3' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssSTLevel3 = (STLevel3Structure) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
		}

		public void RecursiveReset() {
			ssSTLevel3.RecursiveReset();
		}

		public void InternalRecursiveSave() {
			ssSTLevel3.InternalRecursiveSave();
		}


		public RCLevel3Record Duplicate() {
			RCLevel3Record t;
			t.ssSTLevel3 = (STLevel3Structure) this.ssSTLevel3.Duplicate();
			t.OptimizedAttributes = null;
			return t;
		}

		IRecord IRecord.Duplicate() {
			return Duplicate();
		}

		public void ToXml(Object parent, System.Xml.XmlElement baseElem, String fieldName, int detailLevel) {
			System.Xml.XmlElement recordElem = VarValue.AppendChild(baseElem, "Record");
			if (fieldName != null) {
				VarValue.AppendAttribute(recordElem, "debug.field", fieldName);
			}
			if (detailLevel > 0) {
				ssSTLevel3.ToXml(this, recordElem, "Level3", detailLevel - 1);
			} else {
				VarValue.AppendDeferredEvaluationElement(recordElem);
			}
		}

		public void EvaluateFields(VarValue variable, Object parent, String baseName, String fields) {
			String head = VarValue.GetHead(fields);
			String tail = VarValue.GetTail(fields);
			variable.Found = false;
			if (head == "level3") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Level3")) variable.Value = ssSTLevel3; else variable.Optimized = true;
				variable.SetFieldName("level3");
			}
			if (variable.Found && tail != null) variable.EvaluateFields(this, head, tail);
		}

		public bool ChangedAttributeGet(GlobalObjectKey key) {
			throw new Exception("Method not Supported");
		}

		public bool OptimizedAttributeGet(GlobalObjectKey key) {
			throw new Exception("Method not Supported");
		}

		public object AttributeGet(GlobalObjectKey key) {
			if (key == IdLevel3) {
				return ssSTLevel3;
			} else {
				throw new Exception("Invalid key");
			}
		}
		public void FillFromOther(IRecord other) {
			if (other == null) return;
			ssSTLevel3.FillFromOther((IRecord) other.AttributeGet(IdLevel3));
		}
		public bool IsDefault() {
			RCLevel3Record defaultStruct = new RCLevel3Record(null);
			if (this.ssSTLevel3 != defaultStruct.ssSTLevel3) return false;
			return true;
		}
	} // RCLevel3Record

	/// <summary>
	/// Structure <code>RCLevel2Record</code>
	/// </summary>
	[Serializable()]
	public partial struct RCLevel2Record: ISerializable, ITypedRecord<RCLevel2Record> {
		internal static readonly GlobalObjectKey IdLevel2 = GlobalObjectKey.Parse("ZeUn+SVFyflTkf74Qg0FUw*Ac5KrM+DZiIWG5Xg8vRRcQ");

		public static void EnsureInitialized() {}
		[System.Xml.Serialization.XmlElement("Level2")]
		public STLevel2Structure ssSTLevel2;


		public static implicit operator STLevel2Structure(RCLevel2Record r) {
			return r.ssSTLevel2;
		}

		public static implicit operator RCLevel2Record(STLevel2Structure r) {
			RCLevel2Record res = new RCLevel2Record(null);
			res.ssSTLevel2 = r;
			return res;
		}

		public BitArray OptimizedAttributes;

		public RCLevel2Record(params string[] dummy) {
			OptimizedAttributes = null;
			ssSTLevel2 = new STLevel2Structure(null);
		}

		public BitArray[] GetDefaultOptimizedValues() {
			BitArray[] all = new BitArray[1];
			all[0] = null;
			return all;
		}

		public BitArray[] AllOptimizedAttributes {
			set {
				if (value == null) {
				} else {
					ssSTLevel2.OptimizedAttributes = value[0];
				}
			}
			get {
				BitArray[] all = new BitArray[1];
				all[0] = null;
				return all;
			}
		}

		/// <summary>
		/// Read a record from database
		/// </summary>
		/// <param name="r"> Data base reader</param>
		/// <param name="index"> index</param>
		public void Read(IDataReader r, ref int index) {
			ssSTLevel2.Read(r, ref index);
		}
		/// <summary>
		/// Read from database
		/// </summary>
		/// <param name="r"> Data reader</param>
		public void ReadDB(IDataReader r) {
			int index = 0;
			Read(r, ref index);
		}

		/// <summary>
		/// Read from record
		/// </summary>
		/// <param name="r"> Record</param>
		public void ReadIM(RCLevel2Record r) {
			this = r;
		}


		public static bool operator == (RCLevel2Record a, RCLevel2Record b) {
			if (a.ssSTLevel2 != b.ssSTLevel2) return false;
			return true;
		}

		public static bool operator != (RCLevel2Record a, RCLevel2Record b) {
			return !(a==b);
		}

		public override bool Equals(object o) {
			if (o.GetType() != typeof(RCLevel2Record)) return false;
			return (this == (RCLevel2Record) o);
		}

		public override int GetHashCode() {
			try {
				return base.GetHashCode()
				^ ssSTLevel2.GetHashCode()
				;
			} catch {
				return base.GetHashCode();
			}
		}

		public void GetObjectData(SerializationInfo info, StreamingContext context) {
			Type objInfo = this.GetType();
			FieldInfo[] fields;
			fields = objInfo.GetFields(BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			for (int i = 0; i < fields.Length; i++)
			if (fields[i] .FieldType.IsSerializable)
			info.AddValue(fields[i] .Name, fields[i] .GetValue(this));
		}

		public RCLevel2Record(SerializationInfo info, StreamingContext context) {
			OptimizedAttributes = null;
			ssSTLevel2 = new STLevel2Structure(null);
			Type objInfo = this.GetType();
			FieldInfo fieldInfo = null;
			fieldInfo = objInfo.GetField("ssSTLevel2", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssSTLevel2' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssSTLevel2 = (STLevel2Structure) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
		}

		public void RecursiveReset() {
			ssSTLevel2.RecursiveReset();
		}

		public void InternalRecursiveSave() {
			ssSTLevel2.InternalRecursiveSave();
		}


		public RCLevel2Record Duplicate() {
			RCLevel2Record t;
			t.ssSTLevel2 = (STLevel2Structure) this.ssSTLevel2.Duplicate();
			t.OptimizedAttributes = null;
			return t;
		}

		IRecord IRecord.Duplicate() {
			return Duplicate();
		}

		public void ToXml(Object parent, System.Xml.XmlElement baseElem, String fieldName, int detailLevel) {
			System.Xml.XmlElement recordElem = VarValue.AppendChild(baseElem, "Record");
			if (fieldName != null) {
				VarValue.AppendAttribute(recordElem, "debug.field", fieldName);
			}
			if (detailLevel > 0) {
				ssSTLevel2.ToXml(this, recordElem, "Level2", detailLevel - 1);
			} else {
				VarValue.AppendDeferredEvaluationElement(recordElem);
			}
		}

		public void EvaluateFields(VarValue variable, Object parent, String baseName, String fields) {
			String head = VarValue.GetHead(fields);
			String tail = VarValue.GetTail(fields);
			variable.Found = false;
			if (head == "level2") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Level2")) variable.Value = ssSTLevel2; else variable.Optimized = true;
				variable.SetFieldName("level2");
			}
			if (variable.Found && tail != null) variable.EvaluateFields(this, head, tail);
		}

		public bool ChangedAttributeGet(GlobalObjectKey key) {
			throw new Exception("Method not Supported");
		}

		public bool OptimizedAttributeGet(GlobalObjectKey key) {
			throw new Exception("Method not Supported");
		}

		public object AttributeGet(GlobalObjectKey key) {
			if (key == IdLevel2) {
				return ssSTLevel2;
			} else {
				throw new Exception("Invalid key");
			}
		}
		public void FillFromOther(IRecord other) {
			if (other == null) return;
			ssSTLevel2.FillFromOther((IRecord) other.AttributeGet(IdLevel2));
		}
		public bool IsDefault() {
			RCLevel2Record defaultStruct = new RCLevel2Record(null);
			if (this.ssSTLevel2 != defaultStruct.ssSTLevel2) return false;
			return true;
		}
	} // RCLevel2Record

	/// <summary>
	/// Structure <code>RCLevel1Record</code>
	/// </summary>
	[Serializable()]
	public partial struct RCLevel1Record: ISerializable, ITypedRecord<RCLevel1Record> {
		internal static readonly GlobalObjectKey IdLevel1 = GlobalObjectKey.Parse("ZeUn+SVFyflTkf74Qg0FUw*l8_wuGkBl3J7U6DNY96POw");

		public static void EnsureInitialized() {}
		[System.Xml.Serialization.XmlElement("Level1")]
		public STLevel1Structure ssSTLevel1;


		public static implicit operator STLevel1Structure(RCLevel1Record r) {
			return r.ssSTLevel1;
		}

		public static implicit operator RCLevel1Record(STLevel1Structure r) {
			RCLevel1Record res = new RCLevel1Record(null);
			res.ssSTLevel1 = r;
			return res;
		}

		public BitArray OptimizedAttributes;

		public RCLevel1Record(params string[] dummy) {
			OptimizedAttributes = null;
			ssSTLevel1 = new STLevel1Structure(null);
		}

		public BitArray[] GetDefaultOptimizedValues() {
			BitArray[] all = new BitArray[1];
			all[0] = null;
			return all;
		}

		public BitArray[] AllOptimizedAttributes {
			set {
				if (value == null) {
				} else {
					ssSTLevel1.OptimizedAttributes = value[0];
				}
			}
			get {
				BitArray[] all = new BitArray[1];
				all[0] = null;
				return all;
			}
		}

		/// <summary>
		/// Read a record from database
		/// </summary>
		/// <param name="r"> Data base reader</param>
		/// <param name="index"> index</param>
		public void Read(IDataReader r, ref int index) {
			ssSTLevel1.Read(r, ref index);
		}
		/// <summary>
		/// Read from database
		/// </summary>
		/// <param name="r"> Data reader</param>
		public void ReadDB(IDataReader r) {
			int index = 0;
			Read(r, ref index);
		}

		/// <summary>
		/// Read from record
		/// </summary>
		/// <param name="r"> Record</param>
		public void ReadIM(RCLevel1Record r) {
			this = r;
		}


		public static bool operator == (RCLevel1Record a, RCLevel1Record b) {
			if (a.ssSTLevel1 != b.ssSTLevel1) return false;
			return true;
		}

		public static bool operator != (RCLevel1Record a, RCLevel1Record b) {
			return !(a==b);
		}

		public override bool Equals(object o) {
			if (o.GetType() != typeof(RCLevel1Record)) return false;
			return (this == (RCLevel1Record) o);
		}

		public override int GetHashCode() {
			try {
				return base.GetHashCode()
				^ ssSTLevel1.GetHashCode()
				;
			} catch {
				return base.GetHashCode();
			}
		}

		public void GetObjectData(SerializationInfo info, StreamingContext context) {
			Type objInfo = this.GetType();
			FieldInfo[] fields;
			fields = objInfo.GetFields(BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			for (int i = 0; i < fields.Length; i++)
			if (fields[i] .FieldType.IsSerializable)
			info.AddValue(fields[i] .Name, fields[i] .GetValue(this));
		}

		public RCLevel1Record(SerializationInfo info, StreamingContext context) {
			OptimizedAttributes = null;
			ssSTLevel1 = new STLevel1Structure(null);
			Type objInfo = this.GetType();
			FieldInfo fieldInfo = null;
			fieldInfo = objInfo.GetField("ssSTLevel1", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssSTLevel1' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssSTLevel1 = (STLevel1Structure) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
		}

		public void RecursiveReset() {
			ssSTLevel1.RecursiveReset();
		}

		public void InternalRecursiveSave() {
			ssSTLevel1.InternalRecursiveSave();
		}


		public RCLevel1Record Duplicate() {
			RCLevel1Record t;
			t.ssSTLevel1 = (STLevel1Structure) this.ssSTLevel1.Duplicate();
			t.OptimizedAttributes = null;
			return t;
		}

		IRecord IRecord.Duplicate() {
			return Duplicate();
		}

		public void ToXml(Object parent, System.Xml.XmlElement baseElem, String fieldName, int detailLevel) {
			System.Xml.XmlElement recordElem = VarValue.AppendChild(baseElem, "Record");
			if (fieldName != null) {
				VarValue.AppendAttribute(recordElem, "debug.field", fieldName);
			}
			if (detailLevel > 0) {
				ssSTLevel1.ToXml(this, recordElem, "Level1", detailLevel - 1);
			} else {
				VarValue.AppendDeferredEvaluationElement(recordElem);
			}
		}

		public void EvaluateFields(VarValue variable, Object parent, String baseName, String fields) {
			String head = VarValue.GetHead(fields);
			String tail = VarValue.GetTail(fields);
			variable.Found = false;
			if (head == "level1") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Level1")) variable.Value = ssSTLevel1; else variable.Optimized = true;
				variable.SetFieldName("level1");
			}
			if (variable.Found && tail != null) variable.EvaluateFields(this, head, tail);
		}

		public bool ChangedAttributeGet(GlobalObjectKey key) {
			throw new Exception("Method not Supported");
		}

		public bool OptimizedAttributeGet(GlobalObjectKey key) {
			throw new Exception("Method not Supported");
		}

		public object AttributeGet(GlobalObjectKey key) {
			if (key == IdLevel1) {
				return ssSTLevel1;
			} else {
				throw new Exception("Invalid key");
			}
		}
		public void FillFromOther(IRecord other) {
			if (other == null) return;
			ssSTLevel1.FillFromOther((IRecord) other.AttributeGet(IdLevel1));
		}
		public bool IsDefault() {
			RCLevel1Record defaultStruct = new RCLevel1Record(null);
			if (this.ssSTLevel1 != defaultStruct.ssSTLevel1) return false;
			return true;
		}
	} // RCLevel1Record

	/// <summary>
	/// Structure <code>RCProductRecord</code>
	/// </summary>
	[Serializable()]
	public partial struct RCProductRecord: ISerializable, ITypedRecord<RCProductRecord> {
		internal static readonly GlobalObjectKey IdProduct = GlobalObjectKey.Parse("ZeUn+SVFyflTkf74Qg0FUw*CsVHiEYGoVPxmk56oZzfQg");

		public static void EnsureInitialized() {}
		[System.Xml.Serialization.XmlElement("Product")]
		public ENProductEntity ssENProduct;


		public static implicit operator ENProductEntity(RCProductRecord r) {
			return r.ssENProduct;
		}

		public static implicit operator RCProductRecord(ENProductEntity r) {
			RCProductRecord res = new RCProductRecord(null);
			res.ssENProduct = r;
			return res;
		}

		public BitArray OptimizedAttributes;

		public RCProductRecord(params string[] dummy) {
			OptimizedAttributes = null;
			ssENProduct = new ENProductEntity(null);
		}

		public BitArray[] GetDefaultOptimizedValues() {
			BitArray[] all = new BitArray[1];
			all[0] = null;
			return all;
		}

		public BitArray[] AllOptimizedAttributes {
			set {
				if (value == null) {
				} else {
					ssENProduct.OptimizedAttributes = value[0];
				}
			}
			get {
				BitArray[] all = new BitArray[1];
				all[0] = null;
				return all;
			}
		}

		/// <summary>
		/// Read a record from database
		/// </summary>
		/// <param name="r"> Data base reader</param>
		/// <param name="index"> index</param>
		public void Read(IDataReader r, ref int index) {
			ssENProduct.Read(r, ref index);
		}
		/// <summary>
		/// Read from database
		/// </summary>
		/// <param name="r"> Data reader</param>
		public void ReadDB(IDataReader r) {
			int index = 0;
			Read(r, ref index);
		}

		/// <summary>
		/// Read from record
		/// </summary>
		/// <param name="r"> Record</param>
		public void ReadIM(RCProductRecord r) {
			this = r;
		}


		public static bool operator == (RCProductRecord a, RCProductRecord b) {
			if (a.ssENProduct != b.ssENProduct) return false;
			return true;
		}

		public static bool operator != (RCProductRecord a, RCProductRecord b) {
			return !(a==b);
		}

		public override bool Equals(object o) {
			if (o.GetType() != typeof(RCProductRecord)) return false;
			return (this == (RCProductRecord) o);
		}

		public override int GetHashCode() {
			try {
				return base.GetHashCode()
				^ ssENProduct.GetHashCode()
				;
			} catch {
				return base.GetHashCode();
			}
		}

		public void GetObjectData(SerializationInfo info, StreamingContext context) {
			Type objInfo = this.GetType();
			FieldInfo[] fields;
			fields = objInfo.GetFields(BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			for (int i = 0; i < fields.Length; i++)
			if (fields[i] .FieldType.IsSerializable)
			info.AddValue(fields[i] .Name, fields[i] .GetValue(this));
		}

		public RCProductRecord(SerializationInfo info, StreamingContext context) {
			OptimizedAttributes = null;
			ssENProduct = new ENProductEntity(null);
			Type objInfo = this.GetType();
			FieldInfo fieldInfo = null;
			fieldInfo = objInfo.GetField("ssENProduct", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssENProduct' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssENProduct = (ENProductEntity) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
		}

		public void RecursiveReset() {
			ssENProduct.RecursiveReset();
		}

		public void InternalRecursiveSave() {
			ssENProduct.InternalRecursiveSave();
		}


		public RCProductRecord Duplicate() {
			RCProductRecord t;
			t.ssENProduct = (ENProductEntity) this.ssENProduct.Duplicate();
			t.OptimizedAttributes = null;
			return t;
		}

		IRecord IRecord.Duplicate() {
			return Duplicate();
		}

		public void ToXml(Object parent, System.Xml.XmlElement baseElem, String fieldName, int detailLevel) {
			System.Xml.XmlElement recordElem = VarValue.AppendChild(baseElem, "Record");
			if (fieldName != null) {
				VarValue.AppendAttribute(recordElem, "debug.field", fieldName);
			}
			if (detailLevel > 0) {
				ssENProduct.ToXml(this, recordElem, "Product", detailLevel - 1);
			} else {
				VarValue.AppendDeferredEvaluationElement(recordElem);
			}
		}

		public void EvaluateFields(VarValue variable, Object parent, String baseName, String fields) {
			String head = VarValue.GetHead(fields);
			String tail = VarValue.GetTail(fields);
			variable.Found = false;
			if (head == "product") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Product")) variable.Value = ssENProduct; else variable.Optimized = true;
				variable.SetFieldName("product");
			}
			if (variable.Found && tail != null) variable.EvaluateFields(this, head, tail);
		}

		public bool ChangedAttributeGet(GlobalObjectKey key) {
			throw new Exception("Method not Supported");
		}

		public bool OptimizedAttributeGet(GlobalObjectKey key) {
			throw new Exception("Method not Supported");
		}

		public object AttributeGet(GlobalObjectKey key) {
			if (key == IdProduct) {
				return ssENProduct;
			} else {
				throw new Exception("Invalid key");
			}
		}
		public void FillFromOther(IRecord other) {
			if (other == null) return;
			ssENProduct.FillFromOther((IRecord) other.AttributeGet(IdProduct));
		}
		public bool IsDefault() {
			RCProductRecord defaultStruct = new RCProductRecord(null);
			if (this.ssENProduct != defaultStruct.ssENProduct) return false;
			return true;
		}
	} // RCProductRecord

	/// <summary>
	/// Structure <code>RCOrderCustomerRecord</code>
	/// </summary>
	[Serializable()]
	public partial struct RCOrderCustomerRecord: ISerializable, ITypedRecord<RCOrderCustomerRecord> {
		internal static readonly GlobalObjectKey IdOrder = GlobalObjectKey.Parse("ZeUn+SVFyflTkf74Qg0FUw*2vML6YuTj7dlwg4UZOLQow");
		internal static readonly GlobalObjectKey IdCustomer = GlobalObjectKey.Parse("ZeUn+SVFyflTkf74Qg0FUw*idcOTHMQH+OzlyM1igUfcw");

		public static void EnsureInitialized() {}
		[System.Xml.Serialization.XmlElement("Order")]
		public STOrderStructure ssSTOrder;

		[System.Xml.Serialization.XmlElement("Customer")]
		public STCustomerStructure ssSTCustomer;


		public BitArray OptimizedAttributes;

		public RCOrderCustomerRecord(params string[] dummy) {
			OptimizedAttributes = null;
			ssSTOrder = new STOrderStructure(null);
			ssSTCustomer = new STCustomerStructure(null);
		}

		public BitArray[] GetDefaultOptimizedValues() {
			BitArray[] all = new BitArray[2];
			all[0] = null;
			all[1] = null;
			return all;
		}

		public BitArray[] AllOptimizedAttributes {
			set {
				if (value == null) {
				} else {
					ssSTOrder.OptimizedAttributes = value[0];
					ssSTCustomer.OptimizedAttributes = value[1];
				}
			}
			get {
				BitArray[] all = new BitArray[2];
				all[0] = null;
				all[1] = null;
				return all;
			}
		}

		/// <summary>
		/// Read a record from database
		/// </summary>
		/// <param name="r"> Data base reader</param>
		/// <param name="index"> index</param>
		public void Read(IDataReader r, ref int index) {
			ssSTOrder.Read(r, ref index);
			ssSTCustomer.Read(r, ref index);
		}
		/// <summary>
		/// Read from database
		/// </summary>
		/// <param name="r"> Data reader</param>
		public void ReadDB(IDataReader r) {
			int index = 0;
			Read(r, ref index);
		}

		/// <summary>
		/// Read from record
		/// </summary>
		/// <param name="r"> Record</param>
		public void ReadIM(RCOrderCustomerRecord r) {
			this = r;
		}


		public static bool operator == (RCOrderCustomerRecord a, RCOrderCustomerRecord b) {
			if (a.ssSTOrder != b.ssSTOrder) return false;
			if (a.ssSTCustomer != b.ssSTCustomer) return false;
			return true;
		}

		public static bool operator != (RCOrderCustomerRecord a, RCOrderCustomerRecord b) {
			return !(a==b);
		}

		public override bool Equals(object o) {
			if (o.GetType() != typeof(RCOrderCustomerRecord)) return false;
			return (this == (RCOrderCustomerRecord) o);
		}

		public override int GetHashCode() {
			try {
				return base.GetHashCode()
				^ ssSTOrder.GetHashCode()
				^ ssSTCustomer.GetHashCode()
				;
			} catch {
				return base.GetHashCode();
			}
		}

		public void GetObjectData(SerializationInfo info, StreamingContext context) {
			Type objInfo = this.GetType();
			FieldInfo[] fields;
			fields = objInfo.GetFields(BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			for (int i = 0; i < fields.Length; i++)
			if (fields[i] .FieldType.IsSerializable)
			info.AddValue(fields[i] .Name, fields[i] .GetValue(this));
		}

		public RCOrderCustomerRecord(SerializationInfo info, StreamingContext context) {
			OptimizedAttributes = null;
			ssSTOrder = new STOrderStructure(null);
			ssSTCustomer = new STCustomerStructure(null);
			Type objInfo = this.GetType();
			FieldInfo fieldInfo = null;
			fieldInfo = objInfo.GetField("ssSTOrder", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssSTOrder' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssSTOrder = (STOrderStructure) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("ssSTCustomer", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssSTCustomer' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssSTCustomer = (STCustomerStructure) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
		}

		public void RecursiveReset() {
			ssSTOrder.RecursiveReset();
			ssSTCustomer.RecursiveReset();
		}

		public void InternalRecursiveSave() {
			ssSTOrder.InternalRecursiveSave();
			ssSTCustomer.InternalRecursiveSave();
		}


		public RCOrderCustomerRecord Duplicate() {
			RCOrderCustomerRecord t;
			t.ssSTOrder = (STOrderStructure) this.ssSTOrder.Duplicate();
			t.ssSTCustomer = (STCustomerStructure) this.ssSTCustomer.Duplicate();
			t.OptimizedAttributes = null;
			return t;
		}

		IRecord IRecord.Duplicate() {
			return Duplicate();
		}

		public void ToXml(Object parent, System.Xml.XmlElement baseElem, String fieldName, int detailLevel) {
			System.Xml.XmlElement recordElem = VarValue.AppendChild(baseElem, "Record");
			if (fieldName != null) {
				VarValue.AppendAttribute(recordElem, "debug.field", fieldName);
			}
			if (detailLevel > 0) {
				ssSTOrder.ToXml(this, recordElem, "Order", detailLevel - 1);
				ssSTCustomer.ToXml(this, recordElem, "Customer", detailLevel - 1);
			} else {
				VarValue.AppendDeferredEvaluationElement(recordElem);
			}
		}

		public void EvaluateFields(VarValue variable, Object parent, String baseName, String fields) {
			String head = VarValue.GetHead(fields);
			String tail = VarValue.GetTail(fields);
			variable.Found = false;
			if (head == "order") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Order")) variable.Value = ssSTOrder; else variable.Optimized = true;
				variable.SetFieldName("order");
			} else if (head == "customer") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Customer")) variable.Value = ssSTCustomer; else variable.Optimized = true;
				variable.SetFieldName("customer");
			}
			if (variable.Found && tail != null) variable.EvaluateFields(this, head, tail);
		}

		public bool ChangedAttributeGet(GlobalObjectKey key) {
			throw new Exception("Method not Supported");
		}

		public bool OptimizedAttributeGet(GlobalObjectKey key) {
			throw new Exception("Method not Supported");
		}

		public object AttributeGet(GlobalObjectKey key) {
			if (key == IdOrder) {
				return ssSTOrder;
			} else if (key == IdCustomer) {
				return ssSTCustomer;
			} else {
				throw new Exception("Invalid key");
			}
		}
		public void FillFromOther(IRecord other) {
			if (other == null) return;
			ssSTOrder.FillFromOther((IRecord) other.AttributeGet(IdOrder));
			ssSTCustomer.FillFromOther((IRecord) other.AttributeGet(IdCustomer));
		}
		public bool IsDefault() {
			RCOrderCustomerRecord defaultStruct = new RCOrderCustomerRecord(null);
			if (this.ssSTOrder != defaultStruct.ssSTOrder) return false;
			if (this.ssSTCustomer != defaultStruct.ssSTCustomer) return false;
			return true;
		}
	} // RCOrderCustomerRecord

	/// <summary>
	/// RecordList type <code>RLAllTypesRecordList</code> that represents a record list of
	///  <code>AllTypes</code>
	/// </summary>
	[Serializable()]
	public partial class RLAllTypesRecordList: GenericRecordList<RCAllTypesRecord>, IEnumerable, IEnumerator, ISerializable {
		public static void EnsureInitialized() {}

		protected override RCAllTypesRecord GetElementDefaultValue() {
			return new RCAllTypesRecord("");
		}

		public T[] ToArray<T>(Func<RCAllTypesRecord, T> converter) {
			return ToArray(this, converter);
		}

		public static T[] ToArray<T>(RLAllTypesRecordList recordlist, Func<RCAllTypesRecord, T> converter) {
			return InnerToArray(recordlist, converter);
		}
		public static implicit operator RLAllTypesRecordList(RCAllTypesRecord[] array) {
			RLAllTypesRecordList result = new RLAllTypesRecordList();
			result.InnerFromArray(array);
			return result;
		}

		public static RLAllTypesRecordList ToList<T>(T[] array, Func <T, RCAllTypesRecord> converter) {
			RLAllTypesRecordList result = new RLAllTypesRecordList();
			result.InnerFromArray(array, converter);
			return result;
		}

		public static RLAllTypesRecordList FromRestList<T>(RestList<T> restList, Func <T, RCAllTypesRecord> converter) {
			RLAllTypesRecordList result = new RLAllTypesRecordList();
			result.InnerFromRestList(restList, converter);
			return result;
		}
		/// <summary>
		/// Default Constructor
		/// </summary>
		public RLAllTypesRecordList(): base() {
		}

		/// <summary>
		/// Constructor with transaction parameter
		/// </summary>
		/// <param name="trans"> IDbTransaction Parameter</param>
		[Obsolete("Use the Default Constructor and set the Transaction afterwards.")]
		public RLAllTypesRecordList(IDbTransaction trans): base(trans) {
		}

		/// <summary>
		/// Constructor with transaction parameter and alternate read method
		/// </summary>
		/// <param name="trans"> IDbTransaction Parameter</param>
		/// <param name="alternateReadDBMethod"> Alternate Read Method</param>
		[Obsolete("Use the Default Constructor and set the Transaction afterwards.")]
		public RLAllTypesRecordList(IDbTransaction trans, ReadDBMethodDelegate alternateReadDBMethod): this(trans) {
			this.alternateReadDBMethod = alternateReadDBMethod;
		}

		/// <summary>
		/// Constructor declaration for serialization
		/// </summary>
		/// <param name="info"> SerializationInfo</param>
		/// <param name="context"> StreamingContext</param>
		public RLAllTypesRecordList(SerializationInfo info, StreamingContext context): base(info, context) {
		}

		public override BitArray[] GetDefaultOptimizedValues() {
			BitArray[] def = new BitArray[1];
			def[0] = null;
			return def;
		}
		/// <summary>
		/// Create as new list
		/// </summary>
		/// <returns>The new record list</returns>
		protected override OSList<RCAllTypesRecord> NewList() {
			return new RLAllTypesRecordList();
		}


	} // RLAllTypesRecordList

	/// <summary>
	/// RecordList type <code>RLCustomerRecordList</code> that represents a record list of
	///  <code>Customer</code>
	/// </summary>
	[Serializable()]
	public partial class RLCustomerRecordList: GenericRecordList<RCCustomerRecord>, IEnumerable, IEnumerator, ISerializable {
		public static void EnsureInitialized() {}

		protected override RCCustomerRecord GetElementDefaultValue() {
			return new RCCustomerRecord("");
		}

		public T[] ToArray<T>(Func<RCCustomerRecord, T> converter) {
			return ToArray(this, converter);
		}

		public static T[] ToArray<T>(RLCustomerRecordList recordlist, Func<RCCustomerRecord, T> converter) {
			return InnerToArray(recordlist, converter);
		}
		public static implicit operator RLCustomerRecordList(RCCustomerRecord[] array) {
			RLCustomerRecordList result = new RLCustomerRecordList();
			result.InnerFromArray(array);
			return result;
		}

		public static RLCustomerRecordList ToList<T>(T[] array, Func <T, RCCustomerRecord> converter) {
			RLCustomerRecordList result = new RLCustomerRecordList();
			result.InnerFromArray(array, converter);
			return result;
		}

		public static RLCustomerRecordList FromRestList<T>(RestList<T> restList, Func <T, RCCustomerRecord> converter) {
			RLCustomerRecordList result = new RLCustomerRecordList();
			result.InnerFromRestList(restList, converter);
			return result;
		}
		/// <summary>
		/// Default Constructor
		/// </summary>
		public RLCustomerRecordList(): base() {
		}

		/// <summary>
		/// Constructor with transaction parameter
		/// </summary>
		/// <param name="trans"> IDbTransaction Parameter</param>
		[Obsolete("Use the Default Constructor and set the Transaction afterwards.")]
		public RLCustomerRecordList(IDbTransaction trans): base(trans) {
		}

		/// <summary>
		/// Constructor with transaction parameter and alternate read method
		/// </summary>
		/// <param name="trans"> IDbTransaction Parameter</param>
		/// <param name="alternateReadDBMethod"> Alternate Read Method</param>
		[Obsolete("Use the Default Constructor and set the Transaction afterwards.")]
		public RLCustomerRecordList(IDbTransaction trans, ReadDBMethodDelegate alternateReadDBMethod): this(trans) {
			this.alternateReadDBMethod = alternateReadDBMethod;
		}

		/// <summary>
		/// Constructor declaration for serialization
		/// </summary>
		/// <param name="info"> SerializationInfo</param>
		/// <param name="context"> StreamingContext</param>
		public RLCustomerRecordList(SerializationInfo info, StreamingContext context): base(info, context) {
		}

		public override BitArray[] GetDefaultOptimizedValues() {
			BitArray[] def = new BitArray[1];
			def[0] = null;
			return def;
		}
		/// <summary>
		/// Create as new list
		/// </summary>
		/// <returns>The new record list</returns>
		protected override OSList<RCCustomerRecord> NewList() {
			return new RLCustomerRecordList();
		}


	} // RLCustomerRecordList

	/// <summary>
	/// RecordList type <code>RLOrderLineRecordList</code> that represents a record list of
	///  <code>OrderLine</code>
	/// </summary>
	[Serializable()]
	public partial class RLOrderLineRecordList: GenericRecordList<RCOrderLineRecord>, IEnumerable, IEnumerator, ISerializable {
		public static void EnsureInitialized() {}

		protected override RCOrderLineRecord GetElementDefaultValue() {
			return new RCOrderLineRecord("");
		}

		public T[] ToArray<T>(Func<RCOrderLineRecord, T> converter) {
			return ToArray(this, converter);
		}

		public static T[] ToArray<T>(RLOrderLineRecordList recordlist, Func<RCOrderLineRecord, T> converter) {
			return InnerToArray(recordlist, converter);
		}
		public static implicit operator RLOrderLineRecordList(RCOrderLineRecord[] array) {
			RLOrderLineRecordList result = new RLOrderLineRecordList();
			result.InnerFromArray(array);
			return result;
		}

		public static RLOrderLineRecordList ToList<T>(T[] array, Func <T, RCOrderLineRecord> converter) {
			RLOrderLineRecordList result = new RLOrderLineRecordList();
			result.InnerFromArray(array, converter);
			return result;
		}

		public static RLOrderLineRecordList FromRestList<T>(RestList<T> restList, Func <T, RCOrderLineRecord> converter) {
			RLOrderLineRecordList result = new RLOrderLineRecordList();
			result.InnerFromRestList(restList, converter);
			return result;
		}
		/// <summary>
		/// Default Constructor
		/// </summary>
		public RLOrderLineRecordList(): base() {
		}

		/// <summary>
		/// Constructor with transaction parameter
		/// </summary>
		/// <param name="trans"> IDbTransaction Parameter</param>
		[Obsolete("Use the Default Constructor and set the Transaction afterwards.")]
		public RLOrderLineRecordList(IDbTransaction trans): base(trans) {
		}

		/// <summary>
		/// Constructor with transaction parameter and alternate read method
		/// </summary>
		/// <param name="trans"> IDbTransaction Parameter</param>
		/// <param name="alternateReadDBMethod"> Alternate Read Method</param>
		[Obsolete("Use the Default Constructor and set the Transaction afterwards.")]
		public RLOrderLineRecordList(IDbTransaction trans, ReadDBMethodDelegate alternateReadDBMethod): this(trans) {
			this.alternateReadDBMethod = alternateReadDBMethod;
		}

		/// <summary>
		/// Constructor declaration for serialization
		/// </summary>
		/// <param name="info"> SerializationInfo</param>
		/// <param name="context"> StreamingContext</param>
		public RLOrderLineRecordList(SerializationInfo info, StreamingContext context): base(info, context) {
		}

		public override BitArray[] GetDefaultOptimizedValues() {
			BitArray[] def = new BitArray[1];
			def[0] = null;
			return def;
		}
		/// <summary>
		/// Create as new list
		/// </summary>
		/// <returns>The new record list</returns>
		protected override OSList<RCOrderLineRecord> NewList() {
			return new RLOrderLineRecordList();
		}


	} // RLOrderLineRecordList

	/// <summary>
	/// RecordList type <code>RLOrderRecordList</code> that represents a record list of
	///  <code>Order</code>
	/// </summary>
	[Serializable()]
	public partial class RLOrderRecordList: GenericRecordList<RCOrderRecord>, IEnumerable, IEnumerator, ISerializable {
		public static void EnsureInitialized() {}

		protected override RCOrderRecord GetElementDefaultValue() {
			return new RCOrderRecord("");
		}

		public T[] ToArray<T>(Func<RCOrderRecord, T> converter) {
			return ToArray(this, converter);
		}

		public static T[] ToArray<T>(RLOrderRecordList recordlist, Func<RCOrderRecord, T> converter) {
			return InnerToArray(recordlist, converter);
		}
		public static implicit operator RLOrderRecordList(RCOrderRecord[] array) {
			RLOrderRecordList result = new RLOrderRecordList();
			result.InnerFromArray(array);
			return result;
		}

		public static RLOrderRecordList ToList<T>(T[] array, Func <T, RCOrderRecord> converter) {
			RLOrderRecordList result = new RLOrderRecordList();
			result.InnerFromArray(array, converter);
			return result;
		}

		public static RLOrderRecordList FromRestList<T>(RestList<T> restList, Func <T, RCOrderRecord> converter) {
			RLOrderRecordList result = new RLOrderRecordList();
			result.InnerFromRestList(restList, converter);
			return result;
		}
		/// <summary>
		/// Default Constructor
		/// </summary>
		public RLOrderRecordList(): base() {
		}

		/// <summary>
		/// Constructor with transaction parameter
		/// </summary>
		/// <param name="trans"> IDbTransaction Parameter</param>
		[Obsolete("Use the Default Constructor and set the Transaction afterwards.")]
		public RLOrderRecordList(IDbTransaction trans): base(trans) {
		}

		/// <summary>
		/// Constructor with transaction parameter and alternate read method
		/// </summary>
		/// <param name="trans"> IDbTransaction Parameter</param>
		/// <param name="alternateReadDBMethod"> Alternate Read Method</param>
		[Obsolete("Use the Default Constructor and set the Transaction afterwards.")]
		public RLOrderRecordList(IDbTransaction trans, ReadDBMethodDelegate alternateReadDBMethod): this(trans) {
			this.alternateReadDBMethod = alternateReadDBMethod;
		}

		/// <summary>
		/// Constructor declaration for serialization
		/// </summary>
		/// <param name="info"> SerializationInfo</param>
		/// <param name="context"> StreamingContext</param>
		public RLOrderRecordList(SerializationInfo info, StreamingContext context): base(info, context) {
		}

		public override BitArray[] GetDefaultOptimizedValues() {
			BitArray[] def = new BitArray[1];
			def[0] = null;
			return def;
		}
		/// <summary>
		/// Create as new list
		/// </summary>
		/// <returns>The new record list</returns>
		protected override OSList<RCOrderRecord> NewList() {
			return new RLOrderRecordList();
		}


	} // RLOrderRecordList

	/// <summary>
	/// RecordList type <code>RLKitRecordList</code> that represents a record list of
	///  <code>Kit</code>
	/// </summary>
	[Serializable()]
	public partial class RLKitRecordList: GenericRecordList<RCKitRecord>, IEnumerable, IEnumerator, ISerializable {
		public static void EnsureInitialized() {}

		protected override RCKitRecord GetElementDefaultValue() {
			return new RCKitRecord("");
		}

		public T[] ToArray<T>(Func<RCKitRecord, T> converter) {
			return ToArray(this, converter);
		}

		public static T[] ToArray<T>(RLKitRecordList recordlist, Func<RCKitRecord, T> converter) {
			return InnerToArray(recordlist, converter);
		}
		public static implicit operator RLKitRecordList(RCKitRecord[] array) {
			RLKitRecordList result = new RLKitRecordList();
			result.InnerFromArray(array);
			return result;
		}

		public static RLKitRecordList ToList<T>(T[] array, Func <T, RCKitRecord> converter) {
			RLKitRecordList result = new RLKitRecordList();
			result.InnerFromArray(array, converter);
			return result;
		}

		public static RLKitRecordList FromRestList<T>(RestList<T> restList, Func <T, RCKitRecord> converter) {
			RLKitRecordList result = new RLKitRecordList();
			result.InnerFromRestList(restList, converter);
			return result;
		}
		/// <summary>
		/// Default Constructor
		/// </summary>
		public RLKitRecordList(): base() {
		}

		/// <summary>
		/// Constructor with transaction parameter
		/// </summary>
		/// <param name="trans"> IDbTransaction Parameter</param>
		[Obsolete("Use the Default Constructor and set the Transaction afterwards.")]
		public RLKitRecordList(IDbTransaction trans): base(trans) {
		}

		/// <summary>
		/// Constructor with transaction parameter and alternate read method
		/// </summary>
		/// <param name="trans"> IDbTransaction Parameter</param>
		/// <param name="alternateReadDBMethod"> Alternate Read Method</param>
		[Obsolete("Use the Default Constructor and set the Transaction afterwards.")]
		public RLKitRecordList(IDbTransaction trans, ReadDBMethodDelegate alternateReadDBMethod): this(trans) {
			this.alternateReadDBMethod = alternateReadDBMethod;
		}

		/// <summary>
		/// Constructor declaration for serialization
		/// </summary>
		/// <param name="info"> SerializationInfo</param>
		/// <param name="context"> StreamingContext</param>
		public RLKitRecordList(SerializationInfo info, StreamingContext context): base(info, context) {
		}

		public override BitArray[] GetDefaultOptimizedValues() {
			BitArray[] def = new BitArray[1];
			def[0] = null;
			return def;
		}
		/// <summary>
		/// Create as new list
		/// </summary>
		/// <returns>The new record list</returns>
		protected override OSList<RCKitRecord> NewList() {
			return new RLKitRecordList();
		}


	} // RLKitRecordList

	/// <summary>
	/// RecordList type <code>RLNoteRecordList</code> that represents a record list of
	///  <code>Note</code>
	/// </summary>
	[Serializable()]
	public partial class RLNoteRecordList: GenericRecordList<RCNoteRecord>, IEnumerable, IEnumerator, ISerializable {
		public static void EnsureInitialized() {}

		protected override RCNoteRecord GetElementDefaultValue() {
			return new RCNoteRecord("");
		}

		public T[] ToArray<T>(Func<RCNoteRecord, T> converter) {
			return ToArray(this, converter);
		}

		public static T[] ToArray<T>(RLNoteRecordList recordlist, Func<RCNoteRecord, T> converter) {
			return InnerToArray(recordlist, converter);
		}
		public static implicit operator RLNoteRecordList(RCNoteRecord[] array) {
			RLNoteRecordList result = new RLNoteRecordList();
			result.InnerFromArray(array);
			return result;
		}

		public static RLNoteRecordList ToList<T>(T[] array, Func <T, RCNoteRecord> converter) {
			RLNoteRecordList result = new RLNoteRecordList();
			result.InnerFromArray(array, converter);
			return result;
		}

		public static RLNoteRecordList FromRestList<T>(RestList<T> restList, Func <T, RCNoteRecord> converter) {
			RLNoteRecordList result = new RLNoteRecordList();
			result.InnerFromRestList(restList, converter);
			return result;
		}
		/// <summary>
		/// Default Constructor
		/// </summary>
		public RLNoteRecordList(): base() {
		}

		/// <summary>
		/// Constructor with transaction parameter
		/// </summary>
		/// <param name="trans"> IDbTransaction Parameter</param>
		[Obsolete("Use the Default Constructor and set the Transaction afterwards.")]
		public RLNoteRecordList(IDbTransaction trans): base(trans) {
		}

		/// <summary>
		/// Constructor with transaction parameter and alternate read method
		/// </summary>
		/// <param name="trans"> IDbTransaction Parameter</param>
		/// <param name="alternateReadDBMethod"> Alternate Read Method</param>
		[Obsolete("Use the Default Constructor and set the Transaction afterwards.")]
		public RLNoteRecordList(IDbTransaction trans, ReadDBMethodDelegate alternateReadDBMethod): this(trans) {
			this.alternateReadDBMethod = alternateReadDBMethod;
		}

		/// <summary>
		/// Constructor declaration for serialization
		/// </summary>
		/// <param name="info"> SerializationInfo</param>
		/// <param name="context"> StreamingContext</param>
		public RLNoteRecordList(SerializationInfo info, StreamingContext context): base(info, context) {
		}

		public override BitArray[] GetDefaultOptimizedValues() {
			BitArray[] def = new BitArray[1];
			def[0] = null;
			return def;
		}
		/// <summary>
		/// Create as new list
		/// </summary>
		/// <returns>The new record list</returns>
		protected override OSList<RCNoteRecord> NewList() {
			return new RLNoteRecordList();
		}


	} // RLNoteRecordList

	/// <summary>
	/// RecordList type <code>RLLevel3RecordList</code> that represents a record list of
	///  <code>Level3</code>
	/// </summary>
	[Serializable()]
	public partial class RLLevel3RecordList: GenericRecordList<RCLevel3Record>, IEnumerable, IEnumerator, ISerializable {
		public static void EnsureInitialized() {}

		protected override RCLevel3Record GetElementDefaultValue() {
			return new RCLevel3Record("");
		}

		public T[] ToArray<T>(Func<RCLevel3Record, T> converter) {
			return ToArray(this, converter);
		}

		public static T[] ToArray<T>(RLLevel3RecordList recordlist, Func<RCLevel3Record, T> converter) {
			return InnerToArray(recordlist, converter);
		}
		public static implicit operator RLLevel3RecordList(RCLevel3Record[] array) {
			RLLevel3RecordList result = new RLLevel3RecordList();
			result.InnerFromArray(array);
			return result;
		}

		public static RLLevel3RecordList ToList<T>(T[] array, Func <T, RCLevel3Record> converter) {
			RLLevel3RecordList result = new RLLevel3RecordList();
			result.InnerFromArray(array, converter);
			return result;
		}

		public static RLLevel3RecordList FromRestList<T>(RestList<T> restList, Func <T, RCLevel3Record> converter) {
			RLLevel3RecordList result = new RLLevel3RecordList();
			result.InnerFromRestList(restList, converter);
			return result;
		}
		/// <summary>
		/// Default Constructor
		/// </summary>
		public RLLevel3RecordList(): base() {
		}

		/// <summary>
		/// Constructor with transaction parameter
		/// </summary>
		/// <param name="trans"> IDbTransaction Parameter</param>
		[Obsolete("Use the Default Constructor and set the Transaction afterwards.")]
		public RLLevel3RecordList(IDbTransaction trans): base(trans) {
		}

		/// <summary>
		/// Constructor with transaction parameter and alternate read method
		/// </summary>
		/// <param name="trans"> IDbTransaction Parameter</param>
		/// <param name="alternateReadDBMethod"> Alternate Read Method</param>
		[Obsolete("Use the Default Constructor and set the Transaction afterwards.")]
		public RLLevel3RecordList(IDbTransaction trans, ReadDBMethodDelegate alternateReadDBMethod): this(trans) {
			this.alternateReadDBMethod = alternateReadDBMethod;
		}

		/// <summary>
		/// Constructor declaration for serialization
		/// </summary>
		/// <param name="info"> SerializationInfo</param>
		/// <param name="context"> StreamingContext</param>
		public RLLevel3RecordList(SerializationInfo info, StreamingContext context): base(info, context) {
		}

		public override BitArray[] GetDefaultOptimizedValues() {
			BitArray[] def = new BitArray[1];
			def[0] = null;
			return def;
		}
		/// <summary>
		/// Create as new list
		/// </summary>
		/// <returns>The new record list</returns>
		protected override OSList<RCLevel3Record> NewList() {
			return new RLLevel3RecordList();
		}


	} // RLLevel3RecordList

	/// <summary>
	/// RecordList type <code>RLLevel2RecordList</code> that represents a record list of
	///  <code>Level2</code>
	/// </summary>
	[Serializable()]
	public partial class RLLevel2RecordList: GenericRecordList<RCLevel2Record>, IEnumerable, IEnumerator, ISerializable {
		public static void EnsureInitialized() {}

		protected override RCLevel2Record GetElementDefaultValue() {
			return new RCLevel2Record("");
		}

		public T[] ToArray<T>(Func<RCLevel2Record, T> converter) {
			return ToArray(this, converter);
		}

		public static T[] ToArray<T>(RLLevel2RecordList recordlist, Func<RCLevel2Record, T> converter) {
			return InnerToArray(recordlist, converter);
		}
		public static implicit operator RLLevel2RecordList(RCLevel2Record[] array) {
			RLLevel2RecordList result = new RLLevel2RecordList();
			result.InnerFromArray(array);
			return result;
		}

		public static RLLevel2RecordList ToList<T>(T[] array, Func <T, RCLevel2Record> converter) {
			RLLevel2RecordList result = new RLLevel2RecordList();
			result.InnerFromArray(array, converter);
			return result;
		}

		public static RLLevel2RecordList FromRestList<T>(RestList<T> restList, Func <T, RCLevel2Record> converter) {
			RLLevel2RecordList result = new RLLevel2RecordList();
			result.InnerFromRestList(restList, converter);
			return result;
		}
		/// <summary>
		/// Default Constructor
		/// </summary>
		public RLLevel2RecordList(): base() {
		}

		/// <summary>
		/// Constructor with transaction parameter
		/// </summary>
		/// <param name="trans"> IDbTransaction Parameter</param>
		[Obsolete("Use the Default Constructor and set the Transaction afterwards.")]
		public RLLevel2RecordList(IDbTransaction trans): base(trans) {
		}

		/// <summary>
		/// Constructor with transaction parameter and alternate read method
		/// </summary>
		/// <param name="trans"> IDbTransaction Parameter</param>
		/// <param name="alternateReadDBMethod"> Alternate Read Method</param>
		[Obsolete("Use the Default Constructor and set the Transaction afterwards.")]
		public RLLevel2RecordList(IDbTransaction trans, ReadDBMethodDelegate alternateReadDBMethod): this(trans) {
			this.alternateReadDBMethod = alternateReadDBMethod;
		}

		/// <summary>
		/// Constructor declaration for serialization
		/// </summary>
		/// <param name="info"> SerializationInfo</param>
		/// <param name="context"> StreamingContext</param>
		public RLLevel2RecordList(SerializationInfo info, StreamingContext context): base(info, context) {
		}

		public override BitArray[] GetDefaultOptimizedValues() {
			BitArray[] def = new BitArray[1];
			def[0] = null;
			return def;
		}
		/// <summary>
		/// Create as new list
		/// </summary>
		/// <returns>The new record list</returns>
		protected override OSList<RCLevel2Record> NewList() {
			return new RLLevel2RecordList();
		}


	} // RLLevel2RecordList

	/// <summary>
	/// RecordList type <code>RLLevel1RecordList</code> that represents a record list of
	///  <code>Level1</code>
	/// </summary>
	[Serializable()]
	public partial class RLLevel1RecordList: GenericRecordList<RCLevel1Record>, IEnumerable, IEnumerator, ISerializable {
		public static void EnsureInitialized() {}

		protected override RCLevel1Record GetElementDefaultValue() {
			return new RCLevel1Record("");
		}

		public T[] ToArray<T>(Func<RCLevel1Record, T> converter) {
			return ToArray(this, converter);
		}

		public static T[] ToArray<T>(RLLevel1RecordList recordlist, Func<RCLevel1Record, T> converter) {
			return InnerToArray(recordlist, converter);
		}
		public static implicit operator RLLevel1RecordList(RCLevel1Record[] array) {
			RLLevel1RecordList result = new RLLevel1RecordList();
			result.InnerFromArray(array);
			return result;
		}

		public static RLLevel1RecordList ToList<T>(T[] array, Func <T, RCLevel1Record> converter) {
			RLLevel1RecordList result = new RLLevel1RecordList();
			result.InnerFromArray(array, converter);
			return result;
		}

		public static RLLevel1RecordList FromRestList<T>(RestList<T> restList, Func <T, RCLevel1Record> converter) {
			RLLevel1RecordList result = new RLLevel1RecordList();
			result.InnerFromRestList(restList, converter);
			return result;
		}
		/// <summary>
		/// Default Constructor
		/// </summary>
		public RLLevel1RecordList(): base() {
		}

		/// <summary>
		/// Constructor with transaction parameter
		/// </summary>
		/// <param name="trans"> IDbTransaction Parameter</param>
		[Obsolete("Use the Default Constructor and set the Transaction afterwards.")]
		public RLLevel1RecordList(IDbTransaction trans): base(trans) {
		}

		/// <summary>
		/// Constructor with transaction parameter and alternate read method
		/// </summary>
		/// <param name="trans"> IDbTransaction Parameter</param>
		/// <param name="alternateReadDBMethod"> Alternate Read Method</param>
		[Obsolete("Use the Default Constructor and set the Transaction afterwards.")]
		public RLLevel1RecordList(IDbTransaction trans, ReadDBMethodDelegate alternateReadDBMethod): this(trans) {
			this.alternateReadDBMethod = alternateReadDBMethod;
		}

		/// <summary>
		/// Constructor declaration for serialization
		/// </summary>
		/// <param name="info"> SerializationInfo</param>
		/// <param name="context"> StreamingContext</param>
		public RLLevel1RecordList(SerializationInfo info, StreamingContext context): base(info, context) {
		}

		public override BitArray[] GetDefaultOptimizedValues() {
			BitArray[] def = new BitArray[1];
			def[0] = null;
			return def;
		}
		/// <summary>
		/// Create as new list
		/// </summary>
		/// <returns>The new record list</returns>
		protected override OSList<RCLevel1Record> NewList() {
			return new RLLevel1RecordList();
		}


	} // RLLevel1RecordList

	/// <summary>
	/// RecordList type <code>RLProductRecordList</code> that represents a record list of
	///  <code>Product</code>
	/// </summary>
	[Serializable()]
	public partial class RLProductRecordList: GenericRecordList<RCProductRecord>, IEnumerable, IEnumerator, ISerializable {
		public static void EnsureInitialized() {}

		protected override RCProductRecord GetElementDefaultValue() {
			return new RCProductRecord("");
		}

		public T[] ToArray<T>(Func<RCProductRecord, T> converter) {
			return ToArray(this, converter);
		}

		public static T[] ToArray<T>(RLProductRecordList recordlist, Func<RCProductRecord, T> converter) {
			return InnerToArray(recordlist, converter);
		}
		public static implicit operator RLProductRecordList(RCProductRecord[] array) {
			RLProductRecordList result = new RLProductRecordList();
			result.InnerFromArray(array);
			return result;
		}

		public static RLProductRecordList ToList<T>(T[] array, Func <T, RCProductRecord> converter) {
			RLProductRecordList result = new RLProductRecordList();
			result.InnerFromArray(array, converter);
			return result;
		}

		public static RLProductRecordList FromRestList<T>(RestList<T> restList, Func <T, RCProductRecord> converter) {
			RLProductRecordList result = new RLProductRecordList();
			result.InnerFromRestList(restList, converter);
			return result;
		}
		/// <summary>
		/// Default Constructor
		/// </summary>
		public RLProductRecordList(): base() {
		}

		/// <summary>
		/// Constructor with transaction parameter
		/// </summary>
		/// <param name="trans"> IDbTransaction Parameter</param>
		[Obsolete("Use the Default Constructor and set the Transaction afterwards.")]
		public RLProductRecordList(IDbTransaction trans): base(trans) {
		}

		/// <summary>
		/// Constructor with transaction parameter and alternate read method
		/// </summary>
		/// <param name="trans"> IDbTransaction Parameter</param>
		/// <param name="alternateReadDBMethod"> Alternate Read Method</param>
		[Obsolete("Use the Default Constructor and set the Transaction afterwards.")]
		public RLProductRecordList(IDbTransaction trans, ReadDBMethodDelegate alternateReadDBMethod): this(trans) {
			this.alternateReadDBMethod = alternateReadDBMethod;
		}

		/// <summary>
		/// Constructor declaration for serialization
		/// </summary>
		/// <param name="info"> SerializationInfo</param>
		/// <param name="context"> StreamingContext</param>
		public RLProductRecordList(SerializationInfo info, StreamingContext context): base(info, context) {
		}

		public override BitArray[] GetDefaultOptimizedValues() {
			BitArray[] def = new BitArray[1];
			def[0] = null;
			return def;
		}
		/// <summary>
		/// Create as new list
		/// </summary>
		/// <returns>The new record list</returns>
		protected override OSList<RCProductRecord> NewList() {
			return new RLProductRecordList();
		}


	} // RLProductRecordList

	/// <summary>
	/// RecordList type <code>RLOrderCustomerRecordList</code> that represents a record list of
	///  <code>OrderCustomer</code>
	/// </summary>
	[Serializable()]
	public partial class RLOrderCustomerRecordList: GenericRecordList<RCOrderCustomerRecord>, IEnumerable, IEnumerator, ISerializable {
		public static void EnsureInitialized() {}

		protected override RCOrderCustomerRecord GetElementDefaultValue() {
			return new RCOrderCustomerRecord("");
		}

		public T[] ToArray<T>(Func<RCOrderCustomerRecord, T> converter) {
			return ToArray(this, converter);
		}

		public static T[] ToArray<T>(RLOrderCustomerRecordList recordlist, Func<RCOrderCustomerRecord, T> converter) {
			return InnerToArray(recordlist, converter);
		}
		public static implicit operator RLOrderCustomerRecordList(RCOrderCustomerRecord[] array) {
			RLOrderCustomerRecordList result = new RLOrderCustomerRecordList();
			result.InnerFromArray(array);
			return result;
		}

		public static RLOrderCustomerRecordList ToList<T>(T[] array, Func <T, RCOrderCustomerRecord> converter) {
			RLOrderCustomerRecordList result = new RLOrderCustomerRecordList();
			result.InnerFromArray(array, converter);
			return result;
		}

		public static RLOrderCustomerRecordList FromRestList<T>(RestList<T> restList, Func <T, RCOrderCustomerRecord> converter) {
			RLOrderCustomerRecordList result = new RLOrderCustomerRecordList();
			result.InnerFromRestList(restList, converter);
			return result;
		}
		/// <summary>
		/// Default Constructor
		/// </summary>
		public RLOrderCustomerRecordList(): base() {
		}

		/// <summary>
		/// Constructor with transaction parameter
		/// </summary>
		/// <param name="trans"> IDbTransaction Parameter</param>
		[Obsolete("Use the Default Constructor and set the Transaction afterwards.")]
		public RLOrderCustomerRecordList(IDbTransaction trans): base(trans) {
		}

		/// <summary>
		/// Constructor with transaction parameter and alternate read method
		/// </summary>
		/// <param name="trans"> IDbTransaction Parameter</param>
		/// <param name="alternateReadDBMethod"> Alternate Read Method</param>
		[Obsolete("Use the Default Constructor and set the Transaction afterwards.")]
		public RLOrderCustomerRecordList(IDbTransaction trans, ReadDBMethodDelegate alternateReadDBMethod): this(trans) {
			this.alternateReadDBMethod = alternateReadDBMethod;
		}

		/// <summary>
		/// Constructor declaration for serialization
		/// </summary>
		/// <param name="info"> SerializationInfo</param>
		/// <param name="context"> StreamingContext</param>
		public RLOrderCustomerRecordList(SerializationInfo info, StreamingContext context): base(info, context) {
		}

		public override BitArray[] GetDefaultOptimizedValues() {
			BitArray[] def = new BitArray[1];
			def[0] = null;
			return def;
		}
		/// <summary>
		/// Create as new list
		/// </summary>
		/// <returns>The new record list</returns>
		protected override OSList<RCOrderCustomerRecord> NewList() {
			return new RLOrderCustomerRecordList();
		}


	} // RLOrderCustomerRecordList

	/// <summary>
	/// Entity <code>ENInvoiceEntityRecord</code> that represents the Service Studio entity
	///  <code>Invoice</code> <p> Description: An entity in the shape Service Studio generates (EN...EntityRecord,
	///  private _ss fields behind properties that track ChangedAttributes).</p>
	/// </summary>
	[Serializable()]
	public partial struct ENInvoiceEntityRecord: ISerializable, ITypedRecord<ENInvoiceEntityRecord>, ISimpleRecord {
		internal static readonly GlobalObjectKey IdId = GlobalObjectKey.Parse("lrHFp2zdWe3cgPrRVvVkyw*Inv0iceIdAttrKey01aBcQ");
		internal static readonly GlobalObjectKey IdRef = GlobalObjectKey.Parse("lrHFp2zdWe3cgPrRVvVkyw*Inv0iceRefAttrKey2aBcQ");
		internal static readonly GlobalObjectKey IdIssuedOn = GlobalObjectKey.Parse("lrHFp2zdWe3cgPrRVvVkyw*Inv0iceIssuedOnKey3aBQ");

		public static void EnsureInitialized() {}
		[System.Xml.Serialization.XmlElement("Id")]
		private long _ssId;
		public long ssId {
			get {
				return _ssId;
			}
			set {
				if ((_ssId != value) || OptimizedAttributes[0]) {
					ChangedAttributes = new BitArray(3, true);
					_ssId = value;
				}
			}
		}

		[System.Xml.Serialization.XmlElement("Ref")]
		private string _ssRef;
		public string ssRef {
			get {
				return _ssRef;
			}
			set {
				if ((_ssRef != value) || OptimizedAttributes[1]) {
					ChangedAttributes[1] = true;
					_ssRef = value;
				}
			}
		}

		[System.Xml.Serialization.XmlElement("IssuedOn")]
		private DateTime _ssIssuedOn;
		public DateTime ssIssuedOn {
			get {
				return _ssIssuedOn;
			}
			set {
				if ((_ssIssuedOn != value) || OptimizedAttributes[2]) {
					ChangedAttributes[2] = true;
					_ssIssuedOn = value;
				}
			}
		}


		public BitArray ChangedAttributes;

		public BitArray OptimizedAttributes;

		public ENInvoiceEntityRecord(params string[] dummy) {
			ChangedAttributes = new BitArray(3, true);
			OptimizedAttributes = new BitArray(3, false);
			_ssId = 0L;
			_ssRef = "";
			_ssIssuedOn = new DateTime(1900, 1, 1, 0, 0, 0);
		}

		public BitArray[] GetDefaultOptimizedValues() {
			BitArray[] all = new BitArray[0];
			return all;
		}

		public BitArray[] AllOptimizedAttributes {
			set {
				if (value == null) {
				} else {
				}
			}
			get {
				BitArray[] all = new BitArray[0];
				return all;
			}
		}

		/// <summary>
		/// Read a record from database
		/// </summary>
		/// <param name="r"> Data base reader</param>
		/// <param name="index"> index</param>
		public void Read(IDataReader r, ref int index) {
			ssId = r.ReadLongInteger(index++, "Invoice.Id", 0L);
			ssRef = r.ReadText(index++, "Invoice.Ref", "");
			ssIssuedOn = r.ReadDate(index++, "Invoice.IssuedOn", new DateTime(1900, 1, 1, 0, 0, 0));
			ChangedAttributes = new BitArray(3, false);
			OptimizedAttributes = new BitArray(3, false);
		}
		/// <summary>
		/// Read from database
		/// </summary>
		/// <param name="r"> Data reader</param>
		public void ReadDB(IDataReader r) {
			int index = 0;
			Read(r, ref index);
		}

		/// <summary>
		/// Read from record
		/// </summary>
		/// <param name="r"> Record</param>
		public void ReadIM(ENInvoiceEntityRecord r) {
			this = r;
		}


		public static bool operator == (ENInvoiceEntityRecord a, ENInvoiceEntityRecord b) {
			if (a.ssId != b.ssId) return false;
			if (a.ssRef != b.ssRef) return false;
			if (a.ssIssuedOn != b.ssIssuedOn) return false;
			return true;
		}

		public static bool operator != (ENInvoiceEntityRecord a, ENInvoiceEntityRecord b) {
			return !(a==b);
		}

		public override bool Equals(object o) {
			if (o.GetType() != typeof(ENInvoiceEntityRecord)) return false;
			return (this == (ENInvoiceEntityRecord) o);
		}

		public override int GetHashCode() {
			try {
				return base.GetHashCode()
				^ ssId.GetHashCode()
				^ ssRef.GetHashCode()
				^ ssIssuedOn.GetHashCode()
				;
			} catch {
				return base.GetHashCode();
			}
		}

		public void GetObjectData(SerializationInfo info, StreamingContext context) {
			Type objInfo = this.GetType();
			FieldInfo[] fields;
			fields = objInfo.GetFields(BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			for (int i = 0; i < fields.Length; i++)
			if (fields[i] .FieldType.IsSerializable)
			info.AddValue(fields[i] .Name, fields[i] .GetValue(this));
		}

		public ENInvoiceEntityRecord(SerializationInfo info, StreamingContext context) {
			ChangedAttributes = new BitArray(3, true);
			OptimizedAttributes = new BitArray(3, false);
			_ssId = 0L;
			_ssRef = "";
			_ssIssuedOn = new DateTime(1900, 1, 1, 0, 0, 0);
			Type objInfo = this.GetType();
			FieldInfo fieldInfo = null;
			fieldInfo = objInfo.GetField("_ssId", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named '_ssId' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				_ssId = (long) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("_ssRef", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named '_ssRef' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				_ssRef = (string) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("_ssIssuedOn", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named '_ssIssuedOn' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				_ssIssuedOn = (DateTime) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
		}

		public void RecursiveReset() {
		}

		public void InternalRecursiveSave() {
		}


		public ENInvoiceEntityRecord Duplicate() {
			ENInvoiceEntityRecord t;
			t._ssId = this._ssId;
			t._ssRef = this._ssRef;
			t._ssIssuedOn = this._ssIssuedOn;
			t.ChangedAttributes = new BitArray(3);
			t.OptimizedAttributes = new BitArray(3);
			for (int i = 0; i < 3; i++) {
				t.ChangedAttributes[i] = ChangedAttributes[i];
				t.OptimizedAttributes[i] = OptimizedAttributes[i];
			}
			return t;
		}

		IRecord IRecord.Duplicate() {
			return Duplicate();
		}

		public void ToXml(Object parent, System.Xml.XmlElement baseElem, String fieldName, int detailLevel) {
			System.Xml.XmlElement recordElem = VarValue.AppendChild(baseElem, "Entity");
			if (fieldName != null) {
				VarValue.AppendAttribute(recordElem, "debug.field", fieldName);
				fieldName = fieldName.ToLowerInvariant();
			}
			if (detailLevel > 0) {
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".Id")) VarValue.AppendAttribute(recordElem, "Id", ssId, detailLevel, TypeKind.LongInteger); else VarValue.AppendOptimizedAttribute(recordElem, "Id");
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".Ref")) VarValue.AppendAttribute(recordElem, "Ref", ssRef, detailLevel, TypeKind.Text); else VarValue.AppendOptimizedAttribute(recordElem, "Ref");
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".IssuedOn")) VarValue.AppendAttribute(recordElem, "IssuedOn", ssIssuedOn, detailLevel, TypeKind.Date); else VarValue.AppendOptimizedAttribute(recordElem, "IssuedOn");
			} else {
				VarValue.AppendDeferredEvaluationElement(recordElem);
			}
		}

		public void EvaluateFields(VarValue variable, Object parent, String baseName, String fields) {
			String head = VarValue.GetHead(fields);
			String tail = VarValue.GetTail(fields);
			variable.Found = false;
			if (head == "id") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Id")) variable.Value = ssId; else variable.Optimized = true;
			} else if (head == "ref") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Ref")) variable.Value = ssRef; else variable.Optimized = true;
			} else if (head == "issuedon") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".IssuedOn")) variable.Value = ssIssuedOn; else variable.Optimized = true;
			}
			if (variable.Found && tail != null) variable.EvaluateFields(this, head, tail);
		}

		public bool ChangedAttributeGet(GlobalObjectKey key) {
			if (key.Equals(IdId)) {
				return ChangedAttributes[0];
			} else if (key.Equals(IdRef)) {
				return ChangedAttributes[1];
			} else if (key.Equals(IdIssuedOn)) {
				return ChangedAttributes[2];
			} else {
				throw new Exception("Invalid key");
			}
		}

		public bool OptimizedAttributeGet(GlobalObjectKey key) {
			if (key.Equals(IdId)) {
				return OptimizedAttributes[0];
			} else if (key.Equals(IdRef)) {
				return OptimizedAttributes[1];
			} else if (key.Equals(IdIssuedOn)) {
				return OptimizedAttributes[2];
			} else {
				throw new Exception("Invalid key");
			}
		}

		public object AttributeGet(GlobalObjectKey key) {
			if (key == IdId) {
				return ssId;
			} else if (key == IdRef) {
				return ssRef;
			} else if (key == IdIssuedOn) {
				return ssIssuedOn;
			} else {
				throw new Exception("Invalid key");
			}
		}
		public void FillFromOther(IRecord other) {
			ChangedAttributes = new BitArray(3);
			OptimizedAttributes = new BitArray(3);
			if (other == null) return;
			ssId = (long) other.AttributeGet(IdId);
			ChangedAttributes[0] = other.ChangedAttributeGet(IdId);
			OptimizedAttributes[0] = other.OptimizedAttributeGet(IdId);
			ssRef = (string) other.AttributeGet(IdRef);
			ChangedAttributes[1] = other.ChangedAttributeGet(IdRef);
			OptimizedAttributes[1] = other.OptimizedAttributeGet(IdRef);
			ssIssuedOn = (DateTime) other.AttributeGet(IdIssuedOn);
			ChangedAttributes[2] = other.ChangedAttributeGet(IdIssuedOn);
			OptimizedAttributes[2] = other.OptimizedAttributeGet(IdIssuedOn);
		}
	} // ENInvoiceEntityRecord
	/// <summary>
	/// Structure <code>STTaggedStructure</code> that represents the Service Studio structure
	///  <code>Tagged</code> <p> Description: A structure with a Text List attribute (a list of a basic type). The
	///  field type is the platform's BasicTypeList&lt;string&gt;; the generated field of a Text List attribute
	///  is still to be confirmed on a server (backlog W-9).</p>
	/// </summary>
	[Serializable()]
	public partial struct STTaggedStructure: ISerializable, ITypedRecord<STTaggedStructure>, ISimpleRecord {
		internal static readonly GlobalObjectKey IdTitle = GlobalObjectKey.Parse("lrHFp2zdWe3cgPrRVvVkyw*Tagg3dTitleAttrKey1aBQ");
		internal static readonly GlobalObjectKey IdTags = GlobalObjectKey.Parse("lrHFp2zdWe3cgPrRVvVkyw*Tagg3dTagsAttrKey02aBQ");

		public static void EnsureInitialized() {}
		[System.Xml.Serialization.XmlElement("Title")]
		public string ssTitle;

		[System.Xml.Serialization.XmlElement("Tags")]
		public BasicTypeList<string> ssTags;


		public BitArray OptimizedAttributes;

		public STTaggedStructure(params string[] dummy) {
			OptimizedAttributes = null;
			ssTitle = "";
			ssTags = new BasicTypeList<string>();
		}

		public BitArray[] GetDefaultOptimizedValues() {
			BitArray[] all = new BitArray[0];
			return all;
		}

		public BitArray[] AllOptimizedAttributes {
			set {
				if (value == null) {
				} else {
				}
			}
			get {
				BitArray[] all = new BitArray[0];
				return all;
			}
		}

		/// <summary>
		/// Read a record from database
		/// </summary>
		/// <param name="r"> Data base reader</param>
		/// <param name="index"> index</param>
		public void Read(IDataReader r, ref int index) {
			ssTitle = r.ReadText(index++, "Tagged.Title", "");
		}
		/// <summary>
		/// Read from database
		/// </summary>
		/// <param name="r"> Data reader</param>
		public void ReadDB(IDataReader r) {
			int index = 0;
			Read(r, ref index);
		}

		/// <summary>
		/// Read from record
		/// </summary>
		/// <param name="r"> Record</param>
		public void ReadIM(STTaggedStructure r) {
			this = r;
		}


		public static bool operator == (STTaggedStructure a, STTaggedStructure b) {
			if (a.ssTitle != b.ssTitle) return false;
			if (a.ssTags != b.ssTags) return false;
			return true;
		}

		public static bool operator != (STTaggedStructure a, STTaggedStructure b) {
			return !(a==b);
		}

		public override bool Equals(object o) {
			if (o.GetType() != typeof(STTaggedStructure)) return false;
			return (this == (STTaggedStructure) o);
		}

		public override int GetHashCode() {
			try {
				return base.GetHashCode()
				^ ssTitle.GetHashCode()
				^ ssTags.GetHashCode()
				;
			} catch {
				return base.GetHashCode();
			}
		}

		public void GetObjectData(SerializationInfo info, StreamingContext context) {
			Type objInfo = this.GetType();
			FieldInfo[] fields;
			fields = objInfo.GetFields(BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			for (int i = 0; i < fields.Length; i++)
			if (fields[i] .FieldType.IsSerializable)
			info.AddValue(fields[i] .Name, fields[i] .GetValue(this));
		}

		public STTaggedStructure(SerializationInfo info, StreamingContext context) {
			OptimizedAttributes = null;
			ssTitle = "";
			ssTags = new BasicTypeList<string>();
			Type objInfo = this.GetType();
			FieldInfo fieldInfo = null;
			fieldInfo = objInfo.GetField("ssTitle", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssTitle' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssTitle = (string) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("ssTags", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssTags' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssTags = (BasicTypeList<string>) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
		}

		public void RecursiveReset() {
			ssTags.RecursiveReset();
		}

		public void InternalRecursiveSave() {
			ssTags.InternalRecursiveSave();
		}


		public STTaggedStructure Duplicate() {
			STTaggedStructure t;
			t.ssTitle = this.ssTitle;
			t.ssTags = (BasicTypeList<string>) this.ssTags.Duplicate();
			t.OptimizedAttributes = null;
			return t;
		}

		IRecord IRecord.Duplicate() {
			return Duplicate();
		}

		public void ToXml(Object parent, System.Xml.XmlElement baseElem, String fieldName, int detailLevel) {
			System.Xml.XmlElement recordElem = VarValue.AppendChild(baseElem, "Structure");
			if (fieldName != null) {
				VarValue.AppendAttribute(recordElem, "debug.field", fieldName);
				fieldName = fieldName.ToLowerInvariant();
			}
			if (detailLevel > 0) {
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".Title")) VarValue.AppendAttribute(recordElem, "Title", ssTitle, detailLevel, TypeKind.Text); else VarValue.AppendOptimizedAttribute(recordElem, "Title");
				ssTags.ToXml(this, recordElem, "Tags", detailLevel - 1);
			} else {
				VarValue.AppendDeferredEvaluationElement(recordElem);
			}
		}

		public void EvaluateFields(VarValue variable, Object parent, String baseName, String fields) {
			String head = VarValue.GetHead(fields);
			String tail = VarValue.GetTail(fields);
			variable.Found = false;
			if (head == "title") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Title")) variable.Value = ssTitle; else variable.Optimized = true;
			} else if (head == "tags") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Tags")) variable.Value = ssTags; else variable.Optimized = true;
				variable.SetFieldName("tags");
			}
			if (variable.Found && tail != null) variable.EvaluateFields(this, head, tail);
		}

		public bool ChangedAttributeGet(GlobalObjectKey key) {
			throw new Exception("Method not Supported");
		}

		public bool OptimizedAttributeGet(GlobalObjectKey key) {
			throw new Exception("Method not Supported");
		}

		public object AttributeGet(GlobalObjectKey key) {
			if (key == IdTitle) {
				return ssTitle;
			} else if (key == IdTags) {
				return ssTags;
			} else {
				throw new Exception("Invalid key");
			}
		}
		public void FillFromOther(IRecord other) {
			if (other == null) return;
			ssTitle = (string) other.AttributeGet(IdTitle);
			ssTags = new BasicTypeList<string>();
			ssTags.FillFromOther((IOSList) other.AttributeGet(IdTags));
		}
		public bool IsDefault() {
			STTaggedStructure defaultStruct = new STTaggedStructure(null);
			if (this.ssTitle != defaultStruct.ssTitle) return false;
			if (this.ssTags != null && this.ssTags.Length != 0) return false;
			return true;
		}
	} // STTaggedStructure
	/// <summary>
	/// Structure <code>RCInvoiceRecord</code>
	/// </summary>
	[Serializable()]
	public partial struct RCInvoiceRecord: ISerializable, ITypedRecord<RCInvoiceRecord> {
		internal static readonly GlobalObjectKey IdInvoice = GlobalObjectKey.Parse("ZeUn+SVFyflTkf74Qg0FUw*Inv0iceRecWrapKey1aBcQ");

		public static void EnsureInitialized() {}
		[System.Xml.Serialization.XmlElement("Invoice")]
		public ENInvoiceEntityRecord ssENInvoice;


		public static implicit operator ENInvoiceEntityRecord(RCInvoiceRecord r) {
			return r.ssENInvoice;
		}

		public static implicit operator RCInvoiceRecord(ENInvoiceEntityRecord r) {
			RCInvoiceRecord res = new RCInvoiceRecord(null);
			res.ssENInvoice = r;
			return res;
		}

		public BitArray OptimizedAttributes;

		public RCInvoiceRecord(params string[] dummy) {
			OptimizedAttributes = null;
			ssENInvoice = new ENInvoiceEntityRecord(null);
		}

		public BitArray[] GetDefaultOptimizedValues() {
			BitArray[] all = new BitArray[1];
			all[0] = null;
			return all;
		}

		public BitArray[] AllOptimizedAttributes {
			set {
				if (value == null) {
				} else {
					ssENInvoice.OptimizedAttributes = value[0];
				}
			}
			get {
				BitArray[] all = new BitArray[1];
				all[0] = null;
				return all;
			}
		}

		/// <summary>
		/// Read a record from database
		/// </summary>
		/// <param name="r"> Data base reader</param>
		/// <param name="index"> index</param>
		public void Read(IDataReader r, ref int index) {
			ssENInvoice.Read(r, ref index);
		}
		/// <summary>
		/// Read from database
		/// </summary>
		/// <param name="r"> Data reader</param>
		public void ReadDB(IDataReader r) {
			int index = 0;
			Read(r, ref index);
		}

		/// <summary>
		/// Read from record
		/// </summary>
		/// <param name="r"> Record</param>
		public void ReadIM(RCInvoiceRecord r) {
			this = r;
		}


		public static bool operator == (RCInvoiceRecord a, RCInvoiceRecord b) {
			if (a.ssENInvoice != b.ssENInvoice) return false;
			return true;
		}

		public static bool operator != (RCInvoiceRecord a, RCInvoiceRecord b) {
			return !(a==b);
		}

		public override bool Equals(object o) {
			if (o.GetType() != typeof(RCInvoiceRecord)) return false;
			return (this == (RCInvoiceRecord) o);
		}

		public override int GetHashCode() {
			try {
				return base.GetHashCode()
				^ ssENInvoice.GetHashCode()
				;
			} catch {
				return base.GetHashCode();
			}
		}

		public void GetObjectData(SerializationInfo info, StreamingContext context) {
			Type objInfo = this.GetType();
			FieldInfo[] fields;
			fields = objInfo.GetFields(BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			for (int i = 0; i < fields.Length; i++)
			if (fields[i] .FieldType.IsSerializable)
			info.AddValue(fields[i] .Name, fields[i] .GetValue(this));
		}

		public RCInvoiceRecord(SerializationInfo info, StreamingContext context) {
			OptimizedAttributes = null;
			ssENInvoice = new ENInvoiceEntityRecord(null);
			Type objInfo = this.GetType();
			FieldInfo fieldInfo = null;
			fieldInfo = objInfo.GetField("ssENInvoice", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssENInvoice' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssENInvoice = (ENInvoiceEntityRecord) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
		}

		public void RecursiveReset() {
			ssENInvoice.RecursiveReset();
		}

		public void InternalRecursiveSave() {
			ssENInvoice.InternalRecursiveSave();
		}


		public RCInvoiceRecord Duplicate() {
			RCInvoiceRecord t;
			t.ssENInvoice = (ENInvoiceEntityRecord) this.ssENInvoice.Duplicate();
			t.OptimizedAttributes = null;
			return t;
		}

		IRecord IRecord.Duplicate() {
			return Duplicate();
		}

		public void ToXml(Object parent, System.Xml.XmlElement baseElem, String fieldName, int detailLevel) {
			System.Xml.XmlElement recordElem = VarValue.AppendChild(baseElem, "Record");
			if (fieldName != null) {
				VarValue.AppendAttribute(recordElem, "debug.field", fieldName);
			}
			if (detailLevel > 0) {
				ssENInvoice.ToXml(this, recordElem, "Invoice", detailLevel - 1);
			} else {
				VarValue.AppendDeferredEvaluationElement(recordElem);
			}
		}

		public void EvaluateFields(VarValue variable, Object parent, String baseName, String fields) {
			String head = VarValue.GetHead(fields);
			String tail = VarValue.GetTail(fields);
			variable.Found = false;
			if (head == "invoice") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Invoice")) variable.Value = ssENInvoice; else variable.Optimized = true;
				variable.SetFieldName("invoice");
			}
			if (variable.Found && tail != null) variable.EvaluateFields(this, head, tail);
		}

		public bool ChangedAttributeGet(GlobalObjectKey key) {
			throw new Exception("Method not Supported");
		}

		public bool OptimizedAttributeGet(GlobalObjectKey key) {
			throw new Exception("Method not Supported");
		}

		public object AttributeGet(GlobalObjectKey key) {
			if (key == IdInvoice) {
				return ssENInvoice;
			} else {
				throw new Exception("Invalid key");
			}
		}
		public void FillFromOther(IRecord other) {
			if (other == null) return;
			ssENInvoice.FillFromOther((IRecord) other.AttributeGet(IdInvoice));
		}
		public bool IsDefault() {
			RCInvoiceRecord defaultStruct = new RCInvoiceRecord(null);
			if (this.ssENInvoice != defaultStruct.ssENInvoice) return false;
			return true;
		}
	} // RCInvoiceRecord

	/// <summary>
	/// RecordList type <code>RLInvoiceRecordList</code> that represents a record list of
	///  <code>Invoice</code>
	/// </summary>
	[Serializable()]
	public partial class RLInvoiceRecordList: GenericRecordList<RCInvoiceRecord>, IEnumerable, IEnumerator, ISerializable {
		public static void EnsureInitialized() {}

		protected override RCInvoiceRecord GetElementDefaultValue() {
			return new RCInvoiceRecord("");
		}

		public T[] ToArray<T>(Func<RCInvoiceRecord, T> converter) {
			return ToArray(this, converter);
		}

		public static T[] ToArray<T>(RLInvoiceRecordList recordlist, Func<RCInvoiceRecord, T> converter) {
			return InnerToArray(recordlist, converter);
		}
		public static implicit operator RLInvoiceRecordList(RCInvoiceRecord[] array) {
			RLInvoiceRecordList result = new RLInvoiceRecordList();
			result.InnerFromArray(array);
			return result;
		}

		public static RLInvoiceRecordList ToList<T>(T[] array, Func <T, RCInvoiceRecord> converter) {
			RLInvoiceRecordList result = new RLInvoiceRecordList();
			result.InnerFromArray(array, converter);
			return result;
		}

		public static RLInvoiceRecordList FromRestList<T>(RestList<T> restList, Func <T, RCInvoiceRecord> converter) {
			RLInvoiceRecordList result = new RLInvoiceRecordList();
			result.InnerFromRestList(restList, converter);
			return result;
		}
		/// <summary>
		/// Default Constructor
		/// </summary>
		public RLInvoiceRecordList(): base() {
		}

		/// <summary>
		/// Constructor with transaction parameter
		/// </summary>
		/// <param name="trans"> IDbTransaction Parameter</param>
		[Obsolete("Use the Default Constructor and set the Transaction afterwards.")]
		public RLInvoiceRecordList(IDbTransaction trans): base(trans) {
		}

		/// <summary>
		/// Constructor with transaction parameter and alternate read method
		/// </summary>
		/// <param name="trans"> IDbTransaction Parameter</param>
		/// <param name="alternateReadDBMethod"> Alternate Read Method</param>
		[Obsolete("Use the Default Constructor and set the Transaction afterwards.")]
		public RLInvoiceRecordList(IDbTransaction trans, ReadDBMethodDelegate alternateReadDBMethod): this(trans) {
			this.alternateReadDBMethod = alternateReadDBMethod;
		}

		/// <summary>
		/// Constructor declaration for serialization
		/// </summary>
		/// <param name="info"> SerializationInfo</param>
		/// <param name="context"> StreamingContext</param>
		public RLInvoiceRecordList(SerializationInfo info, StreamingContext context): base(info, context) {
		}

		public override BitArray[] GetDefaultOptimizedValues() {
			BitArray[] def = new BitArray[1];
			def[0] = null;
			return def;
		}
		/// <summary>
		/// Create as new list
		/// </summary>
		/// <returns>The new record list</returns>
		protected override OSList<RCInvoiceRecord> NewList() {
			return new RLInvoiceRecordList();
		}


	} // RLInvoiceRecordList

	/// <summary>
	/// RecordList type <code>RLInvoiceList</code> that represents a list of the entity
	///  <code>Invoice</code> (an Invoice List variable, as Service Studio generates it)
	/// </summary>
	[Serializable()]
	public partial class RLInvoiceList: GenericRecordList<ENInvoiceEntityRecord>, IEnumerable, IEnumerator, ISerializable {
		public static void EnsureInitialized() {}

		protected override ENInvoiceEntityRecord GetElementDefaultValue() {
			return new ENInvoiceEntityRecord("");
		}

		public T[] ToArray<T>(Func<ENInvoiceEntityRecord, T> converter) {
			return ToArray(this, converter);
		}

		public static T[] ToArray<T>(RLInvoiceList recordlist, Func<ENInvoiceEntityRecord, T> converter) {
			return InnerToArray(recordlist, converter);
		}
		public static implicit operator RLInvoiceList(ENInvoiceEntityRecord[] array) {
			RLInvoiceList result = new RLInvoiceList();
			result.InnerFromArray(array);
			return result;
		}

		public static RLInvoiceList ToList<T>(T[] array, Func <T, ENInvoiceEntityRecord> converter) {
			RLInvoiceList result = new RLInvoiceList();
			result.InnerFromArray(array, converter);
			return result;
		}

		public static RLInvoiceList FromRestList<T>(RestList<T> restList, Func <T, ENInvoiceEntityRecord> converter) {
			RLInvoiceList result = new RLInvoiceList();
			result.InnerFromRestList(restList, converter);
			return result;
		}
		/// <summary>
		/// Default Constructor
		/// </summary>
		public RLInvoiceList(): base() {
		}

		/// <summary>
		/// Constructor with transaction parameter
		/// </summary>
		/// <param name="trans"> IDbTransaction Parameter</param>
		[Obsolete("Use the Default Constructor and set the Transaction afterwards.")]
		public RLInvoiceList(IDbTransaction trans): base(trans) {
		}

		/// <summary>
		/// Constructor with transaction parameter and alternate read method
		/// </summary>
		/// <param name="trans"> IDbTransaction Parameter</param>
		/// <param name="alternateReadDBMethod"> Alternate Read Method</param>
		[Obsolete("Use the Default Constructor and set the Transaction afterwards.")]
		public RLInvoiceList(IDbTransaction trans, ReadDBMethodDelegate alternateReadDBMethod): this(trans) {
			this.alternateReadDBMethod = alternateReadDBMethod;
		}

		/// <summary>
		/// Constructor declaration for serialization
		/// </summary>
		/// <param name="info"> SerializationInfo</param>
		/// <param name="context"> StreamingContext</param>
		public RLInvoiceList(SerializationInfo info, StreamingContext context): base(info, context) {
		}

		public override BitArray[] GetDefaultOptimizedValues() {
			BitArray[] def = new BitArray[1];
			def[0] = null;
			return def;
		}
		/// <summary>
		/// Create as new list
		/// </summary>
		/// <returns>The new record list</returns>
		protected override OSList<ENInvoiceEntityRecord> NewList() {
			return new RLInvoiceList();
		}


	} // RLInvoiceList

	/// <summary>
	/// Structure <code>RCTaggedRecord</code>
	/// </summary>
	[Serializable()]
	public partial struct RCTaggedRecord: ISerializable, ITypedRecord<RCTaggedRecord> {
		internal static readonly GlobalObjectKey IdTagged = GlobalObjectKey.Parse("ZeUn+SVFyflTkf74Qg0FUw*Tagg3dRecWrapKey2xYzQg");

		public static void EnsureInitialized() {}
		[System.Xml.Serialization.XmlElement("Tagged")]
		public STTaggedStructure ssSTTagged;


		public static implicit operator STTaggedStructure(RCTaggedRecord r) {
			return r.ssSTTagged;
		}

		public static implicit operator RCTaggedRecord(STTaggedStructure r) {
			RCTaggedRecord res = new RCTaggedRecord(null);
			res.ssSTTagged = r;
			return res;
		}

		public BitArray OptimizedAttributes;

		public RCTaggedRecord(params string[] dummy) {
			OptimizedAttributes = null;
			ssSTTagged = new STTaggedStructure(null);
		}

		public BitArray[] GetDefaultOptimizedValues() {
			BitArray[] all = new BitArray[1];
			all[0] = null;
			return all;
		}

		public BitArray[] AllOptimizedAttributes {
			set {
				if (value == null) {
				} else {
					ssSTTagged.OptimizedAttributes = value[0];
				}
			}
			get {
				BitArray[] all = new BitArray[1];
				all[0] = null;
				return all;
			}
		}

		/// <summary>
		/// Read a record from database
		/// </summary>
		/// <param name="r"> Data base reader</param>
		/// <param name="index"> index</param>
		public void Read(IDataReader r, ref int index) {
			ssSTTagged.Read(r, ref index);
		}
		/// <summary>
		/// Read from database
		/// </summary>
		/// <param name="r"> Data reader</param>
		public void ReadDB(IDataReader r) {
			int index = 0;
			Read(r, ref index);
		}

		/// <summary>
		/// Read from record
		/// </summary>
		/// <param name="r"> Record</param>
		public void ReadIM(RCTaggedRecord r) {
			this = r;
		}


		public static bool operator == (RCTaggedRecord a, RCTaggedRecord b) {
			if (a.ssSTTagged != b.ssSTTagged) return false;
			return true;
		}

		public static bool operator != (RCTaggedRecord a, RCTaggedRecord b) {
			return !(a==b);
		}

		public override bool Equals(object o) {
			if (o.GetType() != typeof(RCTaggedRecord)) return false;
			return (this == (RCTaggedRecord) o);
		}

		public override int GetHashCode() {
			try {
				return base.GetHashCode()
				^ ssSTTagged.GetHashCode()
				;
			} catch {
				return base.GetHashCode();
			}
		}

		public void GetObjectData(SerializationInfo info, StreamingContext context) {
			Type objInfo = this.GetType();
			FieldInfo[] fields;
			fields = objInfo.GetFields(BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			for (int i = 0; i < fields.Length; i++)
			if (fields[i] .FieldType.IsSerializable)
			info.AddValue(fields[i] .Name, fields[i] .GetValue(this));
		}

		public RCTaggedRecord(SerializationInfo info, StreamingContext context) {
			OptimizedAttributes = null;
			ssSTTagged = new STTaggedStructure(null);
			Type objInfo = this.GetType();
			FieldInfo fieldInfo = null;
			fieldInfo = objInfo.GetField("ssSTTagged", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssSTTagged' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssSTTagged = (STTaggedStructure) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
		}

		public void RecursiveReset() {
			ssSTTagged.RecursiveReset();
		}

		public void InternalRecursiveSave() {
			ssSTTagged.InternalRecursiveSave();
		}


		public RCTaggedRecord Duplicate() {
			RCTaggedRecord t;
			t.ssSTTagged = (STTaggedStructure) this.ssSTTagged.Duplicate();
			t.OptimizedAttributes = null;
			return t;
		}

		IRecord IRecord.Duplicate() {
			return Duplicate();
		}

		public void ToXml(Object parent, System.Xml.XmlElement baseElem, String fieldName, int detailLevel) {
			System.Xml.XmlElement recordElem = VarValue.AppendChild(baseElem, "Record");
			if (fieldName != null) {
				VarValue.AppendAttribute(recordElem, "debug.field", fieldName);
			}
			if (detailLevel > 0) {
				ssSTTagged.ToXml(this, recordElem, "Tagged", detailLevel - 1);
			} else {
				VarValue.AppendDeferredEvaluationElement(recordElem);
			}
		}

		public void EvaluateFields(VarValue variable, Object parent, String baseName, String fields) {
			String head = VarValue.GetHead(fields);
			String tail = VarValue.GetTail(fields);
			variable.Found = false;
			if (head == "tagged") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Tagged")) variable.Value = ssSTTagged; else variable.Optimized = true;
				variable.SetFieldName("tagged");
			}
			if (variable.Found && tail != null) variable.EvaluateFields(this, head, tail);
		}

		public bool ChangedAttributeGet(GlobalObjectKey key) {
			throw new Exception("Method not Supported");
		}

		public bool OptimizedAttributeGet(GlobalObjectKey key) {
			throw new Exception("Method not Supported");
		}

		public object AttributeGet(GlobalObjectKey key) {
			if (key == IdTagged) {
				return ssSTTagged;
			} else {
				throw new Exception("Invalid key");
			}
		}
		public void FillFromOther(IRecord other) {
			if (other == null) return;
			ssSTTagged.FillFromOther((IRecord) other.AttributeGet(IdTagged));
		}
		public bool IsDefault() {
			RCTaggedRecord defaultStruct = new RCTaggedRecord(null);
			if (this.ssSTTagged != defaultStruct.ssSTTagged) return false;
			return true;
		}
	} // RCTaggedRecord

	/// <summary>
	/// RecordList type <code>RLTaggedRecordList</code> that represents a record list of
	///  <code>Tagged</code>
	/// </summary>
	[Serializable()]
	public partial class RLTaggedRecordList: GenericRecordList<RCTaggedRecord>, IEnumerable, IEnumerator, ISerializable {
		public static void EnsureInitialized() {}

		protected override RCTaggedRecord GetElementDefaultValue() {
			return new RCTaggedRecord("");
		}

		public T[] ToArray<T>(Func<RCTaggedRecord, T> converter) {
			return ToArray(this, converter);
		}

		public static T[] ToArray<T>(RLTaggedRecordList recordlist, Func<RCTaggedRecord, T> converter) {
			return InnerToArray(recordlist, converter);
		}
		public static implicit operator RLTaggedRecordList(RCTaggedRecord[] array) {
			RLTaggedRecordList result = new RLTaggedRecordList();
			result.InnerFromArray(array);
			return result;
		}

		public static RLTaggedRecordList ToList<T>(T[] array, Func <T, RCTaggedRecord> converter) {
			RLTaggedRecordList result = new RLTaggedRecordList();
			result.InnerFromArray(array, converter);
			return result;
		}

		public static RLTaggedRecordList FromRestList<T>(RestList<T> restList, Func <T, RCTaggedRecord> converter) {
			RLTaggedRecordList result = new RLTaggedRecordList();
			result.InnerFromRestList(restList, converter);
			return result;
		}
		/// <summary>
		/// Default Constructor
		/// </summary>
		public RLTaggedRecordList(): base() {
		}

		/// <summary>
		/// Constructor with transaction parameter
		/// </summary>
		/// <param name="trans"> IDbTransaction Parameter</param>
		[Obsolete("Use the Default Constructor and set the Transaction afterwards.")]
		public RLTaggedRecordList(IDbTransaction trans): base(trans) {
		}

		/// <summary>
		/// Constructor with transaction parameter and alternate read method
		/// </summary>
		/// <param name="trans"> IDbTransaction Parameter</param>
		/// <param name="alternateReadDBMethod"> Alternate Read Method</param>
		[Obsolete("Use the Default Constructor and set the Transaction afterwards.")]
		public RLTaggedRecordList(IDbTransaction trans, ReadDBMethodDelegate alternateReadDBMethod): this(trans) {
			this.alternateReadDBMethod = alternateReadDBMethod;
		}

		/// <summary>
		/// Constructor declaration for serialization
		/// </summary>
		/// <param name="info"> SerializationInfo</param>
		/// <param name="context"> StreamingContext</param>
		public RLTaggedRecordList(SerializationInfo info, StreamingContext context): base(info, context) {
		}

		public override BitArray[] GetDefaultOptimizedValues() {
			BitArray[] def = new BitArray[1];
			def[0] = null;
			return def;
		}
		/// <summary>
		/// Create as new list
		/// </summary>
		/// <returns>The new record list</returns>
		protected override OSList<RCTaggedRecord> NewList() {
			return new RLTaggedRecordList();
		}


	} // RLTaggedRecordList

	/// <summary>
	/// Structure <code>STPartStructure</code> that represents the Service Studio structure
	///  <code>Part</code> <p> Description: A list item whose only XML attribute, Id, is also an XML attribute of its parent Assembly.</p>
	/// </summary>
	[Serializable()]
	public partial struct STPartStructure: ISerializable, ITypedRecord<STPartStructure>, ISimpleRecord {
		internal static readonly GlobalObjectKey IdAttr_Id = GlobalObjectKey.Parse("VCaIinWqqPnz_KA+hvtnNg*2rDIRSrwvU_CFf44sxSLrQ");
		internal static readonly GlobalObjectKey IdLabel = GlobalObjectKey.Parse("VCaIinWqqPnz_KA+hvtnNg*8oR8xj_RVQ+otQmkGcqNWQ");

		public static void EnsureInitialized() {}
		[System.Xml.Serialization.XmlElement("Attr_Id")]
		public long ssAttr_Id;

		[System.Xml.Serialization.XmlElement("Label")]
		public string ssLabel;


		public BitArray OptimizedAttributes;

		public STPartStructure(params string[] dummy) {
			OptimizedAttributes = null;
			ssAttr_Id = 0L;
			ssLabel = "";
		}

		public BitArray[] GetDefaultOptimizedValues() {
			BitArray[] all = new BitArray[0];
			return all;
		}

		public BitArray[] AllOptimizedAttributes {
			set {
				if (value == null) {
				} else {
				}
			}
			get {
				BitArray[] all = new BitArray[0];
				return all;
			}
		}

		/// <summary>
		/// Read a record from database
		/// </summary>
		/// <param name="r"> Data base reader</param>
		/// <param name="index"> index</param>
		public void Read(IDataReader r, ref int index) {
			ssAttr_Id = r.ReadLongInteger(index++, "Part.Attr_Id", 0L);
			ssLabel = r.ReadText(index++, "Part.Label", "");
		}
		/// <summary>
		/// Read from database
		/// </summary>
		/// <param name="r"> Data reader</param>
		public void ReadDB(IDataReader r) {
			int index = 0;
			Read(r, ref index);
		}

		/// <summary>
		/// Read from record
		/// </summary>
		/// <param name="r"> Record</param>
		public void ReadIM(STPartStructure r) {
			this = r;
		}


		public static bool operator == (STPartStructure a, STPartStructure b) {
			if (a.ssAttr_Id != b.ssAttr_Id) return false;
			if (a.ssLabel != b.ssLabel) return false;
			return true;
		}

		public static bool operator != (STPartStructure a, STPartStructure b) {
			return !(a==b);
		}

		public override bool Equals(object o) {
			if (o.GetType() != typeof(STPartStructure)) return false;
			return (this == (STPartStructure) o);
		}

		public override int GetHashCode() {
			try {
				return base.GetHashCode()
				^ ssAttr_Id.GetHashCode()
				^ ssLabel.GetHashCode()
				;
			} catch {
				return base.GetHashCode();
			}
		}

		public void GetObjectData(SerializationInfo info, StreamingContext context) {
			Type objInfo = this.GetType();
			FieldInfo[] fields;
			fields = objInfo.GetFields(BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			for (int i = 0; i < fields.Length; i++)
			if (fields[i] .FieldType.IsSerializable)
			info.AddValue(fields[i] .Name, fields[i] .GetValue(this));
		}

		public STPartStructure(SerializationInfo info, StreamingContext context) {
			OptimizedAttributes = null;
			ssAttr_Id = 0L;
			ssLabel = "";
			Type objInfo = this.GetType();
			FieldInfo fieldInfo = null;
			fieldInfo = objInfo.GetField("ssAttr_Id", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssAttr_Id' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssAttr_Id = (long) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("ssLabel", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssLabel' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssLabel = (string) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
		}

		public void RecursiveReset() {
		}

		public void InternalRecursiveSave() {
		}


		public STPartStructure Duplicate() {
			STPartStructure t;
			t.ssAttr_Id = this.ssAttr_Id;
			t.ssLabel = this.ssLabel;
			t.OptimizedAttributes = null;
			return t;
		}

		IRecord IRecord.Duplicate() {
			return Duplicate();
		}

		public void ToXml(Object parent, System.Xml.XmlElement baseElem, String fieldName, int detailLevel) {
			System.Xml.XmlElement recordElem = VarValue.AppendChild(baseElem, "Structure");
			if (fieldName != null) {
				VarValue.AppendAttribute(recordElem, "debug.field", fieldName);
				fieldName = fieldName.ToLowerInvariant();
			}
			if (detailLevel > 0) {
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".Attr_Id")) VarValue.AppendAttribute(recordElem, "Attr_Id", ssAttr_Id, detailLevel, TypeKind.LongInteger); else VarValue.AppendOptimizedAttribute(recordElem, "Attr_Id");
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".Label")) VarValue.AppendAttribute(recordElem, "Label", ssLabel, detailLevel, TypeKind.Text); else VarValue.AppendOptimizedAttribute(recordElem, "Label");
			} else {
				VarValue.AppendDeferredEvaluationElement(recordElem);
			}
		}

		public void EvaluateFields(VarValue variable, Object parent, String baseName, String fields) {
			String head = VarValue.GetHead(fields);
			String tail = VarValue.GetTail(fields);
			variable.Found = false;
			if (head == "attr_id") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Attr_Id")) variable.Value = ssAttr_Id; else variable.Optimized = true;
			} else if (head == "label") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Label")) variable.Value = ssLabel; else variable.Optimized = true;
			}
			if (variable.Found && tail != null) variable.EvaluateFields(this, head, tail);
		}

		public bool ChangedAttributeGet(GlobalObjectKey key) {
			throw new Exception("Method not Supported");
		}

		public bool OptimizedAttributeGet(GlobalObjectKey key) {
			throw new Exception("Method not Supported");
		}

		public object AttributeGet(GlobalObjectKey key) {
			if (key == IdAttr_Id) {
				return ssAttr_Id;
			} else if (key == IdLabel) {
				return ssLabel;
			} else {
				throw new Exception("Invalid key");
			}
		}
		public void FillFromOther(IRecord other) {
			if (other == null) return;
			ssAttr_Id = (long) other.AttributeGet(IdAttr_Id);
			ssLabel = (string) other.AttributeGet(IdLabel);
		}
		public bool IsDefault() {
			STPartStructure defaultStruct = new STPartStructure(null);
			if (this.ssAttr_Id != defaultStruct.ssAttr_Id) return false;
			if (this.ssLabel != defaultStruct.ssLabel) return false;
			return true;
		}
	} // STPartStructure

	/// <summary>
	/// Structure <code>STAssemblyStructure</code> that represents the Service Studio structure
	///  <code>Assembly</code> <p> Description: A nested record and a nested list of the same structure, and an XML attribute declared after them.</p>
	/// </summary>
	[Serializable()]
	public partial struct STAssemblyStructure: ISerializable, ITypedRecord<STAssemblyStructure>, ISimpleRecord {
		internal static readonly GlobalObjectKey IdAttr_Id = GlobalObjectKey.Parse("VCaIinWqqPnz_KA+hvtnNg*goLxmK4mCndidJkh39IpoA");
		internal static readonly GlobalObjectKey IdLabel = GlobalObjectKey.Parse("VCaIinWqqPnz_KA+hvtnNg*+etIOBQn48os2i8RbTvWIA");
		internal static readonly GlobalObjectKey IdMainPart = GlobalObjectKey.Parse("VCaIinWqqPnz_KA+hvtnNg*JCpSZIanzj1psedkwzXDHw");
		internal static readonly GlobalObjectKey IdParts = GlobalObjectKey.Parse("VCaIinWqqPnz_KA+hvtnNg*6HqdpGkwNP3lCPJO6zDJgg");
		internal static readonly GlobalObjectKey IdAttr_Rev = GlobalObjectKey.Parse("VCaIinWqqPnz_KA+hvtnNg*tuwZ2TFDuDYb_LFvOW0ifQ");

		public static void EnsureInitialized() {}
		[System.Xml.Serialization.XmlElement("Attr_Id")]
		public long ssAttr_Id;

		[System.Xml.Serialization.XmlElement("Label")]
		public string ssLabel;

		[System.Xml.Serialization.XmlElement("MainPart")]
		public RCPartRecord ssMainPart;

		[System.Xml.Serialization.XmlElement("Parts")]
		public RLPartRecordList ssParts;

		[System.Xml.Serialization.XmlElement("Attr_Rev")]
		public string ssAttr_Rev;


		public BitArray OptimizedAttributes;

		public STAssemblyStructure(params string[] dummy) {
			OptimizedAttributes = null;
			ssAttr_Id = 0L;
			ssLabel = "";
			ssMainPart = new RCPartRecord(null);
			ssParts = new RLPartRecordList();
			ssAttr_Rev = "";
		}

		public BitArray[] GetDefaultOptimizedValues() {
			BitArray[] all = new BitArray[1];
			all[0] = null;
			return all;
		}

		public BitArray[] AllOptimizedAttributes {
			set {
				if (value == null) {
				} else {
					ssMainPart.OptimizedAttributes = value[0];
				}
			}
			get {
				BitArray[] all = new BitArray[1];
				all[0] = null;
				return all;
			}
		}

		/// <summary>
		/// Read a record from database
		/// </summary>
		/// <param name="r"> Data base reader</param>
		/// <param name="index"> index</param>
		public void Read(IDataReader r, ref int index) {
			ssAttr_Id = r.ReadLongInteger(index++, "Assembly.Attr_Id", 0L);
			ssLabel = r.ReadText(index++, "Assembly.Label", "");
			ssAttr_Rev = r.ReadText(index++, "Assembly.Attr_Rev", "");
		}
		/// <summary>
		/// Read from database
		/// </summary>
		/// <param name="r"> Data reader</param>
		public void ReadDB(IDataReader r) {
			int index = 0;
			Read(r, ref index);
		}

		/// <summary>
		/// Read from record
		/// </summary>
		/// <param name="r"> Record</param>
		public void ReadIM(STAssemblyStructure r) {
			this = r;
		}


		public static bool operator == (STAssemblyStructure a, STAssemblyStructure b) {
			if (a.ssAttr_Id != b.ssAttr_Id) return false;
			if (a.ssLabel != b.ssLabel) return false;
			if (a.ssMainPart != b.ssMainPart) return false;
			if (a.ssParts != b.ssParts) return false;
			if (a.ssAttr_Rev != b.ssAttr_Rev) return false;
			return true;
		}

		public static bool operator != (STAssemblyStructure a, STAssemblyStructure b) {
			return !(a==b);
		}

		public override bool Equals(object o) {
			if (o.GetType() != typeof(STAssemblyStructure)) return false;
			return (this == (STAssemblyStructure) o);
		}

		public override int GetHashCode() {
			try {
				return base.GetHashCode()
				^ ssAttr_Id.GetHashCode()
				^ ssLabel.GetHashCode()
				^ ssMainPart.GetHashCode()
				^ ssParts.GetHashCode()
				^ ssAttr_Rev.GetHashCode()
				;
			} catch {
				return base.GetHashCode();
			}
		}

		public void GetObjectData(SerializationInfo info, StreamingContext context) {
			Type objInfo = this.GetType();
			FieldInfo[] fields;
			fields = objInfo.GetFields(BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			for (int i = 0; i < fields.Length; i++)
			if (fields[i] .FieldType.IsSerializable)
			info.AddValue(fields[i] .Name, fields[i] .GetValue(this));
		}

		public STAssemblyStructure(SerializationInfo info, StreamingContext context) {
			OptimizedAttributes = null;
			ssAttr_Id = 0L;
			ssLabel = "";
			ssMainPart = new RCPartRecord(null);
			ssParts = new RLPartRecordList();
			ssAttr_Rev = "";
			Type objInfo = this.GetType();
			FieldInfo fieldInfo = null;
			fieldInfo = objInfo.GetField("ssAttr_Id", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssAttr_Id' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssAttr_Id = (long) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("ssLabel", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssLabel' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssLabel = (string) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("ssMainPart", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssMainPart' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssMainPart = (RCPartRecord) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("ssParts", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssParts' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssParts = (RLPartRecordList) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("ssAttr_Rev", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssAttr_Rev' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssAttr_Rev = (string) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
		}

		public void RecursiveReset() {
			ssMainPart.RecursiveReset();
			ssParts.RecursiveReset();
		}

		public void InternalRecursiveSave() {
			ssMainPart.InternalRecursiveSave();
			ssParts.InternalRecursiveSave();
		}


		public STAssemblyStructure Duplicate() {
			STAssemblyStructure t;
			t.ssAttr_Id = this.ssAttr_Id;
			t.ssLabel = this.ssLabel;
			t.ssMainPart = (RCPartRecord) this.ssMainPart.Duplicate();
			t.ssParts = (RLPartRecordList) this.ssParts.Duplicate();
			t.ssAttr_Rev = this.ssAttr_Rev;
			t.OptimizedAttributes = null;
			return t;
		}

		IRecord IRecord.Duplicate() {
			return Duplicate();
		}

		public void ToXml(Object parent, System.Xml.XmlElement baseElem, String fieldName, int detailLevel) {
			System.Xml.XmlElement recordElem = VarValue.AppendChild(baseElem, "Structure");
			if (fieldName != null) {
				VarValue.AppendAttribute(recordElem, "debug.field", fieldName);
				fieldName = fieldName.ToLowerInvariant();
			}
			if (detailLevel > 0) {
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".Attr_Id")) VarValue.AppendAttribute(recordElem, "Attr_Id", ssAttr_Id, detailLevel, TypeKind.LongInteger); else VarValue.AppendOptimizedAttribute(recordElem, "Attr_Id");
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".Label")) VarValue.AppendAttribute(recordElem, "Label", ssLabel, detailLevel, TypeKind.Text); else VarValue.AppendOptimizedAttribute(recordElem, "Label");
				ssMainPart.ToXml(this, recordElem, "MainPart", detailLevel - 1);
				ssParts.ToXml(this, recordElem, "Parts", detailLevel - 1);
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".Attr_Rev")) VarValue.AppendAttribute(recordElem, "Attr_Rev", ssAttr_Rev, detailLevel, TypeKind.Text); else VarValue.AppendOptimizedAttribute(recordElem, "Attr_Rev");
			} else {
				VarValue.AppendDeferredEvaluationElement(recordElem);
			}
		}

		public void EvaluateFields(VarValue variable, Object parent, String baseName, String fields) {
			String head = VarValue.GetHead(fields);
			String tail = VarValue.GetTail(fields);
			variable.Found = false;
			if (head == "attr_id") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Attr_Id")) variable.Value = ssAttr_Id; else variable.Optimized = true;
			} else if (head == "label") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Label")) variable.Value = ssLabel; else variable.Optimized = true;
			} else if (head == "mainpart") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".MainPart")) variable.Value = ssMainPart; else variable.Optimized = true;
				variable.SetFieldName("mainpart");
			} else if (head == "parts") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Parts")) variable.Value = ssParts; else variable.Optimized = true;
				variable.SetFieldName("parts");
			} else if (head == "attr_rev") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Attr_Rev")) variable.Value = ssAttr_Rev; else variable.Optimized = true;
			}
			if (variable.Found && tail != null) variable.EvaluateFields(this, head, tail);
		}

		public bool ChangedAttributeGet(GlobalObjectKey key) {
			throw new Exception("Method not Supported");
		}

		public bool OptimizedAttributeGet(GlobalObjectKey key) {
			throw new Exception("Method not Supported");
		}

		public object AttributeGet(GlobalObjectKey key) {
			if (key == IdAttr_Id) {
				return ssAttr_Id;
			} else if (key == IdLabel) {
				return ssLabel;
			} else if (key == IdMainPart) {
				return ssMainPart;
			} else if (key == IdParts) {
				return ssParts;
			} else if (key == IdAttr_Rev) {
				return ssAttr_Rev;
			} else {
				throw new Exception("Invalid key");
			}
		}
		public void FillFromOther(IRecord other) {
			if (other == null) return;
			ssAttr_Id = (long) other.AttributeGet(IdAttr_Id);
			ssLabel = (string) other.AttributeGet(IdLabel);
			ssMainPart.FillFromOther((IRecord) other.AttributeGet(IdMainPart));
			ssParts = new RLPartRecordList();
			ssParts.FillFromOther((IOSList) other.AttributeGet(IdParts));
			ssAttr_Rev = (string) other.AttributeGet(IdAttr_Rev);
		}
		public bool IsDefault() {
			STAssemblyStructure defaultStruct = new STAssemblyStructure(null);
			if (this.ssAttr_Id != defaultStruct.ssAttr_Id) return false;
			if (this.ssLabel != defaultStruct.ssLabel) return false;
			if (this.ssMainPart != defaultStruct.ssMainPart) return false;
			if (this.ssParts != null && this.ssParts.Length != 0) return false;
			if (this.ssAttr_Rev != defaultStruct.ssAttr_Rev) return false;
			return true;
		}
	} // STAssemblyStructure

	/// <summary>
	/// Structure <code>STAddressStructure</code> that represents the Service Studio structure
	///  <code>Address</code> <p> Description: A structure with an attribute named like the structure (Address).</p>
	/// </summary>
	[Serializable()]
	public partial struct STAddressStructure: ISerializable, ITypedRecord<STAddressStructure>, ISimpleRecord {
		internal static readonly GlobalObjectKey IdAttr_Type = GlobalObjectKey.Parse("VCaIinWqqPnz_KA+hvtnNg*jsl4M1_ySqivxpV2eJo7sg");
		internal static readonly GlobalObjectKey IdAddress = GlobalObjectKey.Parse("VCaIinWqqPnz_KA+hvtnNg*kC_9PKJ0Tni557bPBdHvQw");
		internal static readonly GlobalObjectKey IdCity = GlobalObjectKey.Parse("VCaIinWqqPnz_KA+hvtnNg*X6fLoqc6JSvh0UdXXk55yA");

		public static void EnsureInitialized() {}
		[System.Xml.Serialization.XmlElement("Attr_Type")]
		public string ssAttr_Type;

		[System.Xml.Serialization.XmlElement("Address")]
		public string ssAddress;

		[System.Xml.Serialization.XmlElement("City")]
		public string ssCity;


		public BitArray OptimizedAttributes;

		public STAddressStructure(params string[] dummy) {
			OptimizedAttributes = null;
			ssAttr_Type = "";
			ssAddress = "";
			ssCity = "";
		}

		public BitArray[] GetDefaultOptimizedValues() {
			BitArray[] all = new BitArray[0];
			return all;
		}

		public BitArray[] AllOptimizedAttributes {
			set {
				if (value == null) {
				} else {
				}
			}
			get {
				BitArray[] all = new BitArray[0];
				return all;
			}
		}

		/// <summary>
		/// Read a record from database
		/// </summary>
		/// <param name="r"> Data base reader</param>
		/// <param name="index"> index</param>
		public void Read(IDataReader r, ref int index) {
			ssAttr_Type = r.ReadText(index++, "Address.Attr_Type", "");
			ssAddress = r.ReadText(index++, "Address.Address", "");
			ssCity = r.ReadText(index++, "Address.City", "");
		}
		/// <summary>
		/// Read from database
		/// </summary>
		/// <param name="r"> Data reader</param>
		public void ReadDB(IDataReader r) {
			int index = 0;
			Read(r, ref index);
		}

		/// <summary>
		/// Read from record
		/// </summary>
		/// <param name="r"> Record</param>
		public void ReadIM(STAddressStructure r) {
			this = r;
		}


		public static bool operator == (STAddressStructure a, STAddressStructure b) {
			if (a.ssAttr_Type != b.ssAttr_Type) return false;
			if (a.ssAddress != b.ssAddress) return false;
			if (a.ssCity != b.ssCity) return false;
			return true;
		}

		public static bool operator != (STAddressStructure a, STAddressStructure b) {
			return !(a==b);
		}

		public override bool Equals(object o) {
			if (o.GetType() != typeof(STAddressStructure)) return false;
			return (this == (STAddressStructure) o);
		}

		public override int GetHashCode() {
			try {
				return base.GetHashCode()
				^ ssAttr_Type.GetHashCode()
				^ ssAddress.GetHashCode()
				^ ssCity.GetHashCode()
				;
			} catch {
				return base.GetHashCode();
			}
		}

		public void GetObjectData(SerializationInfo info, StreamingContext context) {
			Type objInfo = this.GetType();
			FieldInfo[] fields;
			fields = objInfo.GetFields(BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			for (int i = 0; i < fields.Length; i++)
			if (fields[i] .FieldType.IsSerializable)
			info.AddValue(fields[i] .Name, fields[i] .GetValue(this));
		}

		public STAddressStructure(SerializationInfo info, StreamingContext context) {
			OptimizedAttributes = null;
			ssAttr_Type = "";
			ssAddress = "";
			ssCity = "";
			Type objInfo = this.GetType();
			FieldInfo fieldInfo = null;
			fieldInfo = objInfo.GetField("ssAttr_Type", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssAttr_Type' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssAttr_Type = (string) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("ssAddress", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssAddress' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssAddress = (string) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("ssCity", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssCity' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssCity = (string) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
		}

		public void RecursiveReset() {
		}

		public void InternalRecursiveSave() {
		}


		public STAddressStructure Duplicate() {
			STAddressStructure t;
			t.ssAttr_Type = this.ssAttr_Type;
			t.ssAddress = this.ssAddress;
			t.ssCity = this.ssCity;
			t.OptimizedAttributes = null;
			return t;
		}

		IRecord IRecord.Duplicate() {
			return Duplicate();
		}

		public void ToXml(Object parent, System.Xml.XmlElement baseElem, String fieldName, int detailLevel) {
			System.Xml.XmlElement recordElem = VarValue.AppendChild(baseElem, "Structure");
			if (fieldName != null) {
				VarValue.AppendAttribute(recordElem, "debug.field", fieldName);
				fieldName = fieldName.ToLowerInvariant();
			}
			if (detailLevel > 0) {
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".Attr_Type")) VarValue.AppendAttribute(recordElem, "Attr_Type", ssAttr_Type, detailLevel, TypeKind.Text); else VarValue.AppendOptimizedAttribute(recordElem, "Attr_Type");
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".Address")) VarValue.AppendAttribute(recordElem, "Address", ssAddress, detailLevel, TypeKind.Text); else VarValue.AppendOptimizedAttribute(recordElem, "Address");
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".City")) VarValue.AppendAttribute(recordElem, "City", ssCity, detailLevel, TypeKind.Text); else VarValue.AppendOptimizedAttribute(recordElem, "City");
			} else {
				VarValue.AppendDeferredEvaluationElement(recordElem);
			}
		}

		public void EvaluateFields(VarValue variable, Object parent, String baseName, String fields) {
			String head = VarValue.GetHead(fields);
			String tail = VarValue.GetTail(fields);
			variable.Found = false;
			if (head == "attr_type") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Attr_Type")) variable.Value = ssAttr_Type; else variable.Optimized = true;
			} else if (head == "address") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Address")) variable.Value = ssAddress; else variable.Optimized = true;
			} else if (head == "city") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".City")) variable.Value = ssCity; else variable.Optimized = true;
			}
			if (variable.Found && tail != null) variable.EvaluateFields(this, head, tail);
		}

		public bool ChangedAttributeGet(GlobalObjectKey key) {
			throw new Exception("Method not Supported");
		}

		public bool OptimizedAttributeGet(GlobalObjectKey key) {
			throw new Exception("Method not Supported");
		}

		public object AttributeGet(GlobalObjectKey key) {
			if (key == IdAttr_Type) {
				return ssAttr_Type;
			} else if (key == IdAddress) {
				return ssAddress;
			} else if (key == IdCity) {
				return ssCity;
			} else {
				throw new Exception("Invalid key");
			}
		}
		public void FillFromOther(IRecord other) {
			if (other == null) return;
			ssAttr_Type = (string) other.AttributeGet(IdAttr_Type);
			ssAddress = (string) other.AttributeGet(IdAddress);
			ssCity = (string) other.AttributeGet(IdCity);
		}
		public bool IsDefault() {
			STAddressStructure defaultStruct = new STAddressStructure(null);
			if (this.ssAttr_Type != defaultStruct.ssAttr_Type) return false;
			if (this.ssAddress != defaultStruct.ssAddress) return false;
			if (this.ssCity != defaultStruct.ssCity) return false;
			return true;
		}
	} // STAddressStructure

	/// <summary>
	/// Structure <code>STPersonStructure</code> that represents the Service Studio structure
	///  <code>Person</code> <p> Description: A record holding an Address in its Home attribute.</p>
	/// </summary>
	[Serializable()]
	public partial struct STPersonStructure: ISerializable, ITypedRecord<STPersonStructure>, ISimpleRecord {
		internal static readonly GlobalObjectKey IdName = GlobalObjectKey.Parse("VCaIinWqqPnz_KA+hvtnNg*1Pl31r240Y1r68a08V4Daw");
		internal static readonly GlobalObjectKey IdHome = GlobalObjectKey.Parse("VCaIinWqqPnz_KA+hvtnNg*n9xkZNxj5YSHYXJNMueMkw");

		public static void EnsureInitialized() {}
		[System.Xml.Serialization.XmlElement("Name")]
		public string ssName;

		[System.Xml.Serialization.XmlElement("Home")]
		public RCAddressRecord ssHome;


		public BitArray OptimizedAttributes;

		public STPersonStructure(params string[] dummy) {
			OptimizedAttributes = null;
			ssName = "";
			ssHome = new RCAddressRecord(null);
		}

		public BitArray[] GetDefaultOptimizedValues() {
			BitArray[] all = new BitArray[1];
			all[0] = null;
			return all;
		}

		public BitArray[] AllOptimizedAttributes {
			set {
				if (value == null) {
				} else {
					ssHome.OptimizedAttributes = value[0];
				}
			}
			get {
				BitArray[] all = new BitArray[1];
				all[0] = null;
				return all;
			}
		}

		/// <summary>
		/// Read a record from database
		/// </summary>
		/// <param name="r"> Data base reader</param>
		/// <param name="index"> index</param>
		public void Read(IDataReader r, ref int index) {
			ssName = r.ReadText(index++, "Person.Name", "");
		}
		/// <summary>
		/// Read from database
		/// </summary>
		/// <param name="r"> Data reader</param>
		public void ReadDB(IDataReader r) {
			int index = 0;
			Read(r, ref index);
		}

		/// <summary>
		/// Read from record
		/// </summary>
		/// <param name="r"> Record</param>
		public void ReadIM(STPersonStructure r) {
			this = r;
		}


		public static bool operator == (STPersonStructure a, STPersonStructure b) {
			if (a.ssName != b.ssName) return false;
			if (a.ssHome != b.ssHome) return false;
			return true;
		}

		public static bool operator != (STPersonStructure a, STPersonStructure b) {
			return !(a==b);
		}

		public override bool Equals(object o) {
			if (o.GetType() != typeof(STPersonStructure)) return false;
			return (this == (STPersonStructure) o);
		}

		public override int GetHashCode() {
			try {
				return base.GetHashCode()
				^ ssName.GetHashCode()
				^ ssHome.GetHashCode()
				;
			} catch {
				return base.GetHashCode();
			}
		}

		public void GetObjectData(SerializationInfo info, StreamingContext context) {
			Type objInfo = this.GetType();
			FieldInfo[] fields;
			fields = objInfo.GetFields(BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			for (int i = 0; i < fields.Length; i++)
			if (fields[i] .FieldType.IsSerializable)
			info.AddValue(fields[i] .Name, fields[i] .GetValue(this));
		}

		public STPersonStructure(SerializationInfo info, StreamingContext context) {
			OptimizedAttributes = null;
			ssName = "";
			ssHome = new RCAddressRecord(null);
			Type objInfo = this.GetType();
			FieldInfo fieldInfo = null;
			fieldInfo = objInfo.GetField("ssName", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssName' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssName = (string) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("ssHome", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssHome' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssHome = (RCAddressRecord) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
		}

		public void RecursiveReset() {
			ssHome.RecursiveReset();
		}

		public void InternalRecursiveSave() {
			ssHome.InternalRecursiveSave();
		}


		public STPersonStructure Duplicate() {
			STPersonStructure t;
			t.ssName = this.ssName;
			t.ssHome = (RCAddressRecord) this.ssHome.Duplicate();
			t.OptimizedAttributes = null;
			return t;
		}

		IRecord IRecord.Duplicate() {
			return Duplicate();
		}

		public void ToXml(Object parent, System.Xml.XmlElement baseElem, String fieldName, int detailLevel) {
			System.Xml.XmlElement recordElem = VarValue.AppendChild(baseElem, "Structure");
			if (fieldName != null) {
				VarValue.AppendAttribute(recordElem, "debug.field", fieldName);
				fieldName = fieldName.ToLowerInvariant();
			}
			if (detailLevel > 0) {
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".Name")) VarValue.AppendAttribute(recordElem, "Name", ssName, detailLevel, TypeKind.Text); else VarValue.AppendOptimizedAttribute(recordElem, "Name");
				ssHome.ToXml(this, recordElem, "Home", detailLevel - 1);
			} else {
				VarValue.AppendDeferredEvaluationElement(recordElem);
			}
		}

		public void EvaluateFields(VarValue variable, Object parent, String baseName, String fields) {
			String head = VarValue.GetHead(fields);
			String tail = VarValue.GetTail(fields);
			variable.Found = false;
			if (head == "name") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Name")) variable.Value = ssName; else variable.Optimized = true;
			} else if (head == "home") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Home")) variable.Value = ssHome; else variable.Optimized = true;
				variable.SetFieldName("home");
			}
			if (variable.Found && tail != null) variable.EvaluateFields(this, head, tail);
		}

		public bool ChangedAttributeGet(GlobalObjectKey key) {
			throw new Exception("Method not Supported");
		}

		public bool OptimizedAttributeGet(GlobalObjectKey key) {
			throw new Exception("Method not Supported");
		}

		public object AttributeGet(GlobalObjectKey key) {
			if (key == IdName) {
				return ssName;
			} else if (key == IdHome) {
				return ssHome;
			} else {
				throw new Exception("Invalid key");
			}
		}
		public void FillFromOther(IRecord other) {
			if (other == null) return;
			ssName = (string) other.AttributeGet(IdName);
			ssHome.FillFromOther((IRecord) other.AttributeGet(IdHome));
		}
		public bool IsDefault() {
			STPersonStructure defaultStruct = new STPersonStructure(null);
			if (this.ssName != defaultStruct.ssName) return false;
			if (this.ssHome != defaultStruct.ssHome) return false;
			return true;
		}
	} // STPersonStructure

	/// <summary>
	/// Structure <code>STShopStructure</code> that represents the Service Studio structure
	///  <code>Shop</code> <p> Description: A list of order lines and a nested Order that has its own Lines list.</p>
	/// </summary>
	[Serializable()]
	public partial struct STShopStructure: ISerializable, ITypedRecord<STShopStructure>, ISimpleRecord {
		internal static readonly GlobalObjectKey IdAttr_Id = GlobalObjectKey.Parse("VCaIinWqqPnz_KA+hvtnNg*Ndrw5gU7PTZgIjClOW_jfg");
		internal static readonly GlobalObjectKey IdNumber = GlobalObjectKey.Parse("VCaIinWqqPnz_KA+hvtnNg*jrnJNbBZqc32uOKR8FMyPA");
		internal static readonly GlobalObjectKey IdLines = GlobalObjectKey.Parse("VCaIinWqqPnz_KA+hvtnNg*sIoemgIiUUpRNNvGQjIZFg");
		internal static readonly GlobalObjectKey IdOrder = GlobalObjectKey.Parse("VCaIinWqqPnz_KA+hvtnNg*GmMxwQZO4KzuHSAjKldcjw");

		public static void EnsureInitialized() {}
		[System.Xml.Serialization.XmlElement("Attr_Id")]
		public long ssAttr_Id;

		[System.Xml.Serialization.XmlElement("Number")]
		public string ssNumber;

		[System.Xml.Serialization.XmlElement("Lines")]
		public RLOrderLineRecordList ssLines;

		[System.Xml.Serialization.XmlElement("Order")]
		public RCOrderRecord ssOrder;


		public BitArray OptimizedAttributes;

		public STShopStructure(params string[] dummy) {
			OptimizedAttributes = null;
			ssAttr_Id = 0L;
			ssNumber = "";
			ssLines = new RLOrderLineRecordList();
			ssOrder = new RCOrderRecord(null);
		}

		public BitArray[] GetDefaultOptimizedValues() {
			BitArray[] all = new BitArray[1];
			all[0] = null;
			return all;
		}

		public BitArray[] AllOptimizedAttributes {
			set {
				if (value == null) {
				} else {
					ssOrder.OptimizedAttributes = value[0];
				}
			}
			get {
				BitArray[] all = new BitArray[1];
				all[0] = null;
				return all;
			}
		}

		/// <summary>
		/// Read a record from database
		/// </summary>
		/// <param name="r"> Data base reader</param>
		/// <param name="index"> index</param>
		public void Read(IDataReader r, ref int index) {
			ssAttr_Id = r.ReadLongInteger(index++, "Shop.Attr_Id", 0L);
			ssNumber = r.ReadText(index++, "Shop.Number", "");
		}
		/// <summary>
		/// Read from database
		/// </summary>
		/// <param name="r"> Data reader</param>
		public void ReadDB(IDataReader r) {
			int index = 0;
			Read(r, ref index);
		}

		/// <summary>
		/// Read from record
		/// </summary>
		/// <param name="r"> Record</param>
		public void ReadIM(STShopStructure r) {
			this = r;
		}


		public static bool operator == (STShopStructure a, STShopStructure b) {
			if (a.ssAttr_Id != b.ssAttr_Id) return false;
			if (a.ssNumber != b.ssNumber) return false;
			if (a.ssLines != b.ssLines) return false;
			if (a.ssOrder != b.ssOrder) return false;
			return true;
		}

		public static bool operator != (STShopStructure a, STShopStructure b) {
			return !(a==b);
		}

		public override bool Equals(object o) {
			if (o.GetType() != typeof(STShopStructure)) return false;
			return (this == (STShopStructure) o);
		}

		public override int GetHashCode() {
			try {
				return base.GetHashCode()
				^ ssAttr_Id.GetHashCode()
				^ ssNumber.GetHashCode()
				^ ssLines.GetHashCode()
				^ ssOrder.GetHashCode()
				;
			} catch {
				return base.GetHashCode();
			}
		}

		public void GetObjectData(SerializationInfo info, StreamingContext context) {
			Type objInfo = this.GetType();
			FieldInfo[] fields;
			fields = objInfo.GetFields(BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			for (int i = 0; i < fields.Length; i++)
			if (fields[i] .FieldType.IsSerializable)
			info.AddValue(fields[i] .Name, fields[i] .GetValue(this));
		}

		public STShopStructure(SerializationInfo info, StreamingContext context) {
			OptimizedAttributes = null;
			ssAttr_Id = 0L;
			ssNumber = "";
			ssLines = new RLOrderLineRecordList();
			ssOrder = new RCOrderRecord(null);
			Type objInfo = this.GetType();
			FieldInfo fieldInfo = null;
			fieldInfo = objInfo.GetField("ssAttr_Id", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssAttr_Id' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssAttr_Id = (long) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("ssNumber", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssNumber' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssNumber = (string) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("ssLines", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssLines' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssLines = (RLOrderLineRecordList) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("ssOrder", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssOrder' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssOrder = (RCOrderRecord) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
		}

		public void RecursiveReset() {
			ssLines.RecursiveReset();
			ssOrder.RecursiveReset();
		}

		public void InternalRecursiveSave() {
			ssLines.InternalRecursiveSave();
			ssOrder.InternalRecursiveSave();
		}


		public STShopStructure Duplicate() {
			STShopStructure t;
			t.ssAttr_Id = this.ssAttr_Id;
			t.ssNumber = this.ssNumber;
			t.ssLines = (RLOrderLineRecordList) this.ssLines.Duplicate();
			t.ssOrder = (RCOrderRecord) this.ssOrder.Duplicate();
			t.OptimizedAttributes = null;
			return t;
		}

		IRecord IRecord.Duplicate() {
			return Duplicate();
		}

		public void ToXml(Object parent, System.Xml.XmlElement baseElem, String fieldName, int detailLevel) {
			System.Xml.XmlElement recordElem = VarValue.AppendChild(baseElem, "Structure");
			if (fieldName != null) {
				VarValue.AppendAttribute(recordElem, "debug.field", fieldName);
				fieldName = fieldName.ToLowerInvariant();
			}
			if (detailLevel > 0) {
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".Attr_Id")) VarValue.AppendAttribute(recordElem, "Attr_Id", ssAttr_Id, detailLevel, TypeKind.LongInteger); else VarValue.AppendOptimizedAttribute(recordElem, "Attr_Id");
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".Number")) VarValue.AppendAttribute(recordElem, "Number", ssNumber, detailLevel, TypeKind.Text); else VarValue.AppendOptimizedAttribute(recordElem, "Number");
				ssLines.ToXml(this, recordElem, "Lines", detailLevel - 1);
				ssOrder.ToXml(this, recordElem, "Order", detailLevel - 1);
			} else {
				VarValue.AppendDeferredEvaluationElement(recordElem);
			}
		}

		public void EvaluateFields(VarValue variable, Object parent, String baseName, String fields) {
			String head = VarValue.GetHead(fields);
			String tail = VarValue.GetTail(fields);
			variable.Found = false;
			if (head == "attr_id") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Attr_Id")) variable.Value = ssAttr_Id; else variable.Optimized = true;
			} else if (head == "number") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Number")) variable.Value = ssNumber; else variable.Optimized = true;
			} else if (head == "lines") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Lines")) variable.Value = ssLines; else variable.Optimized = true;
				variable.SetFieldName("lines");
			} else if (head == "order") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Order")) variable.Value = ssOrder; else variable.Optimized = true;
				variable.SetFieldName("order");
			}
			if (variable.Found && tail != null) variable.EvaluateFields(this, head, tail);
		}

		public bool ChangedAttributeGet(GlobalObjectKey key) {
			throw new Exception("Method not Supported");
		}

		public bool OptimizedAttributeGet(GlobalObjectKey key) {
			throw new Exception("Method not Supported");
		}

		public object AttributeGet(GlobalObjectKey key) {
			if (key == IdAttr_Id) {
				return ssAttr_Id;
			} else if (key == IdNumber) {
				return ssNumber;
			} else if (key == IdLines) {
				return ssLines;
			} else if (key == IdOrder) {
				return ssOrder;
			} else {
				throw new Exception("Invalid key");
			}
		}
		public void FillFromOther(IRecord other) {
			if (other == null) return;
			ssAttr_Id = (long) other.AttributeGet(IdAttr_Id);
			ssNumber = (string) other.AttributeGet(IdNumber);
			ssLines = new RLOrderLineRecordList();
			ssLines.FillFromOther((IOSList) other.AttributeGet(IdLines));
			ssOrder.FillFromOther((IRecord) other.AttributeGet(IdOrder));
		}
		public bool IsDefault() {
			STShopStructure defaultStruct = new STShopStructure(null);
			if (this.ssAttr_Id != defaultStruct.ssAttr_Id) return false;
			if (this.ssNumber != defaultStruct.ssNumber) return false;
			if (this.ssLines != null && this.ssLines.Length != 0) return false;
			if (this.ssOrder != defaultStruct.ssOrder) return false;
			return true;
		}
	} // STShopStructure

	/// <summary>
	/// Structure <code>STMixedNoteStructure</code> that represents the Service Studio structure
	///  <code>MixedNote</code> <p> Description: Text content (Cont_) next to other elements, one of them a Date Time.</p>
	/// </summary>
	[Serializable()]
	public partial struct STMixedNoteStructure: ISerializable, ITypedRecord<STMixedNoteStructure>, ISimpleRecord {
		internal static readonly GlobalObjectKey IdAttr_Lang = GlobalObjectKey.Parse("VCaIinWqqPnz_KA+hvtnNg*KBNJ0NfzVYOHkFsmliguyA");
		internal static readonly GlobalObjectKey IdCont_Text = GlobalObjectKey.Parse("VCaIinWqqPnz_KA+hvtnNg*eMAefF65irqJgUkh96dLUQ");
		internal static readonly GlobalObjectKey IdAuthor = GlobalObjectKey.Parse("VCaIinWqqPnz_KA+hvtnNg*LYOQo2Bvx_5m8U0fp4XQUQ");
		internal static readonly GlobalObjectKey IdCreatedAt = GlobalObjectKey.Parse("VCaIinWqqPnz_KA+hvtnNg*AFHwIJDyZ7pnfK4LvVn8Gw");

		public static void EnsureInitialized() {}
		[System.Xml.Serialization.XmlElement("Attr_Lang")]
		public string ssAttr_Lang;

		[System.Xml.Serialization.XmlElement("Cont_Text")]
		public string ssCont_Text;

		[System.Xml.Serialization.XmlElement("Author")]
		public string ssAuthor;

		[System.Xml.Serialization.XmlElement("CreatedAt")]
		public DateTime ssCreatedAt;


		public BitArray OptimizedAttributes;

		public STMixedNoteStructure(params string[] dummy) {
			OptimizedAttributes = null;
			ssAttr_Lang = "";
			ssCont_Text = "";
			ssAuthor = "";
			ssCreatedAt = new DateTime(1900, 1, 1, 0, 0, 0);
		}

		public BitArray[] GetDefaultOptimizedValues() {
			BitArray[] all = new BitArray[0];
			return all;
		}

		public BitArray[] AllOptimizedAttributes {
			set {
				if (value == null) {
				} else {
				}
			}
			get {
				BitArray[] all = new BitArray[0];
				return all;
			}
		}

		/// <summary>
		/// Read a record from database
		/// </summary>
		/// <param name="r"> Data base reader</param>
		/// <param name="index"> index</param>
		public void Read(IDataReader r, ref int index) {
			ssAttr_Lang = r.ReadText(index++, "MixedNote.Attr_Lang", "");
			ssCont_Text = r.ReadText(index++, "MixedNote.Cont_Text", "");
			ssAuthor = r.ReadText(index++, "MixedNote.Author", "");
			ssCreatedAt = r.ReadDateTime(index++, "MixedNote.CreatedAt", new DateTime(1900, 1, 1, 0, 0, 0));
		}
		/// <summary>
		/// Read from database
		/// </summary>
		/// <param name="r"> Data reader</param>
		public void ReadDB(IDataReader r) {
			int index = 0;
			Read(r, ref index);
		}

		/// <summary>
		/// Read from record
		/// </summary>
		/// <param name="r"> Record</param>
		public void ReadIM(STMixedNoteStructure r) {
			this = r;
		}


		public static bool operator == (STMixedNoteStructure a, STMixedNoteStructure b) {
			if (a.ssAttr_Lang != b.ssAttr_Lang) return false;
			if (a.ssCont_Text != b.ssCont_Text) return false;
			if (a.ssAuthor != b.ssAuthor) return false;
			if (a.ssCreatedAt != b.ssCreatedAt) return false;
			return true;
		}

		public static bool operator != (STMixedNoteStructure a, STMixedNoteStructure b) {
			return !(a==b);
		}

		public override bool Equals(object o) {
			if (o.GetType() != typeof(STMixedNoteStructure)) return false;
			return (this == (STMixedNoteStructure) o);
		}

		public override int GetHashCode() {
			try {
				return base.GetHashCode()
				^ ssAttr_Lang.GetHashCode()
				^ ssCont_Text.GetHashCode()
				^ ssAuthor.GetHashCode()
				^ ssCreatedAt.GetHashCode()
				;
			} catch {
				return base.GetHashCode();
			}
		}

		public void GetObjectData(SerializationInfo info, StreamingContext context) {
			Type objInfo = this.GetType();
			FieldInfo[] fields;
			fields = objInfo.GetFields(BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			for (int i = 0; i < fields.Length; i++)
			if (fields[i] .FieldType.IsSerializable)
			info.AddValue(fields[i] .Name, fields[i] .GetValue(this));
		}

		public STMixedNoteStructure(SerializationInfo info, StreamingContext context) {
			OptimizedAttributes = null;
			ssAttr_Lang = "";
			ssCont_Text = "";
			ssAuthor = "";
			ssCreatedAt = new DateTime(1900, 1, 1, 0, 0, 0);
			Type objInfo = this.GetType();
			FieldInfo fieldInfo = null;
			fieldInfo = objInfo.GetField("ssAttr_Lang", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssAttr_Lang' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssAttr_Lang = (string) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("ssCont_Text", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssCont_Text' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssCont_Text = (string) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("ssAuthor", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssAuthor' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssAuthor = (string) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("ssCreatedAt", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssCreatedAt' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssCreatedAt = (DateTime) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
		}

		public void RecursiveReset() {
		}

		public void InternalRecursiveSave() {
		}


		public STMixedNoteStructure Duplicate() {
			STMixedNoteStructure t;
			t.ssAttr_Lang = this.ssAttr_Lang;
			t.ssCont_Text = this.ssCont_Text;
			t.ssAuthor = this.ssAuthor;
			t.ssCreatedAt = this.ssCreatedAt;
			t.OptimizedAttributes = null;
			return t;
		}

		IRecord IRecord.Duplicate() {
			return Duplicate();
		}

		public void ToXml(Object parent, System.Xml.XmlElement baseElem, String fieldName, int detailLevel) {
			System.Xml.XmlElement recordElem = VarValue.AppendChild(baseElem, "Structure");
			if (fieldName != null) {
				VarValue.AppendAttribute(recordElem, "debug.field", fieldName);
				fieldName = fieldName.ToLowerInvariant();
			}
			if (detailLevel > 0) {
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".Attr_Lang")) VarValue.AppendAttribute(recordElem, "Attr_Lang", ssAttr_Lang, detailLevel, TypeKind.Text); else VarValue.AppendOptimizedAttribute(recordElem, "Attr_Lang");
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".Cont_Text")) VarValue.AppendAttribute(recordElem, "Cont_Text", ssCont_Text, detailLevel, TypeKind.Text); else VarValue.AppendOptimizedAttribute(recordElem, "Cont_Text");
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".Author")) VarValue.AppendAttribute(recordElem, "Author", ssAuthor, detailLevel, TypeKind.Text); else VarValue.AppendOptimizedAttribute(recordElem, "Author");
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".CreatedAt")) VarValue.AppendAttribute(recordElem, "CreatedAt", ssCreatedAt, detailLevel, TypeKind.DateTime); else VarValue.AppendOptimizedAttribute(recordElem, "CreatedAt");
			} else {
				VarValue.AppendDeferredEvaluationElement(recordElem);
			}
		}

		public void EvaluateFields(VarValue variable, Object parent, String baseName, String fields) {
			String head = VarValue.GetHead(fields);
			String tail = VarValue.GetTail(fields);
			variable.Found = false;
			if (head == "attr_lang") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Attr_Lang")) variable.Value = ssAttr_Lang; else variable.Optimized = true;
			} else if (head == "cont_text") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Cont_Text")) variable.Value = ssCont_Text; else variable.Optimized = true;
			} else if (head == "author") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Author")) variable.Value = ssAuthor; else variable.Optimized = true;
			} else if (head == "createdat") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".CreatedAt")) variable.Value = ssCreatedAt; else variable.Optimized = true;
			}
			if (variable.Found && tail != null) variable.EvaluateFields(this, head, tail);
		}

		public bool ChangedAttributeGet(GlobalObjectKey key) {
			throw new Exception("Method not Supported");
		}

		public bool OptimizedAttributeGet(GlobalObjectKey key) {
			throw new Exception("Method not Supported");
		}

		public object AttributeGet(GlobalObjectKey key) {
			if (key == IdAttr_Lang) {
				return ssAttr_Lang;
			} else if (key == IdCont_Text) {
				return ssCont_Text;
			} else if (key == IdAuthor) {
				return ssAuthor;
			} else if (key == IdCreatedAt) {
				return ssCreatedAt;
			} else {
				throw new Exception("Invalid key");
			}
		}
		public void FillFromOther(IRecord other) {
			if (other == null) return;
			ssAttr_Lang = (string) other.AttributeGet(IdAttr_Lang);
			ssCont_Text = (string) other.AttributeGet(IdCont_Text);
			ssAuthor = (string) other.AttributeGet(IdAuthor);
			ssCreatedAt = (DateTime) other.AttributeGet(IdCreatedAt);
		}
		public bool IsDefault() {
			STMixedNoteStructure defaultStruct = new STMixedNoteStructure(null);
			if (this.ssAttr_Lang != defaultStruct.ssAttr_Lang) return false;
			if (this.ssCont_Text != defaultStruct.ssCont_Text) return false;
			if (this.ssAuthor != defaultStruct.ssAuthor) return false;
			if (this.ssCreatedAt != defaultStruct.ssCreatedAt) return false;
			return true;
		}
	} // STMixedNoteStructure

	/// <summary>
	/// Structure <code>RCPartRecord</code>
	/// </summary>
	[Serializable()]
	public partial struct RCPartRecord: ISerializable, ITypedRecord<RCPartRecord> {
		internal static readonly GlobalObjectKey IdPart = GlobalObjectKey.Parse("VCaIinWqqPnz_KA+hvtnNg*aw7Um9DO2YgZmQiZAPD1bg");

		public static void EnsureInitialized() {}
		[System.Xml.Serialization.XmlElement("Part")]
		public STPartStructure ssSTPart;


		public static implicit operator STPartStructure(RCPartRecord r) {
			return r.ssSTPart;
		}

		public static implicit operator RCPartRecord(STPartStructure r) {
			RCPartRecord res = new RCPartRecord(null);
			res.ssSTPart = r;
			return res;
		}

		public BitArray OptimizedAttributes;

		public RCPartRecord(params string[] dummy) {
			OptimizedAttributes = null;
			ssSTPart = new STPartStructure(null);
		}

		public BitArray[] GetDefaultOptimizedValues() {
			BitArray[] all = new BitArray[1];
			all[0] = null;
			return all;
		}

		public BitArray[] AllOptimizedAttributes {
			set {
				if (value == null) {
				} else {
					ssSTPart.OptimizedAttributes = value[0];
				}
			}
			get {
				BitArray[] all = new BitArray[1];
				all[0] = null;
				return all;
			}
		}

		/// <summary>
		/// Read a record from database
		/// </summary>
		/// <param name="r"> Data base reader</param>
		/// <param name="index"> index</param>
		public void Read(IDataReader r, ref int index) {
			ssSTPart.Read(r, ref index);
		}
		/// <summary>
		/// Read from database
		/// </summary>
		/// <param name="r"> Data reader</param>
		public void ReadDB(IDataReader r) {
			int index = 0;
			Read(r, ref index);
		}

		/// <summary>
		/// Read from record
		/// </summary>
		/// <param name="r"> Record</param>
		public void ReadIM(RCPartRecord r) {
			this = r;
		}


		public static bool operator == (RCPartRecord a, RCPartRecord b) {
			if (a.ssSTPart != b.ssSTPart) return false;
			return true;
		}

		public static bool operator != (RCPartRecord a, RCPartRecord b) {
			return !(a==b);
		}

		public override bool Equals(object o) {
			if (o.GetType() != typeof(RCPartRecord)) return false;
			return (this == (RCPartRecord) o);
		}

		public override int GetHashCode() {
			try {
				return base.GetHashCode()
				^ ssSTPart.GetHashCode()
				;
			} catch {
				return base.GetHashCode();
			}
		}

		public void GetObjectData(SerializationInfo info, StreamingContext context) {
			Type objInfo = this.GetType();
			FieldInfo[] fields;
			fields = objInfo.GetFields(BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			for (int i = 0; i < fields.Length; i++)
			if (fields[i] .FieldType.IsSerializable)
			info.AddValue(fields[i] .Name, fields[i] .GetValue(this));
		}

		public RCPartRecord(SerializationInfo info, StreamingContext context) {
			OptimizedAttributes = null;
			ssSTPart = new STPartStructure(null);
			Type objInfo = this.GetType();
			FieldInfo fieldInfo = null;
			fieldInfo = objInfo.GetField("ssSTPart", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssSTPart' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssSTPart = (STPartStructure) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
		}

		public void RecursiveReset() {
			ssSTPart.RecursiveReset();
		}

		public void InternalRecursiveSave() {
			ssSTPart.InternalRecursiveSave();
		}


		public RCPartRecord Duplicate() {
			RCPartRecord t;
			t.ssSTPart = (STPartStructure) this.ssSTPart.Duplicate();
			t.OptimizedAttributes = null;
			return t;
		}

		IRecord IRecord.Duplicate() {
			return Duplicate();
		}

		public void ToXml(Object parent, System.Xml.XmlElement baseElem, String fieldName, int detailLevel) {
			System.Xml.XmlElement recordElem = VarValue.AppendChild(baseElem, "Record");
			if (fieldName != null) {
				VarValue.AppendAttribute(recordElem, "debug.field", fieldName);
			}
			if (detailLevel > 0) {
				ssSTPart.ToXml(this, recordElem, "Part", detailLevel - 1);
			} else {
				VarValue.AppendDeferredEvaluationElement(recordElem);
			}
		}

		public void EvaluateFields(VarValue variable, Object parent, String baseName, String fields) {
			String head = VarValue.GetHead(fields);
			String tail = VarValue.GetTail(fields);
			variable.Found = false;
			if (head == "part") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Part")) variable.Value = ssSTPart; else variable.Optimized = true;
				variable.SetFieldName("part");
			}
			if (variable.Found && tail != null) variable.EvaluateFields(this, head, tail);
		}

		public bool ChangedAttributeGet(GlobalObjectKey key) {
			throw new Exception("Method not Supported");
		}

		public bool OptimizedAttributeGet(GlobalObjectKey key) {
			throw new Exception("Method not Supported");
		}

		public object AttributeGet(GlobalObjectKey key) {
			if (key == IdPart) {
				return ssSTPart;
			} else {
				throw new Exception("Invalid key");
			}
		}
		public void FillFromOther(IRecord other) {
			if (other == null) return;
			ssSTPart.FillFromOther((IRecord) other.AttributeGet(IdPart));
		}
		public bool IsDefault() {
			RCPartRecord defaultStruct = new RCPartRecord(null);
			if (this.ssSTPart != defaultStruct.ssSTPart) return false;
			return true;
		}
	} // RCPartRecord

	/// <summary>
	/// Structure <code>RCAssemblyRecord</code>
	/// </summary>
	[Serializable()]
	public partial struct RCAssemblyRecord: ISerializable, ITypedRecord<RCAssemblyRecord> {
		internal static readonly GlobalObjectKey IdAssembly = GlobalObjectKey.Parse("VCaIinWqqPnz_KA+hvtnNg*B2mGT27ErNHVJHdy6rHqbg");

		public static void EnsureInitialized() {}
		[System.Xml.Serialization.XmlElement("Assembly")]
		public STAssemblyStructure ssSTAssembly;


		public static implicit operator STAssemblyStructure(RCAssemblyRecord r) {
			return r.ssSTAssembly;
		}

		public static implicit operator RCAssemblyRecord(STAssemblyStructure r) {
			RCAssemblyRecord res = new RCAssemblyRecord(null);
			res.ssSTAssembly = r;
			return res;
		}

		public BitArray OptimizedAttributes;

		public RCAssemblyRecord(params string[] dummy) {
			OptimizedAttributes = null;
			ssSTAssembly = new STAssemblyStructure(null);
		}

		public BitArray[] GetDefaultOptimizedValues() {
			BitArray[] all = new BitArray[1];
			all[0] = null;
			return all;
		}

		public BitArray[] AllOptimizedAttributes {
			set {
				if (value == null) {
				} else {
					ssSTAssembly.OptimizedAttributes = value[0];
				}
			}
			get {
				BitArray[] all = new BitArray[1];
				all[0] = null;
				return all;
			}
		}

		/// <summary>
		/// Read a record from database
		/// </summary>
		/// <param name="r"> Data base reader</param>
		/// <param name="index"> index</param>
		public void Read(IDataReader r, ref int index) {
			ssSTAssembly.Read(r, ref index);
		}
		/// <summary>
		/// Read from database
		/// </summary>
		/// <param name="r"> Data reader</param>
		public void ReadDB(IDataReader r) {
			int index = 0;
			Read(r, ref index);
		}

		/// <summary>
		/// Read from record
		/// </summary>
		/// <param name="r"> Record</param>
		public void ReadIM(RCAssemblyRecord r) {
			this = r;
		}


		public static bool operator == (RCAssemblyRecord a, RCAssemblyRecord b) {
			if (a.ssSTAssembly != b.ssSTAssembly) return false;
			return true;
		}

		public static bool operator != (RCAssemblyRecord a, RCAssemblyRecord b) {
			return !(a==b);
		}

		public override bool Equals(object o) {
			if (o.GetType() != typeof(RCAssemblyRecord)) return false;
			return (this == (RCAssemblyRecord) o);
		}

		public override int GetHashCode() {
			try {
				return base.GetHashCode()
				^ ssSTAssembly.GetHashCode()
				;
			} catch {
				return base.GetHashCode();
			}
		}

		public void GetObjectData(SerializationInfo info, StreamingContext context) {
			Type objInfo = this.GetType();
			FieldInfo[] fields;
			fields = objInfo.GetFields(BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			for (int i = 0; i < fields.Length; i++)
			if (fields[i] .FieldType.IsSerializable)
			info.AddValue(fields[i] .Name, fields[i] .GetValue(this));
		}

		public RCAssemblyRecord(SerializationInfo info, StreamingContext context) {
			OptimizedAttributes = null;
			ssSTAssembly = new STAssemblyStructure(null);
			Type objInfo = this.GetType();
			FieldInfo fieldInfo = null;
			fieldInfo = objInfo.GetField("ssSTAssembly", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssSTAssembly' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssSTAssembly = (STAssemblyStructure) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
		}

		public void RecursiveReset() {
			ssSTAssembly.RecursiveReset();
		}

		public void InternalRecursiveSave() {
			ssSTAssembly.InternalRecursiveSave();
		}


		public RCAssemblyRecord Duplicate() {
			RCAssemblyRecord t;
			t.ssSTAssembly = (STAssemblyStructure) this.ssSTAssembly.Duplicate();
			t.OptimizedAttributes = null;
			return t;
		}

		IRecord IRecord.Duplicate() {
			return Duplicate();
		}

		public void ToXml(Object parent, System.Xml.XmlElement baseElem, String fieldName, int detailLevel) {
			System.Xml.XmlElement recordElem = VarValue.AppendChild(baseElem, "Record");
			if (fieldName != null) {
				VarValue.AppendAttribute(recordElem, "debug.field", fieldName);
			}
			if (detailLevel > 0) {
				ssSTAssembly.ToXml(this, recordElem, "Assembly", detailLevel - 1);
			} else {
				VarValue.AppendDeferredEvaluationElement(recordElem);
			}
		}

		public void EvaluateFields(VarValue variable, Object parent, String baseName, String fields) {
			String head = VarValue.GetHead(fields);
			String tail = VarValue.GetTail(fields);
			variable.Found = false;
			if (head == "assembly") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Assembly")) variable.Value = ssSTAssembly; else variable.Optimized = true;
				variable.SetFieldName("assembly");
			}
			if (variable.Found && tail != null) variable.EvaluateFields(this, head, tail);
		}

		public bool ChangedAttributeGet(GlobalObjectKey key) {
			throw new Exception("Method not Supported");
		}

		public bool OptimizedAttributeGet(GlobalObjectKey key) {
			throw new Exception("Method not Supported");
		}

		public object AttributeGet(GlobalObjectKey key) {
			if (key == IdAssembly) {
				return ssSTAssembly;
			} else {
				throw new Exception("Invalid key");
			}
		}
		public void FillFromOther(IRecord other) {
			if (other == null) return;
			ssSTAssembly.FillFromOther((IRecord) other.AttributeGet(IdAssembly));
		}
		public bool IsDefault() {
			RCAssemblyRecord defaultStruct = new RCAssemblyRecord(null);
			if (this.ssSTAssembly != defaultStruct.ssSTAssembly) return false;
			return true;
		}
	} // RCAssemblyRecord

	/// <summary>
	/// Structure <code>RCAddressRecord</code>
	/// </summary>
	[Serializable()]
	public partial struct RCAddressRecord: ISerializable, ITypedRecord<RCAddressRecord> {
		internal static readonly GlobalObjectKey IdAddress = GlobalObjectKey.Parse("VCaIinWqqPnz_KA+hvtnNg*zeiUeGwfTMxfaRMab6yAHg");

		public static void EnsureInitialized() {}
		[System.Xml.Serialization.XmlElement("Address")]
		public STAddressStructure ssSTAddress;


		public static implicit operator STAddressStructure(RCAddressRecord r) {
			return r.ssSTAddress;
		}

		public static implicit operator RCAddressRecord(STAddressStructure r) {
			RCAddressRecord res = new RCAddressRecord(null);
			res.ssSTAddress = r;
			return res;
		}

		public BitArray OptimizedAttributes;

		public RCAddressRecord(params string[] dummy) {
			OptimizedAttributes = null;
			ssSTAddress = new STAddressStructure(null);
		}

		public BitArray[] GetDefaultOptimizedValues() {
			BitArray[] all = new BitArray[1];
			all[0] = null;
			return all;
		}

		public BitArray[] AllOptimizedAttributes {
			set {
				if (value == null) {
				} else {
					ssSTAddress.OptimizedAttributes = value[0];
				}
			}
			get {
				BitArray[] all = new BitArray[1];
				all[0] = null;
				return all;
			}
		}

		/// <summary>
		/// Read a record from database
		/// </summary>
		/// <param name="r"> Data base reader</param>
		/// <param name="index"> index</param>
		public void Read(IDataReader r, ref int index) {
			ssSTAddress.Read(r, ref index);
		}
		/// <summary>
		/// Read from database
		/// </summary>
		/// <param name="r"> Data reader</param>
		public void ReadDB(IDataReader r) {
			int index = 0;
			Read(r, ref index);
		}

		/// <summary>
		/// Read from record
		/// </summary>
		/// <param name="r"> Record</param>
		public void ReadIM(RCAddressRecord r) {
			this = r;
		}


		public static bool operator == (RCAddressRecord a, RCAddressRecord b) {
			if (a.ssSTAddress != b.ssSTAddress) return false;
			return true;
		}

		public static bool operator != (RCAddressRecord a, RCAddressRecord b) {
			return !(a==b);
		}

		public override bool Equals(object o) {
			if (o.GetType() != typeof(RCAddressRecord)) return false;
			return (this == (RCAddressRecord) o);
		}

		public override int GetHashCode() {
			try {
				return base.GetHashCode()
				^ ssSTAddress.GetHashCode()
				;
			} catch {
				return base.GetHashCode();
			}
		}

		public void GetObjectData(SerializationInfo info, StreamingContext context) {
			Type objInfo = this.GetType();
			FieldInfo[] fields;
			fields = objInfo.GetFields(BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			for (int i = 0; i < fields.Length; i++)
			if (fields[i] .FieldType.IsSerializable)
			info.AddValue(fields[i] .Name, fields[i] .GetValue(this));
		}

		public RCAddressRecord(SerializationInfo info, StreamingContext context) {
			OptimizedAttributes = null;
			ssSTAddress = new STAddressStructure(null);
			Type objInfo = this.GetType();
			FieldInfo fieldInfo = null;
			fieldInfo = objInfo.GetField("ssSTAddress", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssSTAddress' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssSTAddress = (STAddressStructure) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
		}

		public void RecursiveReset() {
			ssSTAddress.RecursiveReset();
		}

		public void InternalRecursiveSave() {
			ssSTAddress.InternalRecursiveSave();
		}


		public RCAddressRecord Duplicate() {
			RCAddressRecord t;
			t.ssSTAddress = (STAddressStructure) this.ssSTAddress.Duplicate();
			t.OptimizedAttributes = null;
			return t;
		}

		IRecord IRecord.Duplicate() {
			return Duplicate();
		}

		public void ToXml(Object parent, System.Xml.XmlElement baseElem, String fieldName, int detailLevel) {
			System.Xml.XmlElement recordElem = VarValue.AppendChild(baseElem, "Record");
			if (fieldName != null) {
				VarValue.AppendAttribute(recordElem, "debug.field", fieldName);
			}
			if (detailLevel > 0) {
				ssSTAddress.ToXml(this, recordElem, "Address", detailLevel - 1);
			} else {
				VarValue.AppendDeferredEvaluationElement(recordElem);
			}
		}

		public void EvaluateFields(VarValue variable, Object parent, String baseName, String fields) {
			String head = VarValue.GetHead(fields);
			String tail = VarValue.GetTail(fields);
			variable.Found = false;
			if (head == "address") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Address")) variable.Value = ssSTAddress; else variable.Optimized = true;
				variable.SetFieldName("address");
			}
			if (variable.Found && tail != null) variable.EvaluateFields(this, head, tail);
		}

		public bool ChangedAttributeGet(GlobalObjectKey key) {
			throw new Exception("Method not Supported");
		}

		public bool OptimizedAttributeGet(GlobalObjectKey key) {
			throw new Exception("Method not Supported");
		}

		public object AttributeGet(GlobalObjectKey key) {
			if (key == IdAddress) {
				return ssSTAddress;
			} else {
				throw new Exception("Invalid key");
			}
		}
		public void FillFromOther(IRecord other) {
			if (other == null) return;
			ssSTAddress.FillFromOther((IRecord) other.AttributeGet(IdAddress));
		}
		public bool IsDefault() {
			RCAddressRecord defaultStruct = new RCAddressRecord(null);
			if (this.ssSTAddress != defaultStruct.ssSTAddress) return false;
			return true;
		}
	} // RCAddressRecord

	/// <summary>
	/// Structure <code>RCPersonRecord</code>
	/// </summary>
	[Serializable()]
	public partial struct RCPersonRecord: ISerializable, ITypedRecord<RCPersonRecord> {
		internal static readonly GlobalObjectKey IdPerson = GlobalObjectKey.Parse("VCaIinWqqPnz_KA+hvtnNg*uJh6xp0KJNT8B8xXUApApw");

		public static void EnsureInitialized() {}
		[System.Xml.Serialization.XmlElement("Person")]
		public STPersonStructure ssSTPerson;


		public static implicit operator STPersonStructure(RCPersonRecord r) {
			return r.ssSTPerson;
		}

		public static implicit operator RCPersonRecord(STPersonStructure r) {
			RCPersonRecord res = new RCPersonRecord(null);
			res.ssSTPerson = r;
			return res;
		}

		public BitArray OptimizedAttributes;

		public RCPersonRecord(params string[] dummy) {
			OptimizedAttributes = null;
			ssSTPerson = new STPersonStructure(null);
		}

		public BitArray[] GetDefaultOptimizedValues() {
			BitArray[] all = new BitArray[1];
			all[0] = null;
			return all;
		}

		public BitArray[] AllOptimizedAttributes {
			set {
				if (value == null) {
				} else {
					ssSTPerson.OptimizedAttributes = value[0];
				}
			}
			get {
				BitArray[] all = new BitArray[1];
				all[0] = null;
				return all;
			}
		}

		/// <summary>
		/// Read a record from database
		/// </summary>
		/// <param name="r"> Data base reader</param>
		/// <param name="index"> index</param>
		public void Read(IDataReader r, ref int index) {
			ssSTPerson.Read(r, ref index);
		}
		/// <summary>
		/// Read from database
		/// </summary>
		/// <param name="r"> Data reader</param>
		public void ReadDB(IDataReader r) {
			int index = 0;
			Read(r, ref index);
		}

		/// <summary>
		/// Read from record
		/// </summary>
		/// <param name="r"> Record</param>
		public void ReadIM(RCPersonRecord r) {
			this = r;
		}


		public static bool operator == (RCPersonRecord a, RCPersonRecord b) {
			if (a.ssSTPerson != b.ssSTPerson) return false;
			return true;
		}

		public static bool operator != (RCPersonRecord a, RCPersonRecord b) {
			return !(a==b);
		}

		public override bool Equals(object o) {
			if (o.GetType() != typeof(RCPersonRecord)) return false;
			return (this == (RCPersonRecord) o);
		}

		public override int GetHashCode() {
			try {
				return base.GetHashCode()
				^ ssSTPerson.GetHashCode()
				;
			} catch {
				return base.GetHashCode();
			}
		}

		public void GetObjectData(SerializationInfo info, StreamingContext context) {
			Type objInfo = this.GetType();
			FieldInfo[] fields;
			fields = objInfo.GetFields(BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			for (int i = 0; i < fields.Length; i++)
			if (fields[i] .FieldType.IsSerializable)
			info.AddValue(fields[i] .Name, fields[i] .GetValue(this));
		}

		public RCPersonRecord(SerializationInfo info, StreamingContext context) {
			OptimizedAttributes = null;
			ssSTPerson = new STPersonStructure(null);
			Type objInfo = this.GetType();
			FieldInfo fieldInfo = null;
			fieldInfo = objInfo.GetField("ssSTPerson", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssSTPerson' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssSTPerson = (STPersonStructure) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
		}

		public void RecursiveReset() {
			ssSTPerson.RecursiveReset();
		}

		public void InternalRecursiveSave() {
			ssSTPerson.InternalRecursiveSave();
		}


		public RCPersonRecord Duplicate() {
			RCPersonRecord t;
			t.ssSTPerson = (STPersonStructure) this.ssSTPerson.Duplicate();
			t.OptimizedAttributes = null;
			return t;
		}

		IRecord IRecord.Duplicate() {
			return Duplicate();
		}

		public void ToXml(Object parent, System.Xml.XmlElement baseElem, String fieldName, int detailLevel) {
			System.Xml.XmlElement recordElem = VarValue.AppendChild(baseElem, "Record");
			if (fieldName != null) {
				VarValue.AppendAttribute(recordElem, "debug.field", fieldName);
			}
			if (detailLevel > 0) {
				ssSTPerson.ToXml(this, recordElem, "Person", detailLevel - 1);
			} else {
				VarValue.AppendDeferredEvaluationElement(recordElem);
			}
		}

		public void EvaluateFields(VarValue variable, Object parent, String baseName, String fields) {
			String head = VarValue.GetHead(fields);
			String tail = VarValue.GetTail(fields);
			variable.Found = false;
			if (head == "person") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Person")) variable.Value = ssSTPerson; else variable.Optimized = true;
				variable.SetFieldName("person");
			}
			if (variable.Found && tail != null) variable.EvaluateFields(this, head, tail);
		}

		public bool ChangedAttributeGet(GlobalObjectKey key) {
			throw new Exception("Method not Supported");
		}

		public bool OptimizedAttributeGet(GlobalObjectKey key) {
			throw new Exception("Method not Supported");
		}

		public object AttributeGet(GlobalObjectKey key) {
			if (key == IdPerson) {
				return ssSTPerson;
			} else {
				throw new Exception("Invalid key");
			}
		}
		public void FillFromOther(IRecord other) {
			if (other == null) return;
			ssSTPerson.FillFromOther((IRecord) other.AttributeGet(IdPerson));
		}
		public bool IsDefault() {
			RCPersonRecord defaultStruct = new RCPersonRecord(null);
			if (this.ssSTPerson != defaultStruct.ssSTPerson) return false;
			return true;
		}
	} // RCPersonRecord

	/// <summary>
	/// Structure <code>RCShopRecord</code>
	/// </summary>
	[Serializable()]
	public partial struct RCShopRecord: ISerializable, ITypedRecord<RCShopRecord> {
		internal static readonly GlobalObjectKey IdShop = GlobalObjectKey.Parse("VCaIinWqqPnz_KA+hvtnNg*a0ftX+xHA0pkB4MU+L9m2w");

		public static void EnsureInitialized() {}
		[System.Xml.Serialization.XmlElement("Shop")]
		public STShopStructure ssSTShop;


		public static implicit operator STShopStructure(RCShopRecord r) {
			return r.ssSTShop;
		}

		public static implicit operator RCShopRecord(STShopStructure r) {
			RCShopRecord res = new RCShopRecord(null);
			res.ssSTShop = r;
			return res;
		}

		public BitArray OptimizedAttributes;

		public RCShopRecord(params string[] dummy) {
			OptimizedAttributes = null;
			ssSTShop = new STShopStructure(null);
		}

		public BitArray[] GetDefaultOptimizedValues() {
			BitArray[] all = new BitArray[1];
			all[0] = null;
			return all;
		}

		public BitArray[] AllOptimizedAttributes {
			set {
				if (value == null) {
				} else {
					ssSTShop.OptimizedAttributes = value[0];
				}
			}
			get {
				BitArray[] all = new BitArray[1];
				all[0] = null;
				return all;
			}
		}

		/// <summary>
		/// Read a record from database
		/// </summary>
		/// <param name="r"> Data base reader</param>
		/// <param name="index"> index</param>
		public void Read(IDataReader r, ref int index) {
			ssSTShop.Read(r, ref index);
		}
		/// <summary>
		/// Read from database
		/// </summary>
		/// <param name="r"> Data reader</param>
		public void ReadDB(IDataReader r) {
			int index = 0;
			Read(r, ref index);
		}

		/// <summary>
		/// Read from record
		/// </summary>
		/// <param name="r"> Record</param>
		public void ReadIM(RCShopRecord r) {
			this = r;
		}


		public static bool operator == (RCShopRecord a, RCShopRecord b) {
			if (a.ssSTShop != b.ssSTShop) return false;
			return true;
		}

		public static bool operator != (RCShopRecord a, RCShopRecord b) {
			return !(a==b);
		}

		public override bool Equals(object o) {
			if (o.GetType() != typeof(RCShopRecord)) return false;
			return (this == (RCShopRecord) o);
		}

		public override int GetHashCode() {
			try {
				return base.GetHashCode()
				^ ssSTShop.GetHashCode()
				;
			} catch {
				return base.GetHashCode();
			}
		}

		public void GetObjectData(SerializationInfo info, StreamingContext context) {
			Type objInfo = this.GetType();
			FieldInfo[] fields;
			fields = objInfo.GetFields(BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			for (int i = 0; i < fields.Length; i++)
			if (fields[i] .FieldType.IsSerializable)
			info.AddValue(fields[i] .Name, fields[i] .GetValue(this));
		}

		public RCShopRecord(SerializationInfo info, StreamingContext context) {
			OptimizedAttributes = null;
			ssSTShop = new STShopStructure(null);
			Type objInfo = this.GetType();
			FieldInfo fieldInfo = null;
			fieldInfo = objInfo.GetField("ssSTShop", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssSTShop' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssSTShop = (STShopStructure) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
		}

		public void RecursiveReset() {
			ssSTShop.RecursiveReset();
		}

		public void InternalRecursiveSave() {
			ssSTShop.InternalRecursiveSave();
		}


		public RCShopRecord Duplicate() {
			RCShopRecord t;
			t.ssSTShop = (STShopStructure) this.ssSTShop.Duplicate();
			t.OptimizedAttributes = null;
			return t;
		}

		IRecord IRecord.Duplicate() {
			return Duplicate();
		}

		public void ToXml(Object parent, System.Xml.XmlElement baseElem, String fieldName, int detailLevel) {
			System.Xml.XmlElement recordElem = VarValue.AppendChild(baseElem, "Record");
			if (fieldName != null) {
				VarValue.AppendAttribute(recordElem, "debug.field", fieldName);
			}
			if (detailLevel > 0) {
				ssSTShop.ToXml(this, recordElem, "Shop", detailLevel - 1);
			} else {
				VarValue.AppendDeferredEvaluationElement(recordElem);
			}
		}

		public void EvaluateFields(VarValue variable, Object parent, String baseName, String fields) {
			String head = VarValue.GetHead(fields);
			String tail = VarValue.GetTail(fields);
			variable.Found = false;
			if (head == "shop") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Shop")) variable.Value = ssSTShop; else variable.Optimized = true;
				variable.SetFieldName("shop");
			}
			if (variable.Found && tail != null) variable.EvaluateFields(this, head, tail);
		}

		public bool ChangedAttributeGet(GlobalObjectKey key) {
			throw new Exception("Method not Supported");
		}

		public bool OptimizedAttributeGet(GlobalObjectKey key) {
			throw new Exception("Method not Supported");
		}

		public object AttributeGet(GlobalObjectKey key) {
			if (key == IdShop) {
				return ssSTShop;
			} else {
				throw new Exception("Invalid key");
			}
		}
		public void FillFromOther(IRecord other) {
			if (other == null) return;
			ssSTShop.FillFromOther((IRecord) other.AttributeGet(IdShop));
		}
		public bool IsDefault() {
			RCShopRecord defaultStruct = new RCShopRecord(null);
			if (this.ssSTShop != defaultStruct.ssSTShop) return false;
			return true;
		}
	} // RCShopRecord

	/// <summary>
	/// Structure <code>RCMixedNoteRecord</code>
	/// </summary>
	[Serializable()]
	public partial struct RCMixedNoteRecord: ISerializable, ITypedRecord<RCMixedNoteRecord> {
		internal static readonly GlobalObjectKey IdMixedNote = GlobalObjectKey.Parse("VCaIinWqqPnz_KA+hvtnNg*HHsvNQsv+ES97M2NRuDeqw");

		public static void EnsureInitialized() {}
		[System.Xml.Serialization.XmlElement("MixedNote")]
		public STMixedNoteStructure ssSTMixedNote;


		public static implicit operator STMixedNoteStructure(RCMixedNoteRecord r) {
			return r.ssSTMixedNote;
		}

		public static implicit operator RCMixedNoteRecord(STMixedNoteStructure r) {
			RCMixedNoteRecord res = new RCMixedNoteRecord(null);
			res.ssSTMixedNote = r;
			return res;
		}

		public BitArray OptimizedAttributes;

		public RCMixedNoteRecord(params string[] dummy) {
			OptimizedAttributes = null;
			ssSTMixedNote = new STMixedNoteStructure(null);
		}

		public BitArray[] GetDefaultOptimizedValues() {
			BitArray[] all = new BitArray[1];
			all[0] = null;
			return all;
		}

		public BitArray[] AllOptimizedAttributes {
			set {
				if (value == null) {
				} else {
					ssSTMixedNote.OptimizedAttributes = value[0];
				}
			}
			get {
				BitArray[] all = new BitArray[1];
				all[0] = null;
				return all;
			}
		}

		/// <summary>
		/// Read a record from database
		/// </summary>
		/// <param name="r"> Data base reader</param>
		/// <param name="index"> index</param>
		public void Read(IDataReader r, ref int index) {
			ssSTMixedNote.Read(r, ref index);
		}
		/// <summary>
		/// Read from database
		/// </summary>
		/// <param name="r"> Data reader</param>
		public void ReadDB(IDataReader r) {
			int index = 0;
			Read(r, ref index);
		}

		/// <summary>
		/// Read from record
		/// </summary>
		/// <param name="r"> Record</param>
		public void ReadIM(RCMixedNoteRecord r) {
			this = r;
		}


		public static bool operator == (RCMixedNoteRecord a, RCMixedNoteRecord b) {
			if (a.ssSTMixedNote != b.ssSTMixedNote) return false;
			return true;
		}

		public static bool operator != (RCMixedNoteRecord a, RCMixedNoteRecord b) {
			return !(a==b);
		}

		public override bool Equals(object o) {
			if (o.GetType() != typeof(RCMixedNoteRecord)) return false;
			return (this == (RCMixedNoteRecord) o);
		}

		public override int GetHashCode() {
			try {
				return base.GetHashCode()
				^ ssSTMixedNote.GetHashCode()
				;
			} catch {
				return base.GetHashCode();
			}
		}

		public void GetObjectData(SerializationInfo info, StreamingContext context) {
			Type objInfo = this.GetType();
			FieldInfo[] fields;
			fields = objInfo.GetFields(BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			for (int i = 0; i < fields.Length; i++)
			if (fields[i] .FieldType.IsSerializable)
			info.AddValue(fields[i] .Name, fields[i] .GetValue(this));
		}

		public RCMixedNoteRecord(SerializationInfo info, StreamingContext context) {
			OptimizedAttributes = null;
			ssSTMixedNote = new STMixedNoteStructure(null);
			Type objInfo = this.GetType();
			FieldInfo fieldInfo = null;
			fieldInfo = objInfo.GetField("ssSTMixedNote", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssSTMixedNote' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssSTMixedNote = (STMixedNoteStructure) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
		}

		public void RecursiveReset() {
			ssSTMixedNote.RecursiveReset();
		}

		public void InternalRecursiveSave() {
			ssSTMixedNote.InternalRecursiveSave();
		}


		public RCMixedNoteRecord Duplicate() {
			RCMixedNoteRecord t;
			t.ssSTMixedNote = (STMixedNoteStructure) this.ssSTMixedNote.Duplicate();
			t.OptimizedAttributes = null;
			return t;
		}

		IRecord IRecord.Duplicate() {
			return Duplicate();
		}

		public void ToXml(Object parent, System.Xml.XmlElement baseElem, String fieldName, int detailLevel) {
			System.Xml.XmlElement recordElem = VarValue.AppendChild(baseElem, "Record");
			if (fieldName != null) {
				VarValue.AppendAttribute(recordElem, "debug.field", fieldName);
			}
			if (detailLevel > 0) {
				ssSTMixedNote.ToXml(this, recordElem, "MixedNote", detailLevel - 1);
			} else {
				VarValue.AppendDeferredEvaluationElement(recordElem);
			}
		}

		public void EvaluateFields(VarValue variable, Object parent, String baseName, String fields) {
			String head = VarValue.GetHead(fields);
			String tail = VarValue.GetTail(fields);
			variable.Found = false;
			if (head == "mixednote") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".MixedNote")) variable.Value = ssSTMixedNote; else variable.Optimized = true;
				variable.SetFieldName("mixednote");
			}
			if (variable.Found && tail != null) variable.EvaluateFields(this, head, tail);
		}

		public bool ChangedAttributeGet(GlobalObjectKey key) {
			throw new Exception("Method not Supported");
		}

		public bool OptimizedAttributeGet(GlobalObjectKey key) {
			throw new Exception("Method not Supported");
		}

		public object AttributeGet(GlobalObjectKey key) {
			if (key == IdMixedNote) {
				return ssSTMixedNote;
			} else {
				throw new Exception("Invalid key");
			}
		}
		public void FillFromOther(IRecord other) {
			if (other == null) return;
			ssSTMixedNote.FillFromOther((IRecord) other.AttributeGet(IdMixedNote));
		}
		public bool IsDefault() {
			RCMixedNoteRecord defaultStruct = new RCMixedNoteRecord(null);
			if (this.ssSTMixedNote != defaultStruct.ssSTMixedNote) return false;
			return true;
		}
	} // RCMixedNoteRecord

	/// <summary>
	/// RecordList type <code>RLPartRecordList</code> that represents a record list of <code>Part</code>
	/// </summary>
	[Serializable()]
	public partial class RLPartRecordList: GenericRecordList<RCPartRecord>, IEnumerable, IEnumerator, ISerializable {
		public static void EnsureInitialized() {}

		protected override RCPartRecord GetElementDefaultValue() {
			return new RCPartRecord("");
		}

		public T[] ToArray<T>(Func<RCPartRecord, T> converter) {
			return ToArray(this, converter);
		}

		public static T[] ToArray<T>(RLPartRecordList recordlist, Func<RCPartRecord, T> converter) {
			return InnerToArray(recordlist, converter);
		}
		public static implicit operator RLPartRecordList(RCPartRecord[] array) {
			RLPartRecordList result = new RLPartRecordList();
			result.InnerFromArray(array);
			return result;
		}

		public static RLPartRecordList ToList<T>(T[] array, Func <T, RCPartRecord> converter) {
			RLPartRecordList result = new RLPartRecordList();
			result.InnerFromArray(array, converter);
			return result;
		}

		public static RLPartRecordList FromRestList<T>(RestList<T> restList, Func <T, RCPartRecord> converter) {
			RLPartRecordList result = new RLPartRecordList();
			result.InnerFromRestList(restList, converter);
			return result;
		}
		/// <summary>
		/// Default Constructor
		/// </summary>
		public RLPartRecordList(): base() {
		}

		/// <summary>
		/// Constructor with transaction parameter
		/// </summary>
		/// <param name="trans"> IDbTransaction Parameter</param>
		[Obsolete("Use the Default Constructor and set the Transaction afterwards.")]
		public RLPartRecordList(IDbTransaction trans): base(trans) {
		}

		/// <summary>
		/// Constructor with transaction parameter and alternate read method
		/// </summary>
		/// <param name="trans"> IDbTransaction Parameter</param>
		/// <param name="alternateReadDBMethod"> Alternate Read Method</param>
		[Obsolete("Use the Default Constructor and set the Transaction afterwards.")]
		public RLPartRecordList(IDbTransaction trans, ReadDBMethodDelegate alternateReadDBMethod): this(trans) {
			this.alternateReadDBMethod = alternateReadDBMethod;
		}

		/// <summary>
		/// Constructor declaration for serialization
		/// </summary>
		/// <param name="info"> SerializationInfo</param>
		/// <param name="context"> StreamingContext</param>
		public RLPartRecordList(SerializationInfo info, StreamingContext context): base(info, context) {
		}

		public override BitArray[] GetDefaultOptimizedValues() {
			BitArray[] def = new BitArray[1];
			def[0] = null;
			return def;
		}
		/// <summary>
		/// Create as new list
		/// </summary>
		/// <returns>The new record list</returns>
		protected override OSList<RCPartRecord> NewList() {
			return new RLPartRecordList();
		}


	} // RLPartRecordList

	/// <summary>
	/// RecordList type <code>RLAssemblyRecordList</code> that represents a record list of <code>Assembly</code>
	/// </summary>
	[Serializable()]
	public partial class RLAssemblyRecordList: GenericRecordList<RCAssemblyRecord>, IEnumerable, IEnumerator, ISerializable {
		public static void EnsureInitialized() {}

		protected override RCAssemblyRecord GetElementDefaultValue() {
			return new RCAssemblyRecord("");
		}

		public T[] ToArray<T>(Func<RCAssemblyRecord, T> converter) {
			return ToArray(this, converter);
		}

		public static T[] ToArray<T>(RLAssemblyRecordList recordlist, Func<RCAssemblyRecord, T> converter) {
			return InnerToArray(recordlist, converter);
		}
		public static implicit operator RLAssemblyRecordList(RCAssemblyRecord[] array) {
			RLAssemblyRecordList result = new RLAssemblyRecordList();
			result.InnerFromArray(array);
			return result;
		}

		public static RLAssemblyRecordList ToList<T>(T[] array, Func <T, RCAssemblyRecord> converter) {
			RLAssemblyRecordList result = new RLAssemblyRecordList();
			result.InnerFromArray(array, converter);
			return result;
		}

		public static RLAssemblyRecordList FromRestList<T>(RestList<T> restList, Func <T, RCAssemblyRecord> converter) {
			RLAssemblyRecordList result = new RLAssemblyRecordList();
			result.InnerFromRestList(restList, converter);
			return result;
		}
		/// <summary>
		/// Default Constructor
		/// </summary>
		public RLAssemblyRecordList(): base() {
		}

		/// <summary>
		/// Constructor with transaction parameter
		/// </summary>
		/// <param name="trans"> IDbTransaction Parameter</param>
		[Obsolete("Use the Default Constructor and set the Transaction afterwards.")]
		public RLAssemblyRecordList(IDbTransaction trans): base(trans) {
		}

		/// <summary>
		/// Constructor with transaction parameter and alternate read method
		/// </summary>
		/// <param name="trans"> IDbTransaction Parameter</param>
		/// <param name="alternateReadDBMethod"> Alternate Read Method</param>
		[Obsolete("Use the Default Constructor and set the Transaction afterwards.")]
		public RLAssemblyRecordList(IDbTransaction trans, ReadDBMethodDelegate alternateReadDBMethod): this(trans) {
			this.alternateReadDBMethod = alternateReadDBMethod;
		}

		/// <summary>
		/// Constructor declaration for serialization
		/// </summary>
		/// <param name="info"> SerializationInfo</param>
		/// <param name="context"> StreamingContext</param>
		public RLAssemblyRecordList(SerializationInfo info, StreamingContext context): base(info, context) {
		}

		public override BitArray[] GetDefaultOptimizedValues() {
			BitArray[] def = new BitArray[1];
			def[0] = null;
			return def;
		}
		/// <summary>
		/// Create as new list
		/// </summary>
		/// <returns>The new record list</returns>
		protected override OSList<RCAssemblyRecord> NewList() {
			return new RLAssemblyRecordList();
		}


	} // RLAssemblyRecordList

	/// <summary>
	/// RecordList type <code>RLAddressRecordList</code> that represents a record list of <code>Address</code>
	/// </summary>
	[Serializable()]
	public partial class RLAddressRecordList: GenericRecordList<RCAddressRecord>, IEnumerable, IEnumerator, ISerializable {
		public static void EnsureInitialized() {}

		protected override RCAddressRecord GetElementDefaultValue() {
			return new RCAddressRecord("");
		}

		public T[] ToArray<T>(Func<RCAddressRecord, T> converter) {
			return ToArray(this, converter);
		}

		public static T[] ToArray<T>(RLAddressRecordList recordlist, Func<RCAddressRecord, T> converter) {
			return InnerToArray(recordlist, converter);
		}
		public static implicit operator RLAddressRecordList(RCAddressRecord[] array) {
			RLAddressRecordList result = new RLAddressRecordList();
			result.InnerFromArray(array);
			return result;
		}

		public static RLAddressRecordList ToList<T>(T[] array, Func <T, RCAddressRecord> converter) {
			RLAddressRecordList result = new RLAddressRecordList();
			result.InnerFromArray(array, converter);
			return result;
		}

		public static RLAddressRecordList FromRestList<T>(RestList<T> restList, Func <T, RCAddressRecord> converter) {
			RLAddressRecordList result = new RLAddressRecordList();
			result.InnerFromRestList(restList, converter);
			return result;
		}
		/// <summary>
		/// Default Constructor
		/// </summary>
		public RLAddressRecordList(): base() {
		}

		/// <summary>
		/// Constructor with transaction parameter
		/// </summary>
		/// <param name="trans"> IDbTransaction Parameter</param>
		[Obsolete("Use the Default Constructor and set the Transaction afterwards.")]
		public RLAddressRecordList(IDbTransaction trans): base(trans) {
		}

		/// <summary>
		/// Constructor with transaction parameter and alternate read method
		/// </summary>
		/// <param name="trans"> IDbTransaction Parameter</param>
		/// <param name="alternateReadDBMethod"> Alternate Read Method</param>
		[Obsolete("Use the Default Constructor and set the Transaction afterwards.")]
		public RLAddressRecordList(IDbTransaction trans, ReadDBMethodDelegate alternateReadDBMethod): this(trans) {
			this.alternateReadDBMethod = alternateReadDBMethod;
		}

		/// <summary>
		/// Constructor declaration for serialization
		/// </summary>
		/// <param name="info"> SerializationInfo</param>
		/// <param name="context"> StreamingContext</param>
		public RLAddressRecordList(SerializationInfo info, StreamingContext context): base(info, context) {
		}

		public override BitArray[] GetDefaultOptimizedValues() {
			BitArray[] def = new BitArray[1];
			def[0] = null;
			return def;
		}
		/// <summary>
		/// Create as new list
		/// </summary>
		/// <returns>The new record list</returns>
		protected override OSList<RCAddressRecord> NewList() {
			return new RLAddressRecordList();
		}


	} // RLAddressRecordList

	/// <summary>
	/// RecordList type <code>RLPersonRecordList</code> that represents a record list of <code>Person</code>
	/// </summary>
	[Serializable()]
	public partial class RLPersonRecordList: GenericRecordList<RCPersonRecord>, IEnumerable, IEnumerator, ISerializable {
		public static void EnsureInitialized() {}

		protected override RCPersonRecord GetElementDefaultValue() {
			return new RCPersonRecord("");
		}

		public T[] ToArray<T>(Func<RCPersonRecord, T> converter) {
			return ToArray(this, converter);
		}

		public static T[] ToArray<T>(RLPersonRecordList recordlist, Func<RCPersonRecord, T> converter) {
			return InnerToArray(recordlist, converter);
		}
		public static implicit operator RLPersonRecordList(RCPersonRecord[] array) {
			RLPersonRecordList result = new RLPersonRecordList();
			result.InnerFromArray(array);
			return result;
		}

		public static RLPersonRecordList ToList<T>(T[] array, Func <T, RCPersonRecord> converter) {
			RLPersonRecordList result = new RLPersonRecordList();
			result.InnerFromArray(array, converter);
			return result;
		}

		public static RLPersonRecordList FromRestList<T>(RestList<T> restList, Func <T, RCPersonRecord> converter) {
			RLPersonRecordList result = new RLPersonRecordList();
			result.InnerFromRestList(restList, converter);
			return result;
		}
		/// <summary>
		/// Default Constructor
		/// </summary>
		public RLPersonRecordList(): base() {
		}

		/// <summary>
		/// Constructor with transaction parameter
		/// </summary>
		/// <param name="trans"> IDbTransaction Parameter</param>
		[Obsolete("Use the Default Constructor and set the Transaction afterwards.")]
		public RLPersonRecordList(IDbTransaction trans): base(trans) {
		}

		/// <summary>
		/// Constructor with transaction parameter and alternate read method
		/// </summary>
		/// <param name="trans"> IDbTransaction Parameter</param>
		/// <param name="alternateReadDBMethod"> Alternate Read Method</param>
		[Obsolete("Use the Default Constructor and set the Transaction afterwards.")]
		public RLPersonRecordList(IDbTransaction trans, ReadDBMethodDelegate alternateReadDBMethod): this(trans) {
			this.alternateReadDBMethod = alternateReadDBMethod;
		}

		/// <summary>
		/// Constructor declaration for serialization
		/// </summary>
		/// <param name="info"> SerializationInfo</param>
		/// <param name="context"> StreamingContext</param>
		public RLPersonRecordList(SerializationInfo info, StreamingContext context): base(info, context) {
		}

		public override BitArray[] GetDefaultOptimizedValues() {
			BitArray[] def = new BitArray[1];
			def[0] = null;
			return def;
		}
		/// <summary>
		/// Create as new list
		/// </summary>
		/// <returns>The new record list</returns>
		protected override OSList<RCPersonRecord> NewList() {
			return new RLPersonRecordList();
		}


	} // RLPersonRecordList

	/// <summary>
	/// RecordList type <code>RLShopRecordList</code> that represents a record list of <code>Shop</code>
	/// </summary>
	[Serializable()]
	public partial class RLShopRecordList: GenericRecordList<RCShopRecord>, IEnumerable, IEnumerator, ISerializable {
		public static void EnsureInitialized() {}

		protected override RCShopRecord GetElementDefaultValue() {
			return new RCShopRecord("");
		}

		public T[] ToArray<T>(Func<RCShopRecord, T> converter) {
			return ToArray(this, converter);
		}

		public static T[] ToArray<T>(RLShopRecordList recordlist, Func<RCShopRecord, T> converter) {
			return InnerToArray(recordlist, converter);
		}
		public static implicit operator RLShopRecordList(RCShopRecord[] array) {
			RLShopRecordList result = new RLShopRecordList();
			result.InnerFromArray(array);
			return result;
		}

		public static RLShopRecordList ToList<T>(T[] array, Func <T, RCShopRecord> converter) {
			RLShopRecordList result = new RLShopRecordList();
			result.InnerFromArray(array, converter);
			return result;
		}

		public static RLShopRecordList FromRestList<T>(RestList<T> restList, Func <T, RCShopRecord> converter) {
			RLShopRecordList result = new RLShopRecordList();
			result.InnerFromRestList(restList, converter);
			return result;
		}
		/// <summary>
		/// Default Constructor
		/// </summary>
		public RLShopRecordList(): base() {
		}

		/// <summary>
		/// Constructor with transaction parameter
		/// </summary>
		/// <param name="trans"> IDbTransaction Parameter</param>
		[Obsolete("Use the Default Constructor and set the Transaction afterwards.")]
		public RLShopRecordList(IDbTransaction trans): base(trans) {
		}

		/// <summary>
		/// Constructor with transaction parameter and alternate read method
		/// </summary>
		/// <param name="trans"> IDbTransaction Parameter</param>
		/// <param name="alternateReadDBMethod"> Alternate Read Method</param>
		[Obsolete("Use the Default Constructor and set the Transaction afterwards.")]
		public RLShopRecordList(IDbTransaction trans, ReadDBMethodDelegate alternateReadDBMethod): this(trans) {
			this.alternateReadDBMethod = alternateReadDBMethod;
		}

		/// <summary>
		/// Constructor declaration for serialization
		/// </summary>
		/// <param name="info"> SerializationInfo</param>
		/// <param name="context"> StreamingContext</param>
		public RLShopRecordList(SerializationInfo info, StreamingContext context): base(info, context) {
		}

		public override BitArray[] GetDefaultOptimizedValues() {
			BitArray[] def = new BitArray[1];
			def[0] = null;
			return def;
		}
		/// <summary>
		/// Create as new list
		/// </summary>
		/// <returns>The new record list</returns>
		protected override OSList<RCShopRecord> NewList() {
			return new RLShopRecordList();
		}


	} // RLShopRecordList

	/// <summary>
	/// RecordList type <code>RLMixedNoteRecordList</code> that represents a record list of <code>MixedNote</code>
	/// </summary>
	[Serializable()]
	public partial class RLMixedNoteRecordList: GenericRecordList<RCMixedNoteRecord>, IEnumerable, IEnumerator, ISerializable {
		public static void EnsureInitialized() {}

		protected override RCMixedNoteRecord GetElementDefaultValue() {
			return new RCMixedNoteRecord("");
		}

		public T[] ToArray<T>(Func<RCMixedNoteRecord, T> converter) {
			return ToArray(this, converter);
		}

		public static T[] ToArray<T>(RLMixedNoteRecordList recordlist, Func<RCMixedNoteRecord, T> converter) {
			return InnerToArray(recordlist, converter);
		}
		public static implicit operator RLMixedNoteRecordList(RCMixedNoteRecord[] array) {
			RLMixedNoteRecordList result = new RLMixedNoteRecordList();
			result.InnerFromArray(array);
			return result;
		}

		public static RLMixedNoteRecordList ToList<T>(T[] array, Func <T, RCMixedNoteRecord> converter) {
			RLMixedNoteRecordList result = new RLMixedNoteRecordList();
			result.InnerFromArray(array, converter);
			return result;
		}

		public static RLMixedNoteRecordList FromRestList<T>(RestList<T> restList, Func <T, RCMixedNoteRecord> converter) {
			RLMixedNoteRecordList result = new RLMixedNoteRecordList();
			result.InnerFromRestList(restList, converter);
			return result;
		}
		/// <summary>
		/// Default Constructor
		/// </summary>
		public RLMixedNoteRecordList(): base() {
		}

		/// <summary>
		/// Constructor with transaction parameter
		/// </summary>
		/// <param name="trans"> IDbTransaction Parameter</param>
		[Obsolete("Use the Default Constructor and set the Transaction afterwards.")]
		public RLMixedNoteRecordList(IDbTransaction trans): base(trans) {
		}

		/// <summary>
		/// Constructor with transaction parameter and alternate read method
		/// </summary>
		/// <param name="trans"> IDbTransaction Parameter</param>
		/// <param name="alternateReadDBMethod"> Alternate Read Method</param>
		[Obsolete("Use the Default Constructor and set the Transaction afterwards.")]
		public RLMixedNoteRecordList(IDbTransaction trans, ReadDBMethodDelegate alternateReadDBMethod): this(trans) {
			this.alternateReadDBMethod = alternateReadDBMethod;
		}

		/// <summary>
		/// Constructor declaration for serialization
		/// </summary>
		/// <param name="info"> SerializationInfo</param>
		/// <param name="context"> StreamingContext</param>
		public RLMixedNoteRecordList(SerializationInfo info, StreamingContext context): base(info, context) {
		}

		public override BitArray[] GetDefaultOptimizedValues() {
			BitArray[] def = new BitArray[1];
			def[0] = null;
			return def;
		}
		/// <summary>
		/// Create as new list
		/// </summary>
		/// <returns>The new record list</returns>
		protected override OSList<RCMixedNoteRecord> NewList() {
			return new RLMixedNoteRecordList();
		}


	} // RLMixedNoteRecordList

	/// <summary>
	/// Structure <code>STLedgerStructure</code> that represents the Service Studio structure
	///  <code>Ledger</code> <p> Description: An entity-typed record attribute (Main: Invoice) and an entity-typed list attribute (Invoices: Invoice List), each holding the entity record itself (ENInvoiceEntityRecord).</p>
	/// </summary>
	[Serializable()]
	public partial struct STLedgerStructure: ISerializable, ITypedRecord<STLedgerStructure>, ISimpleRecord {
		internal static readonly GlobalObjectKey IdLabel = GlobalObjectKey.Parse("VCaIinWqqPnz_KA+hvtnNg*LJR2iuNKCybwbFlBm4cNiQ");
		internal static readonly GlobalObjectKey IdMain = GlobalObjectKey.Parse("VCaIinWqqPnz_KA+hvtnNg*ERZbnK6kJ2TrXSYt51wdew");
		internal static readonly GlobalObjectKey IdInvoices = GlobalObjectKey.Parse("VCaIinWqqPnz_KA+hvtnNg*pTJJIBiKINsllqX008TIuQ");

		public static void EnsureInitialized() {}
		[System.Xml.Serialization.XmlElement("Label")]
		public string ssLabel;

		[System.Xml.Serialization.XmlElement("Main")]
		public ENInvoiceEntityRecord ssMain;

		[System.Xml.Serialization.XmlElement("Invoices")]
		public RLInvoiceList ssInvoices;


		public BitArray OptimizedAttributes;

		public STLedgerStructure(params string[] dummy) {
			OptimizedAttributes = null;
			ssLabel = "";
			ssMain = new ENInvoiceEntityRecord(null);
			ssInvoices = new RLInvoiceList();
		}

		public BitArray[] GetDefaultOptimizedValues() {
			BitArray[] all = new BitArray[1];
			all[0] = null;
			return all;
		}

		public BitArray[] AllOptimizedAttributes {
			set {
				if (value == null) {
				} else {
					ssMain.OptimizedAttributes = value[0];
				}
			}
			get {
				BitArray[] all = new BitArray[1];
				all[0] = null;
				return all;
			}
		}

		/// <summary>
		/// Read a record from database
		/// </summary>
		/// <param name="r"> Data base reader</param>
		/// <param name="index"> index</param>
		public void Read(IDataReader r, ref int index) {
			ssLabel = r.ReadText(index++, "Ledger.Label", "");
		}
		/// <summary>
		/// Read from database
		/// </summary>
		/// <param name="r"> Data reader</param>
		public void ReadDB(IDataReader r) {
			int index = 0;
			Read(r, ref index);
		}

		/// <summary>
		/// Read from record
		/// </summary>
		/// <param name="r"> Record</param>
		public void ReadIM(STLedgerStructure r) {
			this = r;
		}


		public static bool operator == (STLedgerStructure a, STLedgerStructure b) {
			if (a.ssLabel != b.ssLabel) return false;
			if (a.ssMain != b.ssMain) return false;
			if (a.ssInvoices != b.ssInvoices) return false;
			return true;
		}

		public static bool operator != (STLedgerStructure a, STLedgerStructure b) {
			return !(a==b);
		}

		public override bool Equals(object o) {
			if (o.GetType() != typeof(STLedgerStructure)) return false;
			return (this == (STLedgerStructure) o);
		}

		public override int GetHashCode() {
			try {
				return base.GetHashCode()
				^ ssLabel.GetHashCode()
				^ ssMain.GetHashCode()
				^ ssInvoices.GetHashCode()
				;
			} catch {
				return base.GetHashCode();
			}
		}

		public void GetObjectData(SerializationInfo info, StreamingContext context) {
			Type objInfo = this.GetType();
			FieldInfo[] fields;
			fields = objInfo.GetFields(BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			for (int i = 0; i < fields.Length; i++)
			if (fields[i] .FieldType.IsSerializable)
			info.AddValue(fields[i] .Name, fields[i] .GetValue(this));
		}

		public STLedgerStructure(SerializationInfo info, StreamingContext context) {
			OptimizedAttributes = null;
			ssLabel = "";
			ssMain = new ENInvoiceEntityRecord(null);
			ssInvoices = new RLInvoiceList();
			Type objInfo = this.GetType();
			FieldInfo fieldInfo = null;
			fieldInfo = objInfo.GetField("ssLabel", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssLabel' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssLabel = (string) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("ssMain", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssMain' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssMain = (ENInvoiceEntityRecord) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("ssInvoices", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssInvoices' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssInvoices = (RLInvoiceList) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
		}

		public void RecursiveReset() {
			ssMain.RecursiveReset();
			ssInvoices.RecursiveReset();
		}

		public void InternalRecursiveSave() {
			ssMain.InternalRecursiveSave();
			ssInvoices.InternalRecursiveSave();
		}


		public STLedgerStructure Duplicate() {
			STLedgerStructure t;
			t.ssLabel = this.ssLabel;
			t.ssMain = (ENInvoiceEntityRecord) this.ssMain.Duplicate();
			t.ssInvoices = (RLInvoiceList) this.ssInvoices.Duplicate();
			t.OptimizedAttributes = null;
			return t;
		}

		IRecord IRecord.Duplicate() {
			return Duplicate();
		}

		public void ToXml(Object parent, System.Xml.XmlElement baseElem, String fieldName, int detailLevel) {
			System.Xml.XmlElement recordElem = VarValue.AppendChild(baseElem, "Structure");
			if (fieldName != null) {
				VarValue.AppendAttribute(recordElem, "debug.field", fieldName);
				fieldName = fieldName.ToLowerInvariant();
			}
			if (detailLevel > 0) {
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".Label")) VarValue.AppendAttribute(recordElem, "Label", ssLabel, detailLevel, TypeKind.Text); else VarValue.AppendOptimizedAttribute(recordElem, "Label");
				ssMain.ToXml(this, recordElem, "Main", detailLevel - 1);
				ssInvoices.ToXml(this, recordElem, "Invoices", detailLevel - 1);
			} else {
				VarValue.AppendDeferredEvaluationElement(recordElem);
			}
		}

		public void EvaluateFields(VarValue variable, Object parent, String baseName, String fields) {
			String head = VarValue.GetHead(fields);
			String tail = VarValue.GetTail(fields);
			variable.Found = false;
			if (head == "label") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Label")) variable.Value = ssLabel; else variable.Optimized = true;
			} else if (head == "main") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Main")) variable.Value = ssMain; else variable.Optimized = true;
				variable.SetFieldName("main");
			} else if (head == "invoices") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Invoices")) variable.Value = ssInvoices; else variable.Optimized = true;
				variable.SetFieldName("invoices");
			}
			if (variable.Found && tail != null) variable.EvaluateFields(this, head, tail);
		}

		public bool ChangedAttributeGet(GlobalObjectKey key) {
			throw new Exception("Method not Supported");
		}

		public bool OptimizedAttributeGet(GlobalObjectKey key) {
			throw new Exception("Method not Supported");
		}

		public object AttributeGet(GlobalObjectKey key) {
			if (key == IdLabel) {
				return ssLabel;
			} else if (key == IdMain) {
				return ssMain;
			} else if (key == IdInvoices) {
				return ssInvoices;
			} else {
				throw new Exception("Invalid key");
			}
		}
		public void FillFromOther(IRecord other) {
			if (other == null) return;
			ssLabel = (string) other.AttributeGet(IdLabel);
			ssMain.FillFromOther((IRecord) other.AttributeGet(IdMain));
			ssInvoices = new RLInvoiceList();
			ssInvoices.FillFromOther((IOSList) other.AttributeGet(IdInvoices));
		}
		public bool IsDefault() {
			STLedgerStructure defaultStruct = new STLedgerStructure(null);
			if (this.ssLabel != defaultStruct.ssLabel) return false;
			if (this.ssMain != defaultStruct.ssMain) return false;
			if (this.ssInvoices != null && this.ssInvoices.Length != 0) return false;
			return true;
		}
	} // STLedgerStructure

	/// <summary>
	/// Structure <code>RCLedgerRecord</code>
	/// </summary>
	[Serializable()]
	public partial struct RCLedgerRecord: ISerializable, ITypedRecord<RCLedgerRecord> {
		internal static readonly GlobalObjectKey IdLedger = GlobalObjectKey.Parse("VCaIinWqqPnz_KA+hvtnNg*YJkG6Dv4eCFEjXZJfxaRYQ");

		public static void EnsureInitialized() {}
		[System.Xml.Serialization.XmlElement("Ledger")]
		public STLedgerStructure ssSTLedger;


		public static implicit operator STLedgerStructure(RCLedgerRecord r) {
			return r.ssSTLedger;
		}

		public static implicit operator RCLedgerRecord(STLedgerStructure r) {
			RCLedgerRecord res = new RCLedgerRecord(null);
			res.ssSTLedger = r;
			return res;
		}

		public BitArray OptimizedAttributes;

		public RCLedgerRecord(params string[] dummy) {
			OptimizedAttributes = null;
			ssSTLedger = new STLedgerStructure(null);
		}

		public BitArray[] GetDefaultOptimizedValues() {
			BitArray[] all = new BitArray[1];
			all[0] = null;
			return all;
		}

		public BitArray[] AllOptimizedAttributes {
			set {
				if (value == null) {
				} else {
					ssSTLedger.OptimizedAttributes = value[0];
				}
			}
			get {
				BitArray[] all = new BitArray[1];
				all[0] = null;
				return all;
			}
		}

		/// <summary>
		/// Read a record from database
		/// </summary>
		/// <param name="r"> Data base reader</param>
		/// <param name="index"> index</param>
		public void Read(IDataReader r, ref int index) {
			ssSTLedger.Read(r, ref index);
		}
		/// <summary>
		/// Read from database
		/// </summary>
		/// <param name="r"> Data reader</param>
		public void ReadDB(IDataReader r) {
			int index = 0;
			Read(r, ref index);
		}

		/// <summary>
		/// Read from record
		/// </summary>
		/// <param name="r"> Record</param>
		public void ReadIM(RCLedgerRecord r) {
			this = r;
		}


		public static bool operator == (RCLedgerRecord a, RCLedgerRecord b) {
			if (a.ssSTLedger != b.ssSTLedger) return false;
			return true;
		}

		public static bool operator != (RCLedgerRecord a, RCLedgerRecord b) {
			return !(a==b);
		}

		public override bool Equals(object o) {
			if (o.GetType() != typeof(RCLedgerRecord)) return false;
			return (this == (RCLedgerRecord) o);
		}

		public override int GetHashCode() {
			try {
				return base.GetHashCode()
				^ ssSTLedger.GetHashCode()
				;
			} catch {
				return base.GetHashCode();
			}
		}

		public void GetObjectData(SerializationInfo info, StreamingContext context) {
			Type objInfo = this.GetType();
			FieldInfo[] fields;
			fields = objInfo.GetFields(BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			for (int i = 0; i < fields.Length; i++)
			if (fields[i] .FieldType.IsSerializable)
			info.AddValue(fields[i] .Name, fields[i] .GetValue(this));
		}

		public RCLedgerRecord(SerializationInfo info, StreamingContext context) {
			OptimizedAttributes = null;
			ssSTLedger = new STLedgerStructure(null);
			Type objInfo = this.GetType();
			FieldInfo fieldInfo = null;
			fieldInfo = objInfo.GetField("ssSTLedger", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssSTLedger' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssSTLedger = (STLedgerStructure) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
		}

		public void RecursiveReset() {
			ssSTLedger.RecursiveReset();
		}

		public void InternalRecursiveSave() {
			ssSTLedger.InternalRecursiveSave();
		}


		public RCLedgerRecord Duplicate() {
			RCLedgerRecord t;
			t.ssSTLedger = (STLedgerStructure) this.ssSTLedger.Duplicate();
			t.OptimizedAttributes = null;
			return t;
		}

		IRecord IRecord.Duplicate() {
			return Duplicate();
		}

		public void ToXml(Object parent, System.Xml.XmlElement baseElem, String fieldName, int detailLevel) {
			System.Xml.XmlElement recordElem = VarValue.AppendChild(baseElem, "Record");
			if (fieldName != null) {
				VarValue.AppendAttribute(recordElem, "debug.field", fieldName);
			}
			if (detailLevel > 0) {
				ssSTLedger.ToXml(this, recordElem, "Ledger", detailLevel - 1);
			} else {
				VarValue.AppendDeferredEvaluationElement(recordElem);
			}
		}

		public void EvaluateFields(VarValue variable, Object parent, String baseName, String fields) {
			String head = VarValue.GetHead(fields);
			String tail = VarValue.GetTail(fields);
			variable.Found = false;
			if (head == "ledger") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Ledger")) variable.Value = ssSTLedger; else variable.Optimized = true;
				variable.SetFieldName("ledger");
			}
			if (variable.Found && tail != null) variable.EvaluateFields(this, head, tail);
		}

		public bool ChangedAttributeGet(GlobalObjectKey key) {
			throw new Exception("Method not Supported");
		}

		public bool OptimizedAttributeGet(GlobalObjectKey key) {
			throw new Exception("Method not Supported");
		}

		public object AttributeGet(GlobalObjectKey key) {
			if (key == IdLedger) {
				return ssSTLedger;
			} else {
				throw new Exception("Invalid key");
			}
		}
		public void FillFromOther(IRecord other) {
			if (other == null) return;
			ssSTLedger.FillFromOther((IRecord) other.AttributeGet(IdLedger));
		}
		public bool IsDefault() {
			RCLedgerRecord defaultStruct = new RCLedgerRecord(null);
			if (this.ssSTLedger != defaultStruct.ssSTLedger) return false;
			return true;
		}
	} // RCLedgerRecord

	/// <summary>
	/// RecordList type <code>RLLedgerRecordList</code> that represents a record list of <code>Ledger</code>
	/// </summary>
	[Serializable()]
	public partial class RLLedgerRecordList: GenericRecordList<RCLedgerRecord>, IEnumerable, IEnumerator, ISerializable {
		public static void EnsureInitialized() {}

		protected override RCLedgerRecord GetElementDefaultValue() {
			return new RCLedgerRecord("");
		}

		public T[] ToArray<T>(Func<RCLedgerRecord, T> converter) {
			return ToArray(this, converter);
		}

		public static T[] ToArray<T>(RLLedgerRecordList recordlist, Func<RCLedgerRecord, T> converter) {
			return InnerToArray(recordlist, converter);
		}
		public static implicit operator RLLedgerRecordList(RCLedgerRecord[] array) {
			RLLedgerRecordList result = new RLLedgerRecordList();
			result.InnerFromArray(array);
			return result;
		}

		public static RLLedgerRecordList ToList<T>(T[] array, Func <T, RCLedgerRecord> converter) {
			RLLedgerRecordList result = new RLLedgerRecordList();
			result.InnerFromArray(array, converter);
			return result;
		}

		public static RLLedgerRecordList FromRestList<T>(RestList<T> restList, Func <T, RCLedgerRecord> converter) {
			RLLedgerRecordList result = new RLLedgerRecordList();
			result.InnerFromRestList(restList, converter);
			return result;
		}
		/// <summary>
		/// Default Constructor
		/// </summary>
		public RLLedgerRecordList(): base() {
		}

		/// <summary>
		/// Constructor with transaction parameter
		/// </summary>
		/// <param name="trans"> IDbTransaction Parameter</param>
		[Obsolete("Use the Default Constructor and set the Transaction afterwards.")]
		public RLLedgerRecordList(IDbTransaction trans): base(trans) {
		}

		/// <summary>
		/// Constructor with transaction parameter and alternate read method
		/// </summary>
		/// <param name="trans"> IDbTransaction Parameter</param>
		/// <param name="alternateReadDBMethod"> Alternate Read Method</param>
		[Obsolete("Use the Default Constructor and set the Transaction afterwards.")]
		public RLLedgerRecordList(IDbTransaction trans, ReadDBMethodDelegate alternateReadDBMethod): this(trans) {
			this.alternateReadDBMethod = alternateReadDBMethod;
		}

		/// <summary>
		/// Constructor declaration for serialization
		/// </summary>
		/// <param name="info"> SerializationInfo</param>
		/// <param name="context"> StreamingContext</param>
		public RLLedgerRecordList(SerializationInfo info, StreamingContext context): base(info, context) {
		}

		public override BitArray[] GetDefaultOptimizedValues() {
			BitArray[] def = new BitArray[1];
			def[0] = null;
			return def;
		}
		/// <summary>
		/// Create as new list
		/// </summary>
		/// <returns>The new record list</returns>
		protected override OSList<RCLedgerRecord> NewList() {
			return new RLLedgerRecordList();
		}


	} // RLLedgerRecordList

	/// <summary>
	/// Structure <code>STMeasuredStructure</code> that represents the Service Studio structure
	///  <code>Measured</code> <p> Description: Lists of basic types other than Text: an Integer List (Counts) and a Decimal List (Amounts).</p>
	/// </summary>
	[Serializable()]
	public partial struct STMeasuredStructure: ISerializable, ITypedRecord<STMeasuredStructure>, ISimpleRecord {
		internal static readonly GlobalObjectKey IdLabel = GlobalObjectKey.Parse("VCaIinWqqPnz_KA+hvtnNg*mwnV9Mok5cFLLawOMA1hZQ");
		internal static readonly GlobalObjectKey IdCounts = GlobalObjectKey.Parse("VCaIinWqqPnz_KA+hvtnNg*Fvg8dy_llFm29wgUX+F43g");
		internal static readonly GlobalObjectKey IdAmounts = GlobalObjectKey.Parse("VCaIinWqqPnz_KA+hvtnNg*hDHLHwg4SGwtbdQzzBBi5Q");

		public static void EnsureInitialized() {}
		[System.Xml.Serialization.XmlElement("Label")]
		public string ssLabel;

		[System.Xml.Serialization.XmlElement("Counts")]
		public BasicTypeList<int> ssCounts;

		[System.Xml.Serialization.XmlElement("Amounts")]
		public BasicTypeList<decimal> ssAmounts;


		public BitArray OptimizedAttributes;

		public STMeasuredStructure(params string[] dummy) {
			OptimizedAttributes = null;
			ssLabel = "";
			ssCounts = new BasicTypeList<int>();
			ssAmounts = new BasicTypeList<decimal>();
		}

		public BitArray[] GetDefaultOptimizedValues() {
			BitArray[] all = new BitArray[0];
			return all;
		}

		public BitArray[] AllOptimizedAttributes {
			set {
				if (value == null) {
				} else {
				}
			}
			get {
				BitArray[] all = new BitArray[0];
				return all;
			}
		}

		/// <summary>
		/// Read a record from database
		/// </summary>
		/// <param name="r"> Data base reader</param>
		/// <param name="index"> index</param>
		public void Read(IDataReader r, ref int index) {
			ssLabel = r.ReadText(index++, "Measured.Label", "");
		}
		/// <summary>
		/// Read from database
		/// </summary>
		/// <param name="r"> Data reader</param>
		public void ReadDB(IDataReader r) {
			int index = 0;
			Read(r, ref index);
		}

		/// <summary>
		/// Read from record
		/// </summary>
		/// <param name="r"> Record</param>
		public void ReadIM(STMeasuredStructure r) {
			this = r;
		}


		public static bool operator == (STMeasuredStructure a, STMeasuredStructure b) {
			if (a.ssLabel != b.ssLabel) return false;
			if (a.ssCounts != b.ssCounts) return false;
			if (a.ssAmounts != b.ssAmounts) return false;
			return true;
		}

		public static bool operator != (STMeasuredStructure a, STMeasuredStructure b) {
			return !(a==b);
		}

		public override bool Equals(object o) {
			if (o.GetType() != typeof(STMeasuredStructure)) return false;
			return (this == (STMeasuredStructure) o);
		}

		public override int GetHashCode() {
			try {
				return base.GetHashCode()
				^ ssLabel.GetHashCode()
				^ ssCounts.GetHashCode()
				^ ssAmounts.GetHashCode()
				;
			} catch {
				return base.GetHashCode();
			}
		}

		public void GetObjectData(SerializationInfo info, StreamingContext context) {
			Type objInfo = this.GetType();
			FieldInfo[] fields;
			fields = objInfo.GetFields(BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			for (int i = 0; i < fields.Length; i++)
			if (fields[i] .FieldType.IsSerializable)
			info.AddValue(fields[i] .Name, fields[i] .GetValue(this));
		}

		public STMeasuredStructure(SerializationInfo info, StreamingContext context) {
			OptimizedAttributes = null;
			ssLabel = "";
			ssCounts = new BasicTypeList<int>();
			ssAmounts = new BasicTypeList<decimal>();
			Type objInfo = this.GetType();
			FieldInfo fieldInfo = null;
			fieldInfo = objInfo.GetField("ssLabel", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssLabel' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssLabel = (string) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("ssCounts", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssCounts' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssCounts = (BasicTypeList<int>) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("ssAmounts", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssAmounts' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssAmounts = (BasicTypeList<decimal>) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
		}

		public void RecursiveReset() {
			ssCounts.RecursiveReset();
			ssAmounts.RecursiveReset();
		}

		public void InternalRecursiveSave() {
			ssCounts.InternalRecursiveSave();
			ssAmounts.InternalRecursiveSave();
		}


		public STMeasuredStructure Duplicate() {
			STMeasuredStructure t;
			t.ssLabel = this.ssLabel;
			t.ssCounts = (BasicTypeList<int>) this.ssCounts.Duplicate();
			t.ssAmounts = (BasicTypeList<decimal>) this.ssAmounts.Duplicate();
			t.OptimizedAttributes = null;
			return t;
		}

		IRecord IRecord.Duplicate() {
			return Duplicate();
		}

		public void ToXml(Object parent, System.Xml.XmlElement baseElem, String fieldName, int detailLevel) {
			System.Xml.XmlElement recordElem = VarValue.AppendChild(baseElem, "Structure");
			if (fieldName != null) {
				VarValue.AppendAttribute(recordElem, "debug.field", fieldName);
				fieldName = fieldName.ToLowerInvariant();
			}
			if (detailLevel > 0) {
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".Label")) VarValue.AppendAttribute(recordElem, "Label", ssLabel, detailLevel, TypeKind.Text); else VarValue.AppendOptimizedAttribute(recordElem, "Label");
				ssCounts.ToXml(this, recordElem, "Counts", detailLevel - 1);
				ssAmounts.ToXml(this, recordElem, "Amounts", detailLevel - 1);
			} else {
				VarValue.AppendDeferredEvaluationElement(recordElem);
			}
		}

		public void EvaluateFields(VarValue variable, Object parent, String baseName, String fields) {
			String head = VarValue.GetHead(fields);
			String tail = VarValue.GetTail(fields);
			variable.Found = false;
			if (head == "label") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Label")) variable.Value = ssLabel; else variable.Optimized = true;
			} else if (head == "counts") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Counts")) variable.Value = ssCounts; else variable.Optimized = true;
				variable.SetFieldName("counts");
			} else if (head == "amounts") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Amounts")) variable.Value = ssAmounts; else variable.Optimized = true;
				variable.SetFieldName("amounts");
			}
			if (variable.Found && tail != null) variable.EvaluateFields(this, head, tail);
		}

		public bool ChangedAttributeGet(GlobalObjectKey key) {
			throw new Exception("Method not Supported");
		}

		public bool OptimizedAttributeGet(GlobalObjectKey key) {
			throw new Exception("Method not Supported");
		}

		public object AttributeGet(GlobalObjectKey key) {
			if (key == IdLabel) {
				return ssLabel;
			} else if (key == IdCounts) {
				return ssCounts;
			} else if (key == IdAmounts) {
				return ssAmounts;
			} else {
				throw new Exception("Invalid key");
			}
		}
		public void FillFromOther(IRecord other) {
			if (other == null) return;
			ssLabel = (string) other.AttributeGet(IdLabel);
			ssCounts = new BasicTypeList<int>();
			ssCounts.FillFromOther((IOSList) other.AttributeGet(IdCounts));
			ssAmounts = new BasicTypeList<decimal>();
			ssAmounts.FillFromOther((IOSList) other.AttributeGet(IdAmounts));
		}
		public bool IsDefault() {
			STMeasuredStructure defaultStruct = new STMeasuredStructure(null);
			if (this.ssLabel != defaultStruct.ssLabel) return false;
			if (this.ssCounts != null && this.ssCounts.Length != 0) return false;
			if (this.ssAmounts != null && this.ssAmounts.Length != 0) return false;
			return true;
		}
	} // STMeasuredStructure

	/// <summary>
	/// Structure <code>RCMeasuredRecord</code>
	/// </summary>
	[Serializable()]
	public partial struct RCMeasuredRecord: ISerializable, ITypedRecord<RCMeasuredRecord> {
		internal static readonly GlobalObjectKey IdMeasured = GlobalObjectKey.Parse("VCaIinWqqPnz_KA+hvtnNg*yPaqMUfU_nvZdJKdVc5F1w");

		public static void EnsureInitialized() {}
		[System.Xml.Serialization.XmlElement("Measured")]
		public STMeasuredStructure ssSTMeasured;


		public static implicit operator STMeasuredStructure(RCMeasuredRecord r) {
			return r.ssSTMeasured;
		}

		public static implicit operator RCMeasuredRecord(STMeasuredStructure r) {
			RCMeasuredRecord res = new RCMeasuredRecord(null);
			res.ssSTMeasured = r;
			return res;
		}

		public BitArray OptimizedAttributes;

		public RCMeasuredRecord(params string[] dummy) {
			OptimizedAttributes = null;
			ssSTMeasured = new STMeasuredStructure(null);
		}

		public BitArray[] GetDefaultOptimizedValues() {
			BitArray[] all = new BitArray[1];
			all[0] = null;
			return all;
		}

		public BitArray[] AllOptimizedAttributes {
			set {
				if (value == null) {
				} else {
					ssSTMeasured.OptimizedAttributes = value[0];
				}
			}
			get {
				BitArray[] all = new BitArray[1];
				all[0] = null;
				return all;
			}
		}

		/// <summary>
		/// Read a record from database
		/// </summary>
		/// <param name="r"> Data base reader</param>
		/// <param name="index"> index</param>
		public void Read(IDataReader r, ref int index) {
			ssSTMeasured.Read(r, ref index);
		}
		/// <summary>
		/// Read from database
		/// </summary>
		/// <param name="r"> Data reader</param>
		public void ReadDB(IDataReader r) {
			int index = 0;
			Read(r, ref index);
		}

		/// <summary>
		/// Read from record
		/// </summary>
		/// <param name="r"> Record</param>
		public void ReadIM(RCMeasuredRecord r) {
			this = r;
		}


		public static bool operator == (RCMeasuredRecord a, RCMeasuredRecord b) {
			if (a.ssSTMeasured != b.ssSTMeasured) return false;
			return true;
		}

		public static bool operator != (RCMeasuredRecord a, RCMeasuredRecord b) {
			return !(a==b);
		}

		public override bool Equals(object o) {
			if (o.GetType() != typeof(RCMeasuredRecord)) return false;
			return (this == (RCMeasuredRecord) o);
		}

		public override int GetHashCode() {
			try {
				return base.GetHashCode()
				^ ssSTMeasured.GetHashCode()
				;
			} catch {
				return base.GetHashCode();
			}
		}

		public void GetObjectData(SerializationInfo info, StreamingContext context) {
			Type objInfo = this.GetType();
			FieldInfo[] fields;
			fields = objInfo.GetFields(BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			for (int i = 0; i < fields.Length; i++)
			if (fields[i] .FieldType.IsSerializable)
			info.AddValue(fields[i] .Name, fields[i] .GetValue(this));
		}

		public RCMeasuredRecord(SerializationInfo info, StreamingContext context) {
			OptimizedAttributes = null;
			ssSTMeasured = new STMeasuredStructure(null);
			Type objInfo = this.GetType();
			FieldInfo fieldInfo = null;
			fieldInfo = objInfo.GetField("ssSTMeasured", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssSTMeasured' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssSTMeasured = (STMeasuredStructure) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
		}

		public void RecursiveReset() {
			ssSTMeasured.RecursiveReset();
		}

		public void InternalRecursiveSave() {
			ssSTMeasured.InternalRecursiveSave();
		}


		public RCMeasuredRecord Duplicate() {
			RCMeasuredRecord t;
			t.ssSTMeasured = (STMeasuredStructure) this.ssSTMeasured.Duplicate();
			t.OptimizedAttributes = null;
			return t;
		}

		IRecord IRecord.Duplicate() {
			return Duplicate();
		}

		public void ToXml(Object parent, System.Xml.XmlElement baseElem, String fieldName, int detailLevel) {
			System.Xml.XmlElement recordElem = VarValue.AppendChild(baseElem, "Record");
			if (fieldName != null) {
				VarValue.AppendAttribute(recordElem, "debug.field", fieldName);
			}
			if (detailLevel > 0) {
				ssSTMeasured.ToXml(this, recordElem, "Measured", detailLevel - 1);
			} else {
				VarValue.AppendDeferredEvaluationElement(recordElem);
			}
		}

		public void EvaluateFields(VarValue variable, Object parent, String baseName, String fields) {
			String head = VarValue.GetHead(fields);
			String tail = VarValue.GetTail(fields);
			variable.Found = false;
			if (head == "measured") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Measured")) variable.Value = ssSTMeasured; else variable.Optimized = true;
				variable.SetFieldName("measured");
			}
			if (variable.Found && tail != null) variable.EvaluateFields(this, head, tail);
		}

		public bool ChangedAttributeGet(GlobalObjectKey key) {
			throw new Exception("Method not Supported");
		}

		public bool OptimizedAttributeGet(GlobalObjectKey key) {
			throw new Exception("Method not Supported");
		}

		public object AttributeGet(GlobalObjectKey key) {
			if (key == IdMeasured) {
				return ssSTMeasured;
			} else {
				throw new Exception("Invalid key");
			}
		}
		public void FillFromOther(IRecord other) {
			if (other == null) return;
			ssSTMeasured.FillFromOther((IRecord) other.AttributeGet(IdMeasured));
		}
		public bool IsDefault() {
			RCMeasuredRecord defaultStruct = new RCMeasuredRecord(null);
			if (this.ssSTMeasured != defaultStruct.ssSTMeasured) return false;
			return true;
		}
	} // RCMeasuredRecord

	/// <summary>
	/// RecordList type <code>RLMeasuredRecordList</code> that represents a record list of <code>Measured</code>
	/// </summary>
	[Serializable()]
	public partial class RLMeasuredRecordList: GenericRecordList<RCMeasuredRecord>, IEnumerable, IEnumerator, ISerializable {
		public static void EnsureInitialized() {}

		protected override RCMeasuredRecord GetElementDefaultValue() {
			return new RCMeasuredRecord("");
		}

		public T[] ToArray<T>(Func<RCMeasuredRecord, T> converter) {
			return ToArray(this, converter);
		}

		public static T[] ToArray<T>(RLMeasuredRecordList recordlist, Func<RCMeasuredRecord, T> converter) {
			return InnerToArray(recordlist, converter);
		}
		public static implicit operator RLMeasuredRecordList(RCMeasuredRecord[] array) {
			RLMeasuredRecordList result = new RLMeasuredRecordList();
			result.InnerFromArray(array);
			return result;
		}

		public static RLMeasuredRecordList ToList<T>(T[] array, Func <T, RCMeasuredRecord> converter) {
			RLMeasuredRecordList result = new RLMeasuredRecordList();
			result.InnerFromArray(array, converter);
			return result;
		}

		public static RLMeasuredRecordList FromRestList<T>(RestList<T> restList, Func <T, RCMeasuredRecord> converter) {
			RLMeasuredRecordList result = new RLMeasuredRecordList();
			result.InnerFromRestList(restList, converter);
			return result;
		}
		/// <summary>
		/// Default Constructor
		/// </summary>
		public RLMeasuredRecordList(): base() {
		}

		/// <summary>
		/// Constructor with transaction parameter
		/// </summary>
		/// <param name="trans"> IDbTransaction Parameter</param>
		[Obsolete("Use the Default Constructor and set the Transaction afterwards.")]
		public RLMeasuredRecordList(IDbTransaction trans): base(trans) {
		}

		/// <summary>
		/// Constructor with transaction parameter and alternate read method
		/// </summary>
		/// <param name="trans"> IDbTransaction Parameter</param>
		/// <param name="alternateReadDBMethod"> Alternate Read Method</param>
		[Obsolete("Use the Default Constructor and set the Transaction afterwards.")]
		public RLMeasuredRecordList(IDbTransaction trans, ReadDBMethodDelegate alternateReadDBMethod): this(trans) {
			this.alternateReadDBMethod = alternateReadDBMethod;
		}

		/// <summary>
		/// Constructor declaration for serialization
		/// </summary>
		/// <param name="info"> SerializationInfo</param>
		/// <param name="context"> StreamingContext</param>
		public RLMeasuredRecordList(SerializationInfo info, StreamingContext context): base(info, context) {
		}

		public override BitArray[] GetDefaultOptimizedValues() {
			BitArray[] def = new BitArray[1];
			def[0] = null;
			return def;
		}
		/// <summary>
		/// Create as new list
		/// </summary>
		/// <returns>The new record list</returns>
		protected override OSList<RCMeasuredRecord> NewList() {
			return new RLMeasuredRecordList();
		}


	} // RLMeasuredRecordList

	/// <summary>
	/// Structure <code>RCInvoiceProductRecord</code>: an aggregate's record that joins two entities
	/// (Invoice in the generated shape, Product)
	/// </summary>
	[Serializable()]
	public partial struct RCInvoiceProductRecord: ISerializable, ITypedRecord<RCInvoiceProductRecord> {
		internal static readonly GlobalObjectKey IdInvoice = GlobalObjectKey.Parse("ZeUn+SVFyflTkf74Qg0FUw*Inv0iceJoinKey01aBcQxy");
		internal static readonly GlobalObjectKey IdProduct = GlobalObjectKey.Parse("ZeUn+SVFyflTkf74Qg0FUw*Pr0ductJoinKey02aBcQxy");

		public static void EnsureInitialized() {}
		[System.Xml.Serialization.XmlElement("Invoice")]
		public ENInvoiceEntityRecord ssENInvoice;

		[System.Xml.Serialization.XmlElement("Product")]
		public ENProductEntity ssENProduct;


		public BitArray OptimizedAttributes;

		public RCInvoiceProductRecord(params string[] dummy) {
			OptimizedAttributes = null;
			ssENInvoice = new ENInvoiceEntityRecord(null);
			ssENProduct = new ENProductEntity(null);
		}

		public BitArray[] GetDefaultOptimizedValues() {
			BitArray[] all = new BitArray[2];
			all[0] = new BitArray(3, false);
			all[1] = null;
			return all;
		}

		public BitArray[] AllOptimizedAttributes {
			set {
				if (value == null) {
					ssENInvoice.OptimizedAttributes = GetDefaultOptimizedValues()[0];
				} else {
					ssENInvoice.OptimizedAttributes = value[0];
					ssENProduct.OptimizedAttributes = value[1];
				}
			}
			get {
				BitArray[] all = new BitArray[2];
				all[0] = ssENInvoice.OptimizedAttributes;
				all[1] = null;
				return all;
			}
		}

		/// <summary>
		/// Read a record from database
		/// </summary>
		/// <param name="r"> Data base reader</param>
		/// <param name="index"> index</param>
		public void Read(IDataReader r, ref int index) {
			ssENInvoice.Read(r, ref index);
			ssENProduct.Read(r, ref index);
		}
		/// <summary>
		/// Read from database
		/// </summary>
		/// <param name="r"> Data reader</param>
		public void ReadDB(IDataReader r) {
			int index = 0;
			Read(r, ref index);
		}

		/// <summary>
		/// Read from record
		/// </summary>
		/// <param name="r"> Record</param>
		public void ReadIM(RCInvoiceProductRecord r) {
			this = r;
		}


		public static bool operator == (RCInvoiceProductRecord a, RCInvoiceProductRecord b) {
			if (a.ssENInvoice != b.ssENInvoice) return false;
			if (a.ssENProduct != b.ssENProduct) return false;
			return true;
		}

		public static bool operator != (RCInvoiceProductRecord a, RCInvoiceProductRecord b) {
			return !(a==b);
		}

		public override bool Equals(object o) {
			if (o.GetType() != typeof(RCInvoiceProductRecord)) return false;
			return (this == (RCInvoiceProductRecord) o);
		}

		public override int GetHashCode() {
			try {
				return base.GetHashCode()
				^ ssENInvoice.GetHashCode()
				^ ssENProduct.GetHashCode()
				;
			} catch {
				return base.GetHashCode();
			}
		}

		public void GetObjectData(SerializationInfo info, StreamingContext context) {
			Type objInfo = this.GetType();
			FieldInfo[] fields;
			fields = objInfo.GetFields(BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			for (int i = 0; i < fields.Length; i++)
			if (fields[i] .FieldType.IsSerializable)
			info.AddValue(fields[i] .Name, fields[i] .GetValue(this));
		}

		public RCInvoiceProductRecord(SerializationInfo info, StreamingContext context) {
			OptimizedAttributes = null;
			ssENInvoice = new ENInvoiceEntityRecord(null);
			ssENProduct = new ENProductEntity(null);
			Type objInfo = this.GetType();
			FieldInfo fieldInfo = null;
			fieldInfo = objInfo.GetField("ssENInvoice", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssENInvoice' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssENInvoice = (ENInvoiceEntityRecord) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("ssENProduct", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssENProduct' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssENProduct = (ENProductEntity) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
		}

		public void RecursiveReset() {
			ssENInvoice.RecursiveReset();
			ssENProduct.RecursiveReset();
		}

		public void InternalRecursiveSave() {
			ssENInvoice.InternalRecursiveSave();
			ssENProduct.InternalRecursiveSave();
		}


		public RCInvoiceProductRecord Duplicate() {
			RCInvoiceProductRecord t;
			t.ssENInvoice = (ENInvoiceEntityRecord) this.ssENInvoice.Duplicate();
			t.ssENProduct = (ENProductEntity) this.ssENProduct.Duplicate();
			t.OptimizedAttributes = null;
			return t;
		}

		IRecord IRecord.Duplicate() {
			return Duplicate();
		}

		public void ToXml(Object parent, System.Xml.XmlElement baseElem, String fieldName, int detailLevel) {
			System.Xml.XmlElement recordElem = VarValue.AppendChild(baseElem, "Record");
			if (fieldName != null) {
				VarValue.AppendAttribute(recordElem, "debug.field", fieldName);
			}
			if (detailLevel > 0) {
				ssENInvoice.ToXml(this, recordElem, "Invoice", detailLevel - 1);
				ssENProduct.ToXml(this, recordElem, "Product", detailLevel - 1);
			} else {
				VarValue.AppendDeferredEvaluationElement(recordElem);
			}
		}

		public void EvaluateFields(VarValue variable, Object parent, String baseName, String fields) {
			String head = VarValue.GetHead(fields);
			String tail = VarValue.GetTail(fields);
			variable.Found = false;
			if (head == "invoice") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Invoice")) variable.Value = ssENInvoice; else variable.Optimized = true;
				variable.SetFieldName("invoice");
			} else if (head == "product") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Product")) variable.Value = ssENProduct; else variable.Optimized = true;
				variable.SetFieldName("product");
			}
			if (variable.Found && tail != null) variable.EvaluateFields(this, head, tail);
		}

		public bool ChangedAttributeGet(GlobalObjectKey key) {
			throw new Exception("Method not Supported");
		}

		public bool OptimizedAttributeGet(GlobalObjectKey key) {
			throw new Exception("Method not Supported");
		}

		public object AttributeGet(GlobalObjectKey key) {
			if (key == IdInvoice) {
				return ssENInvoice;
			} else if (key == IdProduct) {
				return ssENProduct;
			} else {
				throw new Exception("Invalid key");
			}
		}
		public void FillFromOther(IRecord other) {
			if (other == null) return;
			ssENInvoice.FillFromOther((IRecord) other.AttributeGet(IdInvoice));
			ssENProduct.FillFromOther((IRecord) other.AttributeGet(IdProduct));
		}
		public bool IsDefault() {
			RCInvoiceProductRecord defaultStruct = new RCInvoiceProductRecord(null);
			if (this.ssENInvoice != defaultStruct.ssENInvoice) return false;
			if (this.ssENProduct != defaultStruct.ssENProduct) return false;
			return true;
		}
	} // RCInvoiceProductRecord

	/// <summary>
	/// RecordList type <code>RLInvoiceProductRecordList</code> that represents a record list of
	///  <code>InvoiceProduct</code>
	/// </summary>
	[Serializable()]
	public partial class RLInvoiceProductRecordList: GenericRecordList<RCInvoiceProductRecord>, IEnumerable, IEnumerator, ISerializable {
		public static void EnsureInitialized() {}

		protected override RCInvoiceProductRecord GetElementDefaultValue() {
			return new RCInvoiceProductRecord("");
		}

		public T[] ToArray<T>(Func<RCInvoiceProductRecord, T> converter) {
			return ToArray(this, converter);
		}

		public static T[] ToArray<T>(RLInvoiceProductRecordList recordlist, Func<RCInvoiceProductRecord, T> converter) {
			return InnerToArray(recordlist, converter);
		}
		public static implicit operator RLInvoiceProductRecordList(RCInvoiceProductRecord[] array) {
			RLInvoiceProductRecordList result = new RLInvoiceProductRecordList();
			result.InnerFromArray(array);
			return result;
		}

		public static RLInvoiceProductRecordList ToList<T>(T[] array, Func <T, RCInvoiceProductRecord> converter) {
			RLInvoiceProductRecordList result = new RLInvoiceProductRecordList();
			result.InnerFromArray(array, converter);
			return result;
		}

		public static RLInvoiceProductRecordList FromRestList<T>(RestList<T> restList, Func <T, RCInvoiceProductRecord> converter) {
			RLInvoiceProductRecordList result = new RLInvoiceProductRecordList();
			result.InnerFromRestList(restList, converter);
			return result;
		}
		/// <summary>
		/// Default Constructor
		/// </summary>
		public RLInvoiceProductRecordList(): base() {
		}

		/// <summary>
		/// Constructor with transaction parameter
		/// </summary>
		/// <param name="trans"> IDbTransaction Parameter</param>
		[Obsolete("Use the Default Constructor and set the Transaction afterwards.")]
		public RLInvoiceProductRecordList(IDbTransaction trans): base(trans) {
		}

		/// <summary>
		/// Constructor with transaction parameter and alternate read method
		/// </summary>
		/// <param name="trans"> IDbTransaction Parameter</param>
		/// <param name="alternateReadDBMethod"> Alternate Read Method</param>
		[Obsolete("Use the Default Constructor and set the Transaction afterwards.")]
		public RLInvoiceProductRecordList(IDbTransaction trans, ReadDBMethodDelegate alternateReadDBMethod): this(trans) {
			this.alternateReadDBMethod = alternateReadDBMethod;
		}

		/// <summary>
		/// Constructor declaration for serialization
		/// </summary>
		/// <param name="info"> SerializationInfo</param>
		/// <param name="context"> StreamingContext</param>
		public RLInvoiceProductRecordList(SerializationInfo info, StreamingContext context): base(info, context) {
		}

		/// <summary>
		/// Create as new list
		/// </summary>
		/// <returns>The new record list</returns>
		public override BitArray[] GetDefaultOptimizedValues() {
			BitArray[] def = new BitArray[2];
			def[0] = new BitArray(3, false);
			def[1] = null;
			return def;
		}

		protected override OSList<RCInvoiceProductRecord> NewList() {
			return new RLInvoiceProductRecordList();
		}


	} // RLInvoiceProductRecordList

} // XmlRecordsTestTypes
