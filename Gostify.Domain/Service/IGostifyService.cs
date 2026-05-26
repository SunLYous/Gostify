using Gostify.Domain.Model;

namespace Gostify.Domain.Service;

public interface IGostifyService
{
    public Task<GostifyServiceResult> ValidateAsync(GostifyTask task);
}