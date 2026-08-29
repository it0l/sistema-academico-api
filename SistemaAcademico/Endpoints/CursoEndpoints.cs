using Microsoft.EntityFrameworkCore;
using SistemaAcademico.Data;
using SistemaAcademico.DTOs;
using SistemaAcademico.Models;

namespace SistemaAcademico.Endpoints;

public static class CursoEndpoints
{
    public static IEndpointRouteBuilder MapCursoEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/cursos").WithTags("Cursos");

        group.MapGet("/", async (AppDbContext context, CancellationToken ct) =>
        {
            var cursos = await context.Cursos.AsNoTracking().OrderBy(c => c.Nome).ToListAsync(ct);
            return Results.Ok(cursos.Select(ToResponse));
        });

        group.MapGet("/{id:int}", async (int id, AppDbContext context, CancellationToken ct) =>
        {
            var curso = await context.Cursos.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id, ct);
            return curso is null
                ? Results.NotFound(new { message = "Curso não encontrado." })
                : Results.Ok(ToResponse(curso));
        });

        group.MapPost("/", async (CursoRequest request, AppDbContext context, CancellationToken ct) =>
        {
            var validation = Validate(request);
            if (validation is not null) return validation;

            var curso = new Curso
            {
                Nome = request.Nome.Trim(),
                Professor = request.Professor.Trim(),
                CargaHoraria = request.CargaHoraria
            };

            context.Cursos.Add(curso);
            await context.SaveChangesAsync(ct);
            return Results.Created($"/cursos/{curso.Id}", ToResponse(curso));
        });

        group.MapPut("/{id:int}", async (int id, CursoRequest request, AppDbContext context, CancellationToken ct) =>
        {
            var validation = Validate(request);
            if (validation is not null) return validation;

            var curso = await context.Cursos.FindAsync([id], ct);
            if (curso is null) return Results.NotFound(new { message = "Curso não encontrado." });

            curso.Nome = request.Nome.Trim();
            curso.Professor = request.Professor.Trim();
            curso.CargaHoraria = request.CargaHoraria;

            await context.SaveChangesAsync(ct);
            return Results.Ok(ToResponse(curso));
        });

        group.MapDelete("/{id:int}", async (int id, AppDbContext context, CancellationToken ct) =>
        {
            var curso = await context.Cursos.FindAsync([id], ct);
            if (curso is null) return Results.NotFound(new { message = "Curso não encontrado." });

            context.Cursos.Remove(curso);
            await context.SaveChangesAsync(ct);
            return Results.NoContent();
        });

        return app;
    }

    private static IResult? Validate(CursoRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Nome)) return Results.BadRequest(new { message = "Nome é obrigatório." });
        if (string.IsNullOrWhiteSpace(request.Professor)) return Results.BadRequest(new { message = "Professor é obrigatório." });
        if (request.CargaHoraria <= 0) return Results.BadRequest(new { message = "Carga horária deve ser maior que zero." });
        return null;
    }

    private static CursoResponse ToResponse(Curso curso) => new(
        curso.Id,
        curso.Nome,
        curso.Professor,
        curso.CargaHoraria
    );
}
