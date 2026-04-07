using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChampionApi.Models
{
    public class Logger
    {
        // Первичный ключ лога.
        public int Id { get; set; }

        // Внешний ключ на пользователя который сделал событие
        public int? UserId { get; set; }

        // Навигация к пользователю
        public User? User { get; set; }

        // Тип записи
        [MaxLength(100)]
        public string RecordType { get; set; }

        // id записи из соответствующей таблицы
        public int IdRecord { get; set; }

        // Дата и время изменения.
        public DateTime DateChange { get; set; } = DateTime.UtcNow;

        // Комментарии
        [MaxLength(500)]
        public string Comment { get; set; }
    }
}
