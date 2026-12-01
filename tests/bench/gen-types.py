#!/usr/bin/env python3
"""Generates tests/bench/BenchTypes.cs: OutSystems record types for the benchmark, written the way
Integration Studio / the platform compiler generates them (ISimpleRecord structures with ss-prefixed
fields, RC*Record wrappers with an ssST field, RL*RecordList lists, OptimizedAttributes, Duplicate,
the string[] constructor), so the extension walks them exactly like an app's own structures.

    python3 tests/bench/gen-types.py > tests/bench/BenchTypes.cs

The output is C# 5 and is committed; run the script again only when the schema below changes.
"""
import base64
import hashlib

# kind -> (C# type, default literal, IDataReader method, TypeKind)
BASIC = {
    "Text": ("string", '""', "ReadText", "Text"),
    "Integer": ("int", "0", "ReadInteger", "Integer"),
    "LongInteger": ("long", "0L", "ReadLongInteger", "LongInteger"),
    "Decimal": ("decimal", "0.0M", "ReadDecimal", "Decimal"),
    "Boolean": ("bool", "false", "ReadBoolean", "Boolean"),
    "Date": ("DateTime", "new DateTime(1900, 1, 1, 0, 0, 0)", "ReadDate", "Date"),
    "Time": ("DateTime", "new DateTime(1900, 1, 1, 0, 0, 0)", "ReadTime", "Time"),
    "DateTime": ("DateTime", "new DateTime(1900, 1, 1, 0, 0, 0)", "ReadDateTime", "DateTime"),
}

# name -> [(attribute, kind)]; kind is a BASIC key, "Record:<Name>", "List:<Name>" or "BasicList:<BASIC key>"
# (a list of a basic type, e.g. a Text List: the platform's BasicTypeList<string>)
SCHEMA = [
    ("BenchAddress", "A postal address.", [
        ("Street", "Text"), ("City", "Text"), ("PostalCode", "Text"), ("Country", "Text"),
    ]),
    ("BenchCustomer", "The customer of an order; Code is an XML attribute.", [
        ("Attr_Code", "Text"), ("Name", "Text"), ("Email", "Text"), ("Phone", "Text"),
        ("TaxNumber", "Text"), ("IsCompany", "Boolean"), ("Address", "Record:BenchAddress"),
    ]),
    ("BenchOrderLine", "One line of an order; LineNo is an XML attribute.", [
        ("Attr_LineNo", "Integer"), ("Sku", "Text"), ("Description", "Text"), ("Quantity", "Integer"),
        ("UnitPrice", "Decimal"), ("Discount", "Decimal"), ("Total", "Decimal"),
        ("DeliveryDate", "Date"), ("IsGift", "Boolean"), ("Notes", "Text"),
    ]),
    ("BenchOrder", "An order: header, a nested customer record and a nested list of lines.", [
        ("Attr_Id", "LongInteger"), ("Number", "Text"), ("Status", "Text"), ("OrderDate", "Date"),
        ("CreatedOn", "DateTime"), ("Total", "Decimal"), ("Currency", "Text"), ("IsPaid", "Boolean"),
        ("Notes", "Text"), ("Customer", "Record:BenchCustomer"), ("Lines", "List:BenchOrderLine"),
    ]),
    ("BenchEvent", "A date-heavy record: twelve Date / Time / Date Time attributes.", [
        ("Attr_Id", "LongInteger"), ("Name", "Text"),
        ("Day1", "Date"), ("Day2", "Date"), ("Day3", "Date"), ("Day4", "Date"),
        ("Time1", "Time"), ("Time2", "Time"), ("Time3", "Time"),
        ("Stamp1", "DateTime"), ("Stamp2", "DateTime"), ("Stamp3", "DateTime"),
        ("Stamp4", "DateTime"), ("Stamp5", "DateTime"),
    ]),
    # for the differential check only: basic attributes declared after nested ones, so that an XML
    # attribute or text content is written after the nested elements, at two levels
    ("BenchLateItem", "A list item with an XML attribute and text content declared last.", [
        ("Name", "Text"), ("Address", "Record:BenchAddress"), ("Cont_Text", "Text"), ("Attr_Rank", "Integer"),
    ]),
    ("BenchLate", "Basic attributes declared after a nested record and two nested lists.", [
        ("Head", "Text"), ("Inner", "Record:BenchAddress"), ("Items", "List:BenchOrderLine"),
        ("Attr_Tail", "Text"), ("Cont_Body", "Text"), ("More", "List:BenchLateItem"), ("Attr_Last", "Integer"), ("Note", "Text"),
    ]),
]


