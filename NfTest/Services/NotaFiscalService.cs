using NfTest.Models;
using NfTest.Repositories;

namespace NfTest.Services
{
    public class NotaFiscalService
    {

        //propriedade privada - repositorio
        private readonly NotaFiscalRepository _notaFiscalRepository;

        //construtor publico
        public NotaFiscalService(NotaFiscalRepository notaFiscalRepository)
        {
            _notaFiscalRepository = notaFiscalRepository;
        }

        public async Task ProcessarNotasAsync(IEnumerable<NotaFiscalDto> notasDto)
        {

            //console pra ver quais dados estao sendo processados
            foreach(var n in notasDto)
            {
                Console.WriteLine($"Prestador: {n.Prestador}");
            }

            //mapeia pra entidade 
            var notas = notasDto.Select(dto => new NotaFiscal
            {
                Numero = dto.Numero,
                Prestador = dto.Prestador.Cnpj,
                Tomador = dto.Tomador.Cnpj,
                DataEmissao = dto.DataEmissao,
                Descricao = dto.Servico.Descricao,
                Valor = dto.Servico.Valor
            }).ToList();

            //chama o repositorio pra salvar
            await _notaFiscalRepository.SaveNotesAsync(notas);

        }
    }
}
