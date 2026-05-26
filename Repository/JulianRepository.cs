using CRUD_QRVALIDATE.Data;
using CRUD_QRVALIDATE.Models;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace CRUD_QRVALIDATE.Repository
{
    public class JulianRepository
    {
        private readonly ContextDB _context;

        public JulianRepository(ContextDB contexto)
        {
            _context = contexto;
        }

        public IEnumerable<Julian> GetJulians()
        {
            return _context.Julian.ToList();
        }
        public List<Julian> GetRecords(
            DateTime? startDate,
            DateTime? endDate,
            string customer,
            string partNumber,
            string julianLabel,
            string containerLabel,
            string employeeNumber)
        {
            // Inicia la consulta base
            IQueryable<Julian> query = _context.Julian;

            // Agregar condiciones dinámicas según los valores de los parámetros
            if (startDate.HasValue)
            {
                query = query.Where(e => e.julian_date >= startDate.Value);
            }

            if (endDate.HasValue)
            {
                query = query.Where(e => e.julian_date <= endDate.Value);
            }

            if (!string.IsNullOrWhiteSpace(customer))
            {
                query = query.Where(e => e.julian_Customer == customer);
            }

            if (!string.IsNullOrWhiteSpace(partNumber))
            {
                query = query.Where(e => e.julian_PartNumber == partNumber);
            }

            if (!string.IsNullOrWhiteSpace(julianLabel))
            {
                query = query.Where(e => e.julian_QRCode == julianLabel);
            }

            if (!string.IsNullOrWhiteSpace(containerLabel))
            {
                query = query.Where(e => e.julian_MasterCode == containerLabel);
            }

            if (!string.IsNullOrWhiteSpace(employeeNumber))
            {
                query = query.Where(e => e.julian_EmployeeNumber == employeeNumber);
            }

            // Ejecuta la consulta y retorna los resultados
            return query.ToList();
        }


        public Julian GetQr(string value)
        {
            return _context.Julian
            .Where(e => e.julian_QRCode.Contains(value) ||
                       e.julian_MasterCode.Contains(value) ||
                       e.julian_Base.Contains(value))
            .FirstOrDefault();
        }

        public List<Julian> GetContainer(string masterCode)
        {
            return _context.Julian.Where(e => e.julian_MasterCode == masterCode).ToList();
        }




        public async Task<List<Julian>> GetPaginatedJuliansAsync(int skip, int take, string filter)
        {
            var parameters = new[]
            {
        new SqlParameter("@skip", skip),
        new SqlParameter("@take", take),
        new SqlParameter("@filtrer", filter ?? string.Empty)
    };

            var result = await _context.Julian
                .FromSqlInterpolated($"EXEC GetJulians @skip = {parameters[0]}, @take = {parameters[1]}, @filtrer = {parameters[2]}")
                .ToListAsync();

            return result;
        }

        public async Task<int> GetTotalJuliansAsync(string filter)
        {
            var parameter = new SqlParameter("@filtrer", filter ?? string.Empty);

            var result = await _context.Julian
                .FromSqlInterpolated($"SELECT dbo.GetTotalJulians({parameter})")
                .Select(j => (int)j.ID) // Adaptar al tipo de dato que retorna la función
                .FirstOrDefaultAsync();

            return result;
        }

        public int countjulian()
        {
            return _context.Julian.Count();
        }
        public void DeleteJulians(string code)
        {
            var julians = _context.Julian.Where(j => j.julian_QRCode == code || j.julian_MasterCode == code).ToList();

            if (julians.Any())
            {
                _context.Julian.RemoveRange(julians);
                _context.SaveChanges();
            }
        }




    }
}
