using Microsoft.EntityFrameworkCore;
using StudentModelViewController.Models;

namespace StudentModelViewController.Data
{
    public class ApplicationDBContext:DbContext

    {
        public ApplicationDBContext(DbContextOptions<ApplicationDBContext>options):base(options)
        {
            
        }
        public DbSet<Student>Students { get; set; }
    }
}
