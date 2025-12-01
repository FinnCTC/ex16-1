namespace CustomerMaintenance;

public class Customer
{
    public Customer() { }

    public Customer(string firstName, string lastName, string email) =>
        (this.FirstName, this.LastName, this.Email) = (firstName, lastName, email);

    /// <summary>
    /// Sets the first name of a customer.
    /// </summary>
    public string FirstName { get; set; } = "";
    /// <summary>
    /// Sets the last name of a customer.
    /// </summary>
    public string LastName { get; set; } = "";
    /// <summary>
    /// Sets the email of a customer.
    /// </summary>
    public string Email { get; set; } = "";
    /// <summary>
    /// Gets the display text for the customer.
    /// </summary>
    /// <returns>An error if the info cannot be collected or an error is detected from the Validator class.</returns>
    public string GetDisplayText() => $"{FirstName} {LastName}, {Email}";
}