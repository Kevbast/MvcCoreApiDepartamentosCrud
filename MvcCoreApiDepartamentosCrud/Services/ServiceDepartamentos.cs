using MvcCoreApiDepartamentosCrud.Models;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace MvcCoreApiDepartamentosCrud.Services
{
    public class ServiceDepartamentos
    {
        private string ApiUrl;
        private MediaTypeWithQualityHeaderValue header;

        public ServiceDepartamentos(IConfiguration configuration)
        {
            this.ApiUrl = configuration.GetValue<string>("ApiUrls:ApiCrudDepartamentos");
            this.header = new MediaTypeWithQualityHeaderValue("application/json");

        }
        //metodo apiasync
        private async Task<T> CallApiAsync<T>(string request)
        {
            using(HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri(this.ApiUrl);
                client.DefaultRequestHeaders.Clear();
                client.DefaultRequestHeaders.Accept.Add(this.header);
                HttpResponseMessage response = await client.GetAsync(request);
                if (response.IsSuccessStatusCode)
                {
                    T data = await response.Content.ReadAsAsync<T>();
                    return data;
                }
                else
                {
                    return default(T);
                }
            }
        }

        //procedemos con los metodos
        public async Task<List<Departamento>> GetDepartamentosAsync()
        {
            string request = "api/Departamentos";
            List <Departamento> departamentos= await this.CallApiAsync<List<Departamento>>(request);
            return departamentos;
        }
        public async Task<Departamento> FindDepartamento(int idDepartamento)
        {
            string request = "api/Departamentos/"+ idDepartamento;
            Departamento dept = await this.CallApiAsync<Departamento>(request);
            return dept;
        }
        //LOS MÉTODOS DE ACCION: POST/PUT/DELETE TAMBIÉN PUEDEN SER GENERICOS RECIBIENDO T
        //NORMALMENTE SI SON PETICIONES POR URL NO SE SUELE HACER GENÉRICO
        public async Task CreateDepartamentoAsync(int idDepartamento,string nombre,string localidad)
        {//SOLO LOS CONTROLLERS RECIBEN OBJETO,EN REPOS NO
            using (HttpClient client = new HttpClient())
            {
                string request = "api/Departamentos";
                client.BaseAddress = new Uri(this.ApiUrl);
                client.DefaultRequestHeaders.Clear();
                client.DefaultRequestHeaders.Accept.Add(this.header);
                //CREAMOS NUESTRO MODEL

                Departamento dept = new Departamento();
                dept.IdDepartamento = idDepartamento;
                dept.Nombre = nombre;
                dept.Localidad = localidad;

                string json = JsonConvert.SerializeObject(dept);
                //PARA ENVIAR LA INFORMACUIN SE UTILIZA LA CLASE STRINGCONTENT QUE INDICA LA INFO Y EL FORMATO Y SU TIPO
                StringContent content = new StringContent(json, Encoding.UTF8, "application/json");
                HttpResponseMessage response = await client.PostAsync(request, content);

            }
            
        }
        public async Task UpdateDepartamentoAsync(int idDepartamento, string nombre, string localidad)
        {//SOLO LOS CONTROLLERS RECIBEN OBJETO,EN REPOS NO
            using (HttpClient client = new HttpClient())
            {
                string request = "api/Departamentos";
                client.BaseAddress = new Uri(this.ApiUrl);
                client.DefaultRequestHeaders.Clear();
                client.DefaultRequestHeaders.Accept.Add(this.header);
                //CREAMOS NUESTRO MODEL

                Departamento dept = new Departamento();
                dept.IdDepartamento = idDepartamento;
                dept.Nombre = nombre;
                dept.Localidad = localidad;

                string json = JsonConvert.SerializeObject(dept);
                //PARA ENVIAR LA INFORMACUIN SE UTILIZA LA CLASE STRINGCONTENT QUE INDICA LA INFO Y EL FORMATO Y SU TIPO
                StringContent content = new StringContent(json, Encoding.UTF8, "application/json");
                HttpResponseMessage response = await client.PutAsync(request, content);

            }

        }

        public async Task DeleteDepartamento(int id)
        {
            using (HttpClient client = new HttpClient())
            {
                string request = "api/Departamentos/"+id;
                client.BaseAddress = new Uri(this.ApiUrl);
                client.DefaultRequestHeaders.Clear();
                client.DefaultRequestHeaders.Accept.Add(this.header);//no es necesario por ahora,pero si nos envia algun tipo de info pues si
                HttpResponseMessage response = await client.DeleteAsync(request);
            }
        }





    }
}
