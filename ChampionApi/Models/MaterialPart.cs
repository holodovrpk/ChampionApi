using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChampionApi.Models
{
    public class MaterialPart
    {
        // Первичный ключ партии сырья.
        public int Id { get; set; }

        // Внешний ключ на сырье.
        public int MaterialId { get; set; }

        // Навигация к сырью.
        public Material? Material { get; set; }

        // Внутренний номер партии сырья.
        [MaxLength(100)]
        public string? InternalNumber { get; set; }

        // Номер партии поставщика.
        [MaxLength(100)]
        public string? SupplierNumberPart { get; set; }

        // Наименование поставщика.
        [MaxLength(200)]
        public string? SupplierName { get; set; }

        // Дата поступления партии сырья.
        public DateTime ReceiptDate { get; set; }

        // Количество сырья в партии.
        [Precision(12, 3)]
        public decimal Quantity { get; set; }

        // Единица измерения партии сырья.
        [MaxLength(20)]
        public string Unit { get; set; } = "кг";

        // Лабораторный статус партии сырья.
        // Примеры: Pending, InTesting, Approved, Blocked, Used.
        [MaxLength(50)]
        public string LabStatus { get; set; } = "Не проводились";

            

        // Навигация к лабораторным испытаниям партии сырья.
        public ICollection<LabTest> LabTests { get; set; }
    }

}
