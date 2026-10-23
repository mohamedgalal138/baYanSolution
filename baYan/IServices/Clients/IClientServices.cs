using baYan.Pages.Client.AddClients;
using baYan.Pages.Client.ClientsIndex;
using baYan.Pages.Client.ViewClients;
using baYan.Pages.Invoice.AddInvoices;
using baYan.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.IServices.Clients
{
    public interface IClientServices
    {
        Task<PageResponse<GetAllClientsDto>> GetAllCliets(int? ClientId);
        Task<string> AddClient(AddClientDto addClientDto);
        Task<int> EditClient(AddClientDto addClientDto);
        Task<Profile> GetClientProfile(int ClientId);
        Task<List<ClientOrSupplierInvoicesDto>> GetClientInvoices(int ClientId , bool UnPaid);
        Task<List<ClientRefundsDto>> GetClientRefunds(int ClientId);
        Task<List<ClientPaymentsDto>> GetClientPayments(int ClientId);
        Task<AddClientDto?> GetbyId (int ClientId);
        Task<ClientAutoComplateDto?> GetbyId(int ClientId , bool Active);
        Task<List<ClientAutoComplateDto?>> GetClientList(string value );

    }
}
