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
    public class Material
    {
        // Первичный ключ сырья.
        public int Id { get; set; }
        // Уникальный код сырья.
        [MaxLength(50)]
        public string Code { get; set; } 
        // Наименование сырья.
        [MaxLength(200)]
        public string Name { get; set; } 
        // Тип или категория сырья.
        // Примеры: действующее вещество, наполнитель, стабилизатор.
        [Required, MaxLength(100)]
        public string MaterialType { get; set; } 
        // Единица измерения сырья.
        [Required, MaxLength(20)]
        public string Unit { get; set; } = "кг";
        // Описание сырья.
        [MaxLength(500)]
        public string? Description { get; set; }

        // Навигация к партиям сырья.
        public ICollection<MaterialPart>? Parts { get; set; } 

        // Навигация к строкам рецептур.
        public ICollection<RecipeItem>? RecipeItems { get; set; }
    }

}
