#!/bin/bash
# nel contenitore: prova.sh <comando> <eseguibile>; /prima = .rpm pubblicato, /dopo = .rpm corretto
CMD="$1"; EXE="$2"; . /etc/os-release
nota() { echo "::$1 title=$TIT $ID::$2"; }
if command -v dnf >/dev/null; then ins() { dnf install -y -q "$@"; }; ICU=libicu; PROC=procps-ng; F=dejavu-sans-fonts
else ins() { zypper -nq --no-gpg-checks install --allow-unsigned-rpm "$@"; }; ICU=libicu-devel; PROC=procps; F=dejavu-fonts
  zypper -nq --gpg-auto-import-keys refresh >/dev/null 2>&1
  if ins /prima/*.rpm >/tmp/p 2>&1; then nota notice "PRIMA: si installa (difetto NON confermato)"; rpm -e "$CMD"
  else nota notice "PRIMA: non si installa: $(grep -iE 'nothing provides|nessun' /tmp/p | sort -u | head -4 | tr '\n' ' ')"; fi
fi
ins /dopo/*.rpm >/tmp/i 2>&1 || { cat /tmp/i; nota error "DOPO: installazione fallita: $(tail -c 400 /tmp/i | tr '\n' ' ')"; exit 1; }
nota notice "DOPO: installato; richiede $(rpm -q --requires "$CMD" | grep -v rpmlib | tr '\n' ' ')"
ins xorg-x11-server-Xvfb xwininfo $PROC $F >/tmp/x 2>&1 || { cat /tmp/x; nota error "strumenti di prova: $(tail -c 300 /tmp/x | tr '\n' ' ')"; exit 1; }
Xvfb :9 -screen 0 1280x800x24 >/dev/null 2>&1 & sleep 2; export DISPLAY=:9
avvia() {   # riesce se il programma e' vivo dopo 15 s e ha aperto una finestra (attesa massima 45 s)
  "$CMD" >/tmp/l 2>&1 & P=$!
  for i in $(seq 45); do sleep 1
    X=$(readlink /proc/$P/exe) || return 1
    W=$(xwininfo -root -tree | grep -E '^ +0x[0-9a-f]+ "' | grep -vE ' (1x1|10x10)\+' | head -2 | tr -s ' ' | tr '\n' ' ')
    [ $i -ge 15 ] && [ -n "$W" ] && [ "$(basename "$X")" = "$EXE" ] && return 0
  done; return 1
}
S="senza ICU aggiunta ($(rpm -qa 'libicu*' | tr '\n' ' '))"
if ! avvia; then
  nota warning "non avviato $S: $(head -c 300 /tmp/l | tr '\n' ' ')"; kill $P 2>/dev/null
  ins $ICU >/dev/null 2>&1; S="con ICU aggiunta"
  avvia || { cat /tmp/l; xwininfo -root -tree; nota error "NON AVVIATO $S: $(tail -c 400 /tmp/l | tr '\n' ' ')"; exit 1; }
fi
sleep 10; [ -e /proc/$P/exe ] || { nota error "si e' chiuso dopo l'avvio: $(tail -c 300 /tmp/l | tr '\n' ' ')"; exit 1; }
nota notice "OpenSSL caricata: $(grep -oE 'libssl[^ ]*' /proc/$P/maps | sort -u | tr '\n' ' ')"
nota notice "DOPO: avviato $S; $X; finestra $W"
