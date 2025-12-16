using System.Collections.Generic;
namespace Exam.Core
{
    public class InventoryManager
    {
        private List<string> _items = new List<string>();
        public void AddItem(string item)
        {
            if (string.IsNullOrWhiteSpace(item)) throw new ArgumentNullException();
            _items.Add(item);
        }
        public List<string> GetItems()
        {
            return new List<string>(_items); // Trả về bản copy
        }
        public void Clear()
        {
            _items.Clear();
        }
    }
}