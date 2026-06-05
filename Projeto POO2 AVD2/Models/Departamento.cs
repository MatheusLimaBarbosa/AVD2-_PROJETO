using System.ComponentModel;

namespace Academico.Models
{
    public class Departamento
    {
        public int DepartamentoID { get; set; }

        public string Nome { get; set; } = string.Empty;

        [DisplayName("Instituição")]
        public int? InstituicaoID { get; set; }

        public Instituicao? Instituicao { get; set; }
    }
}