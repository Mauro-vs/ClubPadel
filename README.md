# 🎾 Club Pádel — Sistema de Gestión

<div align="center">

![WPF](https://img.shields.io/badge/WPF-.NET_Framework_4.8-1B5E20?style=for-the-badge&logo=windows&logoColor=white)
![C#](https://img.shields.io/badge/C%23-MVVM-2E7D32?style=for-the-badge&logo=csharp&logoColor=white)
![EF6](https://img.shields.io/badge/Entity_Framework-6.4-4CAF50?style=for-the-badge&logo=dotnet&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL_Server-Express-CC2927?style=for-the-badge&logo=microsoftsqlserver&logoColor=white)
![Crystal Reports](https://img.shields.io/badge/Crystal_Reports-SAP-0070C0?style=for-the-badge)
![Tests](https://img.shields.io/badge/Tests-11_pasados-success?style=for-the-badge&logo=checkmarx&logoColor=white)

**Aplicación de escritorio para la gestión integral de un club polideportivo.**  
Desarrollada con C#, WPF y patrón de diseño MVVM como proyecto final del módulo de Desarrollo de Interfaces — CFGS DAM.

</div>

---

## 📋 Descripción

El sistema permite al personal de recepción y administración del club gestionar de forma centralizada:

- **Socios** — altas, bajas y modificaciones con búsqueda en tiempo real
- **Instalaciones** — pistas de pádel, tenis, gimnasio y otras
- **Reservas** — con validación de solapamientos, cuotas al día y selector de franjas horarias
- **Cuotas** — generación automática mensual calculada por horas reservadas × precio/hora
- **Empleados** — gestión del personal del club
- **Informes** — 4 informes profesionales con Crystal Reports

---

## 🏗️ Arquitectura

La solución implementa el patrón **MVVM (Model–View–ViewModel)** con 4 proyectos independientes:

```
ClubPadel.sln
├── ClubPadel.Model       →  Entidades EF6 + 5 Repositorios de acceso a datos
├── ClubPadel.ViewModel   →  BaseViewModel, RelayCommand, NavigationService + 7 ViewModels
├── ClubPadel.View        →  MainWindow, 7 UserControls, App.xaml, 4 Informes Crystal Reports
└── ClubPadel.Test        →  11 tests (MSTest) — unitarios e integración
```

### Flujo de capas

```
┌─────────────────────────────────────────┐
│              ClubPadel.View             │  ← XAML, UserControls, DataTemplates
│         (sin lógica de negocio)         │
└─────────────────┬───────────────────────┘
                  │  Data Binding
┌─────────────────▼───────────────────────┐
│           ClubPadel.ViewModel           │  ← INotifyPropertyChanged, ICommand
│    (lógica de presentación y estado)    │
└─────────────────┬───────────────────────┘
                  │  Repositorios
┌─────────────────▼───────────────────────┐
│            ClubPadel.Model              │  ← EF6 DbContext, entidades, LINQ
│         (acceso a datos y BD)           │
└─────────────────────────────────────────┘
```

---

## ✨ Funcionalidades destacadas

### 🔍 Buscador en tiempo real
Filtrado instantáneo en todos los DataGrids sin consultas adicionales a la base de datos. Se mantiene una lista completa en memoria y se filtra con LINQ al escribir.

### 🚫 Validación de solapamiento de reservas
Antes de confirmar una reserva el sistema verifica que no exista otra reserva confirmada en la misma instalación y franja horaria usando la condición:
```
HoraInicio_existente < nuevaHoraFin  AND  HoraFin_existente > nuevaHoraInicio
```

### ⚡ Generación automática de cuotas
Con un clic genera las cuotas mensuales de todos los socios calculando el importe real:
```
Importe = Σ (HoraFin - HoraInicio).TotalHours × PrecioHora de cada instalación
```
No crea duplicados y solo genera cuotas para socios con reservas ese mes.

### 🛡️ Protección de integridad
Impide dar de baja socios e instalaciones que tengan reservas futuras confirmadas, mostrando un aviso y solicitando cancelarlas primero.

---

## 🗄️ Base de datos

6 tablas en SQL Server Express conectadas mediante claves foráneas:

```sql
Empleados      (IdEmpleado, Nombre, Usuario, Rol, Activo)
Socios         (IdSocio, Nombre, Apellidos, DNI, Telefono, Email, FechaAlta, Activo)
Instalaciones  (IdInstalacion, Nombre, Tipo, PrecioHora, Activa)
Reservas       (IdReserva, IdSocio, IdInstalacion, IdEmpleado, Fecha, HoraInicio, HoraFin, Estado)
Cuotas         (IdCuota, IdSocio, Mes, Año, Pagado, FechaPago, Importe)
PagosReservas  (IdPago, IdReserva, IdEmpleado, Importe, FechaPago, MetodoPago)
```

El modelo se generó con **Entity Framework 6 — Database First** (`.edmx`).

---

## 📊 Informes Crystal Reports

| Informe | Tipo | Descripción |
|---|---|---|
| Listado de socios activos | Simple | Socios ordenados por apellido |
| Reservas por instalación | Agrupado | Reservas agrupadas por pista con totales |
| Ingresos mensuales | Estadístico | Cuotas cobradas agrupadas por mes/año |
| Listado de reservas | Listado | Todas las reservas ordenadas por fecha |

---

## 🧪 Testing

11 tests con **MSTest (.NET Framework)** organizados en 4 clases:

| Clase | Tipo | Tests |
|---|---|---|
| `RepositorioSociosTests` | Unitario | ObtenerTodos solo activos, ObtenerConInactivos, ObtenerPorId |
| `ValidacionesViewModelTests` | Unitario | Guardar deshabilitado sin datos, habilitado con datos, Nuevo limpia formulario, Dashboard carga |
| `RepositorioReservasTests` | Unitario | ObtenerTodas no null, rango de fechas correcto, rango inválido vacío |
| `IntegracionReservasTests` | Integración | Flujo completo: crear reserva → verificar en BD → limpiar |

---

## 🚀 Instalación y configuración

### Prerrequisitos

- Windows 10 o superior
- [Visual Studio 2022](https://visualstudio.microsoft.com/)
- [.NET Framework 4.8](https://dotnet.microsoft.com/download/dotnet-framework/net48)
- [SQL Server Express](https://www.microsoft.com/sql-server/sql-server-downloads)
- [SAP Crystal Reports para Visual Studio 2022](https://www.tektutorialshub.com/crystal-reports/download-crystal-reports-for-visual-studio-2022/)

### Pasos

**1. Crear la base de datos**
```sql
-- Ejecutar en SQL Server Management Studio:
-- Archivo: script.sql (en la raíz del repositorio)
```

**2. Configurar la cadena de conexión**

En `ClubPadel.View/App.config`, ajustar `data source` con el nombre de tu servidor:
```xml
<add name="ClubPadelEntities"
     connectionString="...data source=TU_SERVIDOR\SQLEXPRESS;
                       initial catalog=ClubPadel;
                       integrated security=True;..."
     providerName="System.Data.EntityClient"/>
```

Copiar la misma cadena de conexión en `ClubPadel.Test/App.config` para que los tests funcionen.

**3. Compilar y ejecutar**
```
1. Abrir ClubPadel.sln en Visual Studio 2022
2. Establecer ClubPadel.View como proyecto de inicio
3. Build → Build Solution (Ctrl+Shift+B)
4. F5 para ejecutar
```

**4. Instalador**

Alternativa al paso 3: ejecutar directamente `Instalador/setup.exe`.

---

## 📁 Estructura del repositorio

```
ClubPadel/
├── ClubPadel.Model/
│   ├── ClubPadelModel.edmx         ← modelo EF6
│   └── Repositorios/
│       ├── RepositorioSocios.cs
│       ├── RepositorioInstalaciones.cs
│       ├── RepositorioReservas.cs
│       ├── RepositorioCuotas.cs
│       └── RepositorioEmpleados.cs
├── ClubPadel.ViewModel/
│   ├── Command/
│   │   ├── BaseViewModel.cs
│   │   └── RelayCommand.cs
│   ├── NavigationService.cs
│   ├── MainViewModel.cs
│   └── [7 ViewModels...]
├── ClubPadel.View/
│   ├── View/                       ← 7 UserControls
│   ├── Informes/                   ← 4 .rpt + 4 DataSets .xsd
│   ├── Helper/InformeHelper.cs
│   ├── MainWindow.xaml
│   └── App.xaml
├── ClubPadel.Test/
│   ├── RepositorioSociosTests.cs
│   ├── RepositorioReservasTests.cs
│   ├── ValidacionesViewModelTests.cs
│   └── IntegracionReservasTests.cs
├── docs/
│   ├── ClubPadel - Figma.fig       ← prototipo Figma
│   ├── ManualUsuario_ClubPadel.pdf
│   ├── ManualTecnico_ClubPadel.pdf
│   └── html/                       ← documentación Doxygen
├── Instalador/
│   └── setup.exe
└── script.sql                      ← script de creación de la BD
```

---

## 🛠️ Tecnologías utilizadas

| Tecnología | Versión | Uso |
|---|---|---|
| C# | .NET Framework 4.8 | Lenguaje principal |
| WPF | .NET Framework 4.8 | Interfaz de usuario |
| MVVM | Patrón propio | Arquitectura |
| Entity Framework | 6.4.4 | ORM — Database First |
| SQL Server | Express | Base de datos |
| SAP Crystal Reports | 13.x | Informes |
| MSTest | .NET Framework | Testing |
| Doxygen | 1.x | Documentación HTML |
| Figma | — | Prototipado UI |

---

## 📚 Documentación

| Documento | Descripción |
|---|---|
| [`docs/ManualUsuario_ClubPadel.pdf`](docs/ManualUsuario_ClubPadel.pdf) | Manual de usuario con capturas de todas las pantallas |
| [`docs/ManualTecnico_ClubPadel.pdf`](docs/ManualTecnico_ClubPadel.pdf) | Manual técnico con arquitectura, componentes y decisiones de diseño |
| [`docs/ClubPadel - Figma.fig`](docs/) | Prototipo de las pantallas en Figma |
| [`docs/html/index.html`](docs/html/index.html) | Documentación de código generada con Doxygen |

---

## 👨‍💻 Autor

**Mauro** — CFGS DAM · Módulo Desarrollo de Interfaces · 2025/2026  
IES L'Estació — Ontinyent

---

<div align="center">
  <sub>Proyecto de recuperación — Aplicación de gestión con C#, WPF y MVVM</sub>
</div>
