using System.IO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Threading.Tasks;
using ENTITY;

namespace DAL
{
    public abstract class Archivo<T>
    {
        protected string _ruta;
        protected Archivo(string ruta)
        {
            _ruta = ruta;
        }

        public string Guardar(T entity)
        {
            try
            {
                StreamWriter sw = new StreamWriter(_ruta, true);
                sw.WriteLine(entity.ToString());
                sw.Close();
                return "se guardo ...";
            }
            catch (Exception)
            {
                return "error al guradr";
                throw;
            }
        }

        public abstract List<T> Consultar();



    }
}
