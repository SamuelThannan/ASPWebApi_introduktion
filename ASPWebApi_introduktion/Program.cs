
//Program.cs är en mycket viktig fil. Här sätts hela applikationen ihop och konfigureras


//Första delen: Service container. Här sätts olika tjänster upp som applikationen
//använder och konfigurerar även hur dessa skall fungera
var builder = WebApplication.CreateBuilder(args);

//Här anger vi att det är ett ASP web api med controllers som vi skall skapa
builder.Services.AddControllers();

//Andra delen: som kallas för en request pipeline. Se det som ett stort rör som requesten
//måste gå igenom innan den hamnar i controllern och på rätt endpoint. I detta rör läggs
//olika typer av funktionalitet på som påverkar web api:et tex hantering av inloggning och behörighet
var app = builder.Build();

//En central sak som måste läggas in i pipelinen är routing. Handlar om hur man mappar en url med
//rätt endpoint
app.UseRouting();
app.UseEndpoints(endpoints => {  endpoints.MapControllers(); });


app.Run();
