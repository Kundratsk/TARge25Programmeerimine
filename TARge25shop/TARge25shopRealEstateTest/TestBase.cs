using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using TARge25shop.ApplicationServices.Services;
using TARge25shop.Core.ServiceInterface;
using TARge25shop.Data;


namespace TARge25shopRealEstateTest
{
    public abstract class TestBase 
    {
        protected IServiceProvider ServiceProvider { get; set; }

        //TestBase konstruktor I
        //TestBase konstruktor I
        //                     V
        protected TestBase()
        {
            var services = new ServiceCollection();
            SetupServices(services);
            ServiceProvider = services.BuildServiceProvider();
        }

        public virtual void SetupServices(IServiceCollection services)
        {
            services.AddScoped<IRealestateServices, RealestateServices>();

            services.AddDbContext<TARge25ShopContext>(x =>
            {
                x.UseInMemoryDatabase("TEST");
                x.ConfigureWarnings(b => b.Ignore(InMemoryEventId.TransactionIgnoredWarning));
            });
        }
    }
}
