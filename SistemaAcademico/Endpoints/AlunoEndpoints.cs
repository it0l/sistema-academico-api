using Microsoft.EntityFrameworkCore;
using SistemaAcademico.Data;
using SistemaAcademico.DTOs;
using SistemaAcademico.Models;

namespace SistemaAcademico.Endpoints;

public static class AlunoEndpoints
{
    public static IEndpointRouteBuilder MapAlunoEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/alunos").WithTags("Alunos");

        group.MapGet("/", async (AppDbContext context, CancellationToken ct) =>
        {
            var alunos = await context.Alunos
                .AsNoTracking()
                .Include(a => a.Matriculas)
                .ThenInclude(m => m.Curso)
                .ToListAsync(ct);

            return Results.Ok(alunos.Select(ToResponse));
        });

        group.MapGet("/{id:int}", async (int id, AppDbContext context, CancellationToken ct) =>
        {
            var aluno = await context.Alunos
                .AsNoTracking()
                .Include(a => a.Matriculas)
                .ThenInclude(m => m.Curso)
                .FirstOrDefaultAsync(a => a.Id == id, ct);

            return aluno is null
                ? Results.NotFound(new { message = "Aluno não encontrado." })
                : Results.Ok(ToResponse(aluno));
        });

        group.MapPost("/", async (AlunoRequest request, AppDbContext context, CancellationToken ct) =>
        {
            var validation = Validate(request);
            if (validation is not null) return validation;

            var aluno = new Aluno
            {
                Nome = request.Nome.Trim(),
                Email = request.Email.Trim(),
                MatriculaNumero = request.MatriculaNumero.Trim(),
                DataNascimento = request.DataNascimento.Trim()
            };

            context.Alunos.Add(aluno);
            await context.SaveChangesAsync(ct);

            return Results.Created($"/alunos/{aluno.Id}", ToResponse(aluno));
        });

        group.MapPut("/{id:int}", async (int id, AlunoRequest request, AppDbContext context, CancellationToken ct) =>
        {
            var validation = Validate(request);
            if (validation is not null) return validation;

            var aluno = await context.Alunos.FindAsync([id], ct);
            if (aluno is null) return Results.NotFound(new { message = "Aluno não encontrado." });

            aluno.Nome = request.Nome.Trim();
            aluno.Email = request.Email.Trim();
            aluno.MatriculaNumero = request.MatriculaNumero.Trim();
            aluno.DataNascimento = request.DataNascimento.Trim();

            await context.SaveChangesAsync(ct);
            return Results.Ok(ToResponse(aluno));
        });

        group.MapDelete("/{id:int}", async (int id, AppDbContext context, CancellationToken ct) =>
        {
            var aluno = await context.Alunos.FindAsync([id], ct);
            if (aluno is null) return Results.NotFound(new { message = "Aluno não encontrado." });

            context.Alunos.Remove(aluno);
            await context.SaveChangesAsync(ct);
            return Results.NoContent();
        });

        return app;
    }

    private static IResult? Validate(AlunoRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Nome)) return Results.BadRequest(new { message = "Nome é obrigatório." });
        if (string.IsNullOrWhiteSpace(request.Email)) return Results.BadRequest(new { message = "Email é obrigatório." });
        if (string.IsNullOrWhiteSpace(request.MatriculaNumero)) return Results.BadRequest(new { message = "Número de matrícula é obrigatório." });
        return null;
    }

    private static AlunoResponse ToResponse(Aluno aluno) => new(
        aluno.Id,
        aluno.Nome,
        aluno.Email,
        aluno.MatriculaNumero,
        aluno.DataNascimento,
        aluno.Matriculas.Select(m => new MatriculaResumoResponse(
            m.Id,
            m.CursoId,
            m.Curso?.Nome ?? string.Empty,
            m.DataMatricula,
            m.Status
        )).ToList()
    );
}
