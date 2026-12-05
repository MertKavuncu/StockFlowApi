using StockFlowApi.Models;

namespace StockFlowApi.Services
{
    public interface ITokenService
    {
        string CreateToken(User user);
    }
}
