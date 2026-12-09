using Microsoft.AspNetCore.Mvc;
using Stripe.Payments.Platform.U1234567.Merchants.Application.QueryServices;
using Stripe.Payments.Platform.U1234567.Merchants.Domain.Model.Queries;
using Stripe.Payments.Platform.U1234567.Merchants.Interfaces.Rest.Resources;
using Stripe.Payments.Platform.U1234567.Merchants.Interfaces.Rest.Transform;

namespace Stripe.Payments.Platform.U1234567.Merchants.Interfaces.Rest;

/// <summary>
/// Provides access to merchant accounts.
/// </summary>
[ApiController]
[Route("api/v1/accounts")]
[Produces("application/json")]
[Tags("Accounts")]
public class AccountsController(IAccountQueryService accountQueryService)
    : ControllerBase
{
    /// <summary>
    /// Retrieves all merchant accounts.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<AccountResource>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllAccounts(CancellationToken cancellationToken)
    {
        var query = new GetAllAccountsQuery();

        var accounts = await accountQueryService.Handle(query, cancellationToken);

        var resources = accounts.Select(
            AccountResourceFromEntityAssembler.ToResourceFromEntity);

        return Ok(resources);
    }
}