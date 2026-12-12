using System;
using System.Collections.Generic;

namespace API_CINESENAI.Models;

public partial class Usuarios
{
    public Guid Id { get; set; }

    public string Nome { get; set; } = null!;

    public string Email { get; set; } = null!;

    public int Idade { get; set; }

    public string Cpf { get; set; } = null!;

    public string SenhaHash { get; set; } = null!;

    public string? Tipo { get; set; }

    public DateTime CriadoEm { get; set; }

    public string Cargo { get; set; } = null!;

    public virtual ICollection<Avaliacoes> Avaliacoes { get; set; } = new List<Avaliacoes>();

    public virtual ICollection<Reservas> Reservas { get; set; } = new List<Reservas>();
}
