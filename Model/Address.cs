using System.ComponentModel.DataAnnotations;

namespace BlazingPizza;

public class Address
{
    public int Id { get; set; }

    [Required, MinLength(3, ErrorMessage = "Your name must to be more than 2 characters in length."), MaxLength(100, ErrorMessage = "Your name has exceeded the amount of allowable characters of 100.")]
    public string Name { get; set; }

    [Required, MinLength(5, ErrorMessage = "The address entered must be more than 4 characters in length."), MaxLength(100, ErrorMessage = "The address entered must be less than 100 characters in length.")]
    public string Line1 { get; set; }

    [MaxLength(100, ErrorMessage = "The maximum length of Line 2 must not exceed 100 characters in length.")]
    public string Line2 { get; set; }

    [Required, MinLength(3, ErrorMessage = "The City entered needs to be more than 2 characters in length."), MaxLength(20, ErrorMessage = "The City entered must only be a maximum of 20 characters in length.")]
    public string City { get; set; }

    [Required, MinLength(3, ErrorMessage = "The Region enetered must be more than 2 characters in length."), MaxLength(20, ErrorMessage = "The Region entered cannot exceed 20 characters in length.")]
    public string Region { get; set; }

    [Required, RegularExpression(@"^([0-9]{5})$", ErrorMessage = "Please use a valid Postal Code of 5 numbers in length.")]
    public string PostalCode { get; set; }
}

