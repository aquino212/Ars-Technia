using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ArsTechnia.API.Models;

public partial class Locai
{
    [Key]
    public int IdLocal { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? Nome { get; set; }

    public int? CapacidadePessoas { get; set; }

    public int? QuantidadeDivisoes { get; set; }

    public int? QuantidadeEquipamentos { get; set; }

    public int? QuantidadeRecursosDidaticos { get; set; }

    [InverseProperty("IdLocalNavigation")]
    public virtual ICollection<Diviso> Divisos { get; set; } = new List<Diviso>();

    [InverseProperty("IdLocalNavigation")]
    public virtual ICollection<Equipamento> Equipamentos { get; set; } = new List<Equipamento>();

    [InverseProperty("IdLocalNavigation")]
    public virtual ICollection<RecursosDidatico> RecursosDidaticos { get; set; } = new List<RecursosDidatico>();

    [InverseProperty("IdLocalNavigation")]
    public virtual ICollection<Reserva> Reservas { get; set; } = new List<Reserva>();
}
