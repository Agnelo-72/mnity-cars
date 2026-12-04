using Microsoft.AspNetCore.Identity;

namespace MnityCars.Data.Identity;

// Mensagens de erro do Identity em português.
// Por defeito o Identity responde em inglês; esta classe substitui só as mensagens
// que o utilizador pode ver ao registar-se.
public class IdentityErrorDescriberPt : IdentityErrorDescriber
{
    public override IdentityError PasswordTooShort(int length)
    {
        return new IdentityError
        {
            Code = nameof(PasswordTooShort),
            Description = $"A password deve ter pelo menos {length} caracteres."
        };
    }

    public override IdentityError PasswordRequiresNonAlphanumeric()
    {
        return new IdentityError
        {
            Code = nameof(PasswordRequiresNonAlphanumeric),
            Description = "A password deve ter pelo menos um símbolo (por exemplo, !)."
        };
    }

    public override IdentityError PasswordRequiresDigit()
    {
        return new IdentityError
        {
            Code = nameof(PasswordRequiresDigit),
            Description = "A password deve ter pelo menos um número."
        };
    }

    public override IdentityError PasswordRequiresLower()
    {
        return new IdentityError
        {
            Code = nameof(PasswordRequiresLower),
            Description = "A password deve ter pelo menos uma letra minúscula."
        };
    }

    public override IdentityError PasswordRequiresUpper()
    {
        return new IdentityError
        {
            Code = nameof(PasswordRequiresUpper),
            Description = "A password deve ter pelo menos uma letra maiúscula."
        };
    }

    public override IdentityError InvalidEmail(string? email)
    {
        return new IdentityError
        {
            Code = nameof(InvalidEmail),
            Description = "O email não é válido."
        };
    }

    public override IdentityError DuplicateEmail(string email)
    {
        return new IdentityError
        {
            Code = nameof(DuplicateEmail),
            Description = "Já existe um utilizador com este email."
        };
    }

    public override IdentityError DuplicateUserName(string userName)
    {
        return new IdentityError
        {
            Code = nameof(DuplicateUserName),
            Description = "Já existe um utilizador com este email."
        };
    }
}
