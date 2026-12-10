# Raccolta degli spot meteor scatter da PSKReporter (MQTT, mqtt.pskreporter.info) per la verifica degli stili.
# Uso: python3 tools/raccogli_spot_mqtt.py <file.tsv> <minuti>
# Scrive le righe nel formato letto da tools/verifica_spot.py:
#   tempo unix; frequenza Hz; SNR; modo; nominativo tx; locator tx; nominativo rx; locator rx; programma
# Modi univocamente MS (MSK144, FSK441, PSK2K, JTMS) su 6 m, 4 m e 2 m.
import sys, json, time
import paho.mqtt.client as mqtt

out, minuti = sys.argv[1], float(sys.argv[2])
f = open(out, 'a', encoding='utf-8')
n = [0]

def on_connect(c, u, fl, rc, *a):
    for band in ('6m', '4m', '2m'):
        for mode in ('MSK144', 'FSK441', 'PSK2K', 'JTMS'):
            c.subscribe('pskr/filter/v2/%s/%s/#' % (band, mode))

def on_message(c, u, m):
    try:
        d = json.loads(m.payload)
        f.write('\t'.join(str(x) for x in (d.get('t', 0), d.get('f', 0), d.get('rp', ''), d.get('md', ''), d.get('sc', ''),
                                           d.get('sl', ''), d.get('rc', ''), d.get('rl', ''), '')) + '\n')
        n[0] += 1
        if n[0] % 20 == 0: f.flush()
    except Exception:
        pass

c = mqtt.Client(mqtt.CallbackAPIVersion.VERSION2)
c.on_connect = on_connect; c.on_message = on_message
c.connect('mqtt.pskreporter.info', 1883, 60)
c.loop_start()
fine = time.time() + minuti * 60
while time.time() < fine:
    time.sleep(30)
    if not c.is_connected():
        try: c.reconnect()
        except Exception: pass
c.loop_stop(); f.close()
print('spot raccolti:', n[0])
