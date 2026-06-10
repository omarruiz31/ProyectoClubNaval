# 🎨 Guía de Colores - ProyectoClubNaval

## Paleta de Colores Utilizada

### Color Primario - Azul Profesional
```csharp
System.Drawing.Color.FromArgb(0, 102, 204)  // RGB(0, 102, 204)
// HEX: #0066CC
// Uso: Botones principales, encabezados de datos
```

### Color de Títulos - Azul Marino Oscuro
```csharp
System.Drawing.Color.FromArgb(0, 60, 120)  // RGB(0, 60, 120)
// HEX: #003C78
// Uso: Títulos principales (18pt Bold)
```

### Color de Éxito - Verde Profesional
```csharp
System.Drawing.Color.FromArgb(34, 177, 76)  // RGB(34, 177, 76)
// HEX: #22B14C
// Uso: Botones "Guardar", "Agregar", "Crear"
```

### Color de Acciones - Azul Cielo
```csharp
System.Drawing.Color.FromArgb(52, 152, 219)  // RGB(52, 152, 219)
// HEX: #3498DB
// Uso: Botones secundarios, "Actualizar", "Seleccionar Foto"
```

### Color de Eliminación - Rojo Profesional
```csharp
System.Drawing.Color.FromArgb(231, 76, 60)  // RGB(231, 76, 60)
// HEX: #E74C3C
// Uso: Botones "Eliminar", acciones peligrosas
```

### Color de Fondo - Gris Claro
```csharp
System.Drawing.Color.FromArgb(240, 245, 250)  // RGB(240, 245, 250)
// HEX: #F0F5FA
// Uso: BackColor de formularios
```

### Color de Texto - Gris Oscuro
```csharp
System.Drawing.Color.FromArgb(64, 64, 64)  // RGB(64, 64, 64)
// HEX: #404040
// Uso: Etiquetas de campos, texto descriptivo
```

### Color de Texto - Blanco
```csharp
System.Drawing.Color.White  // RGB(255, 255, 255)
// HEX: #FFFFFF
// Uso: Texto en botones, encabezados de tablas
```

---

## 🎯 Ejemplos de Aplicación

### Botón Verde - Guardar
```csharp
button.BackColor = System.Drawing.Color.FromArgb(34, 177, 76);
button.ForeColor = System.Drawing.Color.White;
button.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
button.Text = "✓ Guardar Persona";
```

### Botón Azul - Acciones Principales
```csharp
button.BackColor = System.Drawing.Color.FromArgb(0, 102, 204);
button.ForeColor = System.Drawing.Color.White;
button.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
button.Text = "🔍 Consultar";
```

### Botón Rojo - Eliminar
```csharp
button.BackColor = System.Drawing.Color.FromArgb(231, 76, 60);
button.ForeColor = System.Drawing.Color.White;
button.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
button.Text = "🗑️ Eliminar";
```

### Título Principal
```csharp
label.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
label.ForeColor = System.Drawing.Color.FromArgb(0, 60, 120);
label.Text = "🚢 Gestión de Barcos";
```

### DataGridView Encabezados
```csharp
dataGridView.ColumnHeadersDefaultCellStyle.BackColor = 
	System.Drawing.Color.FromArgb(0, 102, 204);
dataGridView.ColumnHeadersDefaultCellStyle.ForeColor = 
	System.Drawing.Color.White;
dataGridView.ColumnHeadersDefaultCellStyle.Font = 
	new Font("Segoe UI", 10F, FontStyle.Bold);
```

---

## 📐 Dimensiones Estándar

### Botones
| Tipo | Ancho | Alto | Uso |
|------|-------|------|-----|
| Pequeño | 140px | 30px | Búsqueda, acciones secundarias |
| Mediano | 240px | 40px | Botones de formularios |
| Grande | 300x350px | 45-50px | Menús principales, acciones críticas |

### Campos de Entrada
| Tipo | Ancho | Alto | Uso |
|------|-------|------|-----|
| Corto | 150px | 30px | ID, valores pequeños |
| Normal | 280-300px | 30px | Nombre, datos estándar |
| Largo | 360px | 30px | Dirección, comentarios |

