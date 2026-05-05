using DAL;
using ENTITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class ServicioPropietario : ICrudGenerico<Propietario>
    {
        IList<Propietario> veterinarios;
        Archivo<Propietario> repositorio;

        public ServicioPropietario()
        {
            repositorio = new RepositorioPropietario(ConfigArchivos.ARC_PROPIETARIO);
            //veterinarios = new List<Veterinario>();
        }
        public List<Propietario> Consultar()
        {
            return repositorio.Consultar(); ;
        }

        public string Guardar(Propietario entity)
        {
            try
            {
                if (entity == null)
                {
                    return "el veterinario nu poede ser nulo ...";
                }
                //veterinarios.Add(entity);

                var mensaje=repositorio.Guardar(entity);
                return mensaje;
            }
            catch (Exception ex)
            {

                return $"error al guardar el veterinario\n  {ex.Message}" ;
            }
        }
        public Propietario ObtenerPorId(int id)
        {
            var lista = repositorio.Consultar();
            var propietario = lista.FirstOrDefault<Propietario>(x => x.Id == id);
            return propietario;
        }

        
    }
}
