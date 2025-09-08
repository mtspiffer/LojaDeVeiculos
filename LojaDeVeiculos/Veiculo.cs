using System;

namespace LojaDeVeiculos
{
    public class Veiculo
    {
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public int Ano { get; set; }
        public string Cor { get; set; }
        public int KM { get; set; }
        public decimal ValorCompra { get; set; }
        public decimal ValorVenda { get; set; }
    }
}
