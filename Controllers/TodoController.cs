using Microsoft.AspNetCore.Mvc;
using PR6_WebApplication.Dto;
using PR6_WebApplication.Util;
using static System.Net.Mime.MediaTypeNames;

namespace PR6_WebApplication.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class TodoController : Controller
    {
        [HttpGet]
        public List<TodoItem> GetAllTasks()
        {
            return TodoList.tasks;
        }

        [HttpGet("{id:long}")]
        public TodoItem GetTaskById(long id) {
            return TodoList.tasks.Where(i => i.Id == id).FirstOrDefault();
        }

        [HttpPost("add")]
        public TodoItem CreateNewTask([FromQuery] string text, [FromQuery] string status)
        {
            TodoItem item = new TodoItem();

            item.Id = TodoList.idForNewItem;
            item.Text = text;
            item.Status = status;

            TodoList.tasks.Add(item);
            TodoList.idForNewItem++;

            return item;
        }

        [HttpPut("update/{id:long}")]
        public TodoItem UpdateNewTask(long id, [FromQuery] string status)
        {
            TodoItem item = TodoList.tasks.Where(i => i.Id == id).FirstOrDefault();

            if (item == null)
            {
                TodoItem itemToCreate = new TodoItem();

                itemToCreate.Id = TodoList.idForNewItem;
                itemToCreate.Text = "";
                itemToCreate.Status = status;

                TodoList.tasks.Add(itemToCreate);
                TodoList.idForNewItem++;

                item = itemToCreate;
            }
            else
            {
                item.Status = status;
            }

            return item;
        }

        [HttpDelete("delete/{id:long}")]
        public bool UpdateNewTask(long id)
        {
            TodoItem itemToDelete = TodoList.tasks.Where(i => i.Id == id).FirstOrDefault();

            if (itemToDelete == null) {
                throw new ArgumentException("Task with this ID is not exists!");
            }
            else
            {
                TodoList.tasks.Remove(itemToDelete);
            }

            return TodoList.tasks.Exists(i => i.Id == id);
        }
    }
}
