using MediatR;

namespace BarberFlow.Application.Features.Client.BarberShops.Queries.GetClientBarberShops;

public sealed record GetClientBarberShopsQuery(
    string? Search,
    int? LocationSearchId,
    int Page,
    int PageSize) : IRequest<ClientBarberShopPageDto>;
