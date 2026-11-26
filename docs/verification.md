# Verificación y límites

La versión actual se identifica como `quiet-home-focus-v2` y fue compilada e instalada en el QN75QN70FAGCZB, Tizen 9, ARMv7 y .NET 6. El código y las ilustraciones actualizados se comprobaron en noviembre de 2026. El fondo genérico sigue disponible cuando no hay una foto local; se conserva compatibilidad con el nombre de fondo de instalaciones anteriores. Las fotos, catálogos reales y capturas personales quedan fuera del repositorio.

## Revisión de selección e imágenes

Antes de instalar se ejecutaron las pruebas de interrupción y navegación rápida sobre SelectionFeedback, además de revisar 24 instantes por transición en composiciones de 1080p y 4K. En el TV se tomaron ocho secuencias de unas 34 muestras de propiedades nativas: escala monótona, objetivo alcanzado y rectángulos de layout estables. El dueño confirmó con el mando que el resultado se veía y se sentía mejor. La actualización posterior de la imagen de Switch 2 conservó ese código de movimiento y se verificó mediante una captura nativa; no hay una segunda confirmación física específica de esa imagen.

Las nuevas variantes de PC, TV y Switch 2 son de 1536 × 1024 y usan una perspectiva más frontal para reducir los bordes diagonales finos. La escena continúa a 1920 × 1080. Las muestras de propiedades, observadas aproximadamente cada 16 ms, no equivalen a medir FPS presentados ni a demostrar una interfaz nativa de 4K/120 Hz. Se retiraron el marcador de revisión y las trazas temporales; el muestreo es optativo y no se inicia en una instalación normal.

## Evidencia anterior del caso de estudio

| Función | Resultado registrado |
|---|---|
| Home y diseño | Botón Home físico y regreso desde búsqueda confirmados. Selectores, catálogo, fuentes y proporciones del fondo persistieron tras reiniciar. |
| Selección | Navegación y capturas de apps, HDMI y accesos; escala centrada de 1,12 en apps/accesos y 1,035 en entradas. |
| Apertura | AppControl en trabajador y continuación en interfaz; solicitudes correctas para ajustes, búsqueda y apps. El refuerzo temporal stock fue aceptado con los permisos del contenedor. |
| Ayuda de volumen | V27 se inició antes de abrir Home manualmente y marcó la ayuda como vista. La operación tardó unos 785 ms fuera del hilo de interfaz. Se confirmó que el volumen cambiaba sin mostrar la guía. |
| Teclado opcional | Se compararon 443 recursos y solo ABC difería. El ejecutable y sus instrucciones en memoria se conservaron. Tras reiniciar, la letra a no abría el panel de variantes y un Down llegaba a h; español y ñ se mantuvieron. |
| Escucha de voz opcional | «Hi Bixby» desactivado persistió sin reaplicarlo. La secuencia off/on/off registró aproximadamente 0,01/3,56/0,00 % de CPU total para el proceso observado, sin detener el servicio completo. |

El reinicio normal cambió el identificador de arranque. No se instalaron servicios root al boot ni reaplicadores de memoria. Las sesiones de validación registraron limpieza del staging y conservación de los archivos de sistema comprobados por el transporte; eso no sustituye revisar cada cambio.

## Comprobaciones del repositorio

Los tests Python comprueban selección y baseline del catálogo, rechazo de IDs inválidos, guardas del plan de primera instalación y restauración de la marca de volumen con un `vconftool` simulado. Ese último caso verifica que un cambio de tipo, un valor desconocido o una lectura fallida no provoquen una escritura.

El launcher y HomeProbe pueden compilarse localmente contra referencias compatibles. Las pruebas del parche de tienda ejecutan las ramas IL de una copia privada; no se incluye esa DLL. Los planes sintéticos y la compilación permiten revisar artefactos, pero no representan una instalación nueva en un TV.

## Qué falta validar en cada adaptación

La instalación completa del repositorio en un segundo TV de fábrica no se ensayó. Tampoco se midieron FPS ni un tiempo fiable hasta contenido reproducible de las apps. Una medición de ajustes por SDB agotó el tiempo de espera y fue descartada.

Tras corregir el retorno de la tienda se confirmaron imagen y sonido en HDMI. No hay una comprobación nueva de reproducción HDMI posterior al cambio visual de noviembre; tampoco se verificaron voz con botón del mando, conexión de un HDMI nuevo ni varios ciclos prolongados de standby en esa ronda. Hay que verificar esas funciones en cada equipo. El selector de arranque permaneció en TV; el autoarranque temprano del proceso Home se observó en este firmware y no acredita ese comportamiento en otros.

Las pruebas de este equipo no amplían el soporte a otros modelos. El flujo de instalación completa en un segundo TV de fábrica sigue sin ensayarse. Usá [la guía de adaptación](adapting-other-tvs.md) para registrar evidencia propia.
