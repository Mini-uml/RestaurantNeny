# 🍽️ RestaurantNeny

## Descripción

RestaurantNeny es una aplicación web desarrollada con ASP.NET Core MVC que permite administrar el menú de un restaurante mediante operaciones CRUD (Crear, Consultar, Editar y Eliminar productos). El sistema incluye autenticación de usuarios y pruebas automatizadas utilizando Selenium WebDriver y NUnit.

---

## Tecnologías utilizadas

- ASP.NET Core MVC (.NET 8)
- C#
- Entity Framework Core
- SQLite
- Bootstrap 5
- Selenium WebDriver
- NUnit
- Visual Studio 2022
- Git y GitHub

---

## Funcionalidades

- Inicio de sesión de usuarios.
- Visualización del menú del restaurante.
- Registro de nuevos productos.
- Edición de productos existentes.
- Eliminación de productos.
- Validaciones mediante Data Annotations.
- Interfaz responsive con Bootstrap.

---

## Pruebas automatizadas

El proyecto incluye pruebas automatizadas desarrolladas con Selenium WebDriver y NUnit.

### Casos de prueba implementados

- ✅ Login exitoso.
- ✅ Login con credenciales incorrectas.
- ✅ Registro de un nuevo producto.
- ✅ Edición de un producto existente.
- ✅ Eliminación de un producto.

---

## Estructura del proyecto

```
RestaurantNeny
│
├── Controllers
├── Models
├── Views
├── Data
├── wwwroot
├── RestaurantNeny.Tests
│   ├── Pages
│   ├── Tests
│   └── Utilities
└── README.md
```

---

## Requisitos

- Visual Studio 2022
- .NET 8 SDK
- Microsoft Edge
- Edge WebDriver
- SQLite

---

## Cómo ejecutar el proyecto

1. Clonar el repositorio.

```bash
git clone https://github.com/TU-USUARIO/RestaurantNeny.git
```

2. Abrir la solución en Visual Studio.

3. Restaurar los paquetes NuGet.

4. Ejecutar la aplicación.

5. Iniciar sesión con:

**Usuario**

```
admin
```

**Contraseña**

```
123456
```

---

## Ejecución de pruebas

1. Abrir el Explorador de pruebas en Visual Studio.

2. Ejecutar todas las pruebas.

Las pruebas automatizadas verifican el correcto funcionamiento de las principales funcionalidades del sistema.

---

## Autor

**Minnelli Rodriguez Mercedes 20241701**

Proyecto desarrollado como práctica académica para la asignatura Programación III.

---

## Estado del proyecto

✅ Proyecto finalizado.
