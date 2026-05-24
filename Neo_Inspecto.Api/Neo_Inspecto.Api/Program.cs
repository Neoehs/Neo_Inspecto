using FirebaseAdmin;
using FirebaseAdmin.Messaging;
using Google.Apis.Auth.OAuth2;
using Hangfire;
using log4net.Config;
using Microsoft.Extensions.FileProviders;
using Neo_Inspecto.Api.Extensions;
using Neo_Inspecto.Application.Interfaces.Firebase;
using Neo_Inspecto.Application.Interfaces.IMailServiceRepo;
using Neo_Inspecto.Core.Entities.Mail;
using Neo_Inspecto.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

#region LOG4NET
XmlConfigurator.Configure(new FileInfo("log4net.config"));
#endregion

#region SERVICES
builder.Services.AddHangfire(x => x.UseSqlServerStorage(builder.Configuration.GetConnectionString("DBConnection")));
builder.Services.AddHangfireServer();
builder.Services.RegisterServices();
builder.Services.AddJwtAuthentication(builder.Configuration);
builder.Services.AddSwaggerDocumentation();
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
        options.JsonSerializerOptions.PropertyNamingPolicy = null;
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.Configure<AppSettings>(builder.Configuration.GetSection("AppSettings"));
#endregion

#region [FIREBASE]
var jsonFilePath = Path.Combine(builder.Environment.ContentRootPath, "Firebase", "Firebase.json");
builder.Services.AddSingleton(provider =>
{
    var firebaseApp = FirebaseApp.GetInstance("neo-inspecto") ?? FirebaseApp.Create(new AppOptions
    {
        Credential = GoogleCredential.FromFile(jsonFilePath)
    });

    return FirebaseMessaging.GetMessaging(firebaseApp);
});
#endregion
var app = builder.Build();
#region MIDDLEWARE
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint(
        "/swagger/v1/swagger.json",
        "Neo Inspecto API V1");

    c.RoutePrefix = string.Empty;
});

app.UseHttpsRedirection();
var uploadFolder = builder.Configuration["FileSettings:UploadPath"];
var uploadPath = Path.Combine(
    Directory.GetCurrentDirectory(),
    uploadFolder!);

if (!Directory.Exists(uploadPath))
{
    Directory.CreateDirectory(uploadPath);
}

app.UseStaticFiles(new StaticFileOptions
{
    FileProvider =
        new PhysicalFileProvider(uploadPath),

    RequestPath = $"/{uploadFolder}"
});

app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();
app.UseHangfireDashboard("/EmailService");
app.MapControllers();
RecurringJob.AddOrUpdate<IMailServiceRepository>("SendEmailNotification", x => x.Send_Mail_Notification(), Cron.Minutely());
RecurringJob.AddOrUpdate<IFirebaseNotificationService>("SendMobileNotification", x => x.SendNotificationAsync(), Cron.Minutely());
#endregion
app.Run();