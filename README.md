# SecondBrain RAG

SecondBrain RAG es una aplicación web desarrollada como Trabajo de Fin de Máster para construir un **segundo cerebro personal** usando **IA local**, **embeddings** y **RAG (Retrieval-Augmented Generation)**. Su objetivo es permitir que una persona capture conocimiento (notas, documentos, páginas wiki), lo organice y luego lo consulte mediante búsqueda semántica y chat contextual sin depender de servicios cloud externos.

---

## 1) Descripción general

SecondBrain RAG combina tres ideas en un único sistema:

- **Gestor de conocimiento personal** para almacenar y organizar información.
- **Wiki viva** para estructurar contenido reutilizable en el tiempo.
- **Asistente IA local con RAG** para responder preguntas usando contexto recuperado desde la base de conocimiento del usuario.

### Propósito del proyecto

- Transformar información dispersa en conocimiento estructurado.
- Mejorar la capacidad de consulta y reutilización de notas/documentación.
- Mantener privacidad al priorizar modelos locales (Ollama).
- Demostrar una arquitectura mantenible y testeable en .NET/Blazor.

### Flujo funcional RAG (alto nivel)

```text
Entrada del usuario
    ↓
Normalización de texto
    ↓
Generación de embedding
    ↓
Búsqueda vectorial Top-K
    ↓
Construcción de contexto
    ↓
Prompt final
    ↓
Respuesta del LLM
    ↓
Referencias a fuentes usadas
```

---

## 2) Stack tecnológico

Tecnologías principales del proyecto:

- **.NET** (backend y capa de aplicación)
- **C#**
- **Blazor** (UI web)
- **Ollama** (modelos locales de chat y embeddings)
- **PostgreSQL**
- **pgvector** (almacenamiento y consulta vectorial)
- **Docker / Docker Compose** (entorno local reproducible)
- **Markdown** (documentación y contenidos)

Tecnologías de apoyo habituales:

- Pruebas unitarias e integración en `tests/`
- Documentación técnica y decisiones (ADR) en `docs/`

---

## 3) Instalación y ejecución

> Estas instrucciones están orientadas a una ejecución local en entorno de desarrollo.

### 3.1 Prerrequisitos

Asegúrate de tener instalado:

- **.NET SDK** (versión compatible con la solución)
- **Docker** y **Docker Compose**
- **Ollama**
- (Opcional) Cliente para PostgreSQL (psql, DBeaver, etc.)

### 3.2 Clonar el repositorio

```bash
git clone <URL_DEL_REPOSITORIO>
cd SecondBrain
```

### 3.3 Levantar infraestructura (PostgreSQL + pgvector)

Si existe `docker-compose.yml` en la raíz:

```bash
docker compose up -d
```

Ejemplo mínimo esperado para PostgreSQL + pgvector:

```yaml
services:
  postgres:
    image: pgvector/pgvector:pg17
    container_name: secondbrain-postgres
    environment:
      POSTGRES_USER: postgres
      POSTGRES_PASSWORD: postgres
      POSTGRES_DB: secondbrain
    ports:
      - "5432:5432"
    volumes:
      - secondbrain_pgdata:/var/lib/postgresql/data

volumes:
  secondbrain_pgdata:
```

### 3.4 Configuración de la aplicación

Configura los valores necesarios (por ejemplo en `appsettings.json`, `appsettings.Development.json` o variables de entorno):

```json
{
  "Ollama": {
    "BaseUrl": "http://localhost:11434",
    "ChatModel": "qwen3",
    "EmbeddingModel": "mxbai-embed-large"
  },
  "Rag": {
    "ChunkSize": 800,
    "ChunkOverlap": 120,
    "TopK": 5,
    "Temperature": 0.2
  },
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=secondbrain;Username=postgres;Password=postgres"
  }
}
```

### 3.5 Descargar modelos en Ollama

Ejemplo (ajusta a los modelos que uses):

```bash
ollama pull qwen3
ollama pull mxbai-embed-large
```

### 3.6 Restaurar, compilar y ejecutar

Desde la raíz del repo:

```bash
dotnet restore
dotnet build
dotnet run --project src/SecondBrain.Web
```

### 3.7 Ejecutar pruebas

```bash
dotnet test
```

---

## 4) Estructura del proyecto

La organización sigue una separación por capas (Clean Architecture):

```text
src/
├── SecondBrain.Web/              # UI Blazor (presentación)
├── SecondBrain.Application/      # Casos de uso, DTOs, contratos
├── SecondBrain.Domain/           # Entidades y reglas de negocio
├── SecondBrain.Infrastructure/   # Persistencia, Ollama, pgvector, servicios externos
└── SecondBrain.Shared/           # Tipos/contratos compartidos

tests/
├── SecondBrain.UnitTests/        # Pruebas unitarias
└── SecondBrain.IntegrationTests/ # Pruebas de integración

docs/
├── architecture/                 # Decisiones de arquitectura
├── decisions/                    # ADRs
├── rag/                          # Documentación del pipeline RAG
└── use-cases/                    # Casos de uso funcionales
```

### Responsabilidades por capa

- **Domain**: lógica de negocio pura, sin dependencias de infraestructura.
- **Application**: orquestación de casos de uso e interfaces.
- **Infrastructure**: implementación técnica concreta (DB, clientes externos, embeddings, etc.).
- **Web**: interacción con usuario y composición de UI, sin lógica de negocio pesada.

---

## 5) Funcionalidades principales

### Gestión de conocimiento

- Crear, editar y eliminar notas.
- Organizar contenido con categorías y etiquetas.
- Crear y mantener páginas tipo wiki.

### Pipeline RAG

- Fragmentación de contenido en chunks.
- Generación de embeddings con modelo local.
- Almacenamiento y búsqueda vectorial (Top-K).
- Construcción de contexto para prompts.

### Asistente conversacional local

- Respuestas basadas en contexto recuperado.
- Referencias a fuentes usadas para justificar respuestas.
- Comportamiento seguro ante falta de contexto: evitar invenciones.

### Privacidad y control local

- Prioridad por ejecución local (Ollama + PostgreSQL).
- Minimización de exposición de conocimiento personal a terceros.

---

## Estado actual

Proyecto en evolución incremental: diseño, implementación y validación de un sistema RAG local mantenible para un contexto académico y profesional.

## Licencia

Pendiente de definir.
