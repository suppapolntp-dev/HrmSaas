using System.Text.Json;
using HrmSaas.Application.Common.Exceptions;
using HrmSaas.Application.Common.Interfaces;
using HrmSaas.Domain.Common;
using HrmSaas.Domain.Employees;
using HrmSaas.Domain.Recruitment;
using Microsoft.EntityFrameworkCore;

namespace HrmSaas.Application.Features.Recruitment;

public sealed class RecruitmentExtendedService
{
    private readonly IAppDbContext _dbContext;
    private readonly ITenantContext _tenantContext;

    public RecruitmentExtendedService(IAppDbContext dbContext, ITenantContext tenantContext)
    {
        _dbContext = dbContext;
        _tenantContext = tenantContext;
    }

    public async Task<IReadOnlyList<HeadcountRequisitionDto>> GetRequisitionsAsync(
        string? status,
        CancellationToken cancellationToken = default)
    {
        var query = from r in _dbContext.HeadcountRequisitions.AsNoTracking()
                    join d in _dbContext.Departments.AsNoTracking() on r.DepartmentId equals d.Id
                    join p in _dbContext.Positions.AsNoTracking() on r.PositionId equals p.Id
                    join e in _dbContext.Employees.AsNoTracking() on r.RequestedByEmployeeId equals e.Id
                    select new { Req = r, Dept = d, Pos = p, Emp = e };

        if (!string.IsNullOrWhiteSpace(status))
        {
            string normalized = status.Trim().ToUpperInvariant();
            query = query.Where(x => x.Req.Status == normalized);
        }

        return await query
            .OrderByDescending(x => x.Req.CreatedAt)
            .Select(x => new HeadcountRequisitionDto(
                x.Req.Id,
                x.Req.RequisitionNumber,
                x.Req.DepartmentId,
                x.Dept.Name,
                x.Req.PositionId,
                x.Pos.Title,
                x.Req.RequestedByEmployeeId,
                x.Emp.FirstName + " " + x.Emp.LastName,
                x.Req.HeadcountCount,
                x.Req.EmploymentType,
                x.Req.Justification,
                x.Req.TargetStartDate,
                x.Req.Status,
                x.Req.ApprovedAt,
                x.Req.RejectionReason))
            .ToListAsync(cancellationToken);
    }

    public async Task<HeadcountRequisitionDto> CreateRequisitionAsync(
        CreateHeadcountRequisitionRequest request,
        CancellationToken cancellationToken = default)
    {
        (Guid tenantId, Guid companyId) = RequireTenantAndCompany();
        Employee requester = await RequireCurrentEmployeeAsync(cancellationToken);

        string number = $"REQ-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..5].ToUpperInvariant()}";

        var entity = HeadcountRequisition.Create(
            tenantId,
            companyId,
            number,
            request.DepartmentId,
            request.PositionId,
            requester.Id,
            request.HeadcountCount,
            request.EmploymentType,
            request.Justification,
            request.TargetStartDate,
            request.SubmitImmediately);

        _dbContext.HeadcountRequisitions.Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var items = await GetRequisitionsAsync(null, cancellationToken);
        return items.First(x => x.Id == entity.Id);
    }

    public async Task<HeadcountRequisitionDto> DecideRequisitionAsync(
        Guid id,
        DecideHeadcountRequisitionRequest request,
        CancellationToken cancellationToken = default)
    {
        Employee approver = await RequireCurrentEmployeeAsync(cancellationToken);
        HeadcountRequisition entity = await _dbContext.HeadcountRequisitions
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken)
            ?? throw new NotFoundException("Headcount requisition not found.");

        DateTimeOffset now = DateTimeOffset.UtcNow;
        Result result = request.Approve
            ? entity.Approve(approver.Id, now)
            : entity.Reject(approver.Id, request.RejectionReason, now);

        if (result.IsFailure)
        {
            throw new ConflictException(result.Error.Message);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        var items = await GetRequisitionsAsync(null, cancellationToken);
        return items.First(x => x.Id == entity.Id);
    }

