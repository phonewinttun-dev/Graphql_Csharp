using Graphql_Csharp.Api.Services;

namespace Graphql_Csharp.Api.AppDbContextModels
{
    public static class DbInitializer
    {
        public static async Task Initialize(StudentService studentService)
        {
            var students = new List<(int Id, string Name, int Age, string Address)>
        {
            (1, "Alice Smith", 20, "123 Maple St"),
            (2, "Bob Johnson", 22, "456 Oak Ave"),
            (3, "Charlie Brown", 19, "789 Pine Rd"),
            (4, "Diana Prince", 21, "101 Elm St"),
            (5, "Evan Wright", 23, "202 Birch Ln"),
            (6, "Fiona Gallagher", 20, "303 Cedar Ct"),
            (7, "George Miller", 22, "404 Spruce Dr"),
            (8, "Hannah Abbott", 19, "505 Walnut Way"),
            (9, "Ian Malcolm", 24, "606 Cherry Blvd"),
            (10, "Julia Chang", 21, "707 Ash Pl")
        };

            foreach (var student in students)
            {
                await studentService.AddAsync(student.Id, student.Name, student.Age, student.Address);
            }
        }
    }
}
