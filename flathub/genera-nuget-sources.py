# Genera nuget-sources.json per flatpak-builder: ripristina YA-MS per linux-x64 e linux-arm64 in una cartella vuota
# e scrive, per ogni pacchetto scaricato, l'indirizzo su nuget.org e lo sha512 (come flatpak-dotnet-generator).
import base64, hashlib, json, os, subprocess, sys, tempfile
proj = sys.argv[1]; out = sys.argv[2]; pre = sys.argv[3:]   # comando per eseguire dotnet dentro lo SDK Flatpak
pk = tempfile.mkdtemp(dir=os.getcwd())
for rid in ("linux-x64", "linux-arm64"):
    subprocess.run(pre + ["dotnet", "restore", proj, "-r", rid, "--packages", pk, "-p:SelfContained=true"], check=True)
src = []
for name in sorted(os.listdir(pk)):
    for ver in sorted(os.listdir(os.path.join(pk, name))):
        f = os.path.join(pk, name, ver, name + "." + ver + ".nupkg")
        if not os.path.exists(f): continue
        sha = hashlib.sha512(open(f, "rb").read()).hexdigest()
        src.append({"type": "file", "url": "https://api.nuget.org/v3-flatcontainer/%s/%s/%s.%s.nupkg" % (name, ver, name, ver),
                    "sha512": sha, "dest": "nuget-sources", "dest-filename": "%s.%s.nupkg" % (name, ver)})
json.dump(src, open(out, "w"), indent=4); print(len(src), "pacchetti")