    public async Task<IReadOnlyList<InterviewScheduleDto>> GetInterviewsAsync(
        Guid? jobApplicationId,
        CancellationToken cancellationToken = default)
    {
        var query = from s in _dbContext.InterviewSchedules.AsNoTracking()
                    join a in _dbContext.JobApplications.AsNoTracking() on s.JobApplicationId equals a.Id
                    select new { Schedule = s, Application = a };

        if (jobApplicationId.HasValue)
        {
            query = query.Where(x => x.Schedule.JobApplicationId == jobApplicationId.Value);
        }

        var schedules = await query
            .OrderByDescending(x => x.Schedule.ScheduledAtUtc)
            .ToListAsync(cancellationToken);

        List<Guid> scheduleIds = schedules.Select(x => x.Schedule.Id).ToList();

        var scorecards = await (from sc in _dbContext.InterviewScorecards.AsNoTracking()
                                join emp in _dbContext.Employees.AsNoTracking() on sc.InterviewerEmployeeId equals emp.Id
                                where scheduleIds.Contains(sc.InterviewScheduleId)
                                select new InterviewScorecardDto(
                                    sc.Id,
                                    sc.InterviewScheduleId,
                                    sc.InterviewerEmployeeId,
                                    emp.FirstName + " " + emp.LastName,
                                    sc.TechnicalScore,
                                    sc.CommunicationScore,
                                    sc.CultureFitScore,
                                    sc.OverallRecommendation,
                                    sc.Comments,
                                    sc.SubmittedAtUtc))
            .ToListAsync(cancellationToken);

        var scorecardsBySchedule = scorecards.GroupBy(x => x.InterviewScheduleId)
            .ToDictionary(g => g.Key, g => (IReadOnlyList<InterviewScorecardDto>)g.ToList());

        var result = new List<InterviewScheduleDto>(schedules.Count);
        foreach (var item in schedules)
        {
            IReadOnlyList<Guid> interviewerIds = ParseGuidArray(item.Schedule.InterviewerEmployeeIdsJson);
            IReadOnlyList<InterviewScorecardDto> itemScorecards = scorecardsBySchedule.TryGetValue(item.Schedule.Id, out var list)
                ? list
                : [];

            result.Add(new InterviewScheduleDto(
                item.Schedule.Id,
                item.Schedule.JobApplicationId,
                item.Application.CandidateFullName,
                item.Application.Email,
                item.Schedule.RoundNumber,
                item.Schedule.Type,
                item.Schedule.ScheduledAtUtc,
                item.Schedule.DurationMinutes,
                item.Schedule.LocationOrLink,
                interviewerIds,
                item.Schedule.Status,
                item.Schedule.Notes,
                itemScorecards));
        }

        return result;
    }

    public async Task<InterviewScheduleDto> ScheduleInterviewAsync(
        CreateInterviewScheduleRequest request,
        CancellationToken cancellationToken = default)
    {
        (Guid tenantId, Guid companyId) = RequireTenantAndCompany();

        bool applicationExists = await _dbContext.JobApplications
            .AnyAsync(x => x.Id == request.JobApplicationId, cancellationToken);
        if (!applicationExists)
        {
            throw new NotFoundException("Job application not found.");
        }

        string jsonIds = JsonSerializer.Serialize(request.InterviewerEmployeeIds ?? []);
        var schedule = InterviewSchedule.Create(
            tenantId,
            companyId,
            request.JobApplicationId,
            request.RoundNumber,
            request.InterviewType,
            request.ScheduledAtUtc,
            request.DurationMinutes,
            request.LocationOrLink,
            jsonIds,
            request.Notes);

        _dbContext.InterviewSchedules.Add(schedule);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var list = await GetInterviewsAsync(request.JobApplicationId, cancellationToken);
        return list.First(x => x.Id == schedule.Id);
    }

    public async Task<InterviewScorecardDto> SubmitScorecardAsync(
        Guid scheduleId,
        SubmitInterviewScorecardRequest request,
        CancellationToken cancellationToken = default)
    {
        (Guid tenantId, Guid companyId) = RequireTenantAndCompany();
        Employee interviewer = await RequireCurrentEmployeeAsync(cancellationToken);

        InterviewSchedule schedule = await _dbContext.InterviewSchedules
            .FirstOrDefaultAsync(x => x.Id == scheduleId, cancellationToken)
            ?? throw new NotFoundException("Interview schedule not found.");

        bool alreadySubmitted = await _dbContext.InterviewScorecards
            .AnyAsync(x => x.InterviewScheduleId == scheduleId && x.InterviewerEmployeeId == interviewer.Id, cancellationToken);
        if (alreadySubmitted)
        {
            throw new ConflictException("You have already submitted a scorecard for this interview.");
        }

        DateTimeOffset now = DateTimeOffset.UtcNow;
        var scorecard = InterviewScorecard.Create(
            tenantId,
            companyId,
            scheduleId,
            interviewer.Id,
            request.TechnicalScore,
            request.CommunicationScore,
            request.CultureFitScore,
            request.OverallRecommendation,
            request.Comments,
            now);

        schedule.MarkCompleted(now);
        _dbContext.InterviewScorecards.Add(scorecard);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new InterviewScorecardDto(
            scorecard.Id,
            scorecard.InterviewScheduleId,
            scorecard.InterviewerEmployeeId,
            $"{interviewer.FirstName} {interviewer.LastName}",
            scorecard.TechnicalScore,
            scorecard.CommunicationScore,
            scorecard.CultureFitScore,
            scorecard.OverallRecommendation,
            scorecard.Comments,
            scorecard.SubmittedAtUtc);
    }

