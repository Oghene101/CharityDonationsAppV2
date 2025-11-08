using CharityDonationsAppV2.Application.Extensions;
using CharityDonationsAppV2.Infrastructure.Extensions;
using CharityDonationsAppV2.Presentation.Extensions;
using CharityDonationsAppV2.Presentation.Services;
using Microsoft.Extensions.Diagnostics.HealthChecks;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddPresentation()
    .AddApplication()
    .AddInfrastructure(builder.Configuration);


var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseAuthentication();
app.UseAuthorization();
app.MapGrpcServices();
// app.MapGrpcService<AdminService>();
// app.MapGrpcService<AuthService>();
app.MapGrpcHealthChecksService();
app.MapGrpcReflectionService();
app.MapGet("/",
    () =>
        "Communication with gRPC endpoints must be made through a gRPC client. To learn how to create a client, visit: https://go.microsoft.com/fwlink/?linkid=2086909");

app.Run();