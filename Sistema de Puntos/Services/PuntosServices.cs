using Sistema_de_Puntos.Interfaces;
using Sistema_de_Puntos.Models;
using System.Diagnostics;

namespace Sistema_de_Puntos.Services
{
    public class PuntosServices : ISisPuntos
    {
        private static List<Puntos> comprasList = new List<Puntos>
        {
            new Puntos {id = Guid.NewGuid(), nombreCliente = "SimonTry", compras = 200, puntosAcumulados = 20, isActive = 1},
            new Puntos {id = Guid.NewGuid(), nombreCliente = "Andres", compras = 1234, puntosAcumulados = 123, isActive = 0}
        };

        public List<Puntos> GetAll() => comprasList.ToList();

        public Puntos getById(Guid id) => comprasList.FirstOrDefault(e => e.id == id);


        public Puntos Create(Puntos newCompra)
        {
            newCompra.id = Guid.NewGuid();
            newCompra.puntosAcumulados = newCompra.compras / 10;
            comprasList.Add(newCompra);
            return newCompra;
        }

        public bool Update(Guid id, Puntos editedCompra)
        {
            //Validar existencia 
            var compraExiste = getById(id);
            if (compraExiste == null) return false;

            compraExiste.nombreCliente = editedCompra.nombreCliente;
            compraExiste.compras = editedCompra.compras;
            compraExiste.puntosAcumulados = editedCompra.compras/10;

            return true;
        }

        public bool ChangeStatus(Guid id)
        {
            var existe = getById(id);
            if (existe == null) return false;

            existe.isActive = existe.isActive == 1 ? 0 : 1;

            return true;
        }
    }
}
