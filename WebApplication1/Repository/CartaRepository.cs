// === REPOSITÓRIO ===
// Implementa a interface e guarda os dados em uma lista (memória)

// === REPOSITÓRIO ===
// Implementa a interface e guarda os dados em uma lista (memória)
using CartasPapaiNoelAPI.Models;

namespace WebApplication1.Repository
{
    public class CartaRepository : ICartaRepository
    {
        private readonly List<Carta> _cartas = new List<Carta>();
        private int _id = 1;

        public void Adicionar(Carta carta)
        {
            carta.Id = _id++;
            _cartas.Add(carta);
        }

        public List<Carta> Listar()
        {
            return _cartas;
        }
    }
}
