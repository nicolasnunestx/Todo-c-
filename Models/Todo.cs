using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace MyTodoApp.Models
{
    public class Todo
    {
        [DisplayName("Titulo")]
        [Required(ErrorMessage = "Campo Obrigatório")]
        public string Title { get; set; }

        public int id { get; set; }

        [DisplayName("Concluída")]
        public bool Done { get; set; } = false;

        [DisplayName("Criado em")]
        public DateTime Created { get; set; } = DateTime.Now;

        [DisplayName("Última Atualização")]
        public DateTime LastUpdateDate { get; set; } = DateTime.Now;

        [DisplayName("Usuário")]
        public string User { get; set; }
    }
}