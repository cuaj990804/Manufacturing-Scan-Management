using CRUD_QRVALIDATE.Data;
using CRUD_QRVALIDATE.Models;
using Microsoft.EntityFrameworkCore;

namespace CRUD_QRVALIDATE.Repository
{
    public class PartNumbersRepository
    {
        private readonly ContextLabel _context;
        public PartNumbersRepository(ContextLabel contexto)
        {
            _context = contexto;
            if (_context.partnumbers == null)
            {
                throw new Exception("La entidad  no fue inicializada correctamente.");
            }
        }

        public List<PartNumbers> Getpartnumber()
        {
            return _context.partnumbers.Include(p => p.Customer).ToList();
        }
        public List<PartNumbers> GetListPN()
        {
            return _context.partnumbers.Include(p => p.Customer).ToList();
        }

        public List<PartNumbers> GetUOM()
        {
            return _context.partnumbers.ToList();
        }
        public List<PartNumbers> GetTest()
        {
            return _context.partnumbers.Include(p => p.partnumber_test).ToList();
        }
        public List<PartNumbers> GetType()
        {
            return _context.partnumbers.ToList();
        }
        public List<PartNumbers> GetColor()
        {
            return _context.partnumbers.Include(p => p.partnumber_color).ToList();
        }
        public void Addpartnumber(PartNumbers partnumber)
        {
            _context.partnumbers.Add(partnumber);
            _context.SaveChanges();
        }


        public void Deletepartnumber(int id)
        {
            var partnumber = _context.partnumbers.Find(id);

            if (partnumber != null)
            {

                _context.partnumbers.Remove(partnumber);
                _context.SaveChanges();
            }
        }

        public void UpdatePartNumber(PartNumbers partnumber)
        {

            _context.partnumbers.Update(partnumber);
            _context.SaveChanges();
        }


    }
}
