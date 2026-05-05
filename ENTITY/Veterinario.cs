using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ENTITY
{
    public class Veterinario : Persona
    {
        //public override string Codificar()
        //{
        //    return $"{Id};{Nombres};{Telefono}";
        //}
        public override string ToString()
        {
            return $"{Id};{Nombres};{Telefono}"; 
        }
    }
}
