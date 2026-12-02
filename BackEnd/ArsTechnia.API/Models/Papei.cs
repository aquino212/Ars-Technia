using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ArsTechnia.API.Models;

public partial class Papei
{
    [Key]
    public int IdPapel { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? Nome { get; set; }

    [InverseProperty("IdPapelNavigation")]
    public virtual ICollection<Usuario> Usuarios { get; set; } = new List<Usuario>();
}
