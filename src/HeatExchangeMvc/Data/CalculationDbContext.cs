using HeatExchangeMvc.Models;
using Microsoft.EntityFrameworkCore;
namespace HeatExchangeMvc.Data;
public class CalculationDbContext(DbContextOptions<CalculationDbContext> options):DbContext(options) {
 public DbSet<SavedCalculation> SavedCalculations=>Set<SavedCalculation>();
}
