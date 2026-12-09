using AutoSalon.Api.Dtos;
using AutoSalon.Api.Infrastructure;
using AutoSalon.Api.Repositories;

namespace AutoSalon.Api.Services;

public interface IClientService
{
    Task<PagedResult<ClientDto>> GetPageAsync(string? search, int page, int pageSize);
    Task<ClientDto> GetAsync(int id);
    Task<ClientDto> UpdateContactsAsync(int id, ClientUpdateRequest request);
}

public class ClientService(IClientRepository clients) : IClientService
{
    public async Task<PagedResult<ClientDto>> GetPageAsync(string? search, int page, int pageSize)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 50);
        var (items, total) = await clients.PageAsync(search, page, pageSize);
        return new PagedResult<ClientDto>(items.Select(x => x.Client.ToDto(x.Purchases)).ToList(), page, pageSize, total);
    }

    public async Task<ClientDto> GetAsync(int id)
    {
        var client = await clients.FindAsync(id) ?? throw new NotFoundException($"Клиент {id} не найден");
        return client.ToDto(await clients.PurchasesCountAsync(id));
    }

    public async Task<ClientDto> UpdateContactsAsync(int id, ClientUpdateRequest request)
    {
        var client = await clients.FindAsync(id) ?? throw new NotFoundException($"Клиент {id} не найден");
        if (await clients.PhoneExistsAsync(request.Phone, id))
            throw new ConflictException($"Телефон {request.Phone} уже используется");
        client.Phone = request.Phone;
        client.Email = request.Email;
        await clients.SaveChangesAsync();
        return client.ToDto(await clients.PurchasesCountAsync(id));
    }
}
