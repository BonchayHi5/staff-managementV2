using WedApi;
using WedApi.Properties;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddControllers();
builder.Services.AddScoped<IStaffRepository, StaffRepository>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.MapControllers();

var connection = builder.Configuration.GetConnectionString("DefaultConnection");

//Console.WriteLine($"Connection string: {connection}");
//

//builder.Services.AddScoped<IStaffRepository, StaffRepository>();
app.UseHttpsRedirection();

// app.MapGet("/staffmanagement", () =>
//     {
//         return new List<Staff>
//         {
//             new Staff
//             {
//                 StaffId = "ST000001",
//                 FullName = "John Doe",
//                 Birthday = new DateTime(1995, 5, 10),
//                 Gender = 1
//             },
//             new Staff
//             {
//                 StaffId = "ST000002",
//                 FullName = "Jane Smith",
//                 Birthday = new DateTime(1998, 8, 20),
//                 Gender = 2
//             }
//         };
//     })
//     .WithName("StaffManagement")
//     .WithOpenApi();



app.Run();
