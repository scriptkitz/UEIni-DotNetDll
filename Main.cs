using Tools.DotNETCommon;
using UnrealBuildTool;
using static System.Collections.Specialized.BitVector32;

namespace UE
{
    public class Ini
    {
        private FileReference _fileRef;
        private ConfigFile _configFile;
        private ConfigHierarchy _hierarchy;
        public Ini(string iniFile)
        {
            _fileRef = new FileReference(iniFile);
            _configFile = new ConfigFile(_fileRef);
            _hierarchy = new ConfigHierarchy(new ConfigFile[] { _configFile });
        }

        // Get
        public string GetString(string section, string key)
        {
            _hierarchy.GetString(section, key, out string value);
            return value;
        }
        public bool GetBool(string section, string key)
        {
            _hierarchy.GetBool(section, key, out bool value);
            return value;
        }
        public int GetInt(string section, string key)
        {
            _hierarchy.GetInt32(section, key, out int value);
            return value;
        }

        // Set
        public void SetString(string section, string key, string value) {
            ConfigFileSection sect =  _configFile.FindOrAddSection(section);
            // 删除所有存在的Key
            sect.Lines.RemoveAll(x => String.Compare(x.Key, key, StringComparison.OrdinalIgnoreCase) == 0);
            sect.Lines.Add(new ConfigLine(ConfigLineAction.Set, key, value));
            FileReference.MakeWriteable(_fileRef);
            _configFile.Write(_fileRef);
        }

        public void DelKey(string section, string key)
        {
            ConfigFileSection sect = _configFile.FindOrAddSection(section);
            // 删除所有存在的Key
            sect.Lines.RemoveAll(x => String.Compare(x.Key, key, StringComparison.OrdinalIgnoreCase) == 0);
        }

        // Array
        public string[] GetArray(string section, string key)
        {
            if(_hierarchy.GetArray(section, key, out List<string> list))
                return list.ToArray(); 
            return null;
        }

        public void AddValue(string section, string key, string value)
        {
            ConfigFileSection sect = _configFile.FindOrAddSection(section);
            sect.Lines.Add(new ConfigLine(ConfigLineAction.Add, key, value));
        }
        public void RemoveValue(string section, string key, string value)
        {
            ConfigFileSection sect = _configFile.FindOrAddSection(section);
            sect.Lines.Add(new ConfigLine(ConfigLineAction.RemoveKeyValue, key, value));
        }

        public void Save()
        {
            FileReference.MakeWriteable(_fileRef);
            _configFile.Write(_fileRef);
        }
    }
}
