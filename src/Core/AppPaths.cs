// YA-MS - cartelle del programma: tutti i dati stanno nella cartella "data" accanto al programma
// (Windows C:\YA-MS, Linux ~/YA-MS). Niente AppData.
// Solo su Mac (dalla 1.9.0, segnalazione n. 2 di 4Z5CP, approvata dall'autore il 23/12/2026) i dati stanno in
// ~/Library/Application Support/YA-MS: accanto a YA-MS.app nasceva una cartella "data" dentro Applicazioni.
using System;
using System.IO;

namespace YAMS
{
    public static class AppPaths
    {
        public const string AppName = "YA-MS";
        // versione dal file VERSION (scritta nell'eseguibile durante la compilazione), senza il codice del commit
        public static readonly string Version = ReadVersion();
        static string ReadVersion()
        {
            try
            {
                System.Reflection.AssemblyInformationalVersionAttribute a = (System.Reflection.AssemblyInformationalVersionAttribute)Attribute.GetCustomAttribute(
                    typeof(AppPaths).Assembly, typeof(System.Reflection.AssemblyInformationalVersionAttribute));
                string v = a != null ? a.InformationalVersion : typeof(AppPaths).Assembly.GetName().Version.ToString(3);
                int i = v.IndexOf('+');
                return i > 0 ? v.Substring(0, i) : v;
            }
            catch { return "0.0.0"; }
        }
        public const string Author = "a cura di Costantino IC8TEM";
        public static string Title { get { return AppName + " " + Version + " - " + Author; } }

        static string dataDir;

        // Cartella del programma: quella dell'eseguibile; su Mac, quella che contiene YA-MS.app
        public static string AppDir
        {
            get
            {
                string b = AppContext.BaseDirectory.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
                int i = b.IndexOf(".app" + Path.DirectorySeparatorChar + "Contents", StringComparison.OrdinalIgnoreCase);
                if (i > 0)
                {
                    string bundle = b.Substring(0, i + 4);
                    return Path.GetDirectoryName(bundle) ?? b;
                }
                return b;
            }
        }

