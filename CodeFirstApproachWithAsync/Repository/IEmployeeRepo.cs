using CodeFirstApproachWithAsync.Models;

namespace CodeFirstApproachWithAsync.Repository
{
    public interface IEmployeeRepo
    {
        Task AddEmployee(Employee employee);

        Task<List<EmpSkills>> GetSkills(int id);
        Task DeleteEmployee(int id);
        Task UpdateEmployee(int id, Employee employee);

    }
    public class EmpRepo : IEmployeeRepo
    {
        private readonly HRSecondContext _context;
        public EmpRepo(HRSecondContext context)
        {
            _context = context;
        }
        public async Task AddEmployee(Employee employee)
        {
            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();
        }
        public async Task<List<EmpSkills>> GetSkills(int id)
        {
            List<EmpSkills> skill_list = new List<EmpSkills>();
            var skills = from e in _context.Employees
                         join es1 in _context.EmpSkills
                         on e.EmpId equals es1.EmpId
                         join s in _context.Skills
                         on es1.SkillId equals s.SkillId
                         where e.EmpId == id
                         select new { s.SkillId, e.EmpId, e.EmpName, s.SkillName, es1.ExperienceInYears, es1.SkillLevel };


            foreach (var item in skills)
            {
                skill_list.Add(new EmpSkills
                {
                    SkillId = item.SkillId,
                    EmpId = item.EmpId,
                    SkillLevel = item.SkillLevel,
                    ExperienceInYears = item.ExperienceInYears,


                });
            }            return skill_list;
        }

        

        public async Task DeleteEmployee(int id)
        {
            var emp = await _context.Employees.FindAsync(id);
            if (emp != null)
            {
                _context.Employees.Remove(emp);
                await _context.SaveChangesAsync();
            }
        }
        public async Task UpdateEmployee(int id, Employee employee)
        {
            _context.Employees.Update(employee);
            await _context.SaveChangesAsync();
        }
    }
}
