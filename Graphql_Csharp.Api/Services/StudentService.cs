using Graphql_Csharp.Api.AppDbContextModels;
using Microsoft.EntityFrameworkCore;

namespace Graphql_Csharp.Api.Services
{
    public class StudentService
    {
        private readonly AppDbContext _context;

        public StudentService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Student>> GetStudentsAsync()
        {
            return await _context.Students.ToListAsync();
        }

        public async Task<Student?> GetStudentByIdAsync(int id)
        {
            return await _context.Students.FindAsync(id);
        }

        public async Task<Student> AddAsync(int id, string name, int age, string address)
        {
            var student = new Student
            {
                Id = id,
                Name = name,
                Age = age,
                Address = address
            };
            _context.Students.Add(student);
            await _context.SaveChangesAsync();
            return student;
        }

        public async Task<Student> AddStudentAsync(string name, int age, string address)
        {
            var student = new Student
            {
                Name = name,
                Age = age,
                Address = address
            };
            _context.Students.Add(student);
            await _context.SaveChangesAsync();
            return student;
        }

        public async Task<Student?> UpdateStudentAsync(int id, string name, int age, string address)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null) return null;

            student.Name = name;
            student.Age = age;
            student.Address = address;

            await _context.SaveChangesAsync();
            return student;
        }

        public async Task<bool> DeleteStudentAsync(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null) return false;

            _context.Students.Remove(student);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
