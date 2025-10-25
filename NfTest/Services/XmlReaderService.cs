using System.Xml.Linq;
using NfTest.Models;

namespace NfTest.Services
{
    public class XmlReaderService
    {

        //metood recebe string file path 
        public List<NotaFiscalDto> ReadFromFile(string filePath)
        {

            //inicia as notasDto
            var notasDto = new List<NotaFiscalDto>();

            //abre o documento 
            var xdoc = XDocument.Load(filePath);
            var notasXml = xdoc.Descendants("NotaFiscal");

            //pra cada nota mapeia pro dto
            foreach (var notaXml in notasXml)
            {
                var dto = new NotaFiscalDto
                {
                    Numero = (int)notaXml.Element("Numero")!,
                    Prestador = new PrestadorDto
                    {
                        Cnpj = (string)notaXml.Element("Prestador")!.Element("CNPJ")!
                    },
                    Tomador = new TomadorDto
                    {
                        Cnpj = (string)notaXml.Element("Tomador")!.Element("CNPJ")!
                    },
                    DataEmissao = (DateTime)notaXml.Element("DataEmissao")!,
                    Servico = new ServicoDto
                    {
                        Descricao = (string)notaXml.Element("Servico")!.Element("Descricao")!,
                        Valor = (decimal)notaXml.Element("Servico")!.Element("Valor")!
                    }
                };
                notasDto.Add(dto);
            }



            return notasDto;
        }
    }
}
