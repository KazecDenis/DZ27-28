using System;
using System.Collections.Generic;
using System.Linq;

public class Inventory
{
    private List<InventoryItem> _items = new();
    private const int _minCount = 0;
    public int CurrentSize => _items.Sum(item => item.Count);
    public int MaxSize {get;}

    public Inventory(List<Item> items, int maxSize)
    {
        if (maxSize <= 0)
            throw new ArgumentOutOfRangeException(nameof(maxSize));

        if (items == null)
            throw new ArgumentNullException(nameof(items));

        if (items.Any(item => item == null))
            throw new ArgumentException("список содержит null!");
        
        int initialSize = items.Sum(item => item.Count);

        if (initialSize > maxSize)
            throw new ArgumentException("предметов больше чем поместится в инвентарь!");
        
        foreach (Item item in items)
        {
            _items.Add(new InventoryItem(item.Name, item.Count));
        }
            MaxSize = maxSize;
    }

    public IReadOnlyList<IReadOnlyItem> Item
    {
        get
        {
            return _items
            .Select(item => new Item(item.Name, item.Count))
            .Cast<IReadOnlyItem>()
            .ToList();
        }
    }
            
    public int Add(Item item)
    {
        if (item == null)
            throw new ArgumentNullException(nameof(item));
        
        if (item.Count <= _minCount)
            throw new ArgumentOutOfRangeException(nameof(item));

        int freeSpace = MaxSize - CurrentSize;
        int addedCount = Math.Min(item.Count, freeSpace);
        
        if (addedCount <= _minCount)
            return _minCount;

        _items.Add(new InventoryItem(item.Name, addedCount));
        item.Remove(addedCount);
        return addedCount;
    }

    public List<IReadOnlyItem> GetItemsBy(string name, int count)
    {
        List<IReadOnlyItem> result = new List<IReadOnlyItem>();
        
        if (count <= _minCount)
            throw new ArgumentOutOfRangeException(nameof(count));

        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Имя не может быть пустым", nameof(name));

        List<InventoryItem> foundItems = _items.Where(item => item.Name == name).ToList();
        int remainingCount = count;

        foreach(InventoryItem item in foundItems)
        {
            int takeCount = Math.Min(item.Count, remainingCount);
            remainingCount -= takeCount;
            result.Add(new Item(item.Name, takeCount));
            item.Remove(takeCount);

            if(remainingCount == _minCount)
                break;
        }

        _items.RemoveAll(item => item.Count == _minCount);
        return result;
    }
    private class InventoryItem
    {
        public string Name {get;}
        public int Count {get; private set;}

        public InventoryItem(string name, int count)
        {
            if (count <= 0)
                throw new ArgumentException("вы передали 0! или отрицательное число!");

            if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Имя не может быть пустым", nameof(name));

            Name = name;
            Count = count;
        }

        public void Remove(int count)
        {
            if (count < 0)
                throw new ArgumentOutOfRangeException(nameof(count));
            
            if (count > Count)
                throw new ArgumentOutOfRangeException(nameof(count));

            Count -= count;
        }
    }
}


public class Item : IReadOnlyItem
{
    private int _count;

    public Item(string name, int count)
    {
        if (count <= 0)
            throw new ArgumentOutOfRangeException(nameof(count));

        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("имя предмета не может быть пустым", nameof(name));

        Name = name;
        Count = count;
    }
    public string Name {get;}
    
    public int Count
    {
        get => _count;
        private set
        {
            if (value < 0)
                throw new ArgumentOutOfRangeException(nameof(value));

            _count = value;
        }
    }   

    public void Remove(int count)
    {
        if (count <= 0)
            throw new ArgumentOutOfRangeException(nameof(count));

        if (count > Count)
            throw new ArgumentOutOfRangeException(nameof(count));

        Count -= count;
    }
}

public interface IReadOnlyItem
{
    string Name{get;}
    int Count{get;}
}





        





