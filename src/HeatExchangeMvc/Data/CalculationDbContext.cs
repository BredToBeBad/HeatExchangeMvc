using HeatExchangeMvc.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace HeatExchangeMvc.Data;

public class CalculationDbContext(DbContextOptions<CalculationDbContext> options)
    : IdentityDbContext<IdentityUser>(options)
{
    public DbSet<SavedCalculation> SavedCalculations => Set<SavedCalculation>();
}
