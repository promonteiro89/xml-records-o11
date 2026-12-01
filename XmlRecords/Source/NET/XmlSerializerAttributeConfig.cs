using System.Collections.Generic;

namespace OutSystems.NssXmlRecords
{
    public enum ERecordListMode
    {
        Child,
        Sequence
    }
    public enum ERecordMode
    {
        Child,
        Sequence
    }

    class XmlSerializerAttributeConfig
    {
        private Dictionary<string, STAttributeXmlConfigStructure> _config = new Dictionary<string, STAttributeXmlConfigStructure>();
        private STDefaultXmlConfigStructure _defaultConfig;
        private string _namespace = null;
        private string _effectiveName = null;

        public XmlSerializerAttributeConfig(RLAttributeXmlConfigRecordList attributesConfig, STDefaultXmlConfigStructure defaultConfig) : this(attributesConfig, defaultConfig, null, null, null) { }
        public XmlSerializerAttributeConfig(RLAttributeXmlConfigRecordList attributesConfig, STDefaultXmlConfigStructure defaultConfig, string namespaceXmlns, string effectiveName, string recordName)
        {
            _defaultConfig = defaultConfig;
            attributesConfig.Reset();
            attributesConfig.StartIteration();
            try
            {
                while (!attributesConfig.Eof)
                {
                    STAttributeXmlConfigStructure attributeConfig = attributesConfig.CurrentRec.ssSTAttributeXmlConfig;
                    string name = attributeConfig.ssName == null ? string.Empty : attributeConfig.ssName.Trim();

                    if (_config.ContainsKey(name))
                        throw new System.ApplicationException("The RecordXmlConfig with RecordName '" + recordName
                            + "' has more than one AttributeXmlConfig with Name '" + name + "'");

                    _config.Add(name, attributeConfig);

                    attributesConfig.Advance();
                }
            }
            finally
            {
                attributesConfig.EndIteration();
            }

            this._namespace = namespaceXmlns;
            this._effectiveName = effectiveName;
        }

        public bool ExcludeIfNull(string attribute)
        {
            if(!_config.ContainsKey(attribute)) 
                return _defaultConfig.ssExcludeIfNull;

            return _config[attribute].ssExcludeIfNull;
        }

        public ERecordListMode RecordListMode(string attribute)
        {
            if (!_config.ContainsKey(attribute))
                return _defaultConfig.ssRecordListMode == "S" ? ERecordListMode.Sequence : ERecordListMode.Child;

            return _config[attribute].ssRecordListMode == "S" ? ERecordListMode.Sequence : ERecordListMode.Child;
        }

        public ERecordMode RecordMode(string attribute)
        {
            if (!_config.ContainsKey(attribute))
                return _defaultConfig.ssRecordMode == "S" ? ERecordMode.Sequence : ERecordMode.Child;

            return _config[attribute].ssRecordMode == "S" ? ERecordMode.Sequence : ERecordMode.Child;
        }

        public string NullValue(string attribute)
        {
            if (!_config.ContainsKey(attribute))
                return string.Empty;

            return _config[attribute].ssNullableValue;
        }

        public string AttributeName(string attribute)
        {
            if (!_config.ContainsKey(attribute))
                return attribute;

            return string.IsNullOrEmpty(_config[attribute].ssAttributeName) ? attribute : _config[attribute].ssAttributeName;
        }

        public string Namespace
        {
            get
            {
                return this._namespace;
            }
        }
        public string EffectiveName
        {
            get
            {
                return this._effectiveName;
            }
        }

        public string AttributePrefix
        {
            get
            {
                return _defaultConfig.ssAttributePrefix;
            }
        }

        public string ContentPrefix
        {
            get
            {
                return _defaultConfig.ssContentPrefix;
            }
        }

        // the layouts of the structures read or written with this config, made once per call (PERF-01)
        private Dictionary<StructureMap, RecordLayout> _layouts;

