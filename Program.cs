using TransactionMiniProject.Models;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

List<User> users = new List<User> {};
List<Transaction> transactions = new List<Transaction> {};
app.MapPost("/set-user", (User data) =>
{
    Console.WriteLine("Post kedliiiiii");
    users.Add(data);
    List<User> resUser = new List<User> {data};
    ResData<User> res = new ResData<User>("success", 201, resUser);
    return res;
});

app.MapGet("/get-user", () =>
{
    ResData<User> res = new ResData<User>("success", 200, users);
    return res;
});

app.MapDelete("/remove-user/{id}", (int id) =>
{
  foreach(User user in users)
    {
        if(user.Id == id)
        {
            users.Remove(user);
            ResData<User> resSuccess = new ResData<User>("success", 200);
            return resSuccess;
        }
    }  
    ResData<User> res = new ResData<User>("not found", 404);

    return res;
});

app.MapPost("/paymet", (Transaction data) =>
{
  foreach(User user in users)
    {
        if(user.Id == data.UserId)
        {
            if (data.TransactionType == "SPEND")
            {
                user.Balance -= data.Sum;
                List<User> resUser = new List<User> {user};
                transactions.Add(data);
                ResData<User> resSuccess = new ResData<User>("success", 201, resUser);
                return resSuccess;
            } 

            if(data.TransactionType == "SPLIT")
            {
                user.Balance += data.Sum;
                List<User> resUser = new List<User> {user};
                transactions.Add(data);
                ResData<User> resSuccess = new ResData<User>("success", 201, resUser);
                return resSuccess;
            }
        }
    }  
    ResData<User> res = new ResData<User>("success", 201);
    return res;
});

app.MapGet("/get-transaction", () =>
{
    ResData<Transaction> res = new ResData<Transaction>("success", 200, transactions);
    return res;
});
app.Run();
