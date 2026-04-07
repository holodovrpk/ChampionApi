using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace ChampionApi.Models
{
    [Index(nameof(Login), IsUnique = true)]
    public class User
    {
        // Первичный ключ пользователя.
        public int Id { get; set; }
        // Логин для входа в систему.
        [Required, MaxLength(50)]
        public string Login { get; set; }
        // Хэш пароля пользователя.
        [Required, MaxLength(255)]
        public string PasswordHash { get; set; }
        // Фамилия пользователя.
        [Required, MaxLength(100)]
        public string Fam { get; set; }
        // Имя пользователя.
        [Required, MaxLength(100)]
        public string FirsName { get; set; }
        // Наименование роли пользователя.
        // Примеры: Технолог, Лаборант, Аппаратчик, Администратор.
        [MaxLength(50)]
        public string RoleName { get; set; }
        // Наименование подразделения пользователя.
        // Примеры: Технологический отдел, Лаборатория, Цех.
        [MaxLength(100)]
        public string Department { get; set; }

        // Навигация к созданным рецептура
        public ICollection<Recipe>? RecipesCreated { get; set; }


        // Навигация к созданным тех картам
        public ICollection<TechnologyCard>? TechnologyCardsCreated { get; set; }


        // Навигация к лаб тестам
        public ICollection<LabTest>? LabTests { get; set; }

        // Навигация к шагам процесса
        public ICollection<PartStep>? PartSteps { get; set; }

        // Навигация к логам
        public ICollection<Logger>? Loggerss { get; set; }
    }

}