### Etiquetas
| Tipo | Tamaño Fuente | Estilo | Uso |
|------|---------------|--------|-----|
| Título | 18pt | Bold | Títulos principales |
| Subtítulo | 14pt | Bold | Títulos secundarios |
| Normal | 11pt | Bold | Etiquetas de campos |
| Texto | 10pt | Regular | Información general |

---

## 🎨 Esquema de Colores por Acción

### CREAR / AGREGAR
```
Color: Verde RGB(34, 177, 76)
Emoji: ➕
Ejemplo: "➕ Agregar Persona"
```

### CONSULTAR / BUSCAR
```
Color: Azul RGB(0, 102, 204)
Emoji: 🔍 📋
Ejemplo: "🔍 Buscar" o "📋 Ver Todos"
```

### ACTUALIZAR / EDITAR
```
Color: Celeste RGB(52, 152, 219)
Emoji: ✏️
Ejemplo: "✏️ Actualizar Persona"
```

### ELIMINAR
```
Color: Rojo RGB(231, 76, 60)
Emoji: 🗑️
Ejemplo: "🗑️ Eliminar Persona"
```

### GUARDAR / CONFIRMAR
```
Color: Verde RGB(34, 177, 76)
Emoji: ✓
Ejemplo: "✓ Guardar Persona"
```

---

## 🖼️ Emojis Utilizados

| Contexto | Emoji | Significado |
|----------|-------|------------|
| Barcos | 🚢 | Gestión de barcos |
| Personas | 👥 | Gestión de personas |
| Búsqueda | 🔍 | Consultar/Buscar |
| Actualizar | ✏️ | Editar/Actualizar |
| Eliminar | 🗑️ | Borrar |
| Guardar | ✓ | Confirmar/Guardar |
| Fotografía | 📷 | Seleccionar imagen |
| Lista | 📋 | Ver listados |
| Gráficos | 📊 | Datos/Estadísticas |
| Usuario | 👤 | Persona/Perfil |
| Advertencia | ⚠️ | Acción peligrosa |
| Ola | 🌊 | Club Naval |
| Navegación | ⛵ | Salidas/Viajes |
| Recarga | 🔄 | Actualizar datos |

---

## 💾 Código Reutilizable

### Establecer Fondo de Formulario
```csharp
this.BackColor = System.Drawing.Color.FromArgb(240, 245, 250);
```

### Crear Botón Estándar (Verde - Crear)
```csharp
button.BackColor = System.Drawing.Color.FromArgb(34, 177, 76);
button.ForeColor = System.Drawing.Color.White;
button.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
button.UseVisualStyleBackColor = false;
```

### Crear Botón de Eliminación (Rojo)
```csharp
button.BackColor = System.Drawing.Color.FromArgb(231, 76, 60);
button.ForeColor = System.Drawing.Color.White;
button.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
button.UseVisualStyleBackColor = false;
```

### Crear Etiqueta Título
```csharp
label.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
label.ForeColor = System.Drawing.Color.FromArgb(0, 60, 120);
```

### Crear Etiqueta de Campo
```csharp
label.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
label.ForeColor = System.Drawing.Color.FromArgb(64, 64, 64);
```

### Estilizar DataGridView
```csharp
dataGridView.ColumnHeadersDefaultCellStyle.BackColor = 
	System.Drawing.Color.FromArgb(0, 102, 204);
dataGridView.ColumnHeadersDefaultCellStyle.ForeColor = 
	System.Drawing.Color.White;
dataGridView.ColumnHeadersDefaultCellStyle.Font = 
	new Font("Segoe UI", 10F, FontStyle.Bold);
dataGridView.BackgroundColor = System.Drawing.Color.White;
```

---

## 🔄 Consistencia Visual

Todos los formularios modernizados siguen estas reglas:

1. **Fondo:** Siempre RGB(240, 245, 250) - Gris claro
2. **Títulos:** Siempre 18pt Bold, RGB(0, 60, 120)
3. **Botones Crear:** Siempre Verde + ➕
4. **Botones Consultar:** Siempre Azul + 🔍 o 📋
5. **Botones Eliminar:** Siempre Rojo + 🗑️
6. **Etiquetas:** Siempre 11pt Bold, RGB(64, 64, 64)
7. **TextBox:** Siempre 10pt, tamaño 280-300x30px

---

**Guía de Colores:** ✅ Completa
**Última Actualización:** 2024
