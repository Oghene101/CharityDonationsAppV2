using CharityDonationsAppV2.Application.Common.Contracts;
using CharityDonationsAppV2.Application.Features.Admin.Commands;
using CharityDonationsAppV2.Application.Features.Auth.Commands;
using CharityDonationsAppV2.Application.Features.Kyc.Commands;
using CharityDonationsAppV2.Domain.Entities;
using RefreshToken = CharityDonationsAppV2.Application.Features.Auth.Commands.RefreshToken;
using User = CharityDonationsAppV2.Domain.Entities.User;

namespace CharityDonationsAppV2.Application.Extensions;

public static class Mappers
{
    #region To Entity

    public static User ToEntity(this SignUp.Command dto)
        => new()
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Email = dto.Email,
            UserName = dto.Email,
            CreatedBy = $"{dto.FirstName} {dto.LastName}",
            UpdatedBy = $"{dto.FirstName} {dto.LastName}"
        };

    public static Address ToEntity(this AddAddress.Command dto)
        => new()
        {
            HouseNumber = dto.HouseNumber,
            Landmark = dto.Landmark,
            Street = dto.Street,
            Lga = dto.Lga,
            City = dto.City,
            State = dto.State,
            Country = dto.Country,
        };

    #endregion

    #region To Command

    #region Auth

    public static SignUp.Command ToCommand(this SignUpRequest dto)
        => new(dto.FirstName, dto.LastName, dto.Email, dto.Password);

    public static ConfirmEmail.Command ToCommand(this Auth.ConfirmEmailRequest dto)
        => new(dto.Email, dto.Token);

    public static SignIn.Command ToCommand(this SignInRequest dto)
        => new(dto.Email, dto.Password);

    public static RefreshToken.Command ToCommand(this RefreshTokenRequest dto)
        => new(dto.AccessToken, dto.RefreshToken);

    public static ChangePassword.Command ToCommand(this ChangePasswordRequest dto)
        => new(dto.OldPassword, dto.NewPassword);

    public static ForgotPassword.Command ToCommand(this ForgotPasswordRequest dto)
        => new(dto.Email);

    public static ResetPassword.Command ToCommand(this ResetPasswordRequest dto)
        => new(dto.Email, dto.Token, dto.NewPassword);

    #endregion

    #region Kyc

    public static AddBvn.Command ToCommand(this AddBvnRequest dto)
        => new(dto.Bvn);

    public static AddNin.Command ToCommand(this AddNinRequest dto)
        => new(dto.Nin);

    public static AddAddress.Command ToCommand(this AddAddressRequest dto)
        => new(dto.HouseNumber, dto.Landmark, dto.Street, dto.Lga, dto.City, dto.State, dto.Country);

    #endregion

    #region Admin

    public static SendEmailConfirmation.Command ToCommand(this SendEmailConfirmationRequest dto)
        => new(dto.Email);

    public static FastForwardLockoutEnd.Command ToCommand(this FastForwardLockOutEndRequest dto)
        => new(dto.Email);

    #endregion

    #endregion
}