namespace TransactionMiniProject.Models;
public class User
{
    public int Id {get;set;}
    public string Username {get;set;}
    public string Number {get;set;}
    public double Balance {get;set;}

    public User(){ }
}


public class Transaction
{
    public int Id {get;set;}

    public int UserId {get;set;}
    public string TransactionType {get;set;}
    public double Sum {get;set;}

    public Transaction() {}
}


public class ResData<Type>
{
    public string Message {get;set;}
    public int StatusCode {get;set;}
    public List<Type> Data {get;set;}

    public ResData(string message, int statusCode, List<Type> data = null)
    {
        Message = message;
        StatusCode = statusCode;
        Data = data;
    }
}