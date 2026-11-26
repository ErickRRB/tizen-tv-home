# Foco y movimiento

El foco amplía HDMI un 3,5 % y apps/botones un 12 %. Imagen y borde son hijos del mismo control; la transformación no cambia los rectángulos de layout. La curva nativa EaseOutSine dura 180 ms. Al interrumpirla se conserva CurrentScale antes de detener la animación. Ese vector pertenece a View y no se debe liberar. La pausa completa el tamaño objetivo y la reconstrucción detiene las animaciones antes de destruir las vistas.

`dotnet run --project tests/selection-feedback/Tests.csproj -p:NuGetAudit=false` ejecuta el código de SelectionFeedback con dobles de NUI para comprobar interrupciones, navegación rápida, fin y movimiento reducido. No mide rendimiento del motor nativo. La revisión de navegador inspeccionó 24 instantes por transición y geometría a 1080p y 4K antes de instalar.

En el QN70F se registraron ocho transiciones nativas con unas 34 muestras por transición: escala monótona, destino alcanzado y rectángulos base estables. Los cambios de propiedad se observaron aproximadamente cada 16 ms; no demuestra FPS presentados por el panel ni una interfaz nativa 4K. El dueño confirmó mejora de aspecto y sensación con el mando. El marcador opcional `selection-review.enabled` se retiró y las trazas temporales se eliminaron. Sin ese marcador no se inicia el muestreo. Nunca se envían estos datos a una red.

PC, TV y Switch 2 usan ilustraciones generadas de 1536×1024, con marcos más frontales y filtrado BoxThenLinear. El tamaño de textura se prepara antes de la animación; no se decodifica una imagen por fotograma. La escena del launcher conserva 1920×1080. Generar una imagen más grande no convierte esa escena en 4K.

Los archivos y sus variantes se describen en [imágenes de entradas](artwork.md).
