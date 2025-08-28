using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
namespace FrameWork01.Context;
using FrameWork01.Models;

internal class CampanyDbContext :DbContext
{  
    public DbSet<Course> courses { get; set; }
    public DbSet<Instructor> instructors { get; set; }
    public DbSet<Department> Departments { get; set; }
    public DbSet<Student> students { get; set; }
    public DbSet<Topic> Topics { get; set; }
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer("server=.;database=ITIDb;Trusted_Connection=true;TrustServerCertificate=true");
    }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Course_Inst>(builder =>
        {
            builder.ToTable("Course_Inst").HasKey(p => new {p.inst_ID,p.Course_ID});
            builder.Property(x=>x.evaluate).HasColumnType("varchar").IsRequired(true);
        });
        modelBuilder.Entity<Stud_Course>(builder =>
        {
            builder.ToTable("Stud_Course").HasKey(x => new { x.Course_ID, x.stud_ID });
            builder.Property(x => x.Grade).HasColumnName("grade_student").HasColumnType("int").IsRequired(true);
        });
    }
}
