namespace SistemaAcademico.DTOs;

public sealed record AlunoRequest(
    string Nome,
    string Email,
    string MatriculaNumero,
    string DataNascimento
);

public sealed record AlunoResponse(
    int Id,
    string Nome,
    string Email,
    string MatriculaNumero,
    string DataNascimento,
    IReadOnlyCollection<MatriculaResumoResponse> Matriculas
);

public sealed record CursoRequest(
    string Nome,
    string Professor,
    int CargaHoraria
);

public sealed record CursoResponse(
    int Id,
    string Nome,
    string Professor,
    int CargaHoraria
);

public sealed record MatriculaRequest(
    int AlunoId,
    int CursoId,
    string DataMatricula,
    string Status
);

public sealed record MatriculaResponse(
    int Id,
    int AlunoId,
    string AlunoNome,
    int CursoId,
    string CursoNome,
    string DataMatricula,
    string Status
);

public sealed record MatriculaResumoResponse(
    int Id,
    int CursoId,
    string CursoNome,
    string DataMatricula,
    string Status
);
