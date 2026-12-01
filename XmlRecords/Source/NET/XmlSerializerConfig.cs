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
        private XmlSerializerAttributeConfig InternalGetConfig(string recordHierarchicalName)
        {
            XmlSerializerAttributeConfig found;
            if (_lookups.TryGetValue(recordHierarchicalName, out found))
                return found;

            found = FindConfig(recordHierarchicalName.Split(new char[] { '/' }, StringSplitOptions.RemoveEmptyEntries))
                ?? new XmlSerializerAttributeConfig(new RLAttributeXmlConfigRecordList(), _defaultConfig);
            _lookups[recordHierarchicalName] = found;
            return found;
        }

        private XmlSerializerAttributeConfig FindConfig(string[] path)
        {
            if (_config.Count == 0 || path.Length == 0)
                return null;

            string record = path[path.Length - 1];
            XmlSerializerAttributeConfig config;
            for (int names = path.Length; names >= 1; names--)
            {
                // the suffix of 'names' names
                if (_config.TryGetValue(string.Join("/", path, path.Length - names, names), out config))
                    return config;
                // the root and the next names - 2 parents, then the record
                if (names >= 2 && names < path.Length
                    && _config.TryGetValue(string.Join("/", path, 0, names - 1) + "/" + record, out config))
                    return config;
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
