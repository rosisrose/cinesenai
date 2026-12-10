using System;
using System.Collections.Generic;

namespace API_CINESENAI.Models;

public partial class Avaliacoes
{
    public Guid Id { get; set; }

    public Guid UsuarioId { get; set; }

    public Guid FilmeId { get; set; }

    public byte Nota { get; set; }

    public string? Comentario { get; set; }

    public DateTime CriadoEm { get; set; }

    public virtual Filmes Filme { get; set; } = null!;

    public virtual Usuarios Usuario { get; set; } = null!;
}
