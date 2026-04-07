using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChampionApi.Models
{
    public class WorkPart
    {
        // Первичный ключ производственной партии.
        public int Id { get; set; }

        // Номер производственной партии.
        [Required, MaxLength(100)]
        public string PartNumber { get; set; }

        // Внешний ключ на производственный заказ.
        public int OrderId { get; set; }

        // Навигация к производственному заказу.
        public Order Order { get; set; }

        // Внешний ключ на продукт.
       // public int ProductId { get; set; }

        // Навигация к продукту.
//        public Product Product { get; set; } = null!;

        // Плановое количество партии.
        [Precision(12, 3)]
        public decimal PlannedQuantity { get; set; }


        // Производственная линия или участок.
        [MaxLength(100)]
        public string? Line { get; set; }

        // Статус партии.
        // Примеры: Planned, InProgress, OnHold, Completed, Blocked, Released, Rejected.
        [Required, MaxLength(50)]
        public string Status { get; set; } = "Запланирован";
     
        // Дата и время начала партии.
        public DateTime? StartedAt { get; set; }
              
        // Текущий шаг.
        [MaxLength(100)]
        public string? CurrentStep { get; set; }
        // наличие предупреждений
        public bool HasWarning { get; set; }
        // наличие критических ошибок
        public bool HasCritical {  get; set; }


        // Навигация к лабораторным испытаниям партии.
        //  public ICollection<LabTest> LabTests { get; set; } = new List<LabTest>();

        // Навигация к шагам партии.
        public ICollection<PartStep>? PartSteps { get; set; }
        // Навигация к событиям партии.
        public ICollection<Event>? Events { get; set; }

    }
}
