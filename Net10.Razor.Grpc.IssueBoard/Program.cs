using Api.Grpc.IssueBoard;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();

var grpcUrl = builder.Configuration["GrpcSettings:IssueServiceUrl"]
    ?? throw new InvalidOperationException("GrpcSettings:IssueServiceUrl is not configured.");

builder.Services.AddGrpcClient<IssueService.IssueServiceClient>(options =>
{
    options.Address = new Uri(grpcUrl);
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

app.Run();
