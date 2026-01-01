namespace PR6_WebApplication
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Говорит: "Включи в сборку файлы, которые содержат описание контроллеров".
            builder.Services.AddControllers();

            // Говорим добавить Swagger.
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            // Говорит: "Включи в точки входа те, что описаны в классах контроллеров".
            app.MapControllers();

            // Говорим использовать Swagger в приложении и включить пользовательский интерфейс.
            // Он будет доступен после запуска по адресу http://localhost:5007/swagger
            app.UseSwagger();
            app.UseSwaggerUI();

            app.MapGet("/", () => "Hello World!");

            // GET EndPoint. Возвращает какое-то значение.
            // GET = "Взять".
            app.MapGet("/get", () => "I am GET EndPoint!");

            // POST EndPoint. Передаёт данные и возвращает какой-то результат.
            // POST = "Передать".
            app.MapPost("/post", (string name) => $"I am POST EndPoint! Hello {name}!");

            // PUT EndPoint. Похож на POST, но всегда подразумевает
            // какие-то изменения на стороне сервера (к примеру, обновление пользователя).
            // PUT = "Положить".
            //
            // Есть ещё PATCH. Выполняет ту же идею, что и PUT => изменение состояния чего-либо,
            // но при этом PUT, если нечего обновлять, создаёт новый объект, а PATCH ничего не делает.
            // На примере базы данных:
            //    При PUT, если какой-то записи не существует, она должна быть создана.
            //    При PATCH, если записи не существует, то ничего делать не требуется.
            app.MapPut("/put", (string subject) => $"I am PUT EndPoint! I will update or create {subject} subject!");

            // DELETE EndPoint. Предназначен для запросов с целью удаления чего-либо.
            // DELETE = "Удалить".
            app.MapDelete("/delete", (int id) => $"I am DELETE EndPoint! Delete entity with ID = {id}");

            app.Run();
        }
    }
}
