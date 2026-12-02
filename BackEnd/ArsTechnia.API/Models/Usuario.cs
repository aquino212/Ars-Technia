using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ArsTechnia.API.Models;

public partial class Usuario
{
    [Key]
    public int IdUsuario { get; set; }

    public int? IdPapel { get; set; }

    [StringLength(120)]
    [Unicode(false)]
    public string? Nome { get; set; }

    [StringLength(254)]
    [Unicode(false)]
    public string? Email { get; set; }

    [StringLength(255)]
    [Unicode(false)]
    public string? Senha { get; set; }

    public bool? Ativo { get; set; }

    [StringLength(255)]
    [Unicode(false)]
    public string? Imagem { get; set; }

    [InverseProperty("IdUsuarioNavigation")]
    public virtual ICollection<HistoricoReserva> HistoricoReservas { get; set; } = new List<HistoricoReserva>();

    [ForeignKey("IdPapel")]
    [InverseProperty("Usuarios")]
    public virtual Papei? IdPapelNavigation { get; set; }

    [InverseProperty("IdAdministradorNavigation")]
    public virtual ICollection<Reserva> ReservaIdAdministradorNavigations { get; set; } = new List<Reserva>();

    [InverseProperty("IdUsuarioNavigation")]
    public virtual ICollection<Reserva> ReservaIdUsuarioNavigations { get; set; } = new List<Reserva>();
}
