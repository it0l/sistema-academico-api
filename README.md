# Sistema Acadêmico API

API REST acadêmica para gerenciamento de alunos, cursos e matrículas, construída com ASP.NET Core Minimal APIs, Entity Framework Core e SQLite.

O projeto foi desenvolvido em contexto acadêmico e depois refatorado para melhorar organização, consultas ao banco, separação de responsabilidades e qualidade de código.

## Principais recursos

- CRUD de alunos, cursos e matrículas
- validações de entrada e regras de negócio
- bloqueio de matrícula duplicada no mesmo curso
- relacionamentos entre aluno, curso e matrícula
- consultas assíncronas com Entity Framework Core
- carregamento explícito de relacionamentos com `Include`
- DTOs para separar contratos HTTP das entidades persistidas
- grupos de endpoints separados por domínio
- migrations automáticas na inicialização
- documentação interativa com Swagger / OpenAPI

## Tecnologias

- C#
- .NET 10
- ASP.NET Core Minimal APIs
- Entity Framework Core
- SQLite
- Swagger / OpenAPI

## Arquitetura

```text
HTTP Request
    |
    v
Minimal API Endpoint Group
    |
    v
DTO / Validation
    |
    v
Entity Framework Core
    |
    v
SQLite
```

A aplicação mantém as entidades de persistência separadas dos contratos utilizados pela API. O `Program.cs` fica responsável apenas pela configuração da aplicação e pelo registro dos grupos de endpoints.

## Estrutura

```text
SistemaAcademico/
├── data/
│   └── AppDbContext.cs
├── DTOs/
│   └── AcademicDtos.cs
├── Endpoints/
│   ├── AlunoEndpoints.cs
│   ├── CursoEndpoints.cs
│   └── MatriculaEndpoints.cs
├── models/
│   ├── Aluno.cs
│   ├── Curso.cs
│   └── Matricula.cs
├── Migrations/
├── Program.cs
├── appsettings.json
└── SistemaAcademico.csproj
```

## Modelo de dados

```mermaid
erDiagram
    ALUNO ||--o{ MATRICULA : possui
    CURSO ||--o{ MATRICULA : recebe
    ALUNO {
        int id
        string nome
        string email
        string matriculaNumero
        string dataNascimento
    }
    CURSO {
        int id
        string nome
        string professor
        int cargaHoraria
    }
    MATRICULA {
        int id
        int alunoId
        int cursoId
        string dataMatricula
        string status
    }
```

## Endpoints

| Método | Rota | Descrição |
| --- | --- | --- |
| GET | `/alunos` | Lista alunos e matrículas associadas |
| GET | `/alunos/{id}` | Busca um aluno |
| POST | `/alunos` | Cadastra um aluno |
| PUT | `/alunos/{id}` | Atualiza um aluno |
| DELETE | `/alunos/{id}` | Remove um aluno |
| GET | `/cursos` | Lista cursos |
| GET | `/cursos/{id}` | Busca um curso |
| POST | `/cursos` | Cadastra um curso |
| PUT | `/cursos/{id}` | Atualiza um curso |
| DELETE | `/cursos/{id}` | Remove um curso |
| GET | `/matriculas` | Lista matrículas com aluno e curso |
| GET | `/matriculas/{id}` | Busca uma matrícula |
| POST | `/matriculas` | Realiza uma matrícula |
| PUT | `/matriculas/{id}` | Atualiza uma matrícula |
| DELETE | `/matriculas/{id}` | Remove uma matrícula |

## Executando localmente

### Pré-requisitos

- .NET SDK 10
- Git

### Instalação

```bash
git clone https://github.com/it0l/sistema-academico-api.git
cd sistema-academico-api
dotnet restore SistemaAcademico/SistemaAcademico.csproj
dotnet run --project SistemaAcademico/SistemaAcademico.csproj
```

A aplicação aplica as migrations automaticamente ao iniciar. Depois, abra o endereço do Swagger informado no terminal, normalmente semelhante a:

```text
http://localhost:5000/swagger
```

As portas podem variar conforme o ambiente.

## Exemplo de aluno

```json
{
  "nome": "Lucas Ito",
  "email": "lucas@example.com",
  "matriculaNumero": "2026001",
  "dataNascimento": "2005-08-15"
}
```

## Decisões da refatoração

A versão inicial concentrava todos os endpoints no `Program.cs` e realizava algumas consultas com múltiplos `ToList()` / `Find()` dentro de loops. A versão atual separa os endpoints por domínio, utiliza operações assíncronas do EF Core e carrega relacionamentos de forma explícita, evitando consultas N+1 desnecessárias.

Também foram introduzidos DTOs para evitar que entidades do EF Core sejam usadas diretamente como contrato público da API.

## Contexto acadêmico

Projeto desenvolvido em equipe para a disciplina de Tópicos Especiais de Sistemas.

**Integrantes:** Lucas Ito, Rafael Moritz, Eduardo Alan e Francisco Canindé.
