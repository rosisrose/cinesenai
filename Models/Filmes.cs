using System;
using System.Collections.Generic;

namespace API_CINESENAI.Models;

public partial class Filmes
{
    public Guid Id { get; set; }

    public string Titulo { get; set; } = null!;

    public string? Descricao { get; set; }

    public string Genero { get; set; } = null!;

    public short DuracaoMinutos { get; set; }

    public string? UrlPoster { get; set; }

    public string Classificacao { get; set; } = null!;

    public string Diretor { get; set; } = null!;

    public virtual ICollection<Avaliacoes> Avaliacoes { get; set; } = new List<Avaliacoes>();

    public virtual ICollection<Sessoes> Sessoes { get; set; } = new List<Sessoes>();
}
