// === INTERFACE DO REPOSITÓRIO ===
// Define o contrato (quais métodos o repositório deve ter)

// === INTERFACE DO REPOSITÓRIO ===
// Define o contrato (quais métodos o repositório deve ter)
using CartasPapaiNoelAPI.Models;

namespace WebApplication1.Repository
{
    public interface ICartaRepository
    {
        void Adicionar(Carta carta);
        List<Carta> Listar();
    }
}