def key(*parts):
    def half(s):
        return base64.b64encode(hashlib.md5(s.encode()).digest()).decode().rstrip("=").replace("/", "_")
    return half("bench-espace") + "*" + half("/".join(parts))


def cs_type(kind):
    if kind.startswith("Record:"):
        return "RC" + kind[7:] + "Record"
    if kind.startswith("List:"):
        return "RL" + kind[5:] + "RecordList"
    if kind.startswith("BasicList:"):
        return "BasicTypeList<" + BASIC[kind[10:]][0] + ">"
    return BASIC[kind][0]


def default(kind):
    if kind.startswith("Record:"):
        return "new " + cs_type(kind) + "(null)"
    if kind.startswith("List:") or kind.startswith("BasicList:"):
        return "new " + cs_type(kind) + "()"
    return BASIC[kind][1]


def is_record(kind):
    return kind.startswith("Record:")


def is_list(kind):
    return kind.startswith("List:") or kind.startswith("BasicList:")


def structure(name, description, attrs):
    st = "ST" + name + "Structure"
    o = []
    w = o.append
    w("\t/// <summary>")
    w("\t/// Structure <code>%s</code> that represents the Service Studio structure" % st)
    w("\t///  <code>%s</code> <p> Description: %s</p>" % (name, description))
    w("\t/// </summary>")
    w("\t[Serializable()]")
    w("\tpublic partial struct %s: ISerializable, ITypedRecord<%s>, ISimpleRecord {" % (st, st))
    for a, k in attrs:
        w('\t\tinternal static readonly GlobalObjectKey Id%s = GlobalObjectKey.Parse("%s");' % (a, key(name, a)))
    w("")
    w("\t\tpublic static void EnsureInitialized() {}")
    for a, k in attrs:
        w('\t\t[System.Xml.Serialization.XmlElement("%s")]' % a)
        w("\t\tpublic %s ss%s;" % (cs_type(k), a))
        w("")
    w("")
    w("\t\tpublic BitArray OptimizedAttributes;")
    w("")
    w("\t\tpublic %s(params string[] dummy) {" % st)
    w("\t\t\tOptimizedAttributes = null;")
    for a, k in attrs:
        w("\t\t\tss%s = %s;" % (a, default(k)))
    w("\t\t}")
    w("")
    records = [a for a, k in attrs if is_record(k)]
    w("\t\tpublic BitArray[] GetDefaultOptimizedValues() {")
    w("\t\t\tBitArray[] all = new BitArray[%d];" % len(records))
    for i in range(len(records)):
        w("\t\t\tall[%d] = null;" % i)
    w("\t\t\treturn all;")
    w("\t\t}")
    w("")
    w("\t\tpublic BitArray[] AllOptimizedAttributes {")
    w("\t\t\tset {")
    w("\t\t\t\tif (value == null) {")
    w("\t\t\t\t} else {")
    for i, a in enumerate(records):
        w("\t\t\t\t\tss%s.OptimizedAttributes = value[%d];" % (a, i))
    w("\t\t\t\t}")
    w("\t\t\t}")
    w("\t\t\tget {")
    w("\t\t\t\tBitArray[] all = new BitArray[%d];" % len(records))
    for i in range(len(records)):
        w("\t\t\t\tall[%d] = null;" % i)
    w("\t\t\t\treturn all;")
    w("\t\t\t}")
    w("\t\t}")
    w("")
    w("\t\t/// <summary>")
    w("\t\t/// Read a record from database")
    w("\t\t/// </summary>")
    w('\t\t/// <param name="r"> Data base reader</param>')
    w('\t\t/// <param name="index"> index</param>')
    w("\t\tpublic void Read(IDataReader r, ref int index) {")
    for a, k in attrs:
        if k in BASIC:
            w('\t\t\tss%s = r.%s(index++, "%s.%s", %s);' % (a, BASIC[k][2], name, a, BASIC[k][1]))
    w("\t\t}")
    w("\t\t/// <summary>")
    w("\t\t/// Read from database")
    w("\t\t/// </summary>")
    w('\t\t/// <param name="r"> Data reader</param>')
    w("\t\tpublic void ReadDB(IDataReader r) {")
    w("\t\t\tint index = 0;")
    w("\t\t\tRead(r, ref index);")
    w("\t\t}")
    w("")
    w("\t\t/// <summary>")
    w("\t\t/// Read from record")
    w("\t\t/// </summary>")
    w('\t\t/// <param name="r"> Record</param>')
    w("\t\tpublic void ReadIM(%s r) {" % st)
    w("\t\t\tthis = r;")
    w("\t\t}")
    w("")
    w("")
    w("\t\tpublic static bool operator == (%s a, %s b) {" % (st, st))
    for a, k in attrs:
        w("\t\t\tif (a.ss%s != b.ss%s) return false;" % (a, a))
    w("\t\t\treturn true;")
    w("\t\t}")
    w("")
    w("\t\tpublic static bool operator != (%s a, %s b) {" % (st, st))
    w("\t\t\treturn !(a==b);")
    w("\t\t}")
    w("")
    w("\t\tpublic override bool Equals(object o) {")
    w("\t\t\tif (o.GetType() != typeof(%s)) return false;" % st)
    w("\t\t\treturn (this == (%s) o);" % st)
    w("\t\t}")
    w("")
    w("\t\tpublic override int GetHashCode() {")
    w("\t\t\ttry {")
    w("\t\t\t\treturn base.GetHashCode()")
    for a, k in attrs:
        w("\t\t\t\t^ ss%s.GetHashCode()" % a)
    w("\t\t\t\t;")
    w("\t\t\t} catch {")
    w("\t\t\t\treturn base.GetHashCode();")
    w("\t\t\t}")
    w("\t\t}")
    w("")
    w("\t\tpublic void GetObjectData(SerializationInfo info, StreamingContext context) {")
    w("\t\t\tType objInfo = this.GetType();")
    w("\t\t\tFieldInfo[] fields;")
    w("\t\t\tfields = objInfo.GetFields(BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);")
    w("\t\t\tfor (int i = 0; i < fields.Length; i++)")
    w("\t\t\tif (fields[i] .FieldType.IsSerializable)")
    w("\t\t\tinfo.AddValue(fields[i] .Name, fields[i] .GetValue(this));")
    w("\t\t}")
    w("")
    w("\t\tpublic %s(SerializationInfo info, StreamingContext context) {" % st)
    w("\t\t\tOptimizedAttributes = null;")
    for a, k in attrs:
        w("\t\t\tss%s = %s;" % (a, default(k)))
    w("\t\t\tType objInfo = this.GetType();")
    w("\t\t\tFieldInfo fieldInfo = null;")
    for a, k in attrs:
        w('\t\t\tfieldInfo = objInfo.GetField("ss%s", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);' % a)
        w("\t\t\tif (fieldInfo == null) {")
        w("\t\t\t\tthrow new Exception(\"The field named 'ss%s' was not found.\");" % a)
        w("\t\t\t}")
        w("\t\t\tif (fieldInfo.FieldType.IsSerializable) {")
        w("\t\t\t\tss%s = (%s) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);" % (a, cs_type(k)))
        w("\t\t\t}")
    w("\t\t}")
    w("")
    nested = [a for a, k in attrs if is_record(k) or is_list(k)]
    w("\t\tpublic void RecursiveReset() {")
    for a in nested:
        w("\t\t\tss%s.RecursiveReset();" % a)
    w("\t\t}")
    w("")
    w("\t\tpublic void InternalRecursiveSave() {")
    for a in nested:
        w("\t\t\tss%s.InternalRecursiveSave();" % a)
    w("\t\t}")
    w("")
    w("")
    w("\t\tpublic %s Duplicate() {" % st)
    w("\t\t\t%s t;" % st)
    for a, k in attrs:
        if is_record(k) or is_list(k):
            w("\t\t\tt.ss%s = (%s) this.ss%s.Duplicate();" % (a, cs_type(k), a))
        else:
            w("\t\t\tt.ss%s = this.ss%s;" % (a, a))
    w("\t\t\tt.OptimizedAttributes = null;")
    w("\t\t\treturn t;")
    w("\t\t}")
    w("")
    w("\t\tIRecord IRecord.Duplicate() {")
    w("\t\t\treturn Duplicate();")
    w("\t\t}")
    w("")
    w("\t\tpublic void ToXml(Object parent, System.Xml.XmlElement baseElem, String fieldName, int detailLevel) {")
    w('\t\t\tSystem.Xml.XmlElement recordElem = VarValue.AppendChild(baseElem, "Structure");')
    w("\t\t\tif (fieldName != null) {")
    w('\t\t\t\tVarValue.AppendAttribute(recordElem, "debug.field", fieldName);')
    w("\t\t\t\tfieldName = fieldName.ToLowerInvariant();")
    w("\t\t\t}")
    w("\t\t\tif (detailLevel > 0) {")
    for a, k in attrs:
        if k in BASIC:
            w('\t\t\t\tif (!VarValue.FieldIsOptimized(parent, fieldName + ".%s")) VarValue.AppendAttribute(recordElem, "%s", ss%s, detailLevel, TypeKind.%s); else VarValue.AppendOptimizedAttribute(recordElem, "%s");' % (a, a, a, BASIC[k][3], a))
        else:
            w('\t\t\t\tss%s.ToXml(this, recordElem, "%s", detailLevel - 1);' % (a, a))
    w("\t\t\t} else {")
    w("\t\t\t\tVarValue.AppendDeferredEvaluationElement(recordElem);")
    w("\t\t\t}")
    w("\t\t}")
    w("")
    w("\t\tpublic void EvaluateFields(VarValue variable, Object parent, String baseName, String fields) {")
    w("\t\t\tString head = VarValue.GetHead(fields);")
    w("\t\t\tString tail = VarValue.GetTail(fields);")
    w("\t\t\tvariable.Found = false;")
    first = True
    for a, k in attrs:
        w('\t\t\t%sif (head == "%s") {' % ("" if first else "} else ", a.lower()))
        w('\t\t\t\tif (!VarValue.FieldIsOptimized(parent, baseName + ".%s")) variable.Value = ss%s; else variable.Optimized = true;' % (a, a))
        if k not in BASIC:
            w('\t\t\t\tvariable.SetFieldName("%s");' % a.lower())
        first = False
    w("\t\t\t}")
    w("\t\t\tif (variable.Found && tail != null) variable.EvaluateFields(this, head, tail);")
    w("\t\t}")
    w("")
    w("\t\tpublic bool ChangedAttributeGet(GlobalObjectKey key) {")
    w('\t\t\tthrow new Exception("Method not Supported");')
    w("\t\t}")
    w("")
    w("\t\tpublic bool OptimizedAttributeGet(GlobalObjectKey key) {")
    w('\t\t\tthrow new Exception("Method not Supported");')
    w("\t\t}")
    w("")
    w("\t\tpublic object AttributeGet(GlobalObjectKey key) {")
    first = True
    for a, k in attrs:
        w("\t\t\t%sif (key == Id%s) {" % ("" if first else "} else ", a))
        w("\t\t\t\treturn ss%s;" % a)
        first = False
    w("\t\t\t} else {")
    w('\t\t\t\tthrow new Exception("Invalid key");')
    w("\t\t\t}")
    w("\t\t}")
    w("\t\tpublic void FillFromOther(IRecord other) {")
    w("\t\t\tif (other == null) return;")
    for a, k in attrs:
        if is_record(k):
            w("\t\t\tss%s.FillFromOther((IRecord) other.AttributeGet(Id%s));" % (a, a))
        elif is_list(k):
            w("\t\t\tss%s = new %s();" % (a, cs_type(k)))
            w("\t\t\tss%s.FillFromOther((IOSList) other.AttributeGet(Id%s));" % (a, a))
        else:
            w("\t\t\tss%s = (%s) other.AttributeGet(Id%s);" % (a, cs_type(k), a))
    w("\t\t}")
    w("\t\tpublic bool IsDefault() {")
    w("\t\t\t%s defaultStruct = new %s(null);" % (st, st))
    for a, k in attrs:
        if is_list(k):
            w("\t\t\tif (this.ss%s != null && this.ss%s.Length != 0) return false;" % (a, a))
        else:
            w("\t\t\tif (this.ss%s != defaultStruct.ss%s) return false;" % (a, a))
    w("\t\t\treturn true;")
    w("\t\t}")
    w("\t} // %s" % st)
    w("")
    return "\n".join(o)


