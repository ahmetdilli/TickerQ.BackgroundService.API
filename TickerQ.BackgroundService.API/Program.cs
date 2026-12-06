using Microsoft.EntityFrameworkCore;
using TickerQ.BackgroundService.API.Context;
using TickerQ.BackgroundService.API.TickerQBackgroundService;
using TickerQ.Dashboard.DependencyInjection;
using TickerQ.DependencyInjection;
using TickerQ.EntityFrameworkCore.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddDbContext<ApplicationDbContext>(opt =>
{
    opt.UseSqlServer(builder.Configuration.GetConnectionString("SqlServer"));
});

builder.Services.AddTickerQ(opt =>
{
    // Bu satýrý ekleyin (uygulamanýza özel, boþluksuz bir isim verin)
    opt.UseApplicationNamespace("tickerq-background-service");

    opt.AddOperationalStore(ef =>
    {
        ef.UseApplicationDbContext<ApplicationDbContext>(TickerQ.EntityFrameworkCore.Customizer.ConfigurationType.UseModelCustomizer);
    });

    opt.AddDashboard(cf =>
    {
        cf.SetBasePath("/tickerq");
        //cf.WithBasicAuth("admin", "1234");
        cf.AllowAnonymousDashboard(); // Þifresiz eriþime açýkça izin verir
    });

    opt.SeedCronTickers(crons =>
    {
        crons.Add(nameof(TickerQService), "*/10 * * * * *"); //10 sn de bir https://tickerq.net/docs/guides/scheduling/cron-ticker buradan bak!
    });
});

//Custom olarak CronTicker çalýþtýrmak için ekleniyor
builder.Services.MapTicker<TickerQService>().WithMaxConcurrency(1);


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseTickerQ(); //TickerQ Dashboard u açmak için
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
