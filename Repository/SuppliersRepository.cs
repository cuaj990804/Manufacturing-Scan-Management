using CRUD_QRVALIDATE.Data;
using CRUD_QRVALIDATE.Models;

namespace CRUD_QRVALIDATE.Repository
{
    public class SuppliersRepository
    {
        private readonly ContextLabel _context;
        public SuppliersRepository(ContextLabel contexto)
        {
            _context = contexto;
            if (_context.suppliers == null)
            {
                throw new Exception("La entidad JulianLabel no fue inicializada correctamente.");
            }
        }

        public List<Suppliers> GetSupplier()
        {
            return _context.suppliers.ToList();
        }
        public void AddSupplier(Suppliers customer)
        {
            _context.suppliers.Add(customer);
            _context.SaveChanges();
        }


        public void DeleteSuppliers(int id)
        {
            var master = _context.suppliers.Find(id);

            if (master != null)
            {

                _context.suppliers.Remove(master);
                _context.SaveChanges();
            }
        }

        public void UpdateSupplier(Suppliers customer)
        {

            _context.suppliers.Update(customer);
            _context.SaveChanges();
        }
    }
}
