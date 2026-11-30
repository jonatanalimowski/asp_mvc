using System.Globalization;
using ASPMVC.Service;
using Microsoft.AspNetCore.Localization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews(options =>
{
    var m = options.ModelBindingMessageProvider;
    m.SetValueMustNotBeNullAccessor(_ => "To pole jest wymagane.");
    m.SetAttemptedValueIsInvalidAccessor((value, field) => $"Wartość „{value}” jest niepoprawna dla pola {field}.");
    m.SetValueIsInvalidAccessor(value => $"Wartość „{value}” jest niepoprawna.");
    m.SetValueMustBeANumberAccessor(field => $"Pole {field} musi być liczbą.");
    m.SetMissingKeyOrValueAccessor(() => "To pole jest wymagane.");
});

builder.Services.AddSingleton<ProductRepository>();
var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

var enUs = new CultureInfo("en-US");
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture(enUs),
    SupportedCultures = new[] { enUs },
    SupportedUICultures = new[] { enUs }
});

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
