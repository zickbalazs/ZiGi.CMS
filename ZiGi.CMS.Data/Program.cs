
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using ZiGi.CMS.Data;

var builder = new HostApplicationBuilder(args);

builder.Services.AddDbContext<ContentContext>(options=>options.UseNpgsql());

var app = builder.Build();
app.Run();