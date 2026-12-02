using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ArsTechnia.API.Models;

public partial class Reserva
{
    [Key]
    public int IdReserva { get; set; }

    public int? IdUsuario { get; set; }

    public int? IdLocal { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? Titulo { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? Finalidade { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DataHoraInicio { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DataHoraFim { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? Status { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DataSolicitacao { get; set; }

    public int? IdAdministrador { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DataDecisao { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? ObservacaoDecisao { get; set; }

    [InverseProperty("IdReservaNavigation")]
    public virtual ICollection<HistoricoReserva> HistoricoReservas { get; set; } = new List<HistoricoReserva>();

    [ForeignKey("IdAdministrador")]
    [InverseProperty("ReservaIdAdministradorNavigations")]
    public virtual Usuario? IdAdministradorNavigation { get; set; }

    [ForeignKey("IdLocal")]
    [InverseProperty("Reservas")]
    public virtual Locai? IdLocalNavigation { get; set; }

    [ForeignKey("IdUsuario")]
    [InverseProperty("ReservaIdUsuarioNavigations")]
    public virtual Usuario? IdUsuarioNavigation { get; set; }
}
