using System;
using System.Collections.Generic;
using System.Linq;

namespace Library.Common
{
    public class CrudService<T> : ICrudService<T> where T : class
    {
        private readonly List<T> _items = new List<T>();

        public void Create(T element) => _items.Add(element);

        public T Read(Guid id)
        {
            return _items.FirstOrDefault(x => (Guid)x.GetType().GetProperty("Id")?.GetValue(x) == id);
        }

        public IEnumerable<T> ReadAll() => _items;

        public void Update(T element)
        {
            var idProp = element.GetType().GetProperty("Id");
            if (idProp == null) return;

            var id = (Guid)idProp.GetValue(element);
            var existing = Read(id);
            if (existing != null)
            {
                _items.Remove(existing);
                _items.Add(element);
            }
        }

        public void Remove(T element) => _items.Remove(element);
    }
}
