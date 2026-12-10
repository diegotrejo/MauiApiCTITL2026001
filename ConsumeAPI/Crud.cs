using System.Net;
using System.Net.Http.Json;

namespace ConsumeAPI
{

    // esta es una clase denominada de tipo Proxy
    // que servirá para consumir API's que cumplan con el estándar OpenAPI
    // y que tengan implementado el CRUD de una entidad

    public static class Crud<T>
    {
        public static string EndPoint { get; set; }        // URL de la API

        public static List<T> Get()
        {
            using (var api = new HttpClient())
            {
                var json = api.GetStringAsync(EndPoint).Result;
                var resultado = Newtonsoft.Json.JsonConvert.DeserializeObject<List<T>>(json);
                return resultado;
            }
        }

        public static T GetById(string id)
        {
            using (var api = new HttpClient())
            {
                var json = api.GetStringAsync($"{EndPoint}/{id}").Result;
                var resultado = Newtonsoft.Json.JsonConvert.DeserializeObject<T>(json);
                return resultado;
            }
        }

        public static T Post(T datos)
        {
            using (var api = new HttpClient())
            {
                var response = api.PostAsJsonAsync(EndPoint, datos).Result;
                if (response.IsSuccessStatusCode)
                {
                    var json = response.Content.ReadAsStringAsync().Result;
                    var resultado = Newtonsoft.Json.JsonConvert.DeserializeObject<T>(json);
                    return resultado;
                }
                else
                {
                    var json = response.Content.ReadAsStringAsync().Result;
                    var error = Newtonsoft.Json.JsonConvert.DeserializeObject<ResponseError>(json);
                    throw new WebException(error.Title);
                }
            }
        }

        public static T Put(string id, T datos)
        {
            using (var api = new HttpClient())
            {
                var response = api.PutAsJsonAsync($"{EndPoint}/{id}", datos).Result;
                if (response.IsSuccessStatusCode)
                {
                    var json = response.Content.ReadAsStringAsync().Result;
                    var resultado = Newtonsoft.Json.JsonConvert.DeserializeObject<T>(json);
                    return resultado;
                }
                else
                {
                    var json = response.Content.ReadAsStringAsync().Result;
                    var error = Newtonsoft.Json.JsonConvert.DeserializeObject<ResponseError>(json);
                    throw new WebException(error.Title);
                }
            }
        }

        public static bool Delete(string id)
        {
            using (var api = new HttpClient())
            {
                var response = api.DeleteAsync($"{EndPoint}/{id}").Result;
                if (response.IsSuccessStatusCode)
                {
                    return true;
                }
                else
                {
                    var json = response.Content.ReadAsStringAsync().Result;
                    var error = Newtonsoft.Json.JsonConvert.DeserializeObject<ResponseError>(json);
                    throw new WebException(error.Title);
                }
            }
        }


    }
}
