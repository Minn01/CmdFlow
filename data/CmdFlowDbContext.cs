using Microsoft.EntityFrameworkCore;
using CmdFlow.Models;

namespace CmdFlow.Data;

public class CmdFlowDbContext : DbContext
{
    public CmdFlowDbContext(DbContextOptions<CmdFlowDbContext> options)
        : base(options)
    {
        //  
    }

    public DbSet<Workflow> Workflows => Set<Workflow>();
    public DbSet<Step> Steps => Set<Step>();
    public DbSet<Variable> Variables => Set<Variable>();
    public DbSet<Requirement> Requirements => Set<Requirement>();
    public DbSet<Condition> Conditions => Set<Condition>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Fluent API goes here later.
    }
}
