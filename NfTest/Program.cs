using NfTest.Models;
using NfTest.Repositories;
using NfTest.Services;
using System.Collections.Generic;

namespace NfTest
{
    public class Program
    {
        static async Task Main(string[] args)
        {

            var connectionString = "Server=DESKTOP-S0CHETM;Database=FiscalDB;User Id=sa;Password=Senha123;TrustServerCertificate=True;"; 

            var xmlService = new XmlReaderService(); 
            var repo = new NotaFiscalRepository(connectionString); 
            var notaService = new NotaFiscalService(repo); 


            // Pasta com vários arquivos XML 
            string xmlDirectory = @"C:\Users\HP\OneDrive\Documentos\Notas";


            // Pega todos os arquivos .xml dentro dessa pasta 
            var xmlFiles = Directory.GetFiles(xmlDirectory, "*.xml");

            var todasNotas = new List<NotaFiscalDto>();

            foreach (var xmlFile in xmlFiles) 
            { 
                var notasDto = xmlService.ReadFromFile(xmlFile);

                todasNotas.AddRange(notasDto);

            }
             
            await notaService.ProcessarNotasAsync(todasNotas);

        }
    }
}
