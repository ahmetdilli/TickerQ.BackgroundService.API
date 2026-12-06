using TickerQ.Utilities.Base;
using TickerQ.Utilities.Interfaces;

namespace TickerQ.BackgroundService.API.TickerQBackgroundService
{
    public class TickerQService : ITickerFunction
    {
        public async Task ExecuteAsync(TickerFunctionContext context, CancellationToken cancellationToken = default)
        {
            Console.WriteLine("TickerQ Asıl Çalışma methodum!");

            await Task.CompletedTask;
        }

        [TickerFunction("TickerQExample")]
        public async Task TickerQExample()
        {
            Console.WriteLine("TickerQ Dashcboard ile seçilip çalışabilirim");

            await Task.CompletedTask;
        }
    }
}
