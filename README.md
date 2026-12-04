# Flappy Bird (Android)

Port Android del decomp de Flappy Bird para Windows Phone (XNA) con MonoGame.

- App: "Flappy Bird", paquete com.flappybird.android
- Ultrawide sin estirar: el mundo 480x800 se escala uniformemente; el espacio extra se reparte a los lados (o arriba/abajo en pantallas muy altas) y los botones se anclan a los bordes.
- El APK no incluye assets del juego. Al abrir la app se pide que elijas tu copia legal (un .zip o .xap que contenga spritesheet_data.xml, los sprites, la fuente y los sonidos). La app la copia en su almacenamiento interno y la reutiliza.
- Compilación: GitHub Actions (.github/workflows/android.yml) genera el APK.
