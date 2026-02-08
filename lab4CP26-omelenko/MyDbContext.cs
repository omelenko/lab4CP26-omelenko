using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace lab4CP26_omelenko;

public class MyDbContext : DbContext
{
    public DbSet<Car> Cars { get; set; }
    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        string connectionString = "server=localhost;port=3306;user=root;password=root;database=my_lab_db";

        options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));
    }
}
