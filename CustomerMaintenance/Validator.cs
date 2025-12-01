namespace CustomerMaintenance;

public static class Validator
{
    /// <summary>
    /// The character sequence to terminate each line
    /// in the validation message.
    /// </summary>
    public static string LineEnd { get; set; } = "\n";
    /// <summary>
    /// Checks whether the user entered a value.
    /// </summary>
    /// <param name="value">The value to be validated.</param>
    /// <param name="name">The name that identifies the value to be validated.</param>
    /// <returns>An error message if the user didn't enter a value.</returns>
    public static string IsPresent(string value, string name)
    {
        string msg = "";
        if (value == "")
        {
            msg = $"{name} is a required field.{LineEnd}";
        }
        return msg;
    }
    /// <summary>
    /// Checks whether the user entered a decimal.
    /// </summary>
    /// <param name="value">The value to be validated.</param>
    /// <param name="name">The name that identifies the value to be validated.</param>
    /// <returns>An error if the user didn't enter a decimal.</returns>
    public static string IsDecimal(string value, string name)
    {
        string msg = "";
        if (!Decimal.TryParse(value, out _))
        {
            msg = $"{name} must be a valid decimal value.{LineEnd}";
        }
        return msg;
    }
    /// <summary>
    /// Checks whether the user entered an int.
    /// </summary>
    /// <param name="value">The value to be validated.</param>
    /// <param name="name">The name that identifies the value to be validated.</param>
    /// <returns>An error message if the user didn't enter an int.</returns>
    public static string IsInt32(string value, string name)
    {
        string msg = "";
        if (!Int32.TryParse(value, out _))
        {
            msg = $"{name} must be a valid integer value.{LineEnd}";
        }
        return msg;
    }
    /// <summary>
    /// Checks whether the entered an int that is within range.
    /// </summary>
    /// <param name="value">The value to be validated.</param>
    /// <param name="name">The name that identifies the value to be validated.</param>
    /// <param name="min">The mininum the int can be.</param>
    /// <param name="max">The maximum the int can be.</param>
    /// <returns>An error message if the int is less that the min or surpasses the max.</returns>
    public static string IsWithinRange(string value, string name, decimal min,
        decimal max)
    {
        string msg = "";
        if (Decimal.TryParse(value, out decimal number))
        {
            if (number < min || number > max)
            {
                msg = $"{name} must be between {min} and {max}.{LineEnd}";
            }
        }
        return msg;
    }
    /// <summary>
    /// Checks if the user entered a valid email.
    /// </summary>
    /// <param name="value">The value to be validated.</param>
    /// <param name="name">The name that identifies the value to be validated.</param>
    /// <returns>An error message if the email is not valid.</returns>
    public static string IsValidEmail(string value, string name)
    {
        string msg = "";
        if (!value.Contains('@') || !value.Contains('.'))
        {
            msg = $"{name} must be a valid email address.{LineEnd}";
        }
        return msg;
    }
}