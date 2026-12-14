# Riepilogo onesto dei download delle release (ramo "statistiche", file <repo>/download.csv).
# Uso: python3 tools/riepilogo_statistiche.py <download.csv> [numero di versioni recenti, 4 di partenza]
# - "Installazioni aggiornate": download di SHA256SUMS.txt.sig, che scarica solo l'aggiornamento automatico.
# - Rumore dei robot: robot e mirror scaricano molti file appena esce la release e poi non tornano; i download
#   del giorno di uscita si mostrano a parte, e si contano come "download veri" solo quelli dei giorni successivi.
# Proposta approvata dall'autore il 14/12/2026.
import csv, sys, re, collections

def categoria(f):
    f = f.lower()
    if 'sha256' in f: return None
    regole = [('windows7', 'Windows 7'), ('windows-arm64', 'Windows ARM64'), ('windows-x86', 'Windows 32 bit'),
              ('win-x86', 'Windows 32 bit'), ('windows', 'Windows 64 bit'), ('win', 'Windows 64 bit'),
              ('legacy', 'Mac (macOS 11-13)'), ('mac', 'Mac'), ('osx', 'Mac'), ('freebsd', 'FreeBSD'),
              ('alpine', 'Alpine'), ('raspberry', 'Raspberry Pi'), ('.pkg.tar.zst', 'Arch'), ('.txz', 'Slackware'),
              ('.deb', 'Debian/Ubuntu'), ('.rpm', 'Fedora/openSUSE'), ('appimage', 'AppImage'), ('flatpak', 'Flatpak'),
              ('linux', 'Linux portatile')]
    for k, v in regole:
        if k in f: return v
    return 'altro'

righe = list(csv.DictReader(open(sys.argv[1], encoding='utf-8')))
nver = int(sys.argv[2]) if len(sys.argv) > 2 else 4
ultimo = {}; primo = {}
for r in sorted(righe, key=lambda r: r['giorno']):
    k = (r['versione'], r['file']); n = int(r['scaricati'])
    ultimo[k] = n
    primo.setdefault(k, n)
def chiave(v):
    return [int(x) for x in re.findall(r'\d+', v)]
versioni = sorted({v for v, _ in ultimo}, key=chiave)[-nver:]
for v in versioni:
    file = {f: n for (vv, f), n in ultimo.items() if vv == v}
    sig = file.get('SHA256SUMS.txt.sig', 0)
    cat = collections.Counter(); uscita = 0
    for f, n in file.items():
        c = categoria(f)
        if not c: continue
        p0 = primo[(v, f)]; uscita += p0
        cat[c] += max(0, n - p0)
    dopo = sum(cat.values())
    dettaglio = ', '.join('%s %d' % (k, n) for k, n in cat.most_common() if n > 0) or 'nessuno'
    print('%s: installazioni aggiornate %d; pacchetti scaricati il giorno di uscita %d (anche robot); nei giorni successivi %d: %s' % (v, sig, uscita, dopo, dettaglio))
