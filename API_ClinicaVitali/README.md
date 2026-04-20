# API Gestión de Clínica Médica Vitali

Sistema backend RESTful desarrollado en **ASP.NET Core 9.0** para la gestión digital de operaciones internas de la Clínica Médica Vitali.

## 📋 Descripción

Permite gestionar de forma eficiente:
- **Pacientes** — registro, búsqueda por cédula y CRUD completo
- **Médicos** — directorio médico con especialidades y horarios
- **Citas Médicas** — programación y gestión de estados
- **Historiales Clínicos** — registro permanente de diagnósticos y tratamientos

## 🔑 Autenticación

El sistema utiliza **Basic Authentication** en todos los endpoints.

| Campo     | Valor        |
|-----------|--------------|
| Usuario   | `admin`      |
| Contraseña| `vitali2025` |

En Swagger: clic en **Authorize** → ingresar usuario y contraseña.

## 🚀 Cómo ejecutar

### Prerrequisitos
- [.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- Visual Studio 2022 / VS Code con extensión C#

### Pasos

```bash
# Clonar el repositorio
git clone https://github.com/TU_USUARIO/API_ClinicaVitali.git
cd API_ClinicaVitali

# Restaurar dependencias
dotnet restore

# Ejecutar
dotnet run
```

La API estará disponible en: `http://localhost:5000`  
Swagger UI: `http://localhost:5000/swagger`

## 📁 Estructura del proyecto

```
API_ClinicaVitali/
├── Autenticacion/
│   └── BasicAuthenticationAttribute.cs   # Filtro de autenticación
├── Controllers/
│   ├── PacienteController.cs
│   ├── MedicoController.cs
│   ├── CitaMedicaController.cs
│   └── HistorialClinicoController.cs
├── Modelos/
│   ├── Paciente.cs
│   ├── Medico.cs
│   ├── CitaMedica.cs
│   └── HistorialClinico.cs
├── Servicios/
│   ├── PacienteServicio.cs
│   ├── MedicoServicio.cs
│   ├── CitaMedicaServicio.cs
│   └── HistorialClinicoServicio.cs
├── Archivos/                              # Almacenamiento JSON
│   ├── pacientes.json
│   ├── medicos.json
│   ├── citas.json
│   └── historial.json
├── Properties/
│   └── launchSettings.json
├── Program.cs
├── appsettings.json
└── API_ClinicaVitali.csproj
```

## 🔗 Endpoints disponibles

### Pacientes — `/api/Paciente`
| Método | Ruta                        | Descripción                    |
|--------|-----------------------------|--------------------------------|
| GET    | `/api/Paciente`             | Listar todos los pacientes     |
| GET    | `/api/Paciente/{id}`        | Buscar paciente por ID         |
| GET    | `/api/Paciente/cedula/{cedula}` | Buscar paciente por cédula |
| POST   | `/api/Paciente`             | Crear nuevo paciente           |
| PUT    | `/api/Paciente/{id}`        | Actualizar paciente (parcial)  |
| DELETE | `/api/Paciente/{id}`        | Eliminar paciente              |

### Médicos — `/api/Medico`
| Método | Ruta               | Descripción                |
|--------|--------------------|----------------------------|
| GET    | `/api/Medico`      | Listar todos los médicos   |
| GET    | `/api/Medico/{id}` | Buscar médico por ID       |
| POST   | `/api/Medico`      | Crear nuevo médico         |
| PUT    | `/api/Medico/{id}` | Actualizar médico (parcial)|
| DELETE | `/api/Medico/{id}` | Eliminar médico            |

### Citas Médicas — `/api/CitaMedica`
| Método | Ruta                   | Descripción                  |
|--------|------------------------|------------------------------|
| GET    | `/api/CitaMedica`      | Listar todas las citas       |
| GET    | `/api/CitaMedica/{id}` | Buscar cita por ID           |
| POST   | `/api/CitaMedica`      | Crear nueva cita             |
| PUT    | `/api/CitaMedica/{id}` | Actualizar cita (parcial)    |
| DELETE | `/api/CitaMedica/{id}` | Eliminar cita                |

### Historial Clínico — `/api/HistorialClinico`
| Método | Ruta                        | Descripción                        |
|--------|-----------------------------|------------------------------------|
| GET    | `/api/HistorialClinico`     | Listar todos los historiales       |
| GET    | `/api/HistorialClinico/{id}`| Buscar historial por ID            |
| POST   | `/api/HistorialClinico`     | Crear nuevo historial clínico      |
| PUT    | `/api/HistorialClinico/{id}`| Actualizar historial (parcial)     |

> **Nota:** El historial clínico no tiene endpoint DELETE por requerimiento del proyecto.

## 💾 Base de datos

Los datos se persisten en archivos **JSON** ubicados en la carpeta `/Archivos/`. Los archivos se crean automáticamente al iniciar la aplicación si no existen.

## 📖 Documentación

Disponible en Swagger UI al ejecutar la aplicación: `http://localhost:5000/swagger`

## 🛠 Tecnologías utilizadas

- ASP.NET Core 9.0
- Swashbuckle (Swagger)
- System.Text.Json
- Basic Authentication personalizada