def record(name):
    st = "ST" + name + "Structure"
    rc = "RC" + name + "Record"
    f = "ssST" + name
    o = []
    w = o.append
    w("\t/// <summary>")
    w("\t/// Structure <code>%s</code>" % rc)
    w("\t/// </summary>")
    w("\t[Serializable()]")
    w("\tpublic partial struct %s: ISerializable, ITypedRecord<%s> {" % (rc, rc))
    w('\t\tinternal static readonly GlobalObjectKey Id%s = GlobalObjectKey.Parse("%s");' % (name, key("record", name)))
    w("")
    w("\t\tpublic static void EnsureInitialized() {}")
    w('\t\t[System.Xml.Serialization.XmlElement("%s")]' % name)
    w("\t\tpublic %s %s;" % (st, f))
    w("")
    w("")
    w("\t\tpublic static implicit operator %s(%s r) {" % (st, rc))
    w("\t\t\treturn r.%s;" % f)
    w("\t\t}")
    w("")
    w("\t\tpublic static implicit operator %s(%s r) {" % (rc, st))
    w("\t\t\t%s res = new %s(null);" % (rc, rc))
    w("\t\t\tres.%s = r;" % f)
    w("\t\t\treturn res;")
    w("\t\t}")
    w("")
    w("\t\tpublic BitArray OptimizedAttributes;")
    w("")
    w("\t\tpublic %s(params string[] dummy) {" % rc)
    w("\t\t\tOptimizedAttributes = null;")
    w("\t\t\t%s = new %s(null);" % (f, st))
    w("\t\t}")
    w("")
    w("\t\tpublic BitArray[] GetDefaultOptimizedValues() {")
    w("\t\t\tBitArray[] all = new BitArray[1];")
    w("\t\t\tall[0] = null;")
    w("\t\t\treturn all;")
    w("\t\t}")
    w("")
    w("\t\tpublic BitArray[] AllOptimizedAttributes {")
    w("\t\t\tset {")
    w("\t\t\t\tif (value == null) {")
    w("\t\t\t\t} else {")
    w("\t\t\t\t\t%s.OptimizedAttributes = value[0];" % f)
    w("\t\t\t\t}")
    w("\t\t\t}")
    w("\t\t\tget {")
    w("\t\t\t\tBitArray[] all = new BitArray[1];")
    w("\t\t\t\tall[0] = null;")
    w("\t\t\t\treturn all;")
    w("\t\t\t}")
    w("\t\t}")
    w("")
    w("\t\t/// <summary>")
    w("\t\t/// Read a record from database")
    w("\t\t/// </summary>")
    w('\t\t/// <param name="r"> Data base reader</param>')
    w('\t\t/// <param name="index"> index</param>')
    w("\t\tpublic void Read(IDataReader r, ref int index) {")
    w("\t\t\t%s.Read(r, ref index);" % f)
    w("\t\t}")
    w("\t\t/// <summary>")
    w("\t\t/// Read from database")
    w("\t\t/// </summary>")
    w('\t\t/// <param name="r"> Data reader</param>')
    w("\t\tpublic void ReadDB(IDataReader r) {")
    w("\t\t\tint index = 0;")
    w("\t\t\tRead(r, ref index);")
    w("\t\t}")
    w("")
    w("\t\t/// <summary>")
    w("\t\t/// Read from record")
    w("\t\t/// </summary>")
    w('\t\t/// <param name="r"> Record</param>')
    w("\t\tpublic void ReadIM(%s r) {" % rc)
    w("\t\t\tthis = r;")
    w("\t\t}")
    w("")
    w("")
    w("\t\tpublic static bool operator == (%s a, %s b) {" % (rc, rc))
    w("\t\t\tif (a.%s != b.%s) return false;" % (f, f))
    w("\t\t\treturn true;")
    w("\t\t}")
    w("")
    w("\t\tpublic static bool operator != (%s a, %s b) {" % (rc, rc))
    w("\t\t\treturn !(a==b);")
    w("\t\t}")
    w("")
    w("\t\tpublic override bool Equals(object o) {")
    w("\t\t\tif (o.GetType() != typeof(%s)) return false;" % rc)
    w("\t\t\treturn (this == (%s) o);" % rc)
    w("\t\t}")
    w("")
    w("\t\tpublic override int GetHashCode() {")
    w("\t\t\ttry {")
    w("\t\t\t\treturn base.GetHashCode()")
    w("\t\t\t\t^ %s.GetHashCode()" % f)
    w("\t\t\t\t;")
    w("\t\t\t} catch {")
    w("\t\t\t\treturn base.GetHashCode();")
    w("\t\t\t}")
    w("\t\t}")
    w("")
    w("\t\tpublic void GetObjectData(SerializationInfo info, StreamingContext context) {")
    w("\t\t\tType objInfo = this.GetType();")
    w("\t\t\tFieldInfo[] fields;")
    w("\t\t\tfields = objInfo.GetFields(BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);")
    w("\t\t\tfor (int i = 0; i < fields.Length; i++)")
    w("\t\t\tif (fields[i] .FieldType.IsSerializable)")
    w("\t\t\tinfo.AddValue(fields[i] .Name, fields[i] .GetValue(this));")
    w("\t\t}")
    w("")
    w("\t\tpublic %s(SerializationInfo info, StreamingContext context) {" % rc)
    w("\t\t\tOptimizedAttributes = null;")
    w("\t\t\t%s = new %s(null);" % (f, st))
    w("\t\t\tType objInfo = this.GetType();")
    w("\t\t\tFieldInfo fieldInfo = null;")
    w('\t\t\tfieldInfo = objInfo.GetField("%s", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);' % f)
    w("\t\t\tif (fieldInfo == null) {")
    w("\t\t\t\tthrow new Exception(\"The field named '%s' was not found.\");" % f)
    w("\t\t\t}")
    w("\t\t\tif (fieldInfo.FieldType.IsSerializable) {")
    w("\t\t\t\t%s = (%s) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);" % (f, st))
    w("\t\t\t}")
    w("\t\t}")
    w("")
    w("\t\tpublic void RecursiveReset() {")
    w("\t\t\t%s.RecursiveReset();" % f)
    w("\t\t}")
    w("")
    w("\t\tpublic void InternalRecursiveSave() {")
    w("\t\t\t%s.InternalRecursiveSave();" % f)
    w("\t\t}")
    w("")
    w("")
    w("\t\tpublic %s Duplicate() {" % rc)
    w("\t\t\t%s t;" % rc)
    w("\t\t\tt.%s = (%s) this.%s.Duplicate();" % (f, st, f))
    w("\t\t\tt.OptimizedAttributes = null;")
    w("\t\t\treturn t;")
    w("\t\t}")
    w("")
    w("\t\tIRecord IRecord.Duplicate() {")
    w("\t\t\treturn Duplicate();")
    w("\t\t}")
    w("")
    w("\t\tpublic void ToXml(Object parent, System.Xml.XmlElement baseElem, String fieldName, int detailLevel) {")
    w('\t\t\tSystem.Xml.XmlElement recordElem = VarValue.AppendChild(baseElem, "Record");')
    w("\t\t\tif (fieldName != null) {")
    w('\t\t\t\tVarValue.AppendAttribute(recordElem, "debug.field", fieldName);')
    w("\t\t\t}")
    w("\t\t\tif (detailLevel > 0) {")
    w('\t\t\t\t%s.ToXml(this, recordElem, "%s", detailLevel - 1);' % (f, name))
    w("\t\t\t} else {")
    w("\t\t\t\tVarValue.AppendDeferredEvaluationElement(recordElem);")
    w("\t\t\t}")
    w("\t\t}")
    w("")
    w("\t\tpublic void EvaluateFields(VarValue variable, Object parent, String baseName, String fields) {")
    w("\t\t\tString head = VarValue.GetHead(fields);")
    w("\t\t\tString tail = VarValue.GetTail(fields);")
    w("\t\t\tvariable.Found = false;")
    w('\t\t\tif (head == "%s") {' % name.lower())
    w('\t\t\t\tif (!VarValue.FieldIsOptimized(parent, baseName + ".%s")) variable.Value = %s; else variable.Optimized = true;' % (name, f))
    w('\t\t\t\tvariable.SetFieldName("%s");' % name.lower())
    w("\t\t\t}")
    w("\t\t\tif (variable.Found && tail != null) variable.EvaluateFields(this, head, tail);")
    w("\t\t}")
    w("")
    w("\t\tpublic bool ChangedAttributeGet(GlobalObjectKey key) {")
    w('\t\t\tthrow new Exception("Method not Supported");')
    w("\t\t}")
    w("")
    w("\t\tpublic bool OptimizedAttributeGet(GlobalObjectKey key) {")
    w('\t\t\tthrow new Exception("Method not Supported");')
    w("\t\t}")
    w("")
    w("\t\tpublic object AttributeGet(GlobalObjectKey key) {")
    w("\t\t\tif (key == Id%s) {" % name)
    w("\t\t\t\treturn %s;" % f)
    w("\t\t\t} else {")
    w('\t\t\t\tthrow new Exception("Invalid key");')
    w("\t\t\t}")
    w("\t\t}")
    w("\t\tpublic void FillFromOther(IRecord other) {")
    w("\t\t\tif (other == null) return;")
    w("\t\t\t%s.FillFromOther((IRecord) other.AttributeGet(Id%s));" % (f, name))
    w("\t\t}")
    w("\t\tpublic bool IsDefault() {")
    w("\t\t\t%s defaultStruct = new %s(null);" % (rc, rc))
    w("\t\t\tif (this.%s != defaultStruct.%s) return false;" % (f, f))
    w("\t\t\treturn true;")
    w("\t\t}")
    w("\t} // %s" % rc)
    w("")
    return "\n".join(o)


