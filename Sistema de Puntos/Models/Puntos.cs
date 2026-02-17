namespace Sistema_de_Puntos.Models
{
    public class Puntos
    {
        public Guid id { get; set; }
        public string nombreCliente { get; set; }
        public int compras {  get; set; }
        public int puntosAcumulados { get; set; }
        public int isActive { get; set; }
    }
}
