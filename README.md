# Sistema Acadêmico API

API REST acadêmica para gerenciamento de alunos, cursos e matrículas. O projeto demonstra persistência de dados, relacionamentos entre entidades, validações e regras de negócio utilizando o ecossistema .NET.

## Funcionalidades

- CRUD de alunos
- CRUD de cursos
- CRUD de matrículas
- consulta das matrículas associadas a cada aluno
- validação de campos obrigatórios
- verificação da existência de alunos e cursos
- bloqueio de matrícula duplicada no mesmo curso
- documentação interativa com Swagger
- criação e atualização automática do banco por migrations

## Tecnologias

- C# e .NET 10
- ASP.NET Core Minimal APIs
- Entity Framework Core
- SQLite
- Swagger / OpenAPI

## Modelo de dados

~~~mermaid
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
~~~

## Endpoints

| Método | Rota | Descrição |
| --- | --- | --- |
| GET | `/alunos` | Lista os alunos e suas matrículas |
| GET | `/alunos/{id}` | Busca um aluno |
| POST | `/alunos` | Cadastra um aluno |
| PUT | `/alunos/{id}` | Atualiza um aluno |
| DELETE | `/alunos/{id}` | Remove um aluno |
| GET | `/cursos` | Lista os cursos |
| GET | `/cursos/{id}` | Busca um curso |
| POST | `/cursos` | Cadastra um curso |
| PUT | `/cursos/{id}` | Atualiza um curso |
| DELETE | `/cursos/{id}` | Remove um curso |
| GET | `/matriculas` | Lista as matrículas |
| GET | `/matriculas/{id}` | Busca uma matrícula |
| POST | `/matriculas` | Realiza uma matrícula |
| PUT | `/matriculas/{id}` | Atualiza uma matrícula |
| DELETE | `/matriculas/{id}` | Remove uma matrícula |

## Executando localmente

### Pré-requisitos

- .NET SDK 10
- Git

### Instalação

~~~bash
git clone https://github.com/it0l/sistemaAcademico.git
cd sistemaAcademico
dotnet restore SistemaAcademico/SistemaAcademico.csproj
dotnet run --project SistemaAcademico/SistemaAcademico.csproj
~~~

A aplicação aplica as migrations automaticamente ao iniciar. Depois da inicialização, abra o endereço de Swagger informado no terminal, normalmente:

~~~text
http://localhost:5000/swagger
~~~

As portas podem variar conforme o ambiente.

## Exemplo

~~~json
{
  "nome": "Lucas Ito",
  "email": "lucas@example.com",
  "matriculaNumero": "2026001",
  "dataNascimento": "2005-08-15"
}
~~~

## Estrutura

~~~text
SistemaAcademico/
├── data/
│   └── AppDbContext.cs
├── models/
│   ├── Aluno.cs
│   ├── Curso.cs
│   └── Matricula.cs
├── Migrations/
├── Program.cs
├── appsettings.json
└── SistemaAcademico.csproj
~~~

## Contexto acadêmico

Projeto desenvolvido em equipe para a disciplina de Tópicos Especiais de Sistemas.

**Integrantes:** Lucas Ito, Rafael Moritz, Eduardo Alan e Francisco Canindé.
