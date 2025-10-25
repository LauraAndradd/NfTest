using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NfTest.Models
{
    public class NotaFiscal
    {
        public int Numero { get; set; }
        public string Prestador { get; set; } = string.Empty;
        public string Tomador { get; set; } = string.Empty;
        public DateTime DataEmissao { get; set; }
        public string Descricao { get; set; } = string.Empty;
        public decimal Valor { get; set; }
    }
}
