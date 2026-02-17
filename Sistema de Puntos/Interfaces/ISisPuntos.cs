using Sistema_de_Puntos.Models;

namespace Sistema_de_Puntos.Interfaces
{
    public interface ISisPuntos
    {
        List<Puntos> GetAll();
        Puntos getById(Guid id);

        Puntos Create(Puntos compra);

        bool Update(Guid id, Puntos compra);

        bool ChangeStatus(Guid id);
    }
}
