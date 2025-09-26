📚 MANUAL DE USUARIO - Sistema de Archivos Jerárquico con Árbol AVL
🎯 DESCRIPCIÓN GENERAL
El sistema simula un sistema de archivos jerárquico utilizando un árbol AVL para búsquedas eficientes de carpetas y archivos.
________________________________________
🚀 INICIO RÁPIDO
1. Ejecutar la Aplicación
•	Abrir el proyecto en Visual Studio
•	Presionar Ctrl + F5 (Ejecutar sin depurar)
•	La aplicación se iniciará automáticamente

[Botón Play] → Ejecutar
2. Estructura Inicial
Al abrir la aplicación, verás una estructura de ejemplo pre-cargada:

📁 root/
    📁 documentos/
        📄 cv.docx
        📄 tesis.pdf
    📁 fotos/
        📁 vacaciones/
        📄 playa.jpg
        📄 montaña.jpg
        📄 perfil.jpg
    📁 sistema/
        📄 config.sys
________________________________________
🖥️ INTERFAZ DE USUARIO - DESGLOSE VISUAL
Panel Izquierdo - Árbol de Archivos

📁 Árbol de Archivos
├── 📁 root
│   ├── 📁 documentos
│   │   ├── 📄 cv.docx
│   │   └── 📄 tesis.pdf
│   ├── 📁 fotos
│   │   ├── 📁 vacaciones
│   │   ├── 📄 playa.jpg
│   │   ├── 📄 montaña.jpg
│   │   └── 📄 perfil.jpg
│   └── 📁 sistema
│       └── 📄 config.sys
Características:
•	📁 Carpetas: Icono de carpeta (pueden contener otros elementos)
•	📄 Archivos: Icono de documento (elementos finales)
•	Click en cualquier elemento para seleccionarlo
Panel Derecho - Controles de Operación
Sección 1: Agregar Nuevos Elementos

┌─────────────────────────────┐
│ Nombre: [_______________]   │
│ Tipo:   [▾ Carpeta     ]   │
│         [AGREGAR NODO  ]   │
└─────────────────────────────┘
Sección 2: Búsqueda de Elementos

┌─────────────────────────────┐
│ Buscar: [________] [BUSCAR] │
└─────────────────────────────┘
Sección 3: Recorridos del Árbol AVL

┌─────────────────────────────┐
│ [PREORDEN]  [POSTORDEN]    │
└─────────────────────────────┘
Sección 4: Información del Sistema

┌─────────────────────────────┐
│ Ruta Actual:                │
│ [/root/documentos/cv.docx]  │
│                             │
│ Total nodos: 12             │
└─────────────────────────────┘
________________________________________
📋 OPERACIONES PASO A PASO
1. 🔽 SELECCIONAR ELEMENTOS EN EL ÁRBOL
Procedimiento:
1.	Haz click en cualquier carpeta o archivo del árbol
2.	Observa cómo se actualiza la "Ruta Actual"
Ejemplo visual:

ANTES:  Ruta Actual: [vacío]
DESPUÉS: Ruta Actual: [/root/fotos/playa.jpg]
2. ➕ AGREGAR NUEVOS ELEMENTOS
Pasos detallados:

PASO 1: 📁 Seleccionar carpeta destino
        ↓
PASO 2: ✏️ Escribir nombre en "Nombre"
        ↓  
PASO 3: 📋 Seleccionar tipo en "Tipo"
        ↓
PASO 4: 🖱️ Click en "AGREGAR NODO"
Ejemplo práctico:
1.	Seleccionar 📁 documentos
2.	Escribir contrato.pdf en "Nombre"
3.	Seleccionar Archivo en "Tipo"
4.	Click en "AGREGAR NODO"
Resultado esperado:

📁 documentos/
    📄 cv.docx
    📄 tesis.pdf
    📄 contrato.pdf  ← NUEVO
3. 🔍 BUSCAR ELEMENTOS
Pasos detallados:

PASO 1: 🔎 Escribir término de búsqueda
        ↓
PASO 2: 🖱️ Click en "BUSCAR"
        ↓
PASO 3: 📋 Ver resultados
Ejemplos de búsqueda:

Búsqueda: "tesis.pdf"
✅ Resultado: "Nodo encontrado: tesis.pdf (Archivo)"
            Ruta: /root/documentos/tesis.pdf

Búsqueda: "musica"
❌ Resultado: "Nodo no encontrado"
4. 📊 REALIZAR RECORRIDOS
Recorrido Preorden (Raíz-Izquierda-Derecha):

Click en [PREORDEN] muestra:
┌─────────────────────────────────┐
│ === RECORRIDO PREORDEN ===     │
│ root (Carpeta)                  │
│ documentos (Carpeta)            │
│ cv.docx (Archivo)               │
│ tesis.pdf (Archivo)             │
│ fotos (Carpeta)                 │
│ ...                             │
└─────────────────────────────────┘
Recorrido Postorden (Izquierda-Derecha-Raíz):

Click en [POSTORDEN] muestra:
┌─────────────────────────────────┐
│ === RECORRIDO POSTORDEN ===    │
│ cv.docx (Archivo)               │
│ tesis.pdf (Archivo)             │
│ documentos (Carpeta)            │
│ playa.jpg (Archivo)             │
│ ...                             │
│ root (Carpeta)                  │
└─────────────────────────────────┘
________________________________________
🎮 EJERCICIOS PRÁCTICOS GUIADOS
Ejercicio 1: Crear Estructura de Proyecto Software

