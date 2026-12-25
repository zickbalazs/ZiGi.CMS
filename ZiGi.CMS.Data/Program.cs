
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using ZiGi.CMS.Data;

var builder = new HostApplicationBuilder(args);

builder.Services.AddDbContext<ContentContext>(options=>
    options
        .UseNpgsql(builder.Configuration.GetValue<string>("ConnectionStrings:ContentContext"))
);

var app = builder.Build();
app.Run();