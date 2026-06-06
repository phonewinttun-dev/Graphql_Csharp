using Graphql_Csharp.Api.AppDbContextModels;
using Graphql_Csharp.Api.Services;

namespace Graphql_Csharp.Api.GraphQL
{
    public class Query
    {
        public Task<List<Student>> GetStudents([Service] StudentService studentService) =>
            studentService.GetStudentsAsync();

        public Task<Student?> GetStudent(int id, [Service] StudentService studentService) =>
            studentService.GetStudentByIdAsync(id);
    }
}
