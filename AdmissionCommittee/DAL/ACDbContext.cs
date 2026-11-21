using DAL;
using Microsoft.EntityFrameworkCore;
using System.Configuration;   

public class ACDbContext : DbContext
{
    public ACDbContext() { }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
        if (!optionsBuilder.IsConfigured)
        {
            var cs = ConfigurationManager.ConnectionStrings["AСDb"]?.ConnectionString
                     ?? throw new InvalidOperationException("Строка подключения 'AСDb' не найдена");
            optionsBuilder.UseNpgsql(cs);
        }
    }

    public DbSet<user> users { get; set; }
    public DbSet<worktime> worktimes { get; set; }
    public DbSet<job_title> job_titles { get; set; }
    public DbSet<abiturient> abiturients { get; set; }
    public DbSet<speciality> specialities { get; set; }
    public DbSet<application> applications { get; set; }
    public DbSet<exam_score> exam_scores { get; set; }
    public DbSet<subject> subjects { get; set; }
    public DbSet<subject_speciality> subject_specialities { get; set; }

}