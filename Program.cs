using BlazorApp10BasePath.Components;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
				.AddInteractiveServerComponents(options =>
				{
					options.DetailedErrors = true;
				});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
	app.UseExceptionHandler("/Error", createScopeForErrors: true);
	app.UseHsts();
}

app.UseHttpsRedirection();

// Option 1 - uncomment to test this method

app.UsePathBase("/admin/");
app.MapBlazorHub("/admin/_blazor");
app.UseAntiforgery();
app.MapStaticAssets();
app.MapRazorComponents<App>()
		.AddInteractiveServerRenderMode();


// Option 2 - comment out to test previous method

//app.Map("/admin", subapp =>
//{
//	subapp.UsePathBase("/admin");
//	subapp.UseRouting();
//	subapp.UseAntiforgery();
//	subapp.UseEndpoints(endpoints =>
//	{
//		endpoints.MapBlazorHub("/admin/_blazor");
//		endpoints.MapStaticAssets();
//		endpoints.MapRazorComponents<App>()
//			.AddInteractiveServerRenderMode();
//	});
//});



app.Run();
