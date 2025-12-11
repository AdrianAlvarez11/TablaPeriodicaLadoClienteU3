using Microsoft.EntityFrameworkCore;
using TablaPeriodicaLadoClienteU3.Models.DTOs;
using TablaPeriodicaLadoClienteU3.Models.Entities;
using TablaPeriodicaLadoClienteU3.Repositories;

namespace TablaPeriodicaLadoClienteU3.Services
{
    public class TablaService
    {
        public TablaService(Repository<Elementos> elementosRepository, Repository<Categorias> categoriasRepository, 
            Repository<Subcategorias> subcategoriasRepository)
        {
            ElementosRepository = elementosRepository;
            CategoriasRepository = categoriasRepository;
            SubcategoriasRepository = subcategoriasRepository;
        }

        public Repository<Elementos> ElementosRepository { get; }
        public Repository<Categorias> CategoriasRepository { get; }
        public Repository<Subcategorias> SubcategoriasRepository { get; }

        public TablaDTO GetTabla()
        {
            TablaDTO tablaDTO = new TablaDTO();

            tablaDTO.Elementos = ElementosRepository.GetAll().AsQueryable()
                .Include(x => x.IdCategoriaNavigation).Include(x => x.IdSubcategoriaNavigation)
                .Select(x => new ElementoDTO
                {
                    NumeroAtomico = x.NumeroAtomico,
                    Simbolo = x.Simbolo,
                    Nombre = x.Nombre,
                    PesoAtomico = x.PesoAtomico,
                    IdCategoria = x.IdCategoria,
                    IdSubcategoria = x.IdSubcategoria,
                    ColorHex = x.IdSubcategoria != null ? x.IdSubcategoriaNavigation.ColorHex : x.IdCategoriaNavigation.ColorHex,
                    Grupo = x.Grupo,
                    Periodo = x.Periodo

                }).OrderBy(x=>x.NumeroAtomico);

            tablaDTO.Categorias = CategoriasRepository.GetAll().Select(x => new CategoriasDTO
            {
                IdCategoria = x.IdCategoria,
                Nombre = x.Nombre,

            });

            tablaDTO.SubCategorias = SubcategoriasRepository.GetAll().Select(x => new SubcategoriasDTO
            {
                IdSubcategoria = x.IdSubcategoria,
                IdCategoria = x.IdCategoria,
                Nombre = x.Nombre,

            });

            return tablaDTO;
        }

        public DetallesDTO? GetDetalles(int id)
        {
            var elemento = ElementosRepository.GetAll().AsQueryable()
                .Include(x => x.IdCategoriaNavigation).Include(x => x.IdSubcategoriaNavigation)
                .Where(x=>x.NumeroAtomico == id).Select(x=> new DetallesDTO
            {
                NumeroAtomico = x.NumeroAtomico,
                Nombre = x.Nombre,
                PesoAtomico = x.PesoAtomico,
                Categoria = x.IdCategoriaNavigation.Nombre,
                Subcategoria = x.IdSubcategoriaNavigation.Nombre,
                ColorHex = x.IdSubcategoria != null ? x.IdSubcategoriaNavigation.ColorHex : x.IdCategoriaNavigation.ColorHex,
                    Simbolo = x.Simbolo,
                AfinidadElectronica = x.AfinidadElectronica,
                ConfiguracionElectronica = x.ConfiguracionElectronica,
                Densidad = x.Densidad,
                Descripcion = x.Descripcion,
                Descubridor = x.Descubridor,
                FechaDescubrimiento = x.FechaDescubrimiento,
                Electronegatividad= x.Electronegatividad,
                EnergiaIonizacion = x.EnergiaIonizacion,
                EstadoFase = x.EstadoFase,
                EstadosOxidacion = x.EstadosOxidacion,
                PuntoEbullicion= x.PuntoEbullicion,
                Historia = x.Historia,
                PuntoFusion = x.PuntoFusion,
                RadioAtomico= x.RadioAtomico,
                UsosAplicaciones = x.UsosAplicaciones

            }).FirstOrDefault();

            return elemento;
        }
        
    }
}
