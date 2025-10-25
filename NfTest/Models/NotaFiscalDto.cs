using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NfTest.Models
{
    public class NotaFiscalDto
    {
        public int Numero { get; set; }
        public PrestadorDto Prestador { get; set; } = new PrestadorDto();
        public TomadorDto Tomador { get; set; } = new TomadorDto();
        public DateTime DataEmissao { get; set; }
        public ServicoDto Servico { get; set; } = new ServicoDto();
    }

    public class PrestadorDto
    {
        public string Cnpj { get; set; } = string.Empty;
    }

    public class TomadorDto
    {
        public string Cnpj { get; set; } = string.Empty;
    }

    public class ServicoDto
    {
        public string Descricao { get; set; } = string.Empty;
        public decimal Valor { get; set; }
    }
}
