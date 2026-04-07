using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChampionApi.Models
{
    public class PartStep
    {
        // Первичный ключ выполнения шага.
        public int Id { get; set; }

        // Внешний ключ на производственную партию.
        public int WorkPArtId { get; set; }

        // Навигация к производственной партии.
        public WorkPart WorkPart { get; set; }

        // Номер шага.
        public int NubmerStep { get; set; }

        // Тип шага.
        [MaxLength(100)]
        public string TypeStep { get; set; }

        // Название шага.
        [MaxLength(100)]
        public string NameStep { get; set; }

        // Статус выполнения шага.
        // Примеры: Pending, InProgress, Completed, Skipped, Failed.
        [Required, MaxLength(50)]
        public string Status { get; set; }

        // Время начала шага.
        public DateTime? StartedAt { get; set; }

        // Время завершения шага.
        public DateTime? CompletedAt { get; set; }

        // Идентификатор пользователя, начавшего шаг.
        public int? UserId { get; set; }

        // Навигация к пользователю, начавшему шаг.
        public User? User { get; set; }

       
        // Параметры шага
        [MaxLength(1000)]
        public string? Parameters { get; set; }

    }
}
