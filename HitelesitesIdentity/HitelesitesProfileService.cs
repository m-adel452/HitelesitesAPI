using Duende.IdentityServer.Extensions;
using Duende.IdentityServer.Models;
using Duende.IdentityServer.Services;
using HitelesitesIdentity.Models;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace HitelesitesIdentity
{
    public class HitelesitesProfileService : IProfileService
    {
        private readonly HitelesitContext _context;

        public HitelesitesProfileService(HitelesitContext context)
        {
            _context = context;
        }

        public Task GetProfileDataAsync(ProfileDataRequestContext context)
            => GetProfileDataAsync(context, CancellationToken.None);

        public async Task GetProfileDataAsync(ProfileDataRequestContext context, CancellationToken ct)
        {
            if (!TryGetUserId(context.Subject, out int userId)) return;

            var loginName = await _context.Users
                .AsNoTracking()
                .Where(u => u.Id == userId)
                .Select(u => u.LoginName)
                .FirstOrDefaultAsync(ct);

            if (loginName == null) return;

            var roles = await _context.Userroles
                .AsNoTracking()
                .Where(ur => ur.UserId == userId)
                .Join(_context.Roles,
                      ur => ur.RoleId,
                      r => r.Id,
                      (ur, r) => r.Megnevezes)
                .ToListAsync(ct);

            context.IssuedClaims.Add(new Claim("name", loginName));

            foreach (var role in roles)
            {
                context.IssuedClaims.Add(new Claim("role", role));
            }
        }

        public Task IsActiveAsync(IsActiveContext context)
            => IsActiveAsync(context, CancellationToken.None);

        public async Task IsActiveAsync(IsActiveContext context, CancellationToken ct)
        {
            if (!TryGetUserId(context.Subject, out int userId))
            {
                context.IsActive = false;
                return;
            }

            context.IsActive = await _context.Users
                .AnyAsync(u => u.Id == userId && u.Active, ct);
        }

        private static bool TryGetUserId(ClaimsPrincipal subject, out int userId)
            => int.TryParse(subject.GetSubjectId(), out userId);
    }
}
