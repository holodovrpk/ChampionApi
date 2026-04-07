using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChampionApi.Models
{
    public class LabTest
    {
        // Первичный ключ лабораторного испытания.
        public int Id { get; set; }

     

        // Внешний ключ на партию сырья, если испытывается сырье.
        public int? MaterialPartId { get; set; }

        // Навигация к партии сырья.
        public MaterialPart? MaterialPart { get; set; }

        // Тип испытания.
        // Примеры: Incoming, Repeat, Final, Control.
        [Required, MaxLength(50)]
        public string TestType { get; set; } = null!;

        // Приоритет испытания.
        // Примеры: Normal, High, Urgent.
        [Required, MaxLength(30)]
        public string Priority { get; set; } = "Normal";

        // Статус испытания.
        // Примеры: Created, InProgress, Completed, Approved, Blocked.
        [Required, MaxLength(50)]
        public string Status { get; set; } = "Создан";

        // Дата и время назначения испытания.
        public DateTime DateStart { get; set; } = DateTime.UtcNow;

        // Дата и время завершения испытания.
        public DateTime? DateStop { get; set; }

        // Идентификатор лаборанта или ответственного исполнителя.
        public int? UserId { get; set; }

        // Навигация к исполнителю испытания.
        public User? User { get; set; }

        // Итоговое решение по испытанию.
        // Примеры: Approved, Blocked, Rejected.
        [MaxLength(50)]
        public string? Result { get; set; }

        // Комментарий к испытанию.
        [MaxLength(500)]
        public string? Comment { get; set; }

    }
}
