using System;
using System.Collections.Generic;

namespace API_CINESENAI.Models;

public partial class Sessoes
{
    public Guid Id { get; set; }

    public Guid FilmeId { get; set; }

    public Guid SalaId { get; set; }

    public DateTime Inicio { get; set; }

    public DateTime Fim { get; set; }

    public decimal Preco { get; set; }

    public virtual Filmes Filme { get; set; } = null!;

    public virtual ICollection<Reservas> Reservas { get; set; } = new List<Reservas>();

    public virtual Salas Sala { get; set; } = null!;
}
