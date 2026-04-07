using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChampionApi.Models
{
    [Index(nameof(ProductId), nameof(Version), IsUnique = true)]
    public class Recipe
    {
        // Первичный ключ рецептуры.
        public int Id { get; set; }

        // Внешний ключ на продукт.
        public int ProductId { get; set; }

        // Навигация к продукту.
        public Product Product { get; set; } = null!;

        // Номер версии рецептуры для продукта.
        public int Version { get; set; }

        // Статус версии рецептуры.
        // Примеры: Draft, OnReview, Approved, Archived.
        [MaxLength(50)]
        public string Status { get; set; } = "Утверждена";

        // Дата создания рецептуры.
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Идентификатор пользователя, создавшего рецептуру.
        public int CreatedByUserId { get; set; }

        // Навигация к автору рецептуры.
        public User? CreatedByUser { get; set; }

        // Дата утверждения рецептуры.
        public DateTime? ApprovedAt { get; set; }

        // Идентификатор пользователя, утвердившего рецептуру.
        public int ApprovedByUserId { get; set; }

        // Комментарий к версии рецептуры.
        [MaxLength(500)]
        public string? Comment { get; set; }

        // Навигация к составу рецептуры.
        public ICollection<RecipeItem>? RecipeItems { get; set; } 
 
    }

}
