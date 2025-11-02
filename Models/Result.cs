using System;

public class Result<T>
{
    public int ResultCode { get; }
    public string ResultDescription { get; }
    public T Data { get; }

    private Result(int code, string description, T data)
    {
        ResultCode = code;
        ResultDescription = description;
        Data = data;
    }

    public static Result<T> Success(T data, string description = "Operatie succesvol") => new Result<T>(0, description, data);
    public static Result<T> Failure(int code, string description, T data = default) => new Result<T>(code, description, data);
}