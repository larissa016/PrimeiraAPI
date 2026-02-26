using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add os serviços basicos para a aplicação, como controladores e OpenAPI 

builder.Services.AddControllers();
//  Add OpenApi (necessario para gerar a documentação da API)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApi();


// builder.build() => e onde a aplicação e contruida.

var app = builder.Build();

// Pipeline de processamento de requisições HTTP/HTTPS.
if (app.Environment.IsDevelopment())
{
    // Endpoin openAPI.
    app.MapOpenApi();

    //Interface do Scalar para testar a API.
   
    app.MapScalarApiReference(options =>
    {
        options.Title = "Primeira API com Scalar";
        options.Theme = ScalarTheme.Default;
        options.ShowSidebar = true;
    });
    // Redireciona a pagina raiz " /" para "/scalar"
    app.MapGet("/", () => Results.Redirect("/scalar"));




    // Abrir a interface do Scalar automaticamente .

}

//Redireciona todas as requisiçoes HTTP para HTTPS
app.UseHttpsRedirection();

//Middleware de autorização (pode ser configurado para proteger endpoints especificos)
app.UseAuthorization();

// Mapeia os controladores para os endpoints da API
app.MapControllers();

//Inicia a aplicação e começa a escutar as requisições
app.Run();
