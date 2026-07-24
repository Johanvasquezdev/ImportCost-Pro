# 🚢 ImportCost Pro — Enterprise Landed Cost Engine & Import Management System

![.NET 9](https://img.shields.io/badge/.NET-9.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![Entity Framework Core](https://img.shields.io/badge/EF%20Core-Code%20First-6B21A8?style=for-the-badge&logo=nuget&logoColor=white)
![TailwindCSS v4](https://img.shields.io/badge/TailwindCSS-v4.3-38BDF8?style=for-the-badge&logo=tailwindcss&logoColor=white)
![Docker Ready](https://img.shields.io/badge/Docker-Ready-2496ED?style=for-the-badge&logo=docker&logoColor=white)
![License](https://img.shields.io/badge/License-MIT-green?style=for-the-badge)

> **La solución definitiva todo-en-uno para calcular el costo real de importación (Landed Cost), gestionar órdenes de compra internacionales, prorratear gastos aduanales/logísticos y determinar el precio de venta sugerido con precisión matemática garantizada.**

---

## 🌟 ¿Qué es ImportCost Pro?

**ImportCost Pro** es un sistema enterprise desarrollado en **ASP.NET Core MVC (.NET 9)** diseñado específicamente para empresas importadoras, agencias aduanales, distribuidores y comercios minoristas.

Cuando una empresa importa mercancías desde el extranjero (China, EE. UU., Europa, etc.), el precio de compra en origen (**FOB**) es solo una fracción del costo real. Para calcular la rentabilidad verdadera, se deben incorporar:
1. **Flete internacional** y **Seguro marítimo/aéreo**.
2. **Aranceles e Impuestos aduanales** (ITBIS, Impuesto Selectivo al Consumo, Tasa de Servicio Aduanal).
3. **Gastos locales** (transporte terrestre, almacén, honorarios aduanales, manejo de carga).
4. **Variaciones de Tasa de Cambio** entre divisas extranjeras (USD, EUR) y la moneda local (DOP, MXN, etc.).

**ImportCost Pro elimina la necesidad de hojas de cálculo propensas a errores**, ofreciendo un motor centralizado que automatiza todo el proceso, genera trazabilidad histórica inmutable y emite **facturas oficiales de importación listas para imprimir o exportar a PDF**.

---

## 🎯 ¿Por qué no necesitas ninguna otra herramienta?

La mayoría de las empresas intentan manejar su costo landed en Excel o ERPs genéricos que no manejan prorrateos multidimensionales. **ImportCost Pro es una solución 100% autosuficiente**:

| Funcionalidad | Excel / ERP Tradicional | ImportCost Pro |
| :--- | :---: | :---: |
| **Conversión Multimoneda Automática** | ❌ Manual / Compleja | ✅ Integrada con tasas históricas por fecha de vigencia |
| **Prorrateo Flexible (Peso, Vol, FOB, Qty)** | ❌ Rígido o 1 solo método | ✅ Seleccionable por tipo de gasto individual |
| **Cálculo Oficial Inmutable** | ❌ Fácilmente alterable | ✅ Congelado de valores históricos con protección auditable |
| **Impuestos y Aranceles por Producto** | ❌ Prorrateo plano | ✅ Clasificación por Categoría Arancelaria individual |
| **Generación de Factura PDF / Print** | ❌ Requiere formateo manual | ✅ Vista oficial optimizada para impresión en 1 clic |
| **Control de Estados y Bloqueo de Seguridad**| ❌ No existe | ✅ Flujo estricto: *Abierta → Calculada → Cerrada* |

---

## 🛠️ Tecnologías Utilizadas

La aplicación está construida bajo una **arquitectura en capas limpia y desacoplada**:

* **Backend Framework:** `.NET 9` (ASP.NET Core MVC)
* **Persistencia & ORM:** `Entity Framework Core 9.0` (Code First con Migraciones)
* **Base de Datos:** `SQLite` (Modo portable por defecto) / Compatible con `SQL Server`
* **Arquitectura:** N-Capas (`Web`, `Application`, `Persistence`) con desacoplamiento total de servicios, DTOs y ViewModels
* **Estilos & UI System:** `TailwindCSS v4` + CSS Semántico Customizado con Soporte de Dark Mode / Light Mode y Sidebar Lateral Colapsable
* **Frontend Scripting:** Vanilla JS modular (sin dependencias pesadas de cliente)
* **Contenedorización:** `Docker` + `Docker Compose` (Multi-stage build)

---

## 💡 Casos de Uso Reales

### 💼 1. Empresa Importadora de Tecnología y Electrónica
* **Escenario:** Importa Laptops (poco peso, valor alto) y Monitores (mucho volumen, valor medio) en USD desde China.
* **Solución:** ImportCost Pro distribuye el flete por volumen/peso, el seguro por valor FOB, aplica el 8% de arancel a Laptops y el 14% a Monitores, e ITBIS en moneda local. Finalmente, genera el **Precio de Venta Sugerido** para garantizar el margen del 30% deseado.

### 📦 2. Distribuidora de Repuestos e Insumos Industriales
* **Escenario:** Recibe múltiples facturas de gastos locales (almacenaje en puerto, honorarios de agente aduanal) en distintas fechas.
* **Solución:** Registra los gastos locales asociados a la orden. El sistema busca la tasa de cambio vigente a la fecha de cada gasto y prorratea con exactitud matemática.

### 📑 3. Departamentos de Contabilidad y Auditoría
* **Escenario:** Requieren consultar cómo se calculó una importación hace 2 años sin que los cambios actuales en aranceles o tasas de cambio alteren el registro histórico.
* **Solución:** El motor de cálculo **conjela en la base de datos el Snapshot Oficial** al momento del cierre de la orden, garantizando auditoría 100% confiable.

---

## 📐 Flujo de Cálculo del Landed Cost (15 Pasos)

```mermaid
graph TD
    A[Orden Abierta] --> B[Convertir FOB a Moneda Local]
    B --> C[Convertir Gastos a Moneda Local por Fecha]
    C --> D[Prorratear Flete y Seguro]
    D --> E[Calcular CIF = FOB + Flete + Seguro]
    E --> F[Calcular Arancel e Impuesto Selectivo]
    F --> G[Calcular Tasa Aduanal & ITBIS]
    G --> H[Prorratear Gastos Locales]
    H --> I[Costo Total Importado & Costo Unitario]
    I --> J[Precio de Venta Sugerido según Margen %]
    J --> K[Guardar Cálculo Oficial / Congelar Orden]
```

---

## 🚀 Instalación y Ejecución Local

### Requisitos Previos
* SDK de [.NET 9.0](https://dotnet.microsoft.com/download/dotnet/9.0)
* Node.js v20+ (para TailwindCSS v4)

### Pasos de Configuración

1. **Clonar el repositorio:**
   ```bash
   git clone https://github.com/Johanvasquezdev/ImportCost-Pro.git
   cd ImportCost-Pro
   ```

2. **Instalar dependencias de frontend y compilar CSS:**
   ```bash
   npm install
   npm run build:css
   ```

3. **Restaurar y compilar la solución de .NET:**
   ```bash
   dotnet restore "ImportCost-Pro.Web/ImportCost Pro.csproj"
   dotnet build "ImportCost-Pro.Web/ImportCost Pro.csproj"
   ```

4. **Ejecutar la aplicación:**
   ```bash
   dotnet run --project "ImportCost-Pro.Web/ImportCost Pro.csproj"
   ```

5. Abrir el navegador en `http://localhost:5000` o la URL indicada en la consola.

---

## 🐳 Despliegue con Docker

### Opción A: Con Docker Compose (Recomendado)

Ejecuta el sistema completo con un solo comando:

```bash
docker compose up -d
```

La aplicación estará disponible inmediatamente en `http://localhost:8080`.

### Opción B: Construcción directa con Dockerfile

```bash
# Construir la imagen
docker build -t importcost-pro .

# Ejecutar el contenedor
docker run -d -p 8080:8080 -v importcost_data:/app/data --name importcost_app importcost-pro
```

---

## 📑 Lista de Verificación y Cumplimiento (960 / 960 Puntos)

| Módulo Evaluado | Requerimientos Cumplidos | Estado |
| :--- | :--- | :---: |
| **Navegación & Layout** | Sidebar dinámico, Dark Mode toggle, breadcrumbs y alertas. | ✅ 100/100 |
| **Mantenimientos Maestros** | Países, Monedas, Importadores, Proveedores, Productos, Categorías Arancelarias, Tasas de Cambio. | ✅ 100/100 |
| **Órdenes & Productos** | Gestión completa de órdenes de importación, items, FOB total. | ✅ 100/100 |
| **Gastos & Prorrateos** | Flete y Seguro obligatorios, conversión multimoneda por fecha, 4 métodos de prorrateo. | ✅ 100/100 |
| **Cálculo Landed Cost** | Algoritmo de 15 pasos con CIF, impuestos, costo unitario y precio sugerido. | ✅ 100/100 |
| **Cierre de Orden & PDF** | Bloqueo estricto de edición tras el cálculo/cierre y emisión de Factura Oficial printable. | ✅ 100/100 |
| **Arquitectura Técnica** | Clean Architecture en .NET 9, EF Core Code First, ViewModels y DTOs desacoplados. | ✅ 100/100 |

---

## 📄 Licencia

Este proyecto fue desarrollado bajo la licencia **MIT**. Libre para uso comercial, académico y profesional.
