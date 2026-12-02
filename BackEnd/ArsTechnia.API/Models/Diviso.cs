using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ArsTechnia.API.Models;

public partial class Diviso
{
    [Key]
    public int IdDivisao { get; set; }

    public int? IdLocal { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? Nome { get; set; }

    public int? CapacidadePessoas { get; set; }

    [StringLength(300)]
    [Unicode(false)]
    public string? EquipamentosAssociados { get; set; }

    [ForeignKey("IdLocal")]
    [InverseProperty("Divisos")]
    public virtual Locai? IdLocalNavigation { get; set; }
}
