using System;
using System.Collections.Generic;
using System.Text;

namespace OutSystems.NssXmlRecords
{
    class XmlSerializerConfig
    {
        private Dictionary<string, XmlSerializerAttributeConfig> _config;
        private STDefaultXmlConfigStructure _defaultConfig;
        private TypeMapper _typeMapper;
        private readonly Dictionary<string, XmlSerializerAttributeConfig> _lookups = new Dictionary<string, XmlSerializerAttributeConfig>();

        public XmlSerializerConfig(RLRecordXmlConfigRecordList ssXmlConfig, STDefaultXmlConfigStructure defaultConfig)
        {

            _defaultConfig = defaultConfig;
            _config = new Dictionary<string, XmlSerializerAttributeConfig>();

            _typeMapper = new TypeMapper(defaultConfig);

            if ((object)ssXmlConfig == null)
                return;

            ssXmlConfig.Reset();
            ssXmlConfig.StartIteration();
            try
            {
                while (!ssXmlConfig.Eof)
                {


                    STRecordXmlConfigStructure structRecConf = ssXmlConfig.CurrentRec.ssSTRecordXmlConfig;
                    string recordName = NormalizeRecordName(structRecConf.ssRecordName);

                    if (_config.ContainsKey(recordName))
                        throw new ApplicationException("XmlConfig has more than one RecordXmlConfig with RecordName '" + recordName + "'");

                    _config.Add(
                       recordName,
                       new XmlSerializerAttributeConfig(
                           structRecConf.ssAttributesConfig, 
                           _defaultConfig, 
                           structRecConf.ssNamespace,
                           structRecConf.ssEffectiveName,
                           recordName));

                    ssXmlConfig.Advance();
                }
            }
            finally
            {
                ssXmlConfig.EndIteration();
            }

        }

        public XmlSerializerAttributeConfig GetConfig(string recordHierarchicalName)
        {
            return InternalGetConfig(recordHierarchicalName);
        }

        public STDefaultXmlConfigStructure GetDefaultConfig()
        {
            return _defaultConfig;
        }

        // RecordName as the lookup sees it: no spaces around the names, no leading, trailing or doubled '/'.
        private static string NormalizeRecordName(string recordName)
        {
            if (recordName == null)
                return string.Empty;
            List<string> parts = new List<string>();
            foreach (string part in recordName.Split('/'))
            {
                string name = part.Trim();
                if (name.Length > 0)
                    parts.Add(name);
            }
            return string.Join("/", parts);
        }

        // The config of the record at the path "Root/Parent/.../Record". The keys that match:
        // - the path's suffixes ("Level1/Level2/Level3", "Level2/Level3", "Level3");
        // - the root and its next parents with the record, as earlier versions matched ("Level1/Level3").
        // They are tried longest first; between two with as many names, the suffix (whose names are the
        // record's closest parents) wins. With only the keys earlier versions matched, the result is the same.
        // A record of an entity-typed variable or list (InvoiceEntityRecord) is also matched by its entity's
        // name (Invoice, TypeMapper.EntityName) in the record's place; at each length its own name comes first.
        private XmlSerializerAttributeConfig InternalGetConfig(string recordHierarchicalName)
        {
            // the record's name is the last one; it is never followed by '/'
            string entityName = _typeMapper.EntityName(recordHierarchicalName.Substring(recordHierarchicalName.LastIndexOf('/') + 1));
            string lookupKey = entityName == null ? recordHierarchicalName : recordHierarchicalName + "\n" + entityName;

            XmlSerializerAttributeConfig found;
            if (_lookups.TryGetValue(lookupKey, out found))
                return found;

            string[] path = recordHierarchicalName.Split(new char[] { '/' }, StringSplitOptions.RemoveEmptyEntries);
            found = FindConfig(path, entityName)
                ?? new XmlSerializerAttributeConfig(new RLAttributeXmlConfigRecordList(), _defaultConfig);
            _lookups[lookupKey] = found;
            return found;
        }

        private XmlSerializerAttributeConfig FindConfig(string[] path, string entityName)
        {
            if (_config.Count == 0 || path.Length == 0)
                return null;

            string[] records = entityName == null
                ? new string[] { path[path.Length - 1] }
                : new string[] { path[path.Length - 1], entityName };
            XmlSerializerAttributeConfig config;
            for (int names = path.Length; names >= 1; names--)
            {
                foreach (string record in records)
                {
                    // the suffix of 'names' names
                    string parents = string.Join("/", path, path.Length - names, names - 1);
                    if (_config.TryGetValue(parents.Length == 0 ? record : parents + "/" + record, out config))
                        return config;
                }
                foreach (string record in records)
                {
                    // the root and the next names - 2 parents, then the record
                    if (names >= 2 && names < path.Length
                        && _config.TryGetValue(string.Join("/", path, 0, names - 1) + "/" + record, out config))
                        return config;
                }
            }
            return null;
        }

        public TypeMapper TypeMapper
        {
            get
            {
                return this._typeMapper;
            }
        }
    }
}
