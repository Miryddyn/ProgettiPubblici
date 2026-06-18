using ProgettoOfficina.DTOS;
using ProgettoOfficina.Repositories;
using ProgettoOfficina.Models;
using System.Collections;

namespace ProgettoOfficina.Services
{
    public class ClienteService : IService<ClienteDTO>
    {
        private readonly ClienteRepo _repo;
        
        public ClienteService(ClienteRepo repo)
        {
            _repo = repo;
        }

        public ClienteDTO? CercaPerId(int id)
        {
            ClienteDTO? risultato = null;
            Cliente? cli = _repo.GetById(id);
            if (cli is not null)
            {
                risultato = new ClienteDTO()
                {
                    cod = cli.Codice,
                    nom = cli.Nome,
                    cog = cli.Cognome,
                    ind = cli.Indirizzo,
                    tel = cli.Telefono,
                    ema = cli.Email
                };
            }

            return risultato;
        }

        public ClienteDTO? CercaPerCodice(string codice)
        {
            ClienteDTO? risultato = null;
            Cliente? cli = _repo.CercaPerCodice(codice);
            if (cli is not null) 
            {
                risultato = new ClienteDTO()
                {
                    cod = cli.Codice,
                    nom = cli.Nome,
                    cog = cli.Cognome,
                    ind = cli.Indirizzo,
                    tel = cli.Telefono,
                    ema = cli.Email
                };
            }
            
            return risultato;
        }

        public ClienteDTO? CercaPerId(string codice)
        {
            ClienteDTO? risultato = null;
            Cliente? cli = _repo.CercaPerCodice(codice);
            if (cli is not null)
            {
                risultato = new ClienteDTO()
                {
                    cod = cli.Codice,
                    nom = cli.Nome,
                    cog = cli.Cognome,
                    ind = cli.Indirizzo,
                    tel = cli.Telefono,
                    ema = cli.Email
                };
            }

            return risultato;
        }

        public int? CercaClienteIdPerCodice(string cod)
        {
            int? risultato = null;

            Cliente? cliente = _repo.GetByCodice(cod);
            if (cliente is not null)
            {
                risultato = cliente.ClienteId;
            }

            return risultato;
        }

        public IEnumerable<ClienteDTO> CercaTutti()
        {
            ICollection<ClienteDTO> risultato = new List<ClienteDTO>();

            IEnumerable<Cliente> clienti = _repo.GetAll();
            foreach (Cliente cliente in clienti)
            {
                ClienteDTO temp = new ClienteDTO()
                {
                    cod = cliente.Codice,
                    nom = cliente.Nome,
                    cog = cliente.Cognome,
                    ind = cliente.Indirizzo,
                    tel = cliente.Telefono,
                    ema = cliente.Email
                };

                risultato.Add(temp);
            }
            return risultato;
        }

        public bool Inserisci(ClienteDTO entity)
        {
            Cliente cli = new Cliente()
            {
                Codice = entity.cod is null ? Guid.NewGuid().ToString().ToUpper(): entity.cod,
                Nome = entity.nom,
                Cognome = entity.cog,
                Indirizzo = entity.ind,
                Telefono = entity.tel,
                Email = entity.ema
            }; 

            return _repo.Create(cli);
        }

        public bool Aggiorna(ClienteDTO entity)
        {
            bool risultato = false;

            Cliente? cli = _repo.GetByCodice(entity.cod);

            if (cli != null && entity.nom != null && entity.cog != null)
            {
                cli.Nome = entity.nom is not null ? entity.nom : cli.Nome;
                cli.Cognome = entity.cog is not null ? entity.cog : cli.Cognome;
                cli.Indirizzo = entity.ind is not null ? entity.ind : cli.Indirizzo;
                cli.Telefono = entity.tel is not null ? entity.tel : cli.Telefono;
                cli.Email = entity.ema is not null ? entity.ema : cli.Email;

                risultato = _repo.Update(cli);
            }
            return risultato;
        }

        public bool Elimina(string codice)
        {
            bool risultato=false;
            Cliente? cli = _repo.GetByCodice(codice);
            if (cli is not null)
            {
               risultato = _repo.Delete(cli.ClienteId);
            }

            return risultato;
        }

    }
}