def record_list(name):
    rc = "RC" + name + "Record"
    rl = "RL" + name + "RecordList"
    o = []
    w = o.append
    w("\t/// <summary>")
    w("\t/// RecordList type <code>%s</code> that represents a record list of <code>%s</code>" % (rl, name))
    w("\t/// </summary>")
    w("\t[Serializable()]")
    w("\tpublic partial class %s: GenericRecordList<%s>, IEnumerable, IEnumerator, ISerializable {" % (rl, rc))
    w("\t\tpublic static void EnsureInitialized() {}")
    w("")
    w("\t\tprotected override %s GetElementDefaultValue() {" % rc)
    w('\t\t\treturn new %s("");' % rc)
    w("\t\t}")
    w("")
    w("\t\tpublic T[] ToArray<T>(Func<%s, T> converter) {" % rc)
    w("\t\t\treturn ToArray(this, converter);")
    w("\t\t}")
    w("")
    w("\t\tpublic static T[] ToArray<T>(%s recordlist, Func<%s, T> converter) {" % (rl, rc))
    w("\t\t\treturn InnerToArray(recordlist, converter);")
    w("\t\t}")
    w("\t\tpublic static implicit operator %s(%s[] array) {" % (rl, rc))
    w("\t\t\t%s result = new %s();" % (rl, rl))
    w("\t\t\tresult.InnerFromArray(array);")
    w("\t\t\treturn result;")
    w("\t\t}")
    w("")
    w("\t\tpublic static %s ToList<T>(T[] array, Func <T, %s> converter) {" % (rl, rc))
    w("\t\t\t%s result = new %s();" % (rl, rl))
    w("\t\t\tresult.InnerFromArray(array, converter);")
    w("\t\t\treturn result;")
    w("\t\t}")
    w("")
    w("\t\tpublic static %s FromRestList<T>(RestList<T> restList, Func <T, %s> converter) {" % (rl, rc))
    w("\t\t\t%s result = new %s();" % (rl, rl))
    w("\t\t\tresult.InnerFromRestList(restList, converter);")
    w("\t\t\treturn result;")
    w("\t\t}")
    w("\t\t/// <summary>")
    w("\t\t/// Default Constructor")
    w("\t\t/// </summary>")
    w("\t\tpublic %s(): base() {" % rl)
    w("\t\t}")
    w("")
    w("\t\t/// <summary>")
    w("\t\t/// Constructor with transaction parameter")
    w("\t\t/// </summary>")
    w('\t\t/// <param name="trans"> IDbTransaction Parameter</param>')
    w('\t\t[Obsolete("Use the Default Constructor and set the Transaction afterwards.")]')
    w("\t\tpublic %s(IDbTransaction trans): base(trans) {" % rl)
    w("\t\t}")
    w("")
    w("\t\t/// <summary>")
    w("\t\t/// Constructor with transaction parameter and alternate read method")
    w("\t\t/// </summary>")
    w('\t\t/// <param name="trans"> IDbTransaction Parameter</param>')
    w('\t\t/// <param name="alternateReadDBMethod"> Alternate Read Method</param>')
    w('\t\t[Obsolete("Use the Default Constructor and set the Transaction afterwards.")]')
    w("\t\tpublic %s(IDbTransaction trans, ReadDBMethodDelegate alternateReadDBMethod): this(trans) {" % rl)
    w("\t\t\tthis.alternateReadDBMethod = alternateReadDBMethod;")
    w("\t\t}")
    w("")
    w("\t\t/// <summary>")
    w("\t\t/// Constructor declaration for serialization")
    w("\t\t/// </summary>")
    w('\t\t/// <param name="info"> SerializationInfo</param>')
    w('\t\t/// <param name="context"> StreamingContext</param>')
    w("\t\tpublic %s(SerializationInfo info, StreamingContext context): base(info, context) {" % rl)
    w("\t\t}")
    w("")
    w("\t\tpublic override BitArray[] GetDefaultOptimizedValues() {")
    w("\t\t\tBitArray[] def = new BitArray[1];")
    w("\t\t\tdef[0] = null;")
    w("\t\t\treturn def;")
    w("\t\t}")
    w("\t\t/// <summary>")
    w("\t\t/// Create as new list")
    w("\t\t/// </summary>")
    w("\t\t/// <returns>The new record list</returns>")
    w("\t\tprotected override OSList<%s> NewList() {" % rc)
    w("\t\t\treturn new %s();" % rl)
    w("\t\t}")
    w("")
    w("")
    w("\t} // %s" % rl)
    w("")
    return "\n".join(o)


def main():
    print("""// Benchmark-only OutSystems record types, written the way Integration Studio generates them in
// XmlRecords/Source/NET/Structures.cs, Records.cs and RecordLists.cs (see tests/TestRecordTypes.cs).
// Generated by tests/bench/gen-types.py; edit the schema there and run it again. C# 5.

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

namespace XmlRecordsBenchTypes {
""")
    for name, description, attrs in SCHEMA:
        print(structure(name, description, attrs))
    for name, description, attrs in SCHEMA:
        print(record(name))
    for name, description, attrs in SCHEMA:
        print(record_list(name))
    print("} // XmlRecordsBenchTypes")


if __name__ == "__main__":
    main()
