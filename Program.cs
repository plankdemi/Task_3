using System.Globalization;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapGet("/", () => Results.Text(
    "API is running. Try /vladislavas_baradulinas_gmail_com?x=4&y=3", "text/plain"));
    
app.MapGet("/vladislavas_baradulinas_gmail_com", (string x, string y) =>
{
    if (!long.TryParse(x, NumberStyles.None, CultureInfo.InvariantCulture, out var a) ||
        !long.TryParse(y, NumberStyles.None, CultureInfo.InvariantCulture, out var b))
    {
        return "NaN";
    }
    if (a == 0 || b == 0) return "0";




    return "" + FindLCM(a, b, FindGCD(a, b));




})
.WithName("LCM")
.WithOpenApi();


app.Run();


long FindGCD(long a, long b)
{
    long higherNum, lowerNum, remainder = -1;
    if (a >= b)
    {
        higherNum = a;
        lowerNum = b;

    }
    else
    {
        higherNum = b;
        lowerNum = a;
    }
    remainder = lowerNum;

    while (remainder != 0)
    {
        lowerNum = remainder;
        remainder = higherNum % lowerNum;
        higherNum = lowerNum;


    }

    return lowerNum;






}
long FindLCM(long a, long b, long GCD)
{
    return (a * b) / GCD;
}
