using CollectionApp.Models;
using Microsoft.EntityFrameworkCore;

namespace CollectionApp.Services
{
    // Сервис для работы с базой данных
    // Все методы статические - можно вызывать без создания объекта
    public static class DataService
    {
        // ============================================
        // МЕТОДЫ ДЛЯ РАБОТЫ СО СПРАВОЧНИКАМИ (Статусы и Места)
        // ============================================

        // Получить все статусы из базы
        public static List<ItemStatus> GetStatuses()
        {
            using var db = new AppDbContext();
            return db.Statuses.ToList();
        }

        // Добавить новый статус
        public static void AddStatus(string name)
        {
            using var db = new AppDbContext();
            db.Statuses.Add(new ItemStatus { StatusName = name });
            db.SaveChanges();
        }

        // Получить все места хранения
        public static List<StorageLocation> GetLocations()
        {
            using var db = new AppDbContext();
            return db.StorageLocations.ToList();
        }

        // Добавить новое место хранения
        public static void AddLocation(string name, string details)
        {
            using var db = new AppDbContext();
            db.StorageLocations.Add(new StorageLocation
            {
                LocationName = name,
                Details = details
            });
            db.SaveChanges();
        }

        // ============================================
        // МЕТОДЫ ДЛЯ РАБОТЫ С ПРЕДМЕТАМИ КОЛЛЕКЦИИ
        // ============================================

        // Получить все предметы (с подгрузкой связанных данных)
        public static List<CollectionItem> GetAllItems()
        {
            using var db = new AppDbContext();
            return db.Items
                .Include(i => i.Status)           // Подгружаем статус
                .Include(i => i.StorageLocation)  // Подгружаем место
                .ToList();
        }

        // Добавить новый предмет
        public static void AddItem(CollectionItem item)
        {
            using var db = new AppDbContext();
            db.Items.Add(item);
            db.SaveChanges();
        }

        // Обновить существующий предмет
        public static void UpdateItem(CollectionItem item)
        {
            using var db = new AppDbContext();
            db.Items.Update(item);
            db.SaveChanges();
        }

        // Удалить предмет по ID
        public static void DeleteItem(int id)
        {
            using var db = new AppDbContext();
            var item = db.Items.Find(id);
            if (item != null)
            {
                db.Items.Remove(item);
                db.SaveChanges();
            }
        }

        // Обновить только место и статус (быстрое изменение)
        public static void UpdateLocationAndStatus(int itemId, int? locationId, int? statusId)
        {
            using var db = new AppDbContext();
            var item = db.Items.Find(itemId);
            if (item == null) return;

            item.StorageLocationId = locationId;
            item.StatusId = statusId;
            db.SaveChanges();
        }

        // ============================================
        // МЕТОДЫ ФИЛЬТРАЦИИ (простые фильтры по одному полю)
        // ============================================

        // Фильтр по статусу
        public static List<CollectionItem> FilterByStatus(int statusId)
        {
            using var db = new AppDbContext();
            return db.Items
                .Include(i => i.Status)
                .Include(i => i.StorageLocation)
                .Where(i => i.StatusId == statusId)
                .ToList();
        }

        // Фильтр по типу предмета
        public static List<CollectionItem> FilterByType(string itemType)
        {
            using var db = new AppDbContext();
            return db.Items
                .Include(i => i.Status)
                .Include(i => i.StorageLocation)
                .Where(i => i.ItemType == itemType)
                .ToList();
        }

        // Фильтр по диапазону цен
        public static List<CollectionItem> FilterByValue(decimal minValue, decimal maxValue)
        {
            using var db = new AppDbContext();
            return db.Items
                .Include(i => i.Status)
                .Include(i => i.StorageLocation)
                .Where(i => i.EstimatedValue >= minValue && i.EstimatedValue <= maxValue)
                .ToList();
        }

        // ============================================
        // ПОИСК 
        // ============================================

        public static List<CollectionItem> Search(
    string itemType,
    string category,
    string nameQuery,
    decimal? minValue,
    decimal? maxValue)
        {
            using var db = new AppDbContext();

            var query = db.Items
                .Include(i => i.Status)
                .Include(i => i.StorageLocation)
                .AsQueryable();

            // Фильтр по типу
            if (!string.IsNullOrWhiteSpace(itemType))
            {
                query = query.Where(i => i.ItemType == itemType);
            }

            // Фильтр по категории - через Like (работает в SQL)
            if (!string.IsNullOrWhiteSpace(category))
            {
                query = query.Where(i => i.Category != null &&
                                         EF.Functions.Like(i.Category, $"%{category}%"));
            }

            // Фильтр по названию - через Like (работает в SQL)
            if (!string.IsNullOrWhiteSpace(nameQuery))
            {
                query = query.Where(i => i.Name != null &&
                                         EF.Functions.Like(i.Name, $"%{nameQuery}%"));
            }

            // Фильтр по цене
            if (minValue.HasValue && minValue.Value > 0)
            {
                query = query.Where(i => i.EstimatedValue >= minValue.Value);
            }
            if (maxValue.HasValue && maxValue.Value < 10000000)
            {
                query = query.Where(i => i.EstimatedValue <= maxValue.Value);
            }

            return query.ToList();
        }

        // ============================================
        // ГЕНЕРАЦИЯ ТЕСТОВЫХ ДАННЫХ
        // ============================================

        // Заполнить базу тестовыми данными (только если база пустая)
        public static void SeedFakeData()
        {
            using var db = new AppDbContext();

            // Если уже есть данные - не добавляем
            if (db.Items.Any()) return;

            // 1. Создаем справочники (статусы)
            var statuses = new List<ItemStatus>
            {
                new ItemStatus { StatusName = "На продажу" },
                new ItemStatus { StatusName = "В коллекции" },
                new ItemStatus { StatusName = "На реставрации" },
                new ItemStatus { StatusName = "Куплено" }
            };
            db.Statuses.AddRange(statuses);

            // 2. Создаем справочники (места хранения)
            var locations = new List<StorageLocation>
            {
                new StorageLocation { LocationName = "Гараж", Details = "Стеллаж 1" },
                new StorageLocation { LocationName = "Кабинет", Details = "Витрина А" },
                new StorageLocation { LocationName = "Подвал", Details = "Коробка 3" },
                new StorageLocation { LocationName = "Спальня", Details = "Тумбочка" }
            };
            db.StorageLocations.AddRange(locations);

            // Сохраняем справочники чтобы получить ID
            db.SaveChanges();

            // 3. Генератор случайных чисел (42 - seed для повторяемости)
            var random = new Random(42);

            // Справочники для генерации
            string[] metals = { "Золото", "Серебро", "Медь", "Бронза", "Никель" };
            string[] countries = { "Россия", "СССР", "Германия", "США", "Франция" };
            string[] conditions = { "Отличное", "Хорошее", "Удовлетворительное", "Плохое" };
            string[] rarities = { "Обычная", "Редкая", "Очень редкая", "Уникальная" };
            string[] coinCategories = { "Юбилейные", "Регулярный чекан", "Пробные" };
            string[] stampSeries = { "Флора", "Фауна", "Космос", "Спорт" };
            string[] antiqueMaterials = { "Дерево", "Металл", "Фарфор", "Стекло" };
            string[] antiquePeriods = { "XIX век", "Начало XX века", "Средневековье" };

            // 4. Генерируем 20 монет
            for (int i = 1; i <= 20; i++)
            {
                var coin = new Coin
                {
                    Name = $"Монета {countries[random.Next(countries.Length)]} {1850 + random.Next(150)}",
                    Category = coinCategories[random.Next(coinCategories.Length)],
                    Year = 1850 + random.Next(175),
                    Condition = conditions[random.Next(conditions.Length)],
                    Rarity = rarities[random.Next(rarities.Length)],
                    EstimatedValue = Math.Round((decimal)(random.NextDouble() * 50000 + 100), 2),
                    StatusId = statuses[random.Next(statuses.Count)].Id,
                    StorageLocationId = locations[random.Next(locations.Count)].Id,
                    Metal = metals[random.Next(metals.Length)],
                    Denomination = $"{random.Next(1, 100)} коп.",
                    Country = countries[random.Next(countries.Length)]
                };
                db.Coins.Add(coin);
            }

            // 5. Генерируем 15 марок
            for (int i = 1; i <= 15; i++)
            {
                var stamp = new Stamp
                {
                    Name = $"Марка серии {stampSeries[random.Next(stampSeries.Length)]} N{i}",
                    Category = stampSeries[random.Next(stampSeries.Length)],
                    Year = 1900 + random.Next(124),
                    Condition = conditions[random.Next(conditions.Length)],
                    Rarity = rarities[random.Next(rarities.Length)],
                    EstimatedValue = Math.Round((decimal)(random.NextDouble() * 10000 + 50), 2),
                    StatusId = statuses[random.Next(statuses.Count)].Id,
                    StorageLocationId = locations[random.Next(locations.Count)].Id,
                    Series = stampSeries[random.Next(stampSeries.Length)],
                    Perforation = $"{10 + random.Next(5)}:{10 + random.Next(5)}",
                    IssuingCountry = countries[random.Next(countries.Length)]
                };
                db.Stamps.Add(stamp);
            }

            // 6. Генерируем 10 антикварных предметов
            string[] antiqueNames = { "Ваза", "Кресло", "Книга", "Картина", "Статуэтка",
                                     "Часы", "Шкатулка", "Подсвечник", "Самовар", "Зеркало" };

            for (int i = 0; i < 10; i++)
            {
                var antique = new Antique
                {
                    Name = $"{antiqueNames[i]} антикварная",
                    Category = "Антиквариат",
                    Year = 1700 + random.Next(200),
                    Condition = conditions[random.Next(conditions.Length)],
                    Rarity = rarities[random.Next(rarities.Length)],
                    EstimatedValue = Math.Round((decimal)(random.NextDouble() * 200000 + 1000), 2),
                    StatusId = statuses[random.Next(statuses.Count)].Id,
                    StorageLocationId = locations[random.Next(locations.Count)].Id,
                    Author = $"Мастер {i + 1}",
                    Material = antiqueMaterials[random.Next(antiqueMaterials.Length)],
                    Period = antiquePeriods[random.Next(antiquePeriods.Length)]
                };
                db.Antiques.Add(antique);
            }

            // Сохраняем все предметы
            db.SaveChanges();
        }
    }
}