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
    public class TechnologyCard
    {
        // Первичный ключ технологической карты.
        public int Id { get; set; }
        // Внешний ключ на продукт.
        public int ProductId { get; set; }
        // Навигация к продукту.
        public Product Product { get; set; } = null!;
        // Номер версии технологической карты.
        public int Version { get; set; }
        // Статус версии технологической карты.
        // Примеры: Draft, Approved, Archived.
        [Required, MaxLength(50)]
        public string Status { get; set; } = "Активная";
        // Дата создания карты.
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        // Идентификатор пользователя, создавшего карту.
        public int? CreatedByUserId { get; set; }
        // Навигация к автору карты.
        [InverseProperty(nameof(User.TechnologyCardsCreated))]        public User? CreatedByUser { get; set; }
        // Дата утверждения карты.
        public DateTime? ApprovedAt { get; set; }
        // Идентификатор пользователя, утвердившего карту.
        public int? ApprovedByUserId { get; set; }

        // Комментарий к версии карты.
        [MaxLength(500)]
        public string? Comment { get; set; }

        // Навигация к шагам технологической карты.
        public ICollection<TechnologyStep>? Steps { get; set; } 
      
    }

}
