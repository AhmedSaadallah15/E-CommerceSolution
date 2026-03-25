namespace E_Commerce.Shared.CommonResult;

public class Error
{
    public string Code { get; }

    public string Description { get;}
    public ErrorType Type { get; }
    private Error(string code, string description, ErrorType type)
    {
        Code = code;
        Description = description;
        Type = type;
    }

    public static Error Failuer(string code = "General.Failure", string description = "General Failure Has Occured.")
    {
        return new Error(code, description , ErrorType.Failure);
    }

    public static Error Validation(string code = "General.Validation", string description = "One or more validation errors occurred.")
    {
        return new Error(code, description, ErrorType.Validation);
    }

    public static Error NotFound(string code = "NotFound.Failure", string description = "The Request Resource Was Not Found")
    {
        return new Error(code, description, ErrorType.NotFound);
    }

    public static Error Unauthorized(string code = "NotFound.Unauthorized", string description = "Authentication is required to access this resource")
    {
        return new Error(code, description, ErrorType.Unauthorized);
    }

    public static Error Forbidden(string code = "NotFound.Forbidden", string description = "You do not have permission to access this resource.")
    {
        return new Error(code, description, ErrorType.Forbidden);
    }

    public static Error InvalidCrendentials(string code = "NotFound.InvalidCrendentials", string description = "The provided credentials are invalid.")
    {
        return new Error(code, description, ErrorType.InvalidCrendentials);
    }

}
