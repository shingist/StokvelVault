using Microsoft.AspNetCore.Mvc;
using StokvelVault.Application.DTOs;
using StokvelVault.Application.Interfaces;
using StokvelVault.Application.Services;

namespace StokvelVault.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StokvelGroupsController : ControllerBase
{
    private readonly StokvelLedgerService _ledgerService;

    public StokvelGroupsController(StokvelLedgerService ledgerService)
    {
        _ledgerService = ledgerService;
    }

    [HttpGet]
    public ActionResult<IReadOnlyList<GroupDetailsDto>> GetGroups()
    {
        return Ok(_ledgerService.GetAllGroups());
    }

    [HttpGet("{groupId:guid}")]
    public ActionResult<GroupDetailsDto> GetGroup(Guid groupId)
    {
        var group = _ledgerService.GetGroupById(groupId);
        return group is null ? NotFound() : Ok(group);
    }

    [HttpPost]
    public async Task<ActionResult<GroupDetailsDto>> CreateGroup([FromBody] CreateGroupRequest request, CancellationToken ct)
    {
        try
        {
            var created = await _ledgerService.CreateGroupAsync(request, ct);
            return CreatedAtAction(nameof(GetGroup), new { groupId = created.Id }, created);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPost("{groupId:guid}/members")]
    public async Task<ActionResult<MemberSummaryDto>> AddMember(Guid groupId, [FromBody] AddMemberRequest request, CancellationToken ct)
    {
        try
        {
            var member = await _ledgerService.AddMemberAsync(groupId, request, ct);
            return Ok(member);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { error = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpGet("{groupId:guid}/contributions")]
    public ActionResult<IReadOnlyList<ContributionDto>> GetContributions(Guid groupId)
    {
        return Ok(_ledgerService.GetGroupContributions(groupId));
    }

    [HttpPost("{groupId:guid}/contributions")]
    public async Task<ActionResult<ContributionDto>> LogContribution(Guid groupId, [FromBody] LogContributionRequest request, CancellationToken ct)
    {
        try
        {
            var contribution = await _ledgerService.LogContributionAsync(groupId, request, ct);
            return Ok(contribution);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { error = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPost("contributions/{contributionId:guid}/reconcile")]
    public async Task<ActionResult<ContributionDto>> ReconcileContribution(
        Guid contributionId,
        [FromBody] ReconcileReceiptRequest request,
        CancellationToken ct)
    {
        try
        {
            var result = await _ledgerService.ReconcileContributionAsync(contributionId, request.ExtractedAmountZar, ct);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { error = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpGet("{groupId:guid}/statement")]
    public IActionResult DownloadStatement(Guid groupId, [FromServices] IStatementGenerator statementGenerator)
    {
        var group = _ledgerService.GetGroupById(groupId);
        if (group is null)
            return NotFound(new { error = $"Stokvel group {groupId} was not found." });

        var entries = _ledgerService.GetGroupLedgerEntries(groupId);
        var pdfBytes = statementGenerator.GenerateGroupStatementPdf(group, entries);

        var safeFileName = $"{group.Name.Replace(" ", "_")}_Statement.pdf";
        return File(pdfBytes, "application/pdf", safeFileName);
    }
}
