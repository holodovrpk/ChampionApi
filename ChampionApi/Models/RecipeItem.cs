using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChampionApi.Models
{

    [Index(nameof(RecipeId), nameof(LoadOrder), IsUnique = true)]
    public class RecipeItem
    {
        // Первичный ключ строки состава рецептуры.
        public int Id { get; set; }

        // Внешний ключ на рецептуру.
        public int RecipeId { get; set; }

        // Навигация к рецептуре.
        public Recipe? Recipe { get; set; }

        // Внешний ключ на сырье.
        public int MaterialId { get; set; }

        // Навигация к сырью.
        public Material Material { get; set; }

        // Порядок загрузки компонента.
        public int LoadOrder { get; set; }

        // Процентная доля компонента в рецептуре.
        [Precision(8, 3)]
        public decimal Percentage { get; set; }

        // Допустимое отклонение по доле компонента.
        [Precision(8, 3)]
        public decimal? AllowedPercent { get; set; }


       
    }


}
