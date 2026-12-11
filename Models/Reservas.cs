using System;
using System.Collections.Generic;

namespace API_CINESENAI.Models;

public partial class Reservas
{
    public Guid Id { get; set; }

    public Guid UsuarioId { get; set; }

    public Guid SessaoId { get; set; }

    public string Status { get; set; } = null!;

    public decimal? PrecoUnitario { get; set; }

    public DateTime CriadoEm { get; set; }

    public virtual Sessoes Sessao { get; set; } = null!;

    public virtual Usuarios Usuario { get; set; } = null!;

    public virtual ICollection<Assentos> Assento { get; set; } = new List<Assentos>();
}
