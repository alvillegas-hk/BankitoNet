using AutoMapper;
using BancoFamiliar.Commons.Helpers.Errors;
using BancoFamiliar.Commons.Interfaces.IRepository;
using BancoFamiliar.Commons.Interfaces.IServices;
using BancoFamiliar.Commons.Models;
using BancoFamiliar.Commons.Request;
using BancoFamiliar.Commons.Response;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;

namespace BancoFamiliar.Core.Services;

public sealed class OnboardingService(
    IFamilyGroupRepository familyRepo,
    IUserRepository userRepo,
    IPersonRepository personRepo,
    IUnitOfWork uow,
    IMapper mapper) : IOnboardingService
{
    public async Task<SignupResponse> SignupAsync(SignupRequest req, CancellationToken ct)
    {
        if (await userRepo.EmailExistsAsync(req.User.Email, ct))
            throw new AppException(StatusCodes.Status409Conflict, "email_already_exists",
                "El email ya está registrado.");
        await using var tx = await uow.BeginTransactionAsync(ct);
        try
        {
            // 1) FamilyGroup: existente o nuevo
            FamilyGroup fg;
            Ulid familyId;

            if (!string.IsNullOrWhiteSpace(req.FamilyGroup?.Id))
            {
                var id = Ulid.Parse(req.FamilyGroup!.Id!);
                fg = await familyRepo.GetByIdAsync(id, forUpdate: true, ct)
                     ?? throw new AppException(StatusCodes.Status404NotFound, "family_group_not_found",
                         "El grupo familiar no existe.");

                var current = await familyRepo.CountMembersAsync(id, ct);
                var max = req.FamilyGroup.MaxMembers ?? fg.MaxMembers;
                if (current >= max)
                    throw new AppException(StatusCodes.Status409Conflict, "family_group_full",
                        "El grupo familiar ya alcanzó el máximo de miembros.");

                familyId = id;
            }
            else
            {
                fg = mapper.Map<FamilyGroup>(req.FamilyGroup ?? new FamilyGroupInRequest
                {
                    Id = null,
                    Name = "Mi familia",
                    MaxMembers = 5
                });
                familyId = fg.Id;
                await familyRepo.AddAsync(fg, ct);
            }

            // 2) User
            var user = mapper.Map<User>(req.User);
            user.FamilyId = familyId;

            var hasher = new PasswordHasher<User>();
            user.PasswordHash = hasher.HashPassword(user, req.User.Password);
            user.Role = req.User.Role ?? BancoFamiliar.Commons.Enums.Role.user;
            user.Priority = req.User.Priority ?? 10;

            await userRepo.AddAsync(user, ct);

            // 3) Person (1:1 con User)
            var person = mapper.Map<Person>(req.Person);
            person.UserId = user.Id;
            await personRepo.AddAsync(person, ct);

            await uow.SaveChangesAsync(ct);
            await uow.CommitAsync(ct);

            return new SignupResponse
            {
                Id = fg.Id.ToString(),
                UserId = user.Id.ToString(),
                PersonId = person.Id.ToString()
            };
        }
        catch
        {
            await uow.RollbackAsync(ct);
            throw;
        }
    }
}