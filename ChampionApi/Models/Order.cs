using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace ChampionApi.Models
{
    public class Order
    {
        // Первичный ключ производственного заказа.
        public int Id { get; set; }
        // Внешний ключ на продукт.
        public int ProductId { get; set; }
        // Навигация к продукту.
        public Product Product { get; set; }
        // Количество необходимого продукта.
        public int CountProduct { get; set; }
        // Статус заказа.
        // Примеры: Draft, Approved, InProgress, Completed, Cancelled.
        [Required, MaxLength(50)]
        public string Status { get; set; } = "Новый";
        //Дата заказа
        public DateTime? DateOrder { get; set; }
        // Комментарий к заказу.
        [MaxLength(300)]
        public string? Comment { get; set; }
        // Навигация к производственным партиям заказа.
        [JsonIgnore]
        public ICollection<WorkPart> WorkParts { get; set; }

    }
}
