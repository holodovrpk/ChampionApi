using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChampionApi.Models
{
    [Index(nameof(Code), IsUnique = true)]
    public class Product
    {
        // Первичный ключ продукта.
        public int Id { get; set; }

        // Уникальный код продукта.
        [MaxLength(50)]
        public string Code { get; set; }
        // Наименование продукта.
        [MaxLength(200)]
        public string Name { get; set; } 
        // Тип продукта.
        // Примеры: гербицид, фунгицид, инсектицид.
        [MaxLength(100)]
        public string ProductType { get; set; }
        // Форма выпуска продукта.
        // Примеры: гранулы, порошок, суспензия.
        [MaxLength(100)]
        public string ReleaseForm { get; set; }
        // Текущий статус продукта.
        // Примеры: Активный, Архивный.
        [MaxLength(50)]
        public string Status { get; set; } = "Активный";


        // Навигация к рецептурам продукта.
        public ICollection<Recipe>? Recipes { get; set; }

        // Навигация к технологическим картам продукта.
        public ICollection<TechnologyCard>? TechnologyCards { get; set; }
        // Навигация к производственным заказам продукта.
        public ICollection<Order>? Orders { get; set; }

        // Навигация к производственным партиям продукта.
        //public ICollection<ProductionBatch> ProductionBatches { get; set; } = new List<ProductionBatch>();
    }

}
