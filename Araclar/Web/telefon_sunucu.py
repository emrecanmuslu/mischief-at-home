"""Telefonda deneme sunucusu: Build/Web klasörünü yerel ağda yayınlar (telefon aynı Wi-Fi'da Safari ile açar).
Kullanım (proje kökünden): python -I Araclar/Web/telefon_sunucu.py [port]
- Önbellek kapalı: her denemede yeni build gelir.
- .wasm doğru türle sunulur (Safari için şart).
- Açılışta telefona girilecek adresi yazar.
"""
import http.server
import os
import socket
import sys

PORT = int(sys.argv[1]) if len(sys.argv) > 1 else 8080
KOK = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "..", "Build", "Web")


def yerel_ip():
    s = socket.socket(socket.AF_INET, socket.SOCK_DGRAM)
    try:
        s.connect(("192.168.1.1", 1))  # paket gönderilmez; yalnız çıkış arayüzü seçilir
        return s.getsockname()[0]
    except OSError:
        return "127.0.0.1"
    finally:
        s.close()


class Isleyici(http.server.SimpleHTTPRequestHandler):
    extensions_map = {
        **http.server.SimpleHTTPRequestHandler.extensions_map,
        ".wasm": "application/wasm",
        ".js": "application/javascript",
        ".data": "application/octet-stream",
    }

    def __init__(self, *a, **k):
        super().__init__(*a, directory=os.path.abspath(KOK), **k)

    def end_headers(self):
        self.send_header("Cache-Control", "no-store, must-revalidate")
        super().end_headers()

    def log_message(self, fmt, *args):
        pass  # sessiz


if __name__ == "__main__":
    if not os.path.isfile(os.path.join(KOK, "index.html")):
        sys.exit("Build/Web/index.html yok: önce Unity'de 'Yaramaz/Telefon Testi (Web build)' çalıştırılmalı.")
    adres = f"http://{yerel_ip()}:{PORT}"
    print(f"Telefonda aç: {adres}", flush=True)
    http.server.ThreadingHTTPServer(("0.0.0.0", PORT), Isleyici).serve_forever()
