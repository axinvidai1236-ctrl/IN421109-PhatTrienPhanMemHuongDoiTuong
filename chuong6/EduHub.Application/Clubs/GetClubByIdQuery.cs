using EduHub.Domain.Entities;
using EduHub.Domain.Interfaces;

namespace EduHub.Application.Clubs;

public record GetClubByIdQuery(Guid Id);

public class GetClubByIdQueryHandler(IClubRepository repo)
{
    public Task<Club?> HandleAsync(GetClubByIdQuery query, CancellationToken ct = default)
        => repo.GetByIdAsync(query.Id, ct);
}
