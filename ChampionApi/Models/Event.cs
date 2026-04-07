using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChampionApi.Models
{
    public class Event
    {
        // Первичный ключ события.
        public int Id { get; set; }

        // Внешний ключ на партию  производства где возникло
        public int? WorkPartId { get; set; }

        // Навигация к партии производства.
        public WorkPart? WorkPart { get; set; }

        // Тип события
        [MaxLength(50)]
        public string EventType { get; set; }

        // Дата и время возникновения.
        public DateTime DateEvent { get; set; } = DateTime.UtcNow;

        // Комментарии
        [MaxLength(500)]
        public string Comment { get; set; }

    }
}
