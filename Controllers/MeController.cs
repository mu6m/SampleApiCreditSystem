using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ApiNet.DTOs;
using ApiNet.Services;

namespace ApiNet.Controllers;

[ApiController, Route("api/me"), Authorize]
public class MeController(IAuthService auth, ICreditService credits) : ControllerBase
{
    private Guid UserId => Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

    [HttpGet]
    public async Task<ActionResult<UserInfo>> GetMe()
    {
        var user = await auth.GetUserAsync(UserId);
        return user == null ? NotFound() : Ok(user);
    }

    [HttpGet("credits")]
    public async Task<ActionResult<CreditBalanceResponse>> GetCredits() =>
        Ok(new CreditBalanceResponse(await credits.GetBalanceAsync(UserId)));

    [HttpGet("transactions")]
    public async Task<ActionResult<List<TransactionResponse>>> GetTransactions() =>
        Ok(await credits.GetTransactionsAsync(UserId));
}
