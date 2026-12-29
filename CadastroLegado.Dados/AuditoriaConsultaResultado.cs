
using System.Data;

namespace CadastroLegado.Dados
{
    public class AuditoriaConsultaResultado
    {
        public DataTable Registros { get; set; }

        public int TotalRegistros { get; set; }

        public int TotalSucessos { get; set; }

        public int TotalFalhas { get; set; }

        public int TotalBloqueios { get; set; }
    }
}
