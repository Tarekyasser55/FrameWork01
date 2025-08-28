using FrameWork01.Context;
using FrameWork01.Models;
using Microsoft.Data.SqlClient;
namespace FrameWork01;

internal class Program
{
    static void Main(string[] args)
    {
        using var context = new CampanyDbContext() ;
        var student = new Student
        {
            Id = 1,
            FName = "tarek",
            LName = "yasser",
            Address ="Giza",
            Age =21,
            D_id=2,

        };
        context.students.Add(student);
        context.SaveChanges(); 


    }
}
