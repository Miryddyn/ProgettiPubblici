using Microsoft.AspNetCore.Http.HttpResults;
using ProgettoOfficina.DTOS;
using ProgettoOfficina.Models;
using ProgettoOfficina.Repositories;

namespace ProgettoOfficina.Services
{
    public class InterventoService : IService<InterventoDTO>
    {
        private readonly InterventoRepo _repo;
        private readonly ClienteService _cliService;
        public InterventoService(InterventoRepo repo, ClienteService clienteService)
        {
            _repo = repo;
            _cliService = clienteService;
        }

        public InterventoDTO? CercaPerCodice(string codice)
        {
            InterventoDTO? risultato = null;

            Intervento? intervento = _repo.GetByCode(codice);
            if (intervento != null)
            {
                risultato = new InterventoDTO
                {
                    Codice = intervento.Codice,
                    Targa = intervento.Targa,
                    Modello = intervento.Modello,
                    Marca = intervento.Marca,
                    Anno = intervento.Anno,
                    Prezzo = intervento.Prezzo,
                    Stato = intervento.Stato,
                    DataIngresso = intervento.DataIngresso,
                    CliRif = _cliService.CercaPerId((int)intervento.ClienteRIF)
                };


            }

            return risultato;
        }

        public bool Aggiorna(InterventoDTO entity)
        {
            bool risultato = false;

            Intervento interv = _repo.GetByCode(entity.Codice);

            if (interv != null || entity.CliRif.cod != null || entity.Targa != null)
            {
                interv.Targa = entity.Targa;
                interv.Modello = entity.Modello;
                interv.Marca = entity.Marca;
                interv.Anno = entity.Anno;
                interv.Prezzo = entity.Prezzo;
                interv.Stato = entity.Stato;
                interv.ClienteRIF = _cliService.CercaClienteIdPerCodice(entity.CliRif.cod);

                risultato = _repo.Update(interv);

            }

            return risultato;
        }

        public IEnumerable<InterventoDTO> CercaTutti()
        {
            List<InterventoDTO> risultato = new List<InterventoDTO>();

            IEnumerable<Intervento> interventi = _repo.GetAll();
            foreach (Intervento interv in interventi)
            {
                InterventoDTO temp = new InterventoDTO
                {
                    Codice = interv.Codice,
                    Targa = interv.Targa,
                    Modello = interv.Modello,
                    Marca = interv.Marca,
                    Anno = interv.Anno,
                    Prezzo = interv.Prezzo,
                    Stato = interv.Stato,
                    DataIngresso = interv.DataIngresso,
                    CliRif = _cliService.CercaPerId((int)interv.ClienteRIF)
                };
                risultato.Add(temp);
            }

            return risultato;
        }

        public IEnumerable<InterventoDTO> CercaPerTarga(string targa)
        {
            List<InterventoDTO> risultato = new List<InterventoDTO>();

            IEnumerable<Intervento> interventi = _repo.GetByTarga(targa);
            foreach (Intervento interv in interventi)
            {
                InterventoDTO temp = new InterventoDTO
                {
                    Codice = interv.Codice,
                    Targa = interv.Targa,
                    Modello = interv.Modello,
                    Marca = interv.Marca,
                    Anno = interv.Anno,
                    Prezzo = interv.Prezzo,
                    Stato = interv.Stato,
                    DataIngresso = interv.DataIngresso,
                    CliRif = _cliService.CercaPerId((int)interv.ClienteRIF)
                };
                risultato.Add(temp);
            }

            return risultato;
        }
        public bool Elimina(string codice)
        {
            bool risultato = false;

            Intervento? interv = _repo.GetByCode(codice);
            if (interv != null)
            {
                risultato = _repo.Delete(interv.InterventoID);
            }

            return risultato;
        }

        public bool Inserisci(InterventoDTO entity)
        {

            bool risultato = false;

            if (entity.CliRif !=null && entity.CliRif.cod != null)
            {
                int? riferimentoCli = _cliService.CercaClienteIdPerCodice(entity.CliRif.cod);

                if (riferimentoCli != null)
                {
                    Intervento interv = new Intervento()
                    {
                        Codice = entity.Codice is null ? Guid.NewGuid().ToString().ToUpper() : entity.Codice,
                        Anno = entity.Anno,
                        Targa = entity.Targa,
                        Marca = entity.Marca,
                        Modello = entity.Modello,
                        Prezzo = entity.Prezzo,
                        Stato = entity.Stato,
                        DataIngresso = new DateTime(DateTime.Now.Year, DateTime.Now.Month,DateTime.Now.Day, DateTime.Now.Hour,DateTime.Now.Minute,DateTime.Now.Second),
                        ClienteRIF = (int)riferimentoCli
                    };

                    risultato = _repo.Create(interv);

                }
            }            
            return risultato;
        }
    }
}
