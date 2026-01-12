using CodeFirstApproachWithAsnyc.Repository;
using CodeFirstApproachWithAsync.Models;
using Microsoft.EntityFrameworkCore;

namespace CodeFirstApproachWithAsync.Repository
{
    public interface IEmpRepository
    {
        Task<IEnumerable<Employee>> GetAllEmployee();
        Task<Employee> FindByEmpId(int id);
        Task AddEmp(Employee employee);

        Task UpdateEmp(int id,Employee employee);
        Task DeleteEmp(int id);
    }


    public class EmpRepository : IEmpRepository
    {
        private readonly HRSecondContext _context;
        public EmpRepository(HRSecondContext context)
        {
            _context = context;
        }
        public async Task AddEmp(Employee employee)
        {
            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteEmp(int id)
        {
            var d = await _context.Employees.FindAsync(id);
            if (d != null)
            {
                _context.Employees.Remove(d);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<Employee?> FindByEmpId(int id)
        {
            return await _context.Employees.FindAsync(id);


        }

        public async Task<IEnumerable<Employee>> GetAllEmployee()
        {
            return await _context.Employees.ToListAsync();
        }

        public async Task UpdateEmp(int id, Employee employee)
        {
            _context.Employees.Update(employee);


            await _context.SaveChangesAsync();
        }
    }


}
