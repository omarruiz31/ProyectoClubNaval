# 📖 Guía de Mantenimiento - Estándares de Diseño

## Introducción

Este documento establece los estándares de diseño visual para el proyecto **ProyectoClubNaval**. Todos los formularios nuevos o modificados deben seguir estas directrices para mantener la consistencia visual.

---

## 1. Paleta de Colores Autorizada

### Colores Primarios (Obligatorios)

| Nombre | RGB | HEX | Uso |
|--------|-----|-----|-----|
| Azul Profesional | (0, 102, 204) | #0066CC | Botones principales, encabezados |
| Azul Marino | (0, 60, 120) | #003C78 | Títulos |
| Verde | (34, 177, 76) | #22B14C | Crear/Guardar |
| Celeste | (52, 152, 219) | #3498DB | Acciones secundarias |
| Rojo | (231, 76, 60) | #E74C3C | Eliminar |
| Gris Claro | (240, 245, 250) | #F0F5FA | Fondo |
| Gris Oscuro | (64, 64, 64) | #404040 | Texto |
| Blanco | (255, 255, 255) | #FFFFFF | Texto en botones |

**⚠️ PROHIBIDO:** Utilizar otros colores sin aprobación

---

## 2. Tipografía

### Fuente Principal
- **Font Family:** Segoe UI
- **Alternativa:** Arial (si Segoe UI no está disponible)

### Tamaños Autorizados

| Elemento | Tamaño | Peso | Uso |
|----------|--------|------|-----|
| Títulos Principales | 18pt | Bold | Encabezados de formularios |
| Títulos Secundarios | 14pt | Bold | Subtítulos |
| Etiquetas | 11pt | Bold | Labels de campos |
| Botones | 10-11pt | Bold | Texto en botones |
| Texto | 10pt | Regular | Información general |

**⚠️ PROHIBIDO:** Usar tamaños de fuente diferentes (ej: 13pt, 15pt)

---

## 3. Dimensiones Estándar

### Botones

```csharp
// Botón Pequeño (Búsqueda, Secundario)
Size: new Size(140, 30)

// Botón Mediano (Formularios)
Size: new Size(240, 40)

// Botón Grande (Menús, Acciones Críticas)
Size: new Size(300, 45) o new Size(350, 50)
```

### Campos de Entrada (TextBox)

```csharp
// Campo Corto (ID, Números)
Size: new Size(150, 30)

// Campo Normal (Nombres, Datos Estándar)
Size: new Size(280, 30)

// Campo Largo (Direcciones, Comentarios)
Size: new Size(360, 30)
```

### Imágenes (PictureBox)

```csharp
// Foto de Perfil
Size: new Size(260, 290)
BorderStyle: FixedSingle
SizeMode: StretchImage

// Foto de Barco
Size: new Size(270, 330)
BorderStyle: FixedSingle
SizeMode: StretchImage
```

---

## 4. Convenciones de Nombres

### Controles

```csharp
// Botones
BUT_Guardar
BUT_Eliminar
BUT_Consultar
BUT_Buscar

// Labels
LBL_Titulo
label1 (para títulos dinámicos)

// TextBox
TXTBOX_Nombre
TXTBOX_IdPersona

// ComboBox
COMBOX_Cargo

// PictureBox
PICBOX_ImgPerfil
PICBOX_ImgBarco

// DataGridView
DGV_Personas
DGV_Barcos
```

---

## 5. Esquema de Acciones y Colores

### Crear / Agregar
```csharp
Botón: BUT_Agregar / BUT_Guardar
Color: Verde RGB(34, 177, 76)
Emoji: ➕ o ✓
Tamaño: Grande (300x45px)
Ubicación: Centro o abajo del formulario
```

### Consultar / Buscar
```csharp
Botón: BUT_Consultar / BUT_Buscar
Color: Azul RGB(0, 102, 204)
Emoji: 🔍 o 📋
Tamaño: Mediano/Grande
```

### Actualizar / Editar
```csharp
Botón: BUT_Actualizar
Color: Celeste RGB(52, 152, 219)
Emoji: ✏️
Tamaño: Mediano (240x40px)
```

### Eliminar
```csharp
Botón: BUT_Eliminar
Color: Rojo RGB(231, 76, 60)
Emoji: 🗑️
Tamaño: Grande (300x45px)
Ubicación: Centro, con confirmación
```

### Secundarios
```csharp
Botón: BUT_SeleccionarFoto
Color: Celeste RGB(52, 152, 219)
Emoji: 📷
Tamaño: Pequeño (140-260px)
```

---

## 6. Estructura de Formularios

### Estructura Recomendada

```
┌─────────────────────────────────┐
│  🎨 Título Principal (18pt)     │  ← RGB(0, 60, 120)
├─────────────────────────────────┤
│                                 │
│  Etiqueta: Campo de entrada     │  ← RGB(64, 64, 64), 11pt Bold
│                                 │
│  ┌─────────────────────────┐    │
│  │ Texto aquí              │    │  ← Campo de 280x30px
│  └─────────────────────────┘    │
│                                 │
│  [Botón Verde]  [Botón Azul]    │  ← Botones grandes
│                                 │
└─────────────────────────────────┘

Fondo: RGB(240, 245, 250)
```

