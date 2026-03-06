using Microsoft.EntityFrameworkCore;
using ElektrikHouse.DataContext.Entities.Models;

namespace ElektrikHouse.Models
{
    public class HomeViewModel
    {
        public List <Product> Products { get; set; } = [];
        public List<Category> Categories { get; set; } = [];
    }
}