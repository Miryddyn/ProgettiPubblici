using ProgettoOfficina.Models;
using ProgettoOfficina.Context;

namespace ProgettoOfficina.Repositories
{
    public class InterventoRepo : IRepoLettura<Intervento>, IRepoScrittura<Intervento>
    {
        private readonly OfficinaContext _context;
        //singletonizzazione della classe, se voglio avere una sola istanza di questa classe in tutto il progetto, per evitare di creare più connessioni al database
        //private static InterventoRepo _instance;

        //public static InterventoRepo GetInstance(OfficinaContext context)
        //{
        //    if (_instance == null)
        //    {
        //        _instance = new InterventoRepo(context);
        //    }
        //    return _instance;
        //}

        public InterventoRepo(OfficinaContext context)
        {
            _context = context;
        }

        public bool Create(Intervento entity)
        {
            bool risultato = false;
            try
            {
                _context.Interventi.Add(entity);
                _context.SaveChanges();

                risultato = true;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return risultato;
        }//Create

        public IEnumerable<Intervento> GetAll()
        {
            return _context.Interventi.ToList();
        }//lista

        public Intervento? GetById(int id)
        {
            return _context.Interventi.Find(id);
        }//cerca per id

        public Intervento? GetByCode(string cod)
        {
            return _context.Interventi.FirstOrDefault(i => i.Codice == cod);
        }//cerca per codice

        public IEnumerable<Intervento> GetByTarga(string targa)
        {
            return _context.Interventi.Where(i => i.Targa == targa);
        }//cerca per codice

        public bool Update(Intervento entity)
        {
            bool risultato = false;

            try
            {
                _context.Interventi.Update(entity);
                _context.SaveChanges();
                risultato = true;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            return risultato;
        }
        public bool Delete(int id)
        {
            bool risultato = false;
            try
            {
                Intervento? interv = _context.Interventi.Find(id);
                if (interv != null) // Controllo di sicurezza aggiunto
                {
                    _context.Interventi.Remove(interv);
                    _context.SaveChanges();
                    risultato = true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return risultato;
        }
    }
}
