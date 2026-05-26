using CRUD_QRVALIDATE.Data;
using CRUD_QRVALIDATE.Models;

namespace CRUD_QRVALIDATE.Repository
{
    public class ContainersRepository
    {
        private readonly ContextDB _context;

        public ContainersRepository(ContextDB contexto)
        {
            _context = contexto;
        }
        public List<containers_released> GetContainers(string value)
        {
            // Inicia la consulta base
            IQueryable<containers_released> query = _context.containers_released;
            query = query.Where(e => e.container_master == value);
            
            // Ejecuta la consulta y retorna los resultados
            return query.ToList();
        }

        public List<containers_released> GetContainersID(int id )
        {
            // Inicia la consulta base
            IQueryable<containers_released> query = _context.containers_released;
            query = query.Where(e => e.ID == id);

            // Ejecuta la consulta y retorna los resultados
            return query.ToList();
        }
        public List<Julian> GetContainer(string value)
        {
            // Inicia la consulta base
            IQueryable<Julian> query = _context.Julian;
            if (value.Length > 80)
            {
                query = query.Where(e => e.julian_MasterCode == value);
            }
            else
            {
                query = query.Where(e => e.julian_QRCode.Contains(value));


            }


            // Ejecuta la consulta y retorna los resultados
            return query.ToList();
        }

        public containers_released GetQRorContainer(string value)
        {
            return _context.containers_released
            .FirstOrDefault(e => e.container_master == value);
        }


        public List<containers_released> GetRecords(
            DateTime? startDate,
            DateTime? endDate,
            string customer,
            string partNumber,
            int standarPack,
            string containerLabel,
            string employeeNumber,
            string status)
        {
            // Inicia la consulta base
            IQueryable<containers_released> query = _context.containers_released;

            // Agregar condiciones dinámicas según los valores de los parámetros
            if (startDate.HasValue)
            {
                query = query.Where(e => e.container_Date >= startDate.Value);
            }

            if (endDate.HasValue)
            {
                query = query.Where(e => e.container_Date <= endDate.Value);
            }

            if (!string.IsNullOrWhiteSpace(customer))
            {
                query = query.Where(e => e.containers_customer == customer);
            }

            if (!string.IsNullOrWhiteSpace(partNumber))
            {
                query = query.Where(e => e.container_PartNumber == partNumber);
            }

            if (standarPack != 0)
            {
                query = query.Where(e => e.container_StandardPack == standarPack);
            }

            if (!string.IsNullOrWhiteSpace(containerLabel))
            {
                query = query.Where(e => e.container_master == containerLabel);
            }

            if (!string.IsNullOrWhiteSpace(employeeNumber))
            {
                query = query.Where(e => e.container_EmployeeNumber == employeeNumber);
            }
            if (!string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(e => e.containers_Status == status);
            }

            // Ejecuta la consulta y retorna los resultados
            return query.ToList();
        }
        public void UpdateContainer(containers_released container)
        {


            _context.containers_released.Update(container);
            _context.SaveChanges();
        }
        public void UpdatejuliansByCode(string oldCode, string newCode)
        {
            var containers = _context.Julian.Where(c => c.julian_MasterCode == oldCode).ToList();

            if (containers.Any())
            {
                foreach (var container in containers)
                {
                    container.julian_MasterCode = newCode;
                }

                _context.Julian.UpdateRange(containers);
                _context.SaveChanges();
            }
        }

     

        public void DeleteContainer(string code)
        {
            var container = _context.containers_released.Where(j => j.container_master == code).ToList();

            if (container.Any())
            {
                _context.containers_released.RemoveRange(container);
                _context.SaveChanges();
            }
        }
        public void DeletejuliansByCode(string code)
        {
            // Buscar todos los registros que coincidan con el code
            var containers = _context.Julian.Where(c => c.julian_MasterCode == code).ToList();

            if (containers.Any())
            {
                // Eliminar todos los registros encontrados
                _context.Julian.RemoveRange(containers);
                _context.SaveChanges();
            }
        }
    }
}
