using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace CollectionApp.Models
{
    // Базовый класс с дискриминатором
    public abstract class CollectionItem
    {
        [Browsable(false)]
        public int Id { get; set; }

        [DisplayName("Название")]
        [Required]
        public string Name { get; set; } = null!;

        [DisplayName("Категория")]
        public string? Category { get; set; }

        [DisplayName("Год")]
        public int? Year { get; set; }

        [DisplayName("Состояние")]
        public string? Condition { get; set; }

        [DisplayName("Редкость")]
        public string? Rarity { get; set; }

        [DisplayName("Оценочная стоимость")]
        public decimal EstimatedValue { get; set; }

        // Навигационные свойства
        [Browsable(false)]
        public int? StatusId { get; set; }
        [DisplayName("Статус")]
        public ItemStatus? Status { get; set; }

        [Browsable(false)]
        public int? StorageLocationId { get; set; }
        [DisplayName("Место хранения")]
        public StorageLocation? StorageLocation { get; set; }

        [Browsable(false)]
        public string ItemType { get; set; } = null!; // дискриминатор
    }

    // Монеты
    public class Coin : CollectionItem
    {
        [DisplayName("Металл")]
        public string? Metal { get; set; }

        [DisplayName("Номинал")]
        public string? Denomination { get; set; }

        [DisplayName("Страна")]
        public string? Country { get; set; }
    }

    // Марки
    public class Stamp : CollectionItem
    {
        [DisplayName("Серия")]
        public string? Series { get; set; }

        [DisplayName("Перфорация")]
        public string? Perforation { get; set; }

        [DisplayName("Страна выпуска")]
        public string? IssuingCountry { get; set; }
    }

    // Книги/Антиквариат
    public class Antique : CollectionItem
    {
        [DisplayName("Автор/Мастер")]
        public string? Author { get; set; }

        [DisplayName("Материал")]
        public string? Material { get; set; }

        [DisplayName("Период")]
        public string? Period { get; set; }
    }

    // Статус предмета
    public class ItemStatus
    {
        [Browsable(false)]
        public int Id { get; set; }

        [DisplayName("Статус")]
        [Required]
        public string StatusName { get; set; } = null!;

        public override string ToString() => StatusName;
    }

    // Место хранения
    public class StorageLocation
    {
        [Browsable(false)]
        public int Id { get; set; }

        [DisplayName("Место")]
        [Required]
        public string LocationName { get; set; } = null!;

        [DisplayName("Детали")]
        public string? Details { get; set; }

        public override string ToString() => $"{LocationName}" + (Details != null ? $" ({Details})" : "");
    }
}
