using CRUD_QRVALIDATE.Data;
using CRUD_QRVALIDATE.Models;
using Microsoft.EntityFrameworkCore;

namespace CRUD_QRVALIDATE.Repository
{
    public class CustomerRepository
    {
        private readonly ContextLabel _context;
        public CustomerRepository(ContextLabel contexto)
        {
            _context = contexto;
            if (_context.Customers == null)
            {
                throw new Exception("La entidad JulianLabel no fue inicializada correctamente.");
            }
        }

        public List<Customers> GetCustomer()
        {
            return _context.Customers.ToList();
        }
        public void AddCustomer(Customers customer)
        {
            _context.Customers.Add(customer);
            _context.SaveChanges();
        }


        public void DeleteCustomer(int id)
        {
            var master = _context.Customers.Find(id);

            if (master != null)
            {

                _context.Customers.Remove(master);
                _context.SaveChanges();
            }
        }

        public void UpdateCustomer(Customers customer)
        {

            _context.Customers.Update(customer);
            _context.SaveChanges();
        }

    }
}
