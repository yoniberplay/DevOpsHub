# DevOpsHub

Plataforma CI/CD para gestionar proyectos, ejecutar pipelines y registrar despliegues. Construida con **ASP.NET Core (.NET 10)** en el back-end y **React 19 + Vite 8** en el front-end.

> **Estado:** Vista preliminar -- las ejecuciones de pipelines son simuladas.

---

## Tabla de contenidos

- [Arquitectura](#arquitectura)
- [Requisitos previos](#requisitos-previos)
- [Instalacion](#instalacion)
- [Docker](#docker)
- [Base de datos](#base-de-datos)
- [API REST](#api-rest)
- [CI/CD](#cicd)
- [Contribucion](#contribucion)
- [Licencia](#licencia)

---

## Arquitectura

```
DevOpsHub/
├── DevOpsHub.sln
├── DevOpsHub.Server/
│   ├── Program.cs                  # Punto de entrada y endpoints
│   ├── Models/
│   │   └── Entidades.cs            # Proyecto, Ejecucion, Despliegue
│   ├── Data/
│   │   ├── AppDbContext.cs          # DbContext (EF Core + SQLite)
│   │   └── DatosIniciales.cs        # Seed de datos de demostración
│   ├── Pipelines/
│   │   ├── PipelineService.cs       # Lógica de ejecución y despliegue
│   │   ├── PipelineEndpoints.cs     # Minimal API endpoints
│   │   ├── EjecutorSimulado.cs      # Simulador de pipeline (80 % éxito)
│   │   └── EstadoPipeline.cs        # Constantes de estado y etapa
│   ├── ClientApp/                   # Front-end React
│   │   ├── src/
│   │   │   ├── App.jsx              # Componente principal (Panel, Proyectos, Despliegues)
│   │   │   ├── main.jsx
│   │   │   ├── styles.css
│   │   │   └── pipelines/
│   │   │       ├── PipelinesView.jsx
│   │   │       ├── TablaEjecuciones.jsx
│   │   │       ├── EtapasPipeline.jsx
│   │   │       └── EstadoEjecucion.jsx
│   │   ├── package.json
│   │   └── vite.config.js
│   ├── wwwroot/                     # Build de producción del front-end
│   └── appsettings.json
```

### Stack tecnologico

| Capa | Tecnologias |
|---|---|
| **Front-end** | React 19, Vite 8, CSS Modules |
| **Back-end** | ASP.NET Core Minimal API, .NET 10 |
| **ORM** | Entity Framework Core 10 |
| **Base de datos** | SQLite (`devopshub.db`) |
| **Proxy dev** | Vite dev server → `http://localhost:5080` |

### Flujo de datos

```
┌────────────┐    HTTP/JSON     ┌──────────────────┐    EF Core    ┌──────────┐
│  React SPA │ ──────────────► │  ASP.NET Core    │ ───────────► │  SQLite  │
│  (Vite)    │ ◄────────────── │  Minimal API     │ ◄─────────── │          │
└────────────┘                  └──────────────────┘               └──────────┘
     :5173 (dev)                     :5080
```

---

## Requisitos previos

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [Node.js 22 LTS](https://nodejs.org/) (solo si modificas el front-end)
- [Docker](https://www.docker.com/) (opcional, para contenedores)
- Git

---

## Instalacion

### Opcion A -- Visual Studio

1. Clona el repositorio:
   ```bash
   git clone https://github.com/yoniberplay/DevOpsHub.git
   ```
2. Abre `DevOpsHub.sln` en Visual Studio 2022/2026.
3. Presiona **F5**. El servidor inicia en `http://localhost:5080`.

> La interfaz ya viene compilada en `wwwroot/`. No necesitas Node.js para ejecutar.

### Opcion B -- Linea de comandos

```bash
git clone https://github.com/yoniberplay/DevOpsHub.git
cd DevOpsHub/DevOpsHub.Server
dotnet restore
dotnet run
```

Abre `http://localhost:5080` en el navegador.

### Recompilar el front-end (opcional)

Si modificas archivos en `ClientApp/`:

```bash
cd DevOpsHub.Server/ClientApp
npm install
npm run build        # genera wwwroot/
```

Para desarrollo con hot reload:

```bash
npm run dev          # inicia Vite en :5173 con proxy a :5080
```

---

## Docker

### Dockerfile

Crea un archivo `Dockerfile` en la raiz del repositorio:

```dockerfile
# ---------- Etapa 1: build del front-end ----------
FROM node:22-alpine AS frontend
WORKDIR /app/client
COPY DevOpsHub.Server/ClientApp/package*.json ./
RUN npm ci
COPY DevOpsHub.Server/ClientApp/ ./
RUN npm run build

# ---------- Etapa 2: build del back-end ----------
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS backend
WORKDIR /src
COPY DevOpsHub.sln ./
COPY DevOpsHub.Server/ DevOpsHub.Server/
COPY --from=frontend /app/client/../wwwroot DevOpsHub.Server/wwwroot/
RUN dotnet publish DevOpsHub.Server/DevOpsHub.Server.csproj \
    -c Release -o /app/publish

# ---------- Etapa 3: imagen final ----------
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=backend /app/publish ./
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
ENTRYPOINT ["dotnet", "DevOpsHub.Server.dll"]
```

### Construir y ejecutar

```bash
docker build -t devopshub .
docker run -d -p 8080:8080 --name devopshub devopshub
```

Accede a `http://localhost:8080`.

### Docker Compose

```yaml
# docker-compose.yml
services:
  devopshub:
    build: .
    ports:
      - "8080:8080"
    volumes:
      - devopshub-data:/app/data
    environment:
      - ASPNETCORE_ENVIRONMENT=Production

volumes:
  devopshub-data:
```

```bash
docker compose up -d
```

---

## Base de datos

DevOpsHub utiliza **SQLite** mediante Entity Framework Core. La base de datos se crea automaticamente al iniciar la aplicacion.

### Esquema

```
┌──────────────┐     ┌──────────────┐     ┌──────────────┐
│   Proyecto   │     │  Ejecucion   │     │  Despliegue  │
├──────────────┤     ├──────────────┤     ├──────────────┤
│ Id       int │◄────│ ProyectoId   │  ┌──│ EjecucionId  │
│ Nombre   str │     │ Id       int │◄─┘  │ Id       int │
│ Reposit. str │     │ Estado   str │     │ ProyectoId   │
│ Rama     str │     │ Etapa    str │     │ Entorno  str │
└──────────────┘     │ Fecha    dt  │     │ Fecha    dt  │
                     └──────────────┘     └──────────────┘
```

### Datos iniciales

Al primer arranque, `DatosIniciales.cs` carga tres proyectos de ejemplo con ejecuciones y un despliegue. Si necesitas reiniciar los datos:

```bash
# Elimina la base y reinicia
rm DevOpsHub.Server/devopshub.db*
dotnet run --project DevOpsHub.Server
```

### Migraciones

El proyecto usa `EnsureCreated()`. Para ambientes de produccion se recomienda migrar a migraciones de EF Core:

```bash
dotnet ef migrations add Inicial --project DevOpsHub.Server
dotnet ef database update --project DevOpsHub.Server
```

---

## API REST

Todos los endpoints estan bajo `/api`.

| Metodo | Endpoint | Descripcion |
|---|---|---|
| `GET` | `/api/proyectos` | Lista todos los proyectos |
| `POST` | `/api/proyectos` | Registra un nuevo proyecto |
| `GET` | `/api/ejecuciones` | Lista todas las ejecuciones |
| `POST` | `/api/proyectos/{id}/ejecutar` | Ejecuta el pipeline de un proyecto |
| `GET` | `/api/despliegues` | Lista todos los despliegues |
| `POST` | `/api/ejecuciones/{id}/desplegar` | Despliega una ejecucion exitosa |

### Ejemplo

```bash
# Registrar un proyecto
curl -X POST http://localhost:5080/api/proyectos \
  -H "Content-Type: application/json" \
  -d '{"nombre":"Mi App","repositorio":"usuario/mi-app","rama":"main"}'

# Ejecutar pipeline
curl -X POST http://localhost:5080/api/proyectos/1/ejecutar

# Desplegar ejecucion exitosa
curl -X POST http://localhost:5080/api/ejecuciones/1/desplegar
```

---

## CI/CD

DevOpsHub gestiona pipelines con cuatro etapas secuenciales:

```
  Codigo  ──►  Compilacion  ──►  Pruebas  ──►  Despliegue
```

### Pipeline simulado

El componente `EjecutorSimulado` genera resultados aleatorios (80 % exito, 20 % fallo en etapa de Pruebas). La arquitectura usa inyeccion de dependencias para facilitar la sustitucion por un ejecutor real:

```csharp
// Registrar un ejecutor real en Program.cs
builder.Services.AddSingleton<IEjecutorPipeline, EjecutorReal>();
```

### GitHub Actions (ejemplo)

Crea `.github/workflows/ci.yml` para automatizar build y pruebas:

```yaml
name: CI

on:
  push:
    branches: [main]
  pull_request:
    branches: [main]

jobs:
  build:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v4

      - name: Setup .NET
        uses: actions/setup-dotnet@v4
        with:
          dotnet-version: '10.0.x'

      - name: Setup Node.js
        uses: actions/setup-node@v4
        with:
          node-version: '22'

      - name: Restore dependencies
        run: dotnet restore

      - name: Build back-end
        run: dotnet build --no-restore --configuration Release

      - name: Build front-end
        working-directory: DevOpsHub.Server/ClientApp
        run: |
          npm ci
          npm run build

      - name: Publish
        run: dotnet publish DevOpsHub.Server/DevOpsHub.Server.csproj -c Release -o ./publish

  docker:
    needs: build
    runs-on: ubuntu-latest
    if: github.ref == 'refs/heads/main'
    steps:
      - uses: actions/checkout@v4

      - name: Build Docker image
        run: docker build -t devopshub:${{ github.sha }} .
```

---

## Contribucion

Las contribuciones son bienvenidas. Sigue estos pasos:

1. **Fork** del repositorio.
2. Crea una rama para tu funcionalidad:
   ```bash
   git checkout -b feature/nueva-funcionalidad
   ```
3. Realiza tus cambios siguiendo las convenciones del proyecto.
4. Haz commit con mensajes descriptivos (Conventional Commits):
   ```bash
   git commit -m "feat: agregar filtro por estado en pipelines"
   ```
5. Envia un **Pull Request** a la rama `main`.

### Convenciones de commits

| Prefijo | Uso |
|---|---|
| `feat:` | Nueva funcionalidad |
| `fix:` | Correccion de errores |
| `docs:` | Cambios en documentacion |
| `refactor:` | Reestructuracion de codigo |
| `style:` | Formato, sin cambio de logica |
| `test:` | Agregar o corregir pruebas |

### Estructura del codigo

- **Models/** -- Entidades del dominio.
- **Data/** -- Contexto de EF Core y datos iniciales.
- **Pipelines/** -- Logica de negocio, endpoints y simulador.
- **ClientApp/src/** -- Componentes React organizados por modulo.

### Normas

- Mantener la cobertura de pruebas.
- No subir archivos `.db` ni `node_modules/`.
- Respetar el estilo de codigo existente (C# con convenciones .NET, JSX con hooks).

---

## Licencia

Este proyecto es de uso academico -- desarrollado para la asignatura **Practica de Ingenieria de Software** en UNICARIBE.

---

<p align="center">
  <b>DevOpsHub</b> &mdash; Plataforma CI/CD<br>
  .NET 10 &bull; React 19 &bull; SQLite &bull; Docker
</p>
