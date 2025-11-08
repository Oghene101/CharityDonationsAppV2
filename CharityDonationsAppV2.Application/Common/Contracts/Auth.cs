namespace CharityDonationsAppV2.Application.Common.Contracts;

public static class Auth
{
    public record ConfirmEmailRequest(string Email, string Token);
}