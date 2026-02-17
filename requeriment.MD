# API de Manejo de Inventario (CRUD Básico)

## 1. Objetivo

Desarrollar una API REST que permita gestionar productos y su inventario mediante operaciones básicas de creación, consulta, actualización y eliminación.

---

## 2. Entidad Principal

### Producto ✅

Representa un artículo dentro del inventario.

**Campos:**

- Id (ID)
- Nombre (string)
- Descripcion (string)
- Precio (decimal)
- Stock (int)
- FechaCreacion (datetime)
- Activo (bool)

---

## 3. Endpoints

### Crear Producto
**POST** /api/productos ✅

Crea un nuevo producto.

---

### Obtener Todos los Productos
**GET** /api/productos 

Devuelve la lista de productos.

---

### Obtener Producto por Id
**GET** /api/productos/{id} ✅

Devuelve un producto específico.

---

### Actualizar Producto
**PUT** /api/productos/{id}

Permite modificar los datos del producto.

---

### Eliminar Producto
**DELETE** /api/productos/{id} 

Realiza una eliminación lógica (Activo = false).

--- 

## 4. Reglas Básicas

- No permitir precios negativos.
- No permitir stock negativo.
- Validar que el producto exista antes de actualizar o eliminar.
- El Id debe generarse automáticamente.
