#!/bin/bash
# diagnosi: quale OpenSSL c'e' in Fedora e quale serve a YA-ROT
. /etc/os-release
n() { echo "::notice title=ssl::$*"; }
n "$PRETTY_NAME; prima: $(rpm -qa '*openssl*' | tr '\n' ' ') file: $(ls /usr/lib64 | grep -E 'libssl' | tr '\n' ' ')"
dnf install -y -q /dopo/*.rpm libicu xorg-x11-server-Xvfb xwininfo procps-ng dejavu-sans-fonts >/tmp/i 2>&1 || { tail /tmp/i; exit 1; }
n "dopo l'installazione: $(rpm -qa '*openssl*' | tr '\n' ' ') file: $(ls /usr/lib64 | grep -E 'libssl' | tr '\n' ' ')"
for l in libssl.so.3 libssl.so.4 libssl.so.1.1; do n "$l fornita da: $(dnf -q repoquery --whatprovides "$l()(64bit)" 2>/dev/null | tr '\n' ' ')"; done
Xvfb :9 -screen 0 1280x800x24 >/dev/null 2>&1 & sleep 2; export DISPLAY=:9
prova() { ya-rot >/tmp/l 2>&1 & P=$!; sleep 15; if [ -e /proc/$P/exe ]; then n "$1: AVVIATO; ssl caricata: $(grep -oE '[^ ]*lib(ssl|crypto)[^ ]*' /proc/$P/maps | sort -u | tr '\n' ' ') finestre: $(xwininfo -root -tree | grep -c YA-ROT)"; kill $P; sleep 1; else n "$1: NON avviato: $(head -c 600 /tmp/l | tr '\n' ' ')"; fi; }
prova "come installato"
dnf install -y -q openssl-libs >/tmp/i 2>&1; n "openssl-libs: $(rpm -q openssl-libs)"; prova "con openssl-libs"
dnf install -y -q 'libssl.so.3()(64bit)' >/tmp/i 2>&1 || n "libssl.so.3 non installabile: $(tail -c 200 /tmp/i | tr '\n' ' ')"; prova "con libssl.so.3"
