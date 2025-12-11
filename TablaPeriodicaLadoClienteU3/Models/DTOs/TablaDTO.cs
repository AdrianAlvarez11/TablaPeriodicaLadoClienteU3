using TablaPeriodicaLadoClienteU3.Models.Entities;

namespace TablaPeriodicaLadoClienteU3.Models.DTOs
{
    public class TablaDTO
    {
        public IEnumerable<ElementoDTO> Elementos { get; set; } = null!;
        public IEnumerable<CategoriasDTO> Categorias { get; set; } = null!;
        public IEnumerable<SubcategoriasDTO> SubCategorias { get; set; } = null!;
        
    }

    public class CategoriasDTO
    {
        public int IdCategoria { get; set; }

        public string Nombre { get; set; } = null!;
    }

    public class SubcategoriasDTO
    {
        public int IdSubcategoria { get; set; }

        public int IdCategoria { get; set; }

        public string Nombre { get; set; } = null!;
    }



    public class ElementoDTO
    {
        public int NumeroAtomico { get; set; }

        public string Simbolo { get; set; } = null!;

        public string Nombre { get; set; } = null!;

        public decimal PesoAtomico { get; set; }

        public int IdCategoria { get; set; }

        public int? IdSubcategoria { get; set; }

        public string ColorHex { get; set; } = null!;

        public int? Grupo { get; set; }

        public int Periodo { get; set; }
    }
}
