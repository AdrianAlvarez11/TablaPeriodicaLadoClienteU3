namespace TablaPeriodicaLadoClienteU3.Models.DTOs
{
    public class DetallesDTO
    {
        public int NumeroAtomico { get; set; }

        public string Simbolo { get; set; } = null!;

        public string Nombre { get; set; } = null!;

        public decimal PesoAtomico { get; set; }

        public string Categoria { get; set; } = null!;

        public string Subcategoria { get; set; } = null!;
        public string ColorHex { get; set; } = null!;
        public decimal? PuntoFusion { get; set; }

        public decimal? PuntoEbullicion { get; set; }

        public string EstadoFase { get; set; } = null!;

        public decimal? Densidad { get; set; }

        public string ConfiguracionElectronica { get; set; } = null!;

        public string EstadosOxidacion { get; set; } = null!;

        public decimal? Electronegatividad { get; set; }

        public int? RadioAtomico { get; set; }

        public decimal? EnergiaIonizacion { get; set; }

        public decimal? AfinidadElectronica { get; set; }

        public string Descripcion { get; set; } = null!;

        public string? UsosAplicaciones { get; set; }

        public string? Historia { get; set; }

        public string? FechaDescubrimiento { get; set; }

        public string? Descubridor { get; set; }

    }
}
