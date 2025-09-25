// === MODEL (CLASSE) ===
// Define os dados da cartinha e suas validações
using System.ComponentModel.DataAnnotations;

namespace CartasPapaiNoelAPI.Models
{
    public class Carta
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "O nome da criança é obrigatório")]
        [StringLength(255, MinimumLength = 3, ErrorMessage = "O nome deve ter entre 3 e 255 caracteres")]
        public string NomeCrianca { get; set; }

        [Required(ErrorMessage = "O endereço é obrigatório")]
        public string Endereco { get; set; }

        [Required(ErrorMessage = "A idade é obrigatória")]
        [Range(0, 14, ErrorMessage = "A idade deve ser menor que 15 anos")]
        public int Idade { get; set; }

        [Required(ErrorMessage = "O texto da carta é obrigatório")]
        [MaxLength(500, ErrorMessage = "A carta pode ter no máximo 500 caracteres")]
        public string TextoCarta { get; set; }
    }
}
