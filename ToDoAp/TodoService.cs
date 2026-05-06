using System;
using System.Collections.Generic;
using System.Text;
using ToDoApp;

namespace ToDoApp
{
    public class TodoService
    {
        private readonly ToDoRepository _repository = new();
        public List<Todo> GetAllTodo() => _repository.GetAll();
        public Todo AddTodo(string title) => _repository.AddTodo(title);
        public bool UpdateTodo(int id, string title) => _repository.Update(id, title);
        public bool DeleteTodo(int id) => _repository.DeleteTodo(id);
        public bool ToggleTodo(int id) => _repository.ToggleTodo(id);
    }
}
