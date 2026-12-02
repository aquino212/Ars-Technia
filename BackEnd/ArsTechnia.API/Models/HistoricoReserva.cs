using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ArsTechnia.API.Models;

public partial class HistoricoReserva
{
    [Key]
    public int IdHistorico { get; set; }

    public int? IdReserva { get; set; }

    public int? IdUsuario { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? StatusAnterior { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? StatusNovo { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? Observacao { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DataAlteracao { get; set; }

    [ForeignKey("IdReserva")]
    [InverseProperty("HistoricoReservas")]
    public virtual Reserva? IdReservaNavigation { get; set; }

    [ForeignKey("IdUsuario")]
    [InverseProperty("HistoricoReservas")]
    public virtual Usuario? IdUsuarioNavigation { get; set; }
}
