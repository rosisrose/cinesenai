using System;
using System.Collections.Generic;

namespace API_CINESENAI.Models;

public partial class Usuarios
{
    public Guid Id { get; set; }

    public string Nome { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string SenhaHash { get; set; } = null!;

    public string Cargo { get; set; } = null!;

    public DateTime CriadoEm { get; set; }

    public virtual ICollection<Avaliacoes> Avaliacoes { get; set; } = new List<Avaliacoes>();

    public virtual ICollection<Reservas> Reservas { get; set; } = new List<Reservas>();
}
