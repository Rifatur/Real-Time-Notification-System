using Microsoft.EntityFrameworkCore;
using Quartz;
using RealTimeNotification.Data;
using RealTimeNotification.Hubs;
using RealTimeNotification.Jobs;
using RealTimeNotification.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();



builder.Services.AddSignalR();
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));


//  Quartz Configuration
builder.Services.AddQuartz(q =>
{
    // Use in-memory store (no DB needed)
    q.UseInMemoryStore();

    // Register your job
    q.AddJob<SendNotificationJob>(opts => opts.WithIdentity("notificationJob"));

    // Add a trigger for the job (runs every minute)
    q.AddTrigger(opts => opts
        .ForJob("notificationJob")
        .WithIdentity("notificationTrigger")
        .WithSimpleSchedule(x => x
            .WithIntervalInMinutes(1)
            .RepeatForever()));
});
builder.Services.AddSingleton<IScheduler>(provider =>
{
    var factory = provider.GetRequiredService<ISchedulerFactory>();
    return factory.GetScheduler().Result;
});
// Add Quartz hosted service (starts the scheduler)
builder.Services.AddQuartzHostedService(q => q.WaitForJobsToComplete = true);
builder.Services.AddScoped<QuartzJobService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapHub<NotificationHub>("/notificationHub");


app.Run();
