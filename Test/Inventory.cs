namespace Test;

internal class Inventory
{
    private const int MaxWeight = 100; // храним внутреннее состояние инвентаря.


    private readonly List<Item> _items = [];  // List<Item> намеренно инкапсулирован и не отдаётся наружу напрямую,так как Item является изменяемым объектом.

    private readonly object _syncRoot = new(); // единый объект синхронизации для всех операций с состоянием инвентаря
    public IReadOnlyList<Item> Items
    {
        get
        {
            lock (_syncRoot)
            {
                // отдаём копии элементов, чтобы внешний код не мог нарушить инварианты инвентаря
                return _items
                    .Select(i => Clone(i))
                    .ToList()
                    .AsReadOnly();
            }
        }
    }

    public bool AddItem(Item item)
    {
        ArgumentNullException.ThrowIfNull(item);

        lock (_syncRoot)
        {
            // проверяем ограничение по максимальному весу

            var newWeight = _items.Sum(i => i.Weight) + item.Weight;
            if (newWeight > MaxWeight)
                return false;


            // проверяем наличие предмета с таким же именем
            var existing = _items.FirstOrDefault(i => i.Name.Equals(item.Name, StringComparison.OrdinalIgnoreCase));

            if (existing is not null)
            {

                // дубликаты объединяются по имени с суммированием веса
                existing.Weight += item.Weight;
            }
            else
            {
                // сохраняем копию предмета, а не внешний объект
                _items.Add(Clone(item));
            }

            return true;
        }
    }

    public bool RemoveItem(Item item)
    {
        ArgumentNullException.ThrowIfNull(item);

        lock (_syncRoot)
            // удаляем предметы по имени, а не по ссылке, так как Inventory не хранит внешние экземпляры Item
        {
            return _items.RemoveAll(i => i.Name.Equals(item.Name, StringComparison.OrdinalIgnoreCase)) > 0;
        }
    }

    public IReadOnlyList<Item> FindByName(string namePart)
    {
        if (string.IsNullOrWhiteSpace(namePart))
            return [];

        lock (_syncRoot)
        {
            // поиск по подстроке без учёта регистра
            return _items
                .Where(i => i.Name.Contains(namePart, StringComparison.OrdinalIgnoreCase))
                .Select(i => Clone(i))
                .ToList()
                .AsReadOnly();
        }
    }

    private static Item Clone(Item item) =>
        new()
        {
            Name = item.Name,
            Weight = item.Weight
        };
}
