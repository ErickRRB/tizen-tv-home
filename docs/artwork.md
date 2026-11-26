# Imágenes de entradas

Las tarjetas activas son `input-google-tv.png`, `input-ps5.png`, `input-switch-2-v2.png`, `input-pc-v2.png`, `input-tv-v2.png` e `input-hdmi.png`, dentro de `launcher/res`. El código usa una alternativa SVG si el PNG no está disponible. Los tres PNG sin sufijo de PC, TV y Switch se conservan como variantes anteriores; el código actual elige sus versiones `-v2`.

Las variantes actuales de PC, TV y Switch 2 se generaron con la herramienta integrada image_gen a 1536×1024. Se conservaron los fondos verde azulado, ámbar y rojo oscuro y se pidieron pantallas más frontales, marcos rectos, antialiasing suave y ausencia de contornos blancos finos o halos. La perspectiva más frontal reduce la diagonal de alto contraste que se veía escalonada al representar el arte en una tarjeta pequeña. Las otras PNG miden 860×580.

La selección de nombre de fuente considera tanto el nombre editado como el detectado. Las imágenes no cambian las etiquetas ni la identificación del puerto. El filtrado y el ajuste mantienen la proporción de la ilustración y recortan el pequeño sobrante para llenar la tarjeta; no se estira la consola o pantalla.

Estos recursos no convierten la escena de 1920×1080 en una interfaz nativa 4K. El resultado se revisó en capturas del TV y el dueño confirmó la mejora de PC/TV; la última imagen de Switch 2 se comprobó en una captura posterior. Las fotos del fondo personal y los logos de las apps instaladas no se incluyen. Ver [procedencia y recursos](../NOTICE.md) y [selección y movimiento](selection-feedback.md).