OBJETIVO: Crear esta estructura
📁 proyecto_software/
    📄 main.cs
    📄 utilidades.cs
    📁 tests/
    📁 docs/
Pasos:
1.	✅ Seleccionar root
2.	✅ Agregar carpeta proyecto_software
3.	✅ Seleccionar proyecto_software
4.	✅ Agregar archivo main.cs
5.	✅ Agregar archivo utilidades.cs
6.	✅ Agregar carpeta tests
7.	✅ Agregar carpeta docs
Ejercicio 2: Práctica de Búsquedas

PRUEBA ESTAS BÚSQUEDAS:
1. "config.sys" → Debe encontrar
2. "fotos" → Debe encontrar  
3. "imagen.png" → No debe encontrar
4. "vacaciones" → Debe encontrar
Ejercicio 3: Explorar Rutas

SELECCIONA ESTOS ELEMENTOS Y OBSERVA LAS RUTAS:
1. 📄 cv.docx → /root/documentos/cv.docx
2. 📁 vacaciones → /root/fotos/vacaciones
3. 📄 config.sys → /root/sistema/config.sys
________________________________________
⚠️ MENSAJES DEL SISTEMA
Mensajes de Confirmación ✅
•	🟢 "Nodo agregado correctamente"
•	🟢 "Nodo encontrado: [nombre]"
•	🟢 "Recorrido generado correctamente"
Mensajes de Error ❌
•	🔴 "Ingrese un nombre válido" (campo vacío)
•	🔴 "Nodo no encontrado" (búsqueda sin resultados)
•	🔴 "Error al agregar nodo" (problema interno)
Mensajes Informativos ℹ️
•	🔵 "Total nodos: X" (contador actualizado)
•	🔵 "Ruta actualizada" (al seleccionar elemento)
________________________________________
💡 CONSEJOS Y MEJORES PRÁCTICAS
Para Usuarios Principiantes 🎓
1.	Explora primero la estructura de ejemplo
2.	Haz click en diferentes elementos para familiarizarte
3.	Practica con búsquedas simples
4.	Usa nombres descriptivos al agregar elementos
Para Uso Avanzado ⚡
1.	Planifica la estructura antes de comenzar
2.	Mantén una jerarquía lógica
3.	Usa los recorridos para entender la estructura del árbol AVL
4.	Experimenta con estructuras complejas
Consejos de Nomenclatura 📝

✅ RECOMENDADO            ❌ NO RECOMENDADO
proyecto_software         ps
documentos_2024           doc
imagen_portada.png        img1.jpg
configuracion_sistema     conf
________________________________________
🔧 CARACTERÍSTICAS TÉCNICAS
Ventajas del Árbol AVL 🚀

⚡ Búsquedas rápidas: O(log n)
⚡ Balance automático
⚡ Eficiencia garantizada
⚡ Optimizado para muchos elementos
Límites del Sistema 📊
Máximo recomendado: 10,000 elementos
Búsquedas: Instantáneas hasta 1,000 elementos
Rendimiento: Óptimo para estructuras de archivos típicas
________________________________________
🆘 SOLUCIÓN DE PROBLEMAS
Problema: No puedo agregar elementos
✅ SOLUCIÓN: Asegúrate de tener seleccionada una carpeta en el árbol
   - Click en 📁 carpeta destino
   - Verificar que esté resaltada
Problema: La búsqueda no encuentra elementos
✅ SOLUCIÓN: Verificar escritura exacta
   - "cv.docx" ≠ "Cv.Docx"
   - Usar mismo formato de nombre
Problema: El árbol no se actualiza
✅ SOLUCIÓN: Los cambios son automáticos
   - Verificar en el contador "Total nodos"
   - Expandir carpetas para ver nuevos elementos
Problema: Error al ejecutar
✅ SOLUCIÓN: 
   1. Cerrar Visual Studio
   2. Reabrir proyecto  
   3. Compilar (Ctrl+Shift+B)
   4. Ejecutar (Ctrl+F5)
________________________________________
📞 INFORMACIÓN TÉCNICA
Especificaciones del Sistema
🖥️ Plataforma: Windows Forms .NET
💾 Lenguaje: C#
🌐 Algoritmo: Árbol AVL Balanceado
📅 Versión: 1.0
Requisitos del Sistema
✅ Windows 7 o superior
✅ .NET Framework 4.5+
✅ 100MB espacio libre
✅ 2GB RAM recomendado
________________________________________
🎉 RECOMENDACIONES FINALES
Para Aprendizaje
•	Experimenta con diferentes estructuras
•	Compara recorridos Preorden vs Postorden
•	Prueba con 20+ elementos para ver la eficiencia
Para Uso Productivo
•	Mantén nombres consistentes
•	Usa jerarquías lógicas
•	Aprovecha las búsquedas rápidas
Para Desarrollo
•	El código está optimizado para rendimiento
•	Fácil de extender y modificar
•	Base sólida para proyectos más complejos
________________________________________
"La organización es el primer paso hacia la eficiencia"
