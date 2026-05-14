# Sistema de Gestión de Parqueadero

Aplicación web para gestión de ingreso y salida de vehículos con cálculo de tarifas y envío de comprobantes por correo.

---

##  Tecnologías

| Capa | Tecnología |
|------|-----------|
| Backend | .NET 8.0 |
| Frontend | Angular |
| Base de Datos | MySQL |
| ORM | Entity Framework Core |

---

## Requisitos Previos

- [.NET 8.0 SDK]
- [Node.js 18+]
- [MySQL 8.0+]
- [Angular CLI 17+]

---

##  Instalación y Configuración

### 1. Clonar repositorio

```bash
git clone https://github.com/NicolasLinares2006/ParqueaderoSimiltech.git
cd ParqueaderoSimiltech
```

---

### 2. Configurar Base de Datos

database/01_create_tables.sql

Nota: Ejecutar paso a paso en su herramienta de gestionar bases de datos
---

### 3. Configurar Backend

```bash
cd backend/Parqueadero
dotnet restore

cd Parqueadero
dotnet run
```

Editar el archivo `appsettings.json` con los datos de conexión y correo:

```json
{
  "ConnectionStrings": {
    "connection": "Server=localhost;Port=3306;Database=test_db;User=usuario;Password=contraseña;"
  },
  "EmailApi": {
    "BaseUrl": "https://dev-sites.similtech.co/api-email",
    "User": "proceso_pruebas",
    "Password": "das487d32_*",
    "Destinatario": "correo@ejemplo.com",
    "Origen": "correo@ejemplo.com",
  }
}
```
Nota: Esta en la salida despúes de ejecutar dotnet run

>  Backend disponible en: `https://localhost:7575/swagger/index.html`

---

### 4. Configurar Frontend

```bash
cd frontend/parqueadero-app
npm install
ng serve
```

Editar el archivo `environment.ts` con los datos del api:

```
  export const environment = {
      apiUrl: 'https://localhost:7107/api'
  };

```

> Frontend disponible en: `http://localhost:4200`

---

##  Estructura del Proyecto

```
parqueadero/
├── backend/
│   └── Parqueadero.API/
│       ├── appsettings.json
│       └── ...
├── frontend/
│   └── parqueadero-app/
│       └── ...
└── database/
    └── 01_create_tables.sql
```

---
