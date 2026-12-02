using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ArsTechnia.API.Models;

public partial class RecursosDidatico
{
    [Key]
    public int IdRecurso { get; set; }

    public int? IdLocal { get; set; }

    [StringLength(120)]
    [Unicode(false)]
    public string? Nome { get; set; }

    public int? Quantidade { get; set; }

    [ForeignKey("IdLocal")]
    [InverseProperty("RecursosDidaticos")]
    public virtual Locai? IdLocalNavigation { get; set; }
}
