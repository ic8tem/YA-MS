// YA-MS - impostazioni in data\config.ini (nessun dato in AppData o in C:\Users)
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace YAMS
{
    public class Config
    {
        public string File;
        Dictionary<string, string> v = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        public Config(string file)
        {
            File = file;
            // copia di sicurezza (scelta dell'autore del 18/12/2026): se config.ini manca, e' vuoto o rovinato
            // (crash o mancanza di corrente durante il salvataggio) si riparte da config.ini.bak, l'ultimo salvataggio riuscito
            if (!Read(file) && Read(file + ".bak")) Restored = true;
        }

        public bool Restored;   // vero se le impostazioni vengono dalla copia di sicurezza

        bool Read(string f)
        {
            try
            {
                if (!System.IO.File.Exists(f)) return false;
                string[] lines = System.IO.File.ReadAllLines(f);
                Dictionary<string, string> t = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                bool head = false;
                foreach (string raw in lines)
                {
                    if (raw.IndexOf('\0') >= 0) return false;              // blocchi di zeri: file troncato da un'interruzione
                    string l = raw.Trim();
                    if (l.StartsWith("# YA-MS")) head = true;
                    if (l.Length == 0 || l.StartsWith("#") || l.StartsWith(";")) continue;
                    int i = l.IndexOf('=');
                    if (i > 0) t[l.Substring(0, i).Trim()] = l.Substring(i + 1).Trim();
                }
                if (t.Count == 0 && !head) return false;
                v = t;
                return true;
            }
            catch { return false; }
        }

        public string Get(string key, string def) { string s; return v.TryGetValue(key, out s) ? s : def; }

        public double GetD(string key, double def)
        {
            string s; double d;
            if (v.TryGetValue(key, out s) && double.TryParse(s.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out d)) return d;
            return def;
        }

        public bool GetB(string key, bool def) { string s; return v.TryGetValue(key, out s) ? (s == "1" || s.ToLowerInvariant() == "true") : def; }

        public void Set(string key, string val) { v[key] = val; }
        public void Set(string key, double val) { v[key] = val.ToString("R", CultureInfo.InvariantCulture); }
        public void Set(string key, bool val) { v[key] = val ? "1" : "0"; }

        public void Save()
        {
            List<string> l = new List<string>();
            l.Add("# YA-MS - impostazioni (modificabile a mano)");
            foreach (KeyValuePair<string, string> kv in v) l.Add(kv.Key + "=" + kv.Value);
            // salvataggio sicuro: si scrive un file temporaneo, lo si forza sul disco e poi si sostituisce config.ini
            // tenendo la versione precedente come config.ini.bak; un'interruzione a meta' lascia intatto almeno uno dei due
            string tmp = File + ".tmp";
            try
            {
                using (FileStream fs = new FileStream(tmp, FileMode.Create, FileAccess.Write, FileShare.None))
                using (StreamWriter w = new StreamWriter(fs, new System.Text.UTF8Encoding(false)))
                {
                    foreach (string x in l) w.WriteLine(x);
                    w.Flush(); fs.Flush(true);
                }
                if (System.IO.File.Exists(File)) System.IO.File.Replace(tmp, File, File + ".bak", true);
                else System.IO.File.Move(tmp, File);
            }
            catch
            {
                try { System.IO.File.WriteAllLines(File, l.ToArray()); } catch { }   // ultima risorsa (es. file system senza Replace)
                try { if (System.IO.File.Exists(tmp)) System.IO.File.Delete(tmp); } catch { }
            }
        }
    }
}
