using Microsoft.EntityFrameworkCore;
using SistemaAcademico.Data;
using SistemaAcademico.DTOs;
using SistemaAcademico.Models;

namespace SistemaAcademico.Endpoints;

public static class MatriculaEndpoints
{
    public static IEndpointRouteBuilder MapMatriculaEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/matriculas").WithTags("Matrículas");

        group.MapGet("/", async (AppDbContext context, CancellationToken ct) =>
        {
            var matriculas = await context.Matriculas
                .AsNoTracking()
                .Include(m => m.Aluno)
                .Include(m => m.Curso)
                .OrderByDescending(m => m.Id)
                .ToListAsync(ct);

            return Results.Ok(matriculas.Select(ToResponse));
        });

        group.MapGet("/{id:int}", async (int id, AppDbContext context, CancellationToken ct) =>
        {
            var matricula = await context.Matriculas
                .AsNoTracking()
                .Include(m => m.Aluno)
                .Include(m => m.Curso)
                .FirstOrDefaultAsync(m => m.Id == id, ct);

            return matricula is null
                ? Results.NotFound(new { message = "Matrícula não encontrada." })
                : Results.Ok(ToResponse(matricula));
        });

        group.MapPost("/", async (MatriculaRequest request, AppDbContext context, CancellationToken ct) =>
        {
            var validation = await ValidateAsync(request, null, context, ct);
            if (validation is not null) return validation;

            var matricula = new Matricula
            {
                AlunoId = request.AlunoId,
                CursoId = request.CursoId,
                DataMatricula = request.DataMatricula.Trim(),
                Status = request.Status.Trim()
            };

            context.Matriculas.Add(matricula);
            await context.SaveChangesAsync(ct);

            matricula.Aluno = await context.Alunos.FindAsync([matricula.AlunoId], ct);
            matricula.Curso = await context.Cursos.FindAsync([matricula.CursoId], ct);

            return Results.Created($"/matriculas/{matricula.Id}", ToResponse(matricula));
        });

        group.MapPut("/{id:int}", async (int id, MatriculaRequest request, AppDbContext context, CancellationToken ct) =>
        {
            var matricula = await context.Matriculas.FindAsync([id], ct);
            if (matricula is null) return Results.NotFound(new { message = "Matrícula não encontrada." });

            var validation = await ValidateAsync(request, id, context, ct);
            if (validation is not null) return validation;

            matricula.AlunoId = request.AlunoId;
            matricula.CursoId = request.CursoId;
            matricula.DataMatricula = request.DataMatricula.Trim();
            matricula.Status = request.Status.Trim();

            await context.SaveChangesAsync(ct);

            matricula.Aluno = await context.Alunos.FindAsync([matricula.AlunoId], ct);
            matricula.Curso = await context.Cursos.FindAsync([matricula.CursoId], ct);
            return Results.Ok(ToResponse(matricula));
        });

        group.MapDelete("/{id:int}", async (int id, AppDbContext context, CancellationToken ct) =>
        {
            var matricula = await context.Matriculas.FindAsync([id], ct);
            if (matricula is null) return Results.NotFound(new { message = "Matrícula não encontrada." });

            context.Matriculas.Remove(matricula);
            await context.SaveChangesAsync(ct);
            return Results.NoContent();
        });

        return app;
    }

    private static async Task<IResult?> ValidateAsync(
        MatriculaRequest request,
        int? currentId,
        AppDbContext context,
        CancellationToken ct)
    {
        if (request.AlunoId <= 0 || !await context.Alunos.AnyAsync(a => a.Id == request.AlunoId, ct))
            return Results.BadRequest(new { message = "Aluno não encontrado." });

        if (request.CursoId <= 0 || !await context.Cursos.AnyAsync(c => c.Id == request.CursoId, ct))
            return Results.BadRequest(new { message = "Curso não encontrado." });

        if (string.IsNullOrWhiteSpace(request.DataMatricula))
            return Results.BadRequest(new { message = "Data da matrícula é obrigatória." });

        if (string.IsNullOrWhiteSpace(request.Status))
            return Results.BadRequest(new { message = "Status é obrigatório." });

        var duplicada = await context.Matriculas.AnyAsync(
            m => m.AlunoId == request.AlunoId
                && m.CursoId == request.CursoId
                && (!currentId.HasValue || m.Id != currentId.Value),
            ct);

        return duplicada
            ? Results.BadRequest(new { message = "Aluno já está matriculado neste curso." })
            : null;
    }

    private static MatriculaResponse ToResponse(Matricula matricula) => new(
        matricula.Id,
        matricula.AlunoId,
        matricula.Aluno?.Nome ?? string.Empty,
        matricula.CursoId,
        matricula.Curso?.Nome ?? string.Empty,
        matricula.DataMatricula,
        matricula.Status
    );
}
