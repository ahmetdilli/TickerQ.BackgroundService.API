Here's the improved `README.md` file, incorporating the new content while maintaining the existing structure and information:

# TickerQ Background Service API

.NET 9 üzerinde TickerQ kullanılarak zamanlanmış görevlerin otomatik çalıştırılmasını ve TickerQ Dashboard üzerinden yönetilmesini gösteren ASP.NET Core Web API örneğidir.

## Özellikler

- Cron ifadesiyle zamanlanmış görev çalıştırma
- SQL Server ve Entity Framework Core ile operasyonel veri saklama
- TickerQ Dashboard üzerinden görevleri görüntüleme ve yönetme
- Ticker fonksiyonlarını sınıf ve metot tabanlı tanımlama
- `net9.0` hedef framework kullanımı

## Kullanılan NuGet paketleri

| Paket | Sürüm | Açıklama |
|---|---:|---|
| `TickerQ` | `9.5.1` | TickerQ görev zamanlayıcısının temel bileşenlerini sağlar. |
| `TickerQ.Dashboard` | `9.5.1` | Görevleri görüntülemek ve yönetmek için web tabanlı dashboard bileşenini sağlar. |
| `TickerQ.EntityFrameworkCore` | `9.5.1` | TickerQ operasyonel verilerinin Entity Framework Core üzerinden saklanmasını sağlar. |
| `Microsoft.EntityFrameworkCore.SqlServer` | `9.0.23` | Entity Framework Core için SQL Server sağlayıcısıdır. |
| `Microsoft.EntityFrameworkCore.Tools` | `9.0.23` | EF Core migration ve veritabanı geliştirme araçlarını sağlar. Yalnızca geliştirme ortamında kullanılır. |
| `Microsoft.AspNetCore.OpenApi` | `9.0.15` | ASP.NET Core API'si için OpenAPI desteği sağlar. |

TickerQ paketleri aynı sürümde, EF Core ve ASP.NET Core paketleri ise .NET 9 ile uyumlu sürümlerde tutulmalıdır.

## Gereksinimler

- .NET 9 SDK
- Visual Studio 2022 veya .NET CLI
- SQL Server veya SQL Server Express
- TickerQ için kullanılabilir bir veritabanı

## Kurulum

1. Depoyu klonlayın ve proje dizinine geçin.

   cd TickerQ.BackgroundService.API

2. Bağımlılıkları geri yükleyin.

   dotnet restore

3. `appsettings.json` içindeki `ConnectionStrings:SqlServer` değerini kendi SQL Server bağlantınıza göre düzenleyin.

4. EF Core veritabanını oluşturun veya migration'ları uygulayın:

   dotnet ef database update

5. Uygulamayı çalıştırın:

   dotnet run


## Database Migration Yapılması

Local DB için;
add-migration tickerQ
update-database

TickerQ tables için;
add-migration AddTickerQTables
update-database


## TickerQ yapılandırması

`Program.cs` içinde TickerQ aşağıdaki bileşenlerle yapılandırılmıştır:

- `UseApplicationNamespace("tickerq-background-service")`: Uygulama için benzersiz bir TickerQ namespace'i tanımlar.
- `AddOperationalStore(...)`: TickerQ operasyonel verilerini `ApplicationDbContext` üzerinden SQL Server'a kaydeder.
- `AddDashboard(...)`: Dashboard'un `/tickerq` adresinde yayınlanmasını sağlar.
- `SeedCronTickers(...)`: Başlangıçta cron tabanlı ticker tanımlar.
- `MapTicker<TickerQService>()`: `TickerQService` sınıfını TickerQ'a kaydeder.
- `WithMaxConcurrency(1)`: Aynı ticker'ın eşzamanlı çalışmasını bir görevle sınırlar.

Mevcut cron tanımı:

crons.Add(nameof(TickerQService), "*/10 * * * * *");

Bu ifade kullanılan TickerQ cron formatına göre görevin 10 saniyede bir çalışmasını sağlar.

## Görev tanımlama

`TickerQService` sınıfı `ITickerFunction` arayüzünü uygular. `ExecuteAsync` metodu cron ile kaydedilen ana görevi temsil eder.

Ayrıca aşağıdaki metot dashboard üzerinden seçilerek çalıştırılabilir:

[TickerFunction("TickerQExample")]
public async Task TickerQExample()
{
    Console.WriteLine("TickerQ Dashboard ile seçilip çalışabilirim");
    await Task.CompletedTask;
}

Yeni bir görev eklerken metodu `TickerFunction` özniteliğiyle işaretleyin ve gerekiyorsa ilgili görevi `SeedCronTickers` içinde cron ifadesiyle kaydedin.

## Dashboard kullanımı

Uygulama geliştirme ortamında çalışırken aşağıdaki adrese gidin:

https://localhost:<port>/tickerq


Dashboard middleware'i `Program.cs` içinde `app.UseTickerQ()` ile etkinleştirilmiştir ve mevcut yapılandırmada yalnızca `Development` ortamında eklenir.

## Güvenlik

Örnek uygulamada `AllowAnonymousDashboard()` etkinleştirilmiştir. Bu ayar dashboard'a kimlik doğrulama olmadan erişilmesini sağlar ve yalnızca yerel geliştirme amacıyla kullanılmalıdır.

Üretim ortamında:

- `AllowAnonymousDashboard()` kaldırılmalı veya devre dışı bırakılmalıdır.
- Dashboard için kimlik doğrulama ve yetkilendirme yapılandırılmalıdır.
- `WithBasicAuth` gibi kimlik doğrulama seçenekleri güvenli gizli bilgilerle kullanılmalıdır.
- SQL Server bağlantı bilgileri kaynak kodunda tutulmamalı; User Secrets, ortam değişkenleri veya güvenli bir secret store kullanılmalıdır.
- `app.UseTickerQ()` yalnızca gerekli ortamlarda etkinleştirilmelidir.

## Proje yapısı

TickerQ.BackgroundService.API/
├── Context/
│   └── ApplicationDbContext.cs
├── TickerQBackgroundService/
│   └── TickerQService.cs
├── Program.cs
├── appsettings.json
└── TickerQ.BackgroundService.API.csproj

## Lisans

Bu örneğin lisans bilgileri proje sahibi tarafından ayrıca belirtilmelidir.

This version maintains the original structure while ensuring clarity and coherence throughout the document. Each section is clearly defined, and the content flows logically from one topic to the next.

## Video anlatımı

https://www.youtube.com/watch?v=OCCE_iS0gLk
Repo: https://github.com/TanerSaydam/TickerQ.Youtube/tree/master
