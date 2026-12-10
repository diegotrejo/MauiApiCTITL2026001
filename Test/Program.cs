using ConsumeAPI;

namespace Test
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ConsumeAPI.Crud<User>.EndPoint = "https://webapplication1-cy9n.onrender.com/api/Users";
            ConsumeAPI.Crud<WeatherForecast>.EndPoint = "https://webapplication1-cy9n.onrender.com/WeatherForecast";

            var user4 = ConsumeAPI.Crud<User>.GetById("4");
            Console.WriteLine(user4.Name);

            var usuarios = ConsumeAPI.Crud<User>.Get();
            var temperaturas = ConsumeAPI.Crud<WeatherForecast>.Get();

            foreach (var usr in usuarios)
            {
                Console.WriteLine($"{usr.Name} - {usr.Email}");
            }

            foreach (var t in temperaturas)
            {
                Console.WriteLine($"{t.Date} - {t.TemperatureC} - {t.TemperatureF} - {t.Summary}");
            }

            //var nuevoUser = ConsumeAPI.Crud<User>.Post( new User { Name = "Maria Daniela", Email="maria@gmail.com" } );
            //nuevoUser.Name = "Elosia Zambrano";
            //nuevoUser.Email = "eloisa@gmail.com";
            //nuevoUser = ConsumeAPI.Crud<User>.Put(nuevoUser.Id.ToString(), nuevoUser);

            //Console.WriteLine($"{nuevoUser.Id} - {nuevoUser.Name}");

            ConsumeAPI.Crud<User>.Delete("12");
            Console.WriteLine("usuario eliminado");
        }
    }
}
