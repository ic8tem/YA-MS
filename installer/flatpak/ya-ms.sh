#!/bin/sh
# YA-MS nel Flatpak: il programma sta in /app (sola lettura); i dati vanno in ~/.var/app/io.github.ic8tem.YA_MS/data/YA-MS
exec /app/lib/ya-ms/YA-MS "$@"
