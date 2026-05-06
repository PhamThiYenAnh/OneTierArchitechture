using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDoApp;

namespace ToDoApp
{
    internal class ToDoRepository
    {
        public readonly List<Todo> _todos = new();
        private int _nextId = 1;
        private readonly string _filePath = "todos.txt";

        private void LoadFromFile()
        {
            if (!File.Exists(_filePath))
            {
                return;
            }
            var lines = File.ReadAllLines(_filePath);
            foreach (var line in lines)
            {
                var item = Todo.FromFileString(line);
                _todos.Add(item);
                if (item.Id >= _nextId)
                {
                    _nextId = item.Id + 1;
                }
            }
        }
        public ToDoRepository()
        {
            LoadFromFile();
        }
        public List<Todo> GetAll()
        {
            return _todos;
        }
        public Todo AddTodo(string title)
        {
            var item = new Todo()
            {
                Id = _nextId,
                Title = title,
                IsSuccess = false
            };
            _todos.Add(item);
            SaveChanges();
            return item;
        }
        private void SaveChanges()
        {
            var lines = _todos.Select(t => t.ToFileString()).ToArray();
            File.WriteAllLines(_filePath, lines);
        }
        public bool Update(int id, string newTitle)
        {
            var item = _todos.FirstOrDefault(t => t.Id == id);
            if (item != null)
            {
                item.Title = newTitle;
                SaveChanges();
                return true;
            }
            return false;

        }
        public bool DeleteTodo(int id)
        {
            var item = _todos.FirstOrDefault(t => t.Id == id);
            if (item != null)
            {
                _todos.Remove(item);
                SaveChanges();
                return true;
            }
            return false;
        }
        public bool ToggleTodo(int id)
        {
            var item = _todos.FirstOrDefault(t => t.Id == id);
            if (item != null)
            {
                item.IsSuccess = !item.IsSuccess;
                SaveChanges();
                return true;
            }
            return false;
        }
    }
}