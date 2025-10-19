using SistemaFacturacion.Application.Interfaces;
using SistemaFacturacion.Domain;

namespace SistemaFacturacion.Application.Services;

public class ClienteService
{
    private readonly IClienteRepository _clienteRepository;

    public ClienteService(IClienteRepository clienteRepository)
    {
        _clienteRepository = clienteRepository;
    }

    public Task<IEnumerable<Cliente>> GetAllClientes()
    {
        return _clienteRepository.GetAllAsync();
    }

    public Task AddCliente(Cliente cliente)
    {
        return _clienteRepository.AddAsync(cliente);
    }

    public Task UpdateCliente(Cliente cliente)
    {
        return _clienteRepository.UpdateAsync(cliente);
    }

    public Task DesactivarCliente(int id)
    {
        return _clienteRepository.DeleteAsync(id);
    }
    public Task<int> GetTotalClientesActivos()
    {
        return _clienteRepository.CountAsync();
    }
}