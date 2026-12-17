using Microsoft.EntityFrameworkCore;
using AtendaFood.Models;

namespace AtendaFood.Data
{
    public class AtendaFoodContext(DbContextOptions<AtendaFoodContext> options) : DbContext(options)
    {
    }
}
