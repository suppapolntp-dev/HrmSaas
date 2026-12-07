using HrmSaas.Application.Features.Compensation;
using HrmSaas.Infrastructure.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HrmSaas.WebApi.Controllers.v1;

[ApiController]
[Route("api/v1/compensation")]
[Authorize]
public sealed class CompensationController : ControllerBase
{
    private readonly CompensationService _compensationService;

    public CompensationController(CompensationService compensationService)
    {
        _compensationService = compensationService;
    }

    [HttpGet("salary-structures")]
    [RequirePermission("compensation.manage")]
    public async Task<ActionResult<IReadOnlyList<SalaryStructureDto>>> GetSalaryStructures(
        [FromQuery] bool includeInactive = false,
        CancellationToken cancellationToken = default)
    {
        return Ok(await _compensationService.GetSalaryStructuresAsync(includeInactive, cancellationToken));
    }

    [HttpPost("salary-structures")]
    [RequirePermission("compensation.manage")]
    public async Task<ActionResult<SalaryStructureDto>> CreateSalaryStructure(
        [FromBody] CreateSalaryStructureRequest request,
        CancellationToken cancellationToken = default)
    {
        SalaryStructureDto created = await _compensationService.CreateSalaryStructureAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetSalaryStructures), new { id = created.Id }, created);
    }

    [HttpGet("welfare-policies")]
    [RequirePermission("portal.welfare.read")]
    public async Task<ActionResult<IReadOnlyList<WelfarePolicyDto>>> GetWelfarePolicies(
        [FromQuery] bool includeInactive = false,
        CancellationToken cancellationToken = default)
    {
        return Ok(await _compensationService.GetWelfarePoliciesAsync(includeInactive, cancellationToken));
    }

    [HttpPost("welfare-policies")]
    [RequirePermission("compensation.manage")]
    public async Task<ActionResult<WelfarePolicyDto>> CreateWelfarePolicy(
        [FromBody] CreateWelfarePolicyRequest request,
        CancellationToken cancellationToken = default)
    {
        WelfarePolicyDto created = await _compensationService.CreateWelfarePolicyAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetWelfarePolicies), new { id = created.Id }, created);
    }

    [HttpGet("welfare-claims/my")]
    [RequirePermission("portal.welfare.read")]
    public async Task<ActionResult<IReadOnlyList<WelfareClaimDto>>> GetMyWelfareClaims(
        CancellationToken cancellationToken = default)
    {
        return Ok(await _compensationService.GetMyWelfareClaimsAsync(cancellationToken));
    }

    [HttpGet("welfare-claims")]
    [RequirePermission("compensation.manage")]
    public async Task<ActionResult<IReadOnlyList<WelfareClaimDto>>> GetWelfareClaims(
        [FromQuery] string? status,
        CancellationToken cancellationToken = default)
    {
        return Ok(await _compensationService.GetWelfareClaimsAsync(status, cancellationToken));
    }

    [HttpPost("welfare-claims")]
    [RequirePermission("portal.welfare.read")]
    public async Task<ActionResult<WelfareClaimDto>> SubmitWelfareClaim(
        [FromBody] SubmitWelfareClaimRequest request,
        CancellationToken cancellationToken = default)
    {
        WelfareClaimDto created = await _compensationService.SubmitWelfareClaimAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetMyWelfareClaims), new { id = created.Id }, created);
    }

    [HttpPost("welfare-claims/{id:guid}/decide")]
    [RequirePermission("compensation.manage")]
    public async Task<ActionResult<WelfareClaimDto>> DecideWelfareClaim(
        Guid id,
        [FromBody] DecideWelfareClaimRequest request,
        CancellationToken cancellationToken = default)
    {
        return Ok(await _compensationService.DecideWelfareClaimAsync(id, request, cancellationToken));
    }

    [HttpPost("welfare-claims/{id:guid}/mark-paid")]
    [RequirePermission("compensation.manage")]
    public async Task<ActionResult<WelfareClaimDto>> MarkWelfareClaimPaid(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return Ok(await _compensationService.MarkWelfareClaimPaidAsync(id, cancellationToken));
    }

    [HttpGet("insurance-policies")]
    [RequirePermission("compensation.manage")]
    public async Task<ActionResult<IReadOnlyList<GroupInsurancePolicyDto>>> GetInsurancePolicies(
        CancellationToken cancellationToken = default)
    {
        return Ok(await _compensationService.GetInsurancePoliciesAsync(cancellationToken));
    }

    [HttpPost("insurance-policies")]
    [RequirePermission("compensation.manage")]
    public async Task<ActionResult<GroupInsurancePolicyDto>> CreateInsurancePolicy(
        [FromBody] CreateGroupInsurancePolicyRequest request,
        CancellationToken cancellationToken = default)
    {
        GroupInsurancePolicyDto created = await _compensationService.CreateInsurancePolicyAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetInsurancePolicies), new { id = created.Id }, created);
    }

    [HttpGet("insurance-members")]
    [RequirePermission("compensation.manage")]
    public async Task<ActionResult<IReadOnlyList<GroupInsuranceMemberDto>>> GetInsuranceMembers(
        [FromQuery] Guid? policyId,
        CancellationToken cancellationToken = default)
    {
        return Ok(await _compensationService.GetInsuranceMembersAsync(policyId, cancellationToken));
    }

    [HttpPost("insurance-members")]
    [RequirePermission("compensation.manage")]
    public async Task<ActionResult<GroupInsuranceMemberDto>> EnrollInsuranceMember(
        [FromBody] EnrollInsuranceMemberRequest request,
        CancellationToken cancellationToken = default)
    {
        GroupInsuranceMemberDto created = await _compensationService.EnrollInsuranceMemberAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetInsuranceMembers), new { id = created.Id }, created);
    }

    [HttpPost("insurance-members/{id:guid}/terminate")]
    [RequirePermission("compensation.manage")]
    public async Task<ActionResult<GroupInsuranceMemberDto>> TerminateInsuranceMember(
        Guid id,
        [FromBody] TerminateInsuranceMemberRequest request,
        CancellationToken cancellationToken = default)
    {
        return Ok(await _compensationService.TerminateInsuranceMemberAsync(id, request, cancellationToken));
    }

    [HttpGet("loans/my")]
    [RequirePermission("portal.welfare.read")]
    public async Task<ActionResult<IReadOnlyList<EmployeeLoanDto>>> GetMyLoans(
        CancellationToken cancellationToken = default)
    {
        return Ok(await _compensationService.GetMyLoansAsync(cancellationToken));
    }

    [HttpGet("loans")]
    [RequirePermission("compensation.manage")]
    public async Task<ActionResult<IReadOnlyList<EmployeeLoanDto>>> GetLoans(
        [FromQuery] string? status,
        CancellationToken cancellationToken = default)
    {
        return Ok(await _compensationService.GetLoansAsync(status, cancellationToken));
    }

    [HttpPost("loans")]
    [RequirePermission("portal.welfare.read")]
    public async Task<ActionResult<EmployeeLoanDto>> RequestLoan(
        [FromBody] RequestEmployeeLoanRequest request,
        CancellationToken cancellationToken = default)
    {
        EmployeeLoanDto created = await _compensationService.RequestLoanAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetMyLoans), new { id = created.Id }, created);
    }

    [HttpPost("loans/{id:guid}/decide")]
    [RequirePermission("compensation.manage")]
    public async Task<ActionResult<EmployeeLoanDto>> DecideLoan(
        Guid id,
        [FromBody] DecideEmployeeLoanRequest request,
        CancellationToken cancellationToken = default)
    {
        return Ok(await _compensationService.DecideLoanAsync(id, request, cancellationToken));
    }
}
