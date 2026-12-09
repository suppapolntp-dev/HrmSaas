using System.Security.Cryptography;
using System.Text;
using HrmSaas.Application.Common.Exceptions;
using HrmSaas.Application.Common.Interfaces;
using HrmSaas.Domain.Employees;
using HrmSaas.Domain.Helpdesk;
using Microsoft.EntityFrameworkCore;

namespace HrmSaas.Application.Features.Helpdesk;

public interface IHelpdeskService
{
    Task<IReadOnlyList<HrSlaPolicyDto>> GetSlaPoliciesAsync(bool includeInactive, CancellationToken cancellationToken = default);
    Task<HrSlaPolicyDto> CreateSlaPolicyAsync(CreateHrSlaPolicyRequest request, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<HrTicketDto>> GetTicketsAsync(string? status, string? category, bool mineOnly, CancellationToken cancellationToken = default);
    Task<HrTicketDto> CreateTicketAsync(CreateHrTicketRequest request, CancellationToken cancellationToken = default);
    Task<HrTicketDto> AssignTicketAsync(Guid id, AssignHrTicketRequest request, CancellationToken cancellationToken = default);
    Task<HrTicketDto> UpdateTicketStatusAsync(Guid id, UpdateHrTicketStatusRequest request, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<HrTicketCommentDto>> GetTicketCommentsAsync(Guid ticketId, bool includeInternal, CancellationToken cancellationToken = default);
    Task<HrTicketCommentDto> AddTicketCommentAsync(Guid ticketId, AddHrTicketCommentRequest request, bool allowInternalNote, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<KnowledgeArticleDto>> GetKnowledgeArticlesAsync(bool publishedOnly, string? category, CancellationToken cancellationToken = default);
    Task<KnowledgeArticleDto> GetKnowledgeArticleByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<KnowledgeArticleDto> CreateKnowledgeArticleAsync(CreateKnowledgeArticleRequest request, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<GeneratedHrLetterDto>> GetHrLettersAsync(bool mineOnly, CancellationToken cancellationToken = default);
    Task<GeneratedHrLetterDto> GenerateHrLetterAsync(GenerateHrLetterRequest request, bool canManage, CancellationToken cancellationToken = default);
    Task<GeneratedHrLetterDto> IssueHrLetterAsync(Guid id, CancellationToken cancellationToken = default);
    Task<GeneratedHrLetterDto> RevokeHrLetterAsync(Guid id, CancellationToken cancellationToken = default);
}

public sealed class HelpdeskService : IHelpdeskService
{
    private readonly IAppDbContext _dbContext;
    private readonly ITenantContext _tenantContext;

    public HelpdeskService(IAppDbContext dbContext, ITenantContext tenantContext)
    {
        _dbContext = dbContext;
        _tenantContext = tenantContext;
    }

    public async Task<IReadOnlyList<HrSlaPolicyDto>> GetSlaPoliciesAsync(
        bool includeInactive,
        CancellationToken cancellationToken = default)
    {
        IQueryable<HrSlaPolicy> query = _dbContext.HrSlaPolicies.AsNoTracking();
        if (!includeInactive)
        {
            query = query.Where(x => x.IsActive);
        }

        return await query
            .OrderBy(x => x.Category)
            .ThenBy(x => x.Priority)
            .Select(x => new HrSlaPolicyDto(
                x.Id,
                x.Code,
                x.Name,
                x.Category,
                x.Priority,
                x.FirstResponseHours,
                x.ResolutionHours,
                x.IsActive))
            .ToListAsync(cancellationToken);
    }

    public async Task<HrSlaPolicyDto> CreateSlaPolicyAsync(
        CreateHrSlaPolicyRequest request,
        CancellationToken cancellationToken = default)
    {
        (Guid tenantId, Guid companyId) = RequireTenantAndCompany();
        string normalizedCode = request.Code.Trim().ToUpperInvariant();

        bool duplicate = await _dbContext.HrSlaPolicies
            .AnyAsync(x => x.Code == normalizedCode, cancellationToken);
        if (duplicate)
        {
            throw new ConflictException($"SLA policy code '{normalizedCode}' already exists.");
        }

        var policy = HrSlaPolicy.Create(
            tenantId,
            companyId,
            normalizedCode,
            request.Name,
            request.Category,
            request.Priority,
            request.FirstResponseHours,
            request.ResolutionHours,
            request.IsActive);

        _dbContext.HrSlaPolicies.Add(policy);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new HrSlaPolicyDto(
            policy.Id,
            policy.Code,
            policy.Name,
            policy.Category,
            policy.Priority,
            policy.FirstResponseHours,
            policy.ResolutionHours,
            policy.IsActive);
    }

    public async Task<IReadOnlyList<HrTicketDto>> GetTicketsAsync(
        string? status,
        string? category,
        bool mineOnly,
        CancellationToken cancellationToken = default)
    {
        Guid? currentEmployeeId = null;
        if (mineOnly)
        {
            Employee currentEmployee = await RequireCurrentEmployeeAsync(cancellationToken);
            currentEmployeeId = currentEmployee.Id;
        }

        return await QueryTicketsAsync(currentEmployeeId, status, category, cancellationToken);
    }

    public async Task<HrTicketDto> CreateTicketAsync(
        CreateHrTicketRequest request,
        CancellationToken cancellationToken = default)
    {
        (Guid tenantId, Guid companyId) = RequireTenantAndCompany();
        Employee requester = await RequireCurrentEmployeeAsync(cancellationToken);

        string normalizedCategory = request.Category.Trim().ToUpperInvariant();
        string normalizedPriority = request.Priority.Trim().ToUpperInvariant();
        DateTimeOffset utcNow = DateTimeOffset.UtcNow;

        HrSlaPolicy? slaPolicy = await _dbContext.HrSlaPolicies
            .AsNoTracking()
            .Where(x => x.IsActive && x.Category == normalizedCategory && x.Priority == normalizedPriority)
            .FirstOrDefaultAsync(cancellationToken);

        if (slaPolicy is null)
        {
            slaPolicy = await _dbContext.HrSlaPolicies
                .AsNoTracking()
                .Where(x => x.IsActive && x.Category == normalizedCategory)
                .FirstOrDefaultAsync(cancellationToken);
        }

        DateTimeOffset? slaDueAt = slaPolicy is not null
            ? utcNow.AddHours(slaPolicy.ResolutionHours)
            : null;

        string ticketNumber = $"HD-{utcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..4].ToUpperInvariant()}";

        var ticket = HrTicket.Create(
            tenantId,
            companyId,
            ticketNumber,
            requester.Id,
            normalizedCategory,
            normalizedPriority,
            request.Subject,
            request.Description,
            slaPolicy?.Id,
            slaDueAt);

        _dbContext.HrTickets.Add(ticket);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new HrTicketDto(
            ticket.Id,
            ticket.TicketNumber,
            ticket.RequesterEmployeeId,
            requester.EmployeeCode,
            $"{requester.FirstName} {requester.LastName}",
            ticket.AssignedToEmployeeId,
            null,
            ticket.SlaPolicyId,
            slaPolicy?.Name,
            ticket.Category,
            ticket.Priority,
            ticket.Subject,
            ticket.Description,
            ticket.Status,
            ticket.SlaDueAt,
            ticket.FirstRespondedAt,
            ticket.ResolvedAt,
            ticket.CreatedAt);
    }

    public async Task<HrTicketDto> AssignTicketAsync(
        Guid id,
        AssignHrTicketRequest request,
        CancellationToken cancellationToken = default)
    {
        var ticket = await _dbContext.HrTickets
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (ticket is null)
        {
            throw new NotFoundException("HR ticket not found.");
        }

        Guid assigneeId;
        if (request.AssigneeEmployeeId.HasValue)
        {
            bool exists = await _dbContext.Employees
                .AnyAsync(x => x.Id == request.AssigneeEmployeeId.Value, cancellationToken);
            if (!exists)
            {
                throw new NotFoundException("Assignee employee not found.");
            }
            assigneeId = request.AssigneeEmployeeId.Value;
        }
        else
        {
            Employee currentEmployee = await RequireCurrentEmployeeAsync(cancellationToken);
            assigneeId = currentEmployee.Id;
        }

        ticket.Assign(assigneeId, DateTimeOffset.UtcNow);
        await _dbContext.SaveChangesAsync(cancellationToken);

        IReadOnlyList<HrTicketDto> list = await QueryTicketByIdAsync(ticket.Id, cancellationToken);
        return list[0];
    }

    public async Task<HrTicketDto> UpdateTicketStatusAsync(
        Guid id,
        UpdateHrTicketStatusRequest request,
        CancellationToken cancellationToken = default)
    {
        var ticket = await _dbContext.HrTickets
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (ticket is null)
        {
            throw new NotFoundException("HR ticket not found.");
        }

        string normalizedStatus = request.Status.Trim().ToUpperInvariant();
        DateTimeOffset utcNow = DateTimeOffset.UtcNow;

        if (normalizedStatus == HrTicketStatus.Resolved)
        {
            ticket.Resolve(utcNow);
        }
        else if (normalizedStatus == HrTicketStatus.Closed)
        {
            ticket.Close(utcNow);
        }
        else
        {
            throw new ValidationAppException(new Dictionary<string, string[]>
            {
                ["status"] = [$"Unsupported ticket status transition '{normalizedStatus}'. Use RESOLVED or CLOSED."]
            });
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        IReadOnlyList<HrTicketDto> list = await QueryTicketByIdAsync(ticket.Id, cancellationToken);
        return list[0];
    }

    public async Task<IReadOnlyList<HrTicketCommentDto>> GetTicketCommentsAsync(
        Guid ticketId,
        bool includeInternal,
        CancellationToken cancellationToken = default)
    {
        bool exists = await _dbContext.HrTickets.AnyAsync(x => x.Id == ticketId, cancellationToken);
        if (!exists)
        {
            throw new NotFoundException("HR ticket not found.");
        }

        var query = from c in _dbContext.HrTicketComments.AsNoTracking()
                    join e in _dbContext.Employees.AsNoTracking() on c.AuthorEmployeeId equals e.Id
                    where c.TicketId == ticketId
                    select new { Comment = c, Author = e };

        if (!includeInternal)
        {
            query = query.Where(x => !x.Comment.IsInternalNote);
        }

        return await query
            .OrderBy(x => x.Comment.PostedAt)
            .Select(x => new HrTicketCommentDto(
                x.Comment.Id,
                x.Comment.TicketId,
                x.Comment.AuthorEmployeeId,
                x.Author.FirstName + " " + x.Author.LastName,
                x.Comment.CommentText,
                x.Comment.IsInternalNote,
                x.Comment.PostedAt))
            .ToListAsync(cancellationToken);
    }

    public async Task<HrTicketCommentDto> AddTicketCommentAsync(
        Guid ticketId,
        AddHrTicketCommentRequest request,
        bool allowInternalNote,
        CancellationToken cancellationToken = default)
    {
        (Guid tenantId, Guid companyId) = RequireTenantAndCompany();
        Employee author = await RequireCurrentEmployeeAsync(cancellationToken);

        bool ticketExists = await _dbContext.HrTickets.AnyAsync(x => x.Id == ticketId, cancellationToken);
        if (!ticketExists)
        {
            throw new NotFoundException("HR ticket not found.");
        }

        bool isInternal = allowInternalNote && request.IsInternalNote;
        var comment = HrTicketComment.Create(
            tenantId,
            companyId,
            ticketId,
            author.Id,
            request.CommentText,
            isInternal,
            DateTimeOffset.UtcNow);

        _dbContext.HrTicketComments.Add(comment);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new HrTicketCommentDto(
            comment.Id,
            comment.TicketId,
            comment.AuthorEmployeeId,
            $"{author.FirstName} {author.LastName}",
            comment.CommentText,
            comment.IsInternalNote,
            comment.PostedAt);
    }

    public async Task<IReadOnlyList<KnowledgeArticleDto>> GetKnowledgeArticlesAsync(
        bool publishedOnly,
        string? category,
        CancellationToken cancellationToken = default)
    {
        IQueryable<KnowledgeArticle> query = _dbContext.KnowledgeArticles.AsNoTracking();
        if (publishedOnly)
        {
            query = query.Where(x => x.IsPublished);
        }

        if (!string.IsNullOrWhiteSpace(category))
        {
            string normalizedCategory = category.Trim().ToUpperInvariant();
            query = query.Where(x => x.Category == normalizedCategory);
        }

        return await query
            .OrderByDescending(x => x.PublishedAt ?? x.CreatedAt)
            .Select(x => new KnowledgeArticleDto(
                x.Id,
                x.Code,
                x.Category,
                x.Title,
                x.Summary,
                x.ContentMarkdown,
                x.IsPublished,
                x.PublishedAt,
                x.ViewCount))
            .ToListAsync(cancellationToken);
    }

    public async Task<KnowledgeArticleDto> GetKnowledgeArticleByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var article = await _dbContext.KnowledgeArticles
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (article is null)
        {
            throw new NotFoundException("Knowledge article not found.");
        }

        article.IncrementViews();
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new KnowledgeArticleDto(
            article.Id,
            article.Code,
            article.Category,
            article.Title,
            article.Summary,
            article.ContentMarkdown,
            article.IsPublished,
            article.PublishedAt,
            article.ViewCount);
    }

    public async Task<KnowledgeArticleDto> CreateKnowledgeArticleAsync(
        CreateKnowledgeArticleRequest request,
        CancellationToken cancellationToken = default)
    {
        (Guid tenantId, Guid companyId) = RequireTenantAndCompany();
        string normalizedCode = request.Code.Trim().ToUpperInvariant();

        bool duplicate = await _dbContext.KnowledgeArticles
            .AnyAsync(x => x.Code == normalizedCode, cancellationToken);
        if (duplicate)
        {
            throw new ConflictException($"Knowledge article code '{normalizedCode}' already exists.");
        }

        var article = KnowledgeArticle.Create(
            tenantId,
            companyId,
            normalizedCode,
            request.Category,
            request.Title,
            request.Summary,
            request.ContentMarkdown,
            request.IsPublished,
            request.IsPublished ? DateTimeOffset.UtcNow : null);

        _dbContext.KnowledgeArticles.Add(article);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new KnowledgeArticleDto(
            article.Id,
            article.Code,
            article.Category,
            article.Title,
            article.Summary,
            article.ContentMarkdown,
            article.IsPublished,
            article.PublishedAt,
            article.ViewCount);
    }

    public async Task<IReadOnlyList<GeneratedHrLetterDto>> GetHrLettersAsync(
        bool mineOnly,
        CancellationToken cancellationToken = default)
    {
        Guid? targetEmployeeId = null;
        if (mineOnly)
        {
            Employee currentEmployee = await RequireCurrentEmployeeAsync(cancellationToken);
            targetEmployeeId = currentEmployee.Id;
        }

        return await QueryLettersAsync(targetEmployeeId, null, cancellationToken);
    }

    public async Task<GeneratedHrLetterDto> GenerateHrLetterAsync(
        GenerateHrLetterRequest request,
        bool canManage,
        CancellationToken cancellationToken = default)
    {
        (Guid tenantId, Guid companyId) = RequireTenantAndCompany();
        Employee currentEmployee = await RequireCurrentEmployeeAsync(cancellationToken);

        Guid targetEmployeeId = canManage && request.EmployeeId.HasValue
            ? request.EmployeeId.Value
            : currentEmployee.Id;

        Employee? targetEmployee = await _dbContext.Employees
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == targetEmployeeId, cancellationToken);
        if (targetEmployee is null)
        {
            throw new NotFoundException("Target employee not found.");
        }

        DateTimeOffset utcNow = DateTimeOffset.UtcNow;
        string letterNumber = $"LTR-{utcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..4].ToUpperInvariant()}";

        var letter = GeneratedHrLetter.Create(
            tenantId,
            companyId,
            letterNumber,
            targetEmployee.Id,
            request.LetterType,
            request.Purpose,
            request.LanguageCode);

        if (canManage && request.AutoIssue)
        {
            string signatureHash = ComputeSignatureHash(letter.LetterNumber, targetEmployee.EmployeeCode, utcNow);
            letter.Issue(currentEmployee.Id, signatureHash, utcNow);
        }

        _dbContext.GeneratedHrLetters.Add(letter);
        await _dbContext.SaveChangesAsync(cancellationToken);

        IReadOnlyList<GeneratedHrLetterDto> result = await QueryLettersAsync(null, letter.Id, cancellationToken);
        return result[0];
    }

    public async Task<GeneratedHrLetterDto> IssueHrLetterAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        Employee issuer = await RequireCurrentEmployeeAsync(cancellationToken);
        var letter = await _dbContext.GeneratedHrLetters
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (letter is null)
        {
            throw new NotFoundException("HR letter not found.");
        }

        Employee employee = await _dbContext.Employees
            .AsNoTracking()
            .FirstAsync(x => x.Id == letter.EmployeeId, cancellationToken);

        DateTimeOffset utcNow = DateTimeOffset.UtcNow;
        string signatureHash = ComputeSignatureHash(letter.LetterNumber, employee.EmployeeCode, utcNow);
        letter.Issue(issuer.Id, signatureHash, utcNow);

        await _dbContext.SaveChangesAsync(cancellationToken);

        IReadOnlyList<GeneratedHrLetterDto> result = await QueryLettersAsync(null, letter.Id, cancellationToken);
        return result[0];
    }

    public async Task<GeneratedHrLetterDto> RevokeHrLetterAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var letter = await _dbContext.GeneratedHrLetters
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (letter is null)
        {
            throw new NotFoundException("HR letter not found.");
        }

        letter.Revoke(DateTimeOffset.UtcNow);
        await _dbContext.SaveChangesAsync(cancellationToken);

        IReadOnlyList<GeneratedHrLetterDto> result = await QueryLettersAsync(null, letter.Id, cancellationToken);
        return result[0];
    }

    private async Task<IReadOnlyList<HrTicketDto>> QueryTicketsAsync(
        Guid? requesterEmployeeId,
        string? status,
        string? category,
        CancellationToken cancellationToken)
    {
        var query = from t in _dbContext.HrTickets.AsNoTracking()
                    join req in _dbContext.Employees.AsNoTracking() on t.RequesterEmployeeId equals req.Id
                    join asn in _dbContext.Employees.AsNoTracking() on t.AssignedToEmployeeId equals asn.Id into asnJoin
                    from assignee in asnJoin.DefaultIfEmpty()
                    join sla in _dbContext.HrSlaPolicies.AsNoTracking() on t.SlaPolicyId equals sla.Id into slaJoin
                    from policy in slaJoin.DefaultIfEmpty()
                    select new { Ticket = t, Requester = req, Assignee = assignee, Policy = policy };

        if (requesterEmployeeId.HasValue)
        {
            query = query.Where(x => x.Ticket.RequesterEmployeeId == requesterEmployeeId.Value);
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            string normalizedStatus = status.Trim().ToUpperInvariant();
            query = query.Where(x => x.Ticket.Status == normalizedStatus);
        }

        if (!string.IsNullOrWhiteSpace(category))
        {
            string normalizedCategory = category.Trim().ToUpperInvariant();
            query = query.Where(x => x.Ticket.Category == normalizedCategory);
        }

        return await query
            .OrderByDescending(x => x.Ticket.CreatedAt)
            .Select(x => new HrTicketDto(
                x.Ticket.Id,
                x.Ticket.TicketNumber,
                x.Ticket.RequesterEmployeeId,
                x.Requester.EmployeeCode,
                x.Requester.FirstName + " " + x.Requester.LastName,
                x.Ticket.AssignedToEmployeeId,
                x.Assignee != null ? x.Assignee.FirstName + " " + x.Assignee.LastName : null,
                x.Ticket.SlaPolicyId,
                x.Policy != null ? x.Policy.Name : null,
                x.Ticket.Category,
                x.Ticket.Priority,
                x.Ticket.Subject,
                x.Ticket.Description,
                x.Ticket.Status,
                x.Ticket.SlaDueAt,
                x.Ticket.FirstRespondedAt,
                x.Ticket.ResolvedAt,
                x.Ticket.CreatedAt))
            .ToListAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<HrTicketDto>> QueryTicketByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var query = from t in _dbContext.HrTickets.AsNoTracking()
                    join req in _dbContext.Employees.AsNoTracking() on t.RequesterEmployeeId equals req.Id
                    join asn in _dbContext.Employees.AsNoTracking() on t.AssignedToEmployeeId equals asn.Id into asnJoin
                    from assignee in asnJoin.DefaultIfEmpty()
                    join sla in _dbContext.HrSlaPolicies.AsNoTracking() on t.SlaPolicyId equals sla.Id into slaJoin
                    from policy in slaJoin.DefaultIfEmpty()
                    where t.Id == id
                    select new HrTicketDto(
                        t.Id,
                        t.TicketNumber,
                        t.RequesterEmployeeId,
                        req.EmployeeCode,
                        req.FirstName + " " + req.LastName,
                        t.AssignedToEmployeeId,
                        assignee != null ? assignee.FirstName + " " + assignee.LastName : null,
                        t.SlaPolicyId,
                        policy != null ? policy.Name : null,
                        t.Category,
                        t.Priority,
                        t.Subject,
                        t.Description,
                        t.Status,
                        t.SlaDueAt,
                        t.FirstRespondedAt,
                        t.ResolvedAt,
                        t.CreatedAt);

        return await query.ToListAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<GeneratedHrLetterDto>> QueryLettersAsync(
        Guid? employeeId,
        Guid? letterId,
        CancellationToken cancellationToken)
    {
        var query = from l in _dbContext.GeneratedHrLetters.AsNoTracking()
                    join emp in _dbContext.Employees.AsNoTracking() on l.EmployeeId equals emp.Id
                    join iss in _dbContext.Employees.AsNoTracking() on l.IssuedByEmployeeId equals iss.Id into issJoin
                    from issuer in issJoin.DefaultIfEmpty()
                    select new { Letter = l, Employee = emp, Issuer = issuer };

        if (employeeId.HasValue)
        {
            query = query.Where(x => x.Letter.EmployeeId == employeeId.Value);
        }

        if (letterId.HasValue)
        {
            query = query.Where(x => x.Letter.Id == letterId.Value);
        }

        return await query
            .OrderByDescending(x => x.Letter.CreatedAt)
            .Select(x => new GeneratedHrLetterDto(
                x.Letter.Id,
                x.Letter.LetterNumber,
                x.Letter.EmployeeId,
                x.Employee.EmployeeCode,
                x.Employee.FirstName + " " + x.Employee.LastName,
                x.Employee.HireDate,
                x.Letter.LetterType,
                x.Letter.Purpose,
                x.Letter.LanguageCode,
                x.Letter.Status,
                x.Letter.IssuedByEmployeeId,
                x.Issuer != null ? x.Issuer.FirstName + " " + x.Issuer.LastName : null,
                x.Letter.IssuedAt,
                x.Letter.SignatureHash))
            .ToListAsync(cancellationToken);
    }

    private static string ComputeSignatureHash(string letterNumber, string employeeCode, DateTimeOffset utcNow)
    {
        byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes($"{letterNumber}:{employeeCode}:{utcNow:O}"));
        return Convert.ToHexString(bytes)[..16];
    }

    private (Guid TenantId, Guid CompanyId) RequireTenantAndCompany()
    {
        if (!_tenantContext.TenantId.HasValue || !_tenantContext.ActiveCompanyId.HasValue)
        {
            throw new UnauthorizedException("Active tenant and company context are required.");
        }

        return (_tenantContext.TenantId.Value, _tenantContext.ActiveCompanyId.Value);
    }

    private async Task<Employee> RequireCurrentEmployeeAsync(CancellationToken cancellationToken)
    {
        Guid userId = _tenantContext.CurrentUserId
            ?? throw new UnauthorizedException("Authenticated user context is required.");

        Employee? employee = await _dbContext.Employees
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.UserId == userId, cancellationToken);

        return employee ?? throw new NotFoundException("Employee profile for current user was not found.");
    }
}