    public async Task<IReadOnlyList<JobOfferDto>> GetOffersAsync(
        string? status,
        CancellationToken cancellationToken = default)
    {
        var query = from o in _dbContext.JobOffers.AsNoTracking()
                    join a in _dbContext.JobApplications.AsNoTracking() on o.JobApplicationId equals a.Id
                    join p in _dbContext.Positions.AsNoTracking() on o.PositionId equals p.Id
                    select new { Offer = o, Application = a, Position = p };

        if (!string.IsNullOrWhiteSpace(status))
        {
            string normalized = status.Trim().ToUpperInvariant();
            query = query.Where(x => x.Offer.Status == normalized);
        }

        return await query
            .OrderByDescending(x => x.Offer.CreatedAt)
            .Select(x => new JobOfferDto(
                x.Offer.Id,
                x.Offer.JobApplicationId,
                x.Application.CandidateFullName,
                x.Offer.OfferNumber,
                x.Offer.PositionId,
                x.Position.Title,
                x.Offer.OfferedBaseSalary,
                x.Offer.Currency,
                x.Offer.ProposedStartDate,
                x.Offer.ExpiresAtDate,
                x.Offer.PreboardingToken,
                x.Offer.Status,
                x.Offer.SentAtUtc,
                x.Offer.RespondedAtUtc,
                x.Offer.CandidateNotes))
            .ToListAsync(cancellationToken);
    }

    public async Task<JobOfferDto> CreateOfferAsync(
        CreateJobOfferRequest request,
        CancellationToken cancellationToken = default)
    {
        (Guid tenantId, Guid companyId) = RequireTenantAndCompany();

        bool appExists = await _dbContext.JobApplications.AnyAsync(x => x.Id == request.JobApplicationId, cancellationToken);
        if (!appExists)
        {
            throw new NotFoundException("Job application not found.");
        }

        string offerNumber = $"OFR-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..5].ToUpperInvariant()}";
        string token = Guid.NewGuid().ToString("N");

        var offer = JobOffer.Create(
            tenantId,
            companyId,
            request.JobApplicationId,
            offerNumber,
            request.PositionId,
            request.OfferedBaseSalary,
            request.Currency,
            request.ProposedStartDate,
            request.ExpiresAtDate,
            token);

        _dbContext.JobOffers.Add(offer);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var offers = await GetOffersAsync(null, cancellationToken);
        return offers.First(x => x.Id == offer.Id);
    }

    public async Task<JobOfferDto> SendOfferAsync(Guid offerId, CancellationToken cancellationToken = default)
    {
        JobOffer offer = await _dbContext.JobOffers
            .FirstOrDefaultAsync(x => x.Id == offerId, cancellationToken)
            ?? throw new NotFoundException("Job offer not found.");

        Result result = offer.Send(DateTimeOffset.UtcNow);
        if (result.IsFailure)
        {
            throw new ConflictException(result.Error.Message);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        var offers = await GetOffersAsync(null, cancellationToken);
        return offers.First(x => x.Id == offer.Id);
    }

    public async Task<JobOfferDto> RespondOfferAsync(
        Guid offerId,
        RespondJobOfferRequest request,
        CancellationToken cancellationToken = default)
    {
        JobOffer offer = await _dbContext.JobOffers
            .FirstOrDefaultAsync(x => x.Id == offerId, cancellationToken)
            ?? throw new NotFoundException("Job offer not found.");

        Result result = offer.Respond(request.Accept, request.CandidateNotes, DateTimeOffset.UtcNow);
        if (result.IsFailure)
        {
            throw new ConflictException(result.Error.Message);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        var offers = await GetOffersAsync(null, cancellationToken);
        return offers.First(x => x.Id == offer.Id);
    }

    private static IReadOnlyList<Guid> ParseGuidArray(string json)
    {
        try
        {
            return JsonSerializer.Deserialize<List<Guid>>(json) ?? [];
        }
        catch
        {
            return [];
        }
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