        /// <summary>How the attributes of a structure are read and written with this config.</summary>
        public RecordLayout Layout(StructureMap structure)
        {
            if (_layouts == null)
                _layouts = new Dictionary<StructureMap, RecordLayout>();
            RecordLayout layout;
            if (!_layouts.TryGetValue(structure, out layout))
            {
                layout = new RecordLayout(structure, this);
                _layouts.Add(structure, layout);
            }
            return layout;
        }
    }

    /// <summary>How the writer writes an attribute (RecordXmlSerializer).</summary>
    enum FieldShape { Element, XmlAttribute, Content, Record, RecordList, BasicList }

    /// <summary>An attribute of a structure with the settings a record's config gives it.</summary>
    sealed class FieldLayout
    {
        public readonly FieldMap Map;
        /// <summary>The attribute's name, without the platform's ss prefix.</summary>
        public readonly string Name;
        /// <summary>Its AttributeName, or its name: with the AttributePrefix or ContentPrefix, if it has one.</summary>
        public readonly string Tag;
        /// <summary>Tag starts with the ContentPrefix.</summary>
        public readonly bool IsContent;
        /// <summary>Tag starts with the AttributePrefix.</summary>
        public readonly bool IsXmlAttribute;
        /// <summary>How the writer writes it.</summary>
        public readonly FieldShape Shape;
        /// <summary>The writer's element name, or the XML attribute's name (AttributePrefix removed).</summary>
        public readonly string WriteTag;
        public readonly bool ExcludeIfNull;
        public readonly string NullValue;
        public readonly ERecordMode RecordMode;
        public readonly ERecordListMode RecordListMode;

        public FieldLayout(FieldMap map, XmlSerializerAttributeConfig config)
        {
            Map = map;
            Name = map.Name;
            Tag = config.AttributeName(Name);
            string contentPrefix = config.ContentPrefix;
            string attributePrefix = config.AttributePrefix;
            IsContent = !string.IsNullOrEmpty(contentPrefix) && Tag.StartsWith(contentPrefix, System.StringComparison.Ordinal);
            IsXmlAttribute = !string.IsNullOrEmpty(attributePrefix) && Tag.StartsWith(attributePrefix, System.StringComparison.Ordinal);

            WriteTag = Tag;
            if (map.IsRecordList)
                Shape = FieldShape.RecordList;
            else if (map.IsRecord)
                Shape = FieldShape.Record;
            // a list of a basic type (a Text List: BasicTypeList, not a RecordList), item by item (BUG-24)
            else if (map.BasicItemType != null)
                Shape = FieldShape.BasicList;
            else if (IsContent)
                Shape = FieldShape.Content;
            else if (IsXmlAttribute)
            {
                Shape = FieldShape.XmlAttribute;
                WriteTag = Tag.Substring(attributePrefix.Length);
            }
            else
                Shape = FieldShape.Element;

            ExcludeIfNull = config.ExcludeIfNull(Name);
            NullValue = config.NullValue(Name);
            RecordMode = config.RecordMode(Name);
            RecordListMode = config.RecordListMode(Name);
        }
    }

    /// <summary>The attributes of a structure with the settings of one record's config, in the order of the structure.</summary>
    sealed class RecordLayout
    {
        public readonly StructureMap Structure;
        public readonly FieldLayout[] Fields;
        private RecordXmlDeserializer.RecordShape _shape;

        public RecordLayout(StructureMap structure, XmlSerializerAttributeConfig config)
        {
            Structure = structure;
            Fields = new FieldLayout[structure.Fields.Length];
            for (int i = 0; i < Fields.Length; i++)
                Fields[i] = new FieldLayout(structure.Fields[i], config);
        }

        /// <summary>The names the reader reads the record from (RecordXmlDeserializer).</summary>
        public RecordXmlDeserializer.RecordShape ReaderShape
        {
            get
            {
                if (_shape == null)
                    _shape = new RecordXmlDeserializer.RecordShape(this);
                return _shape;
            }
        }
    }
}
