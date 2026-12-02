using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ArsTechnia.API.Models;

public partial class Equipamento
{
    [Key]
    public int IdEquipamento { get; set; }

    public int? IdLocal { get; set; }

    [StringLength(120)]
    [Unicode(false)]
    public string? Nome { get; set; }

    public int? Quantidade { get; set; }

    [ForeignKey("IdLocal")]
    [InverseProperty("Equipamentos")]
    public virtual Locai? IdLocalNavigation { get; set; }
}
