using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace AppVentasWinForms.Data.EF;

public partial class Proveedore
{
    [Key]
    [Column("ProveedorID")]
    public int ProveedorId { get; set; }

    [StringLength(100)]
    public string NombreProveedor { get; set; } = null!;

    [StringLength(20)]
    public string? Telefono { get; set; }

    [StringLength(100)]
    public string? Correo { get; set; }

    [StringLength(200)]
    public string? Direccion { get; set; }
}
