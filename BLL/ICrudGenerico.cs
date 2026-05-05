using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public interface ICrudGenerico<T>
    {
        string Guardar(T entity);
        List<T> Consultar();
        T ObtenerPorId(int id);
    }
}