### Distribución de Controles

- **Menús Principales:** 2 o 3 columnas, botones grandes
- **Formularios de Datos:** 2 columnas (izquierda datos, derecha foto)
- **Consultas:** Grid arriba, filtros/botones abajo

---

## 7. Emojis Estándar

**OBLIGATORIO:** Usar estos emojis en los botones

```csharp
// Acciones Principales
➕ Agregar / Crear
✓ Guardar / Confirmar
🗑️ Eliminar / Borrar
✏️ Actualizar / Editar
🔍 Buscar / Consultar

// Información
👤 Persona
🚢 Barco
👥 Personas
📋 Listado
📊 Datos/Estadísticas
⚠️ Advertencia

// Utilidad
📷 Fotografía / Imagen
🔄 Recargar / Actualizar
⛵ Navegación / Salidas
🌊 Agua / Club Naval
```

---

## 8. Checklist para Nuevos Formularios

Cuando crees un nuevo formulario, verifica:

- [ ] **Fondo:** BackColor = RGB(240, 245, 250)
- [ ] **Título:** 18pt Bold, RGB(0, 60, 120), con emoji
- [ ] **Etiquetas:** 11pt Bold, RGB(64, 64, 64)
- [ ] **TextBox:** 10pt, 280-300x30px (normal)
- [ ] **Botones:** Colores apropiados según acción
- [ ] **Botones Principales:** 300x45px mínimo
- [ ] **Emojis:** Incluidos en todos los botones
- [ ] **Nombre de Controles:** Siguen convenciones
- [ ] **Nombre de Formulario:** "Club Naval - [Descripción]"
- [ ] **Distribución:** Clara y balanceada

---

## 9. Errores Comunes a Evitar

### ❌ INCORRECTO

```csharp
// 1. Cambiar colores arbitrariamente
button.BackColor = System.Drawing.Color.Blue;  // ❌ Azul estándar de Windows

// 2. Tamaños inconsistentes
button.Size = new Size(120, 35);  // ❌ No es tamaño estándar

// 3. Sin emojis
button.Text = "Guardar";  // ❌ Falta emoji

// 4. Fuentes diferentes
label.Font = new Font("Arial", 14F);  // ❌ No es Segoe UI

// 5. Botones sin colores diferenciados
// Guardar, Eliminar, Consultar todos con mismo color  // ❌

// 6. Título sin estilo
label1.Text = "Formulario";  // ❌ Falta tamaño, color y emoji
```

### ✅ CORRECTO

```csharp
// 1. Usar colores autorizados
button.BackColor = System.Drawing.Color.FromArgb(34, 177, 76);  // ✅ Verde

// 2. Tamaños estándar
button.Size = new Size(300, 45);  // ✅ Tamaño grande

// 3. Con emoji descriptivo
button.Text = "✓ Guardar";  // ✅ Incluye emoji

// 4. Fuente Segoe UI
label.Font = new Font("Segoe UI", 11F, FontStyle.Bold);  // ✅

// 5. Colores según acción
// Guardar: Verde, Eliminar: Rojo, Consultar: Azul  // ✅

// 6. Título con estilo completo
label.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
label.ForeColor = System.Drawing.Color.FromArgb(0, 60, 120);
label.Text = "📋 Consultar Datos";  // ✅
```

---

## 10. Validación de Compilación

Antes de hacer commit:

```powershell
# Compilar proyecto
dotnet build

# Verificar sin errores
# Verificar sin warnings relacionados con UI
```

---

## 11. Documentación de Cambios

Si modifiques estilos de formularios, actualiza:

1. **CAMBIOS_MODERNIZACION.md** - Lista de cambios visuales
2. **GUIA_COLORES.md** - Paleta actualizada
3. **Este archivo** - Nuevas reglas si aplica

---

## 12. Contacto y Preguntas

En caso de dudas sobre estilos o consistencia visual:

1. Consulta **GUIA_COLORES.md**
2. Revisa formularios existentes de referencia
3. Verifica el **Checklist para Nuevos Formularios**

---

## Resumen de Estándares Clave

| Aspecto | Estándar |
|--------|----------|
| **Fondo** | RGB(240, 245, 250) |
| **Fuente** | Segoe UI |
| **Tamaño Título** | 18pt Bold |
| **Tamaño Etiqueta** | 11pt Bold |
| **Botón Crear** | Verde + ➕ |
| **Botón Eliminar** | Rojo + 🗑️ |
| **Botón Consultar** | Azul + 🔍 |
| **Botón Guardar** | Verde + ✓ |
| **Tamaño Botón Principal** | 300x45px |

---

✅ **Última Actualización:** 2024
✅ **Versión:** 1.0
✅ **Estado:** Vigente