        public static string DataDir
        {
            get
            {
                if (dataDir != null) return dataDir;
                if (OperatingSystem.IsMacOS()) dataDir = MacDataDir(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), AppDir);
                else dataDir = Path.Combine(AppDir, "data");
                // cartella del programma in sola lettura (Mac: avvio dal DMG o dalla copia protetta di Gatekeeper;
                // Flatpak: /app): i dati vanno in una cartella personale scrivibile, altrimenti il programma non parte
                if (!Writable(dataDir)) { dataDir = FallbackDataDir(); ReadOnlyProgramFolder = true; }
                Directory.CreateDirectory(dataDir);
                SeedFrom(Path.Combine(AppContext.BaseDirectory, "data"));
                // su Mac i dati di partenza sono dentro il pacchetto (Contents/Resources/data)
                SeedFrom(Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "Resources", "data")));
                return dataDir;
            }
        }

        // Mac: ~/Library/Application Support/YA-MS. Al primo avvio copia i dati delle versioni precedenti (accanto a
        // YA-MS.app oppure ~/YA-MS/data, i piu' recenti); la vecchia cartella non si tocca. La copia si fa in una cartella
        // provvisoria e si rinomina alla fine: se si interrompe si riparte da capo, se non riesce si continua con la vecchia.
        public static string MacDataDir(string home, string appDir)
        {
            string dst = Path.Combine(home, "Library", "Application Support", AppName);
            if (Directory.Exists(dst)) return dst;
            string old = null; DateTime oldT = DateTime.MinValue;
            foreach (string c in new[] { Path.Combine(appDir, "data"), Path.Combine(home, AppName, "data") })
            {
                // sciami.csv c'e' solo nei dati di YA-MS: in Applicazioni una cartella "data" puo' essere di un altro programma
                if (!File.Exists(Path.Combine(c, "sciami.csv"))) continue;
                string cfg = Path.Combine(c, "config.ini");
                DateTime t = File.GetLastWriteTimeUtc(File.Exists(cfg) ? cfg : Path.Combine(c, "sciami.csv"));
                if (old == null || t > oldT) { old = c; oldT = t; }
            }
            if (old == null) return dst;
            string tmp = dst + ".copia";
            try
            {
                if (Directory.Exists(tmp)) Directory.Delete(tmp, true);
                CopyData(old, tmp, true);
                Directory.Move(tmp, dst);
                return dst;
            }
            catch
            {
                try { if (Directory.Exists(tmp)) Directory.Delete(tmp, true); } catch { }
                return Directory.Exists(dst) ? dst : old;
            }
        }

        // copia una cartella con le sottocartelle, conservando le date (servono a CALL3 e alle traduzioni);
        // in cima salta il pacchetto dell'aggiornamento e i file di blocco dell'istanza
        static void CopyData(string src, string dst, bool top)
        {
            Directory.CreateDirectory(dst);
            foreach (string f in Directory.GetFiles(src))
            {
                string n = Path.GetFileName(f);
                if (top && (n == "ya-ms.lock" || n == "ya-ms.mostra" || n == "ya-ms.riavvio" || n.StartsWith(".prova-scrittura-", StringComparison.Ordinal))) continue;
                string d = Path.Combine(dst, n);
                File.Copy(f, d, true);
                File.SetLastWriteTimeUtc(d, File.GetLastWriteTimeUtc(f));
            }
            foreach (string sub in Directory.GetDirectories(src))
            {
                string n = Path.GetFileName(sub);
                if (top && n == "aggiornamento") continue;
                CopyData(sub, Path.Combine(dst, n), false);
            }
        }

        // true se la cartella del programma non e' scrivibile e i dati stanno nella cartella personale
        public static bool ReadOnlyProgramFolder;

        // il programma e' gestito da un gestore di pacchetti che lo aggiorna da se' (Flatpak)
        public static bool PackageManaged { get { return !string.IsNullOrEmpty(Environment.GetEnvironmentVariable("FLATPAK_ID")); } }

        static bool Writable(string dir)
        {
            try
            {
                Directory.CreateDirectory(dir);
                string t = Path.Combine(dir, ".prova-scrittura-" + Environment.ProcessId);
                File.WriteAllText(t, "");
                File.Delete(t);
                return true;
            }
            catch { return false; }
        }

        // Linux (anche Flatpak): $XDG_DATA_HOME/YA-MS/data (di solito ~/.local/share); Mac: ~/YA-MS/data; Windows: Documenti\YA-MS\data
        static string FallbackDataDir()
        {
            string home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            if (OperatingSystem.IsWindows())
                return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), AppName, "data");
            if (OperatingSystem.IsMacOS()) return Path.Combine(home, AppName, "data");
            string xdg = Environment.GetEnvironmentVariable("XDG_DATA_HOME");
            if (string.IsNullOrEmpty(xdg)) xdg = Path.Combine(home, ".local", "share");
            return Path.Combine(xdg, AppName, "data");
        }

        // copia i file di partenza mancanti (non sovrascrive quelli gia' presenti o modificati dall'utente)
        static void SeedFrom(string src)
        {
            try
            {
                if (!Directory.Exists(src)) return;
                if (Path.GetFullPath(src).TrimEnd('/', '\\') == Path.GetFullPath(dataDir).TrimEnd('/', '\\')) return;
                foreach (string f in Directory.GetFiles(src))
                {
                    string d = Path.Combine(dataDir, Path.GetFileName(f));
                    if (!File.Exists(d)) File.Copy(f, d);
                }
                // traduzioni dell'interfaccia (data/lingue): sono file del programma, si aggiornano se quelli nuovi sono piu' recenti
                string ls = Path.Combine(src, "lingue");
                if (Directory.Exists(ls))
                {
                    string ld = Path.Combine(dataDir, "lingue");
                    Directory.CreateDirectory(ld);
                    foreach (string f in Directory.GetFiles(ls))
                    {
                        try
                        {
                            string d = Path.Combine(ld, Path.GetFileName(f));
                            if (!File.Exists(d) || File.GetLastWriteTimeUtc(f) > File.GetLastWriteTimeUtc(d)) File.Copy(f, d, true);
                        }
                        catch { }
                    }
                }
            }
            catch { }
        }

        public static string DocDir { get { return Path.Combine(AppDir, "doc"); } }
    }
}
