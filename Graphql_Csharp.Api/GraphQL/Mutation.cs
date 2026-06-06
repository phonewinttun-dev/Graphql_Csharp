using Graphql_Csharp.Api.AppDbContextModels;
using Graphql_Csharp.Api.Services;

namespace Graphql_Csharp.Api.GraphQL
{
    public class Mutation
    {
        public Task<Student> AddStudent(
            string name,
            int age,
            string address,
            [Service] StudentService studentService) =>
            studentService.AddStudentAsync(name, age, address);

        public Task<Student?> UpdateStudent(
            int id,
            string name,
            int age,
            string address,
            [Service] StudentService studentService) =>
            studentService.UpdateStudentAsync(id, name, age, address);

        public Task<bool> DeleteStudent(
            int id,
            [Service] StudentService studentService) =>
            studentService.DeleteStudentAsync(id);
    }
}
