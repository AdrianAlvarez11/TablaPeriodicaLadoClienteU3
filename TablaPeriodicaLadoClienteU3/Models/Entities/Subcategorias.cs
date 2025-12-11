using System;
using System.Collections.Generic;

namespace TablaPeriodicaLadoClienteU3.Models.Entities;

public partial class Subcategorias
{
    public int IdSubcategoria { get; set; }

    public int IdCategoria { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Descripcion { get; set; }

    public string? ColorHex { get; set; }

    public virtual ICollection<Elementos> Elementos { get; set; } = new List<Elementos>();

    public virtual Categorias IdCategoriaNavigation { get; set; } = null!;
}
