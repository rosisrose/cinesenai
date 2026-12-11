using System;
using System.Collections.Generic;

namespace API_CINESENAI.Models;

public partial class Assentos
{
    public Guid Id { get; set; }

    public Guid SalaId { get; set; }

    public string Fileira { get; set; } = null!;

    public byte Numero { get; set; }

    public virtual Salas Sala { get; set; } = null!;

    public virtual ICollection<Reservas> Reserva { get; set; } = new List<Reservas>();
}
