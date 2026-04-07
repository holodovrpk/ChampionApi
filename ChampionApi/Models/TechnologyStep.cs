using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChampionApi.Models
{
    public class TechnologyStep
    {
        // Первичный ключ шага.
        public int Id { get; set; }

        // Внешний ключ на технологическую карту.
        public int TechnologyCardId { get; set; }

        // Навигация к технологической карте.
        public TechnologyCard TechnologyCard { get; set; }

        // Порядок шага в технологическом маршруте.
        public int StepOrder { get; set; }

       

        // Название шага.
        [Required, MaxLength(150)]
        public string NameStep { get; set; }

        // Признак обязательности выполнения шага.
        public bool IsRequired { get; set; }  // 

        // Инструкция для аппаратчика.
        [MaxLength(1000)]
        public string? Instruction { get; set; }

        // Описание необходимых параметров.
        [MaxLength(1000)]
        public string? Parameters { get; set; }


        // Минимальная длительность шага в минутах.
        public int? DurationMinMinutes { get; set; }

        // Максимальная длительность шага в минутах.
        public int? DurationMaxMinutes { get; set; }

        // Обозначение линии, зоны или узла оборудования.
        [MaxLength(50)]
        public string? EquipmentZone { get; set; }

        // Комментарий к шагу.
        [MaxLength(300)]
        public string? Comment { get; set; }

    }
}
