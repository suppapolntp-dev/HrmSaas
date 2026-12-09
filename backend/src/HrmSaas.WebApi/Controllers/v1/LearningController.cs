using HrmSaas.Application.Features.Learning;
using HrmSaas.Infrastructure.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HrmSaas.WebApi.Controllers.v1;

[ApiController]
[Route("api/v1/learning")]
[Authorize]
public sealed class LearningController : ControllerBase
{
    private readonly LearningService _learningService;

    public LearningController(LearningService learningService)
    {
        _learningService = learningService;
    }

    [HttpGet("skills")]
    [RequirePermission("portal.learning.read")]
    public async Task<ActionResult<IReadOnlyList<SkillDefinitionDto>>> GetSkills(CancellationToken cancellationToken)
    {
        return Ok(await _learningService.GetSkillsAsync(cancellationToken));
    }

    [HttpPost("skills")]
    [RequirePermission("learning.manage")]
    public async Task<ActionResult<SkillDefinitionDto>> CreateSkill(
        [FromBody] CreateSkillDefinitionRequest request,
        CancellationToken cancellationToken)
    {
        SkillDefinitionDto created = await _learningService.CreateSkillAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetSkills), new { id = created.Id }, created);
    }

    [HttpGet("employee-skills")]
    [RequirePermission("portal.learning.read")]
    public async Task<ActionResult<IReadOnlyList<EmployeeSkillDto>>> GetEmployeeSkills(
        [FromQuery] Guid? employeeId,
        CancellationToken cancellationToken)
    {
        return Ok(await _learningService.GetEmployeeSkillsAsync(employeeId, cancellationToken));
    }

    [HttpPut("employee-skills")]
    [RequirePermission("learning.manage")]
    public async Task<ActionResult<EmployeeSkillDto>> UpsertEmployeeSkill(
        [FromBody] UpsertEmployeeSkillRequest request,
        CancellationToken cancellationToken)
    {
        return Ok(await _learningService.UpsertEmployeeSkillAsync(request, cancellationToken));
    }

    [HttpGet("courses")]
    [RequirePermission("portal.learning.read")]
    public async Task<ActionResult<IReadOnlyList<LearningCourseDto>>> GetCourses(
        [FromQuery] bool includeDrafts = false,
        CancellationToken cancellationToken = default)
    {
        bool canManage = User.Claims.Any(c =>
            c.Type == "permission" &&
            string.Equals(c.Value, "learning.manage", StringComparison.OrdinalIgnoreCase));

        return Ok(await _learningService.GetCoursesAsync(includeDrafts && canManage, cancellationToken));
    }

    [HttpPost("courses")]
    [RequirePermission("learning.manage")]
    public async Task<ActionResult<LearningCourseDto>> CreateCourse(
        [FromBody] CreateLearningCourseRequest request,
        CancellationToken cancellationToken)
    {
        LearningCourseDto created = await _learningService.CreateCourseAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetCourses), new { id = created.Id }, created);
    }

    [HttpGet("my-enrollments")]
    [RequirePermission("portal.learning.read")]
    public async Task<ActionResult<IReadOnlyList<CourseEnrollmentDto>>> GetMyEnrollments(CancellationToken cancellationToken)
    {
        return Ok(await _learningService.GetMyEnrollmentsAsync(cancellationToken));
    }

    [HttpPost("enroll")]
    [RequirePermission("portal.learning.read")]
    public async Task<ActionResult<CourseEnrollmentDto>> Enroll(
        [FromBody] EnrollCourseRequest request,
        CancellationToken cancellationToken)
    {
        CourseEnrollmentDto created = await _learningService.EnrollAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetMyEnrollments), new { id = created.Id }, created);
    }

    [HttpPut("enrollments/{id:guid}/progress")]
    [RequirePermission("portal.learning.read")]
    public async Task<ActionResult<CourseEnrollmentDto>> UpdateProgress(
        Guid id,
        [FromBody] UpdateEnrollmentProgressRequest request,
        CancellationToken cancellationToken)
    {
        return Ok(await _learningService.UpdateEnrollmentProgressAsync(id, request, cancellationToken));
    }

    [HttpGet("budgets")]
    [RequirePermission("portal.learning.read")]
    public async Task<ActionResult<IReadOnlyList<TrainingBudgetDto>>> GetBudgets(
        [FromQuery] int? fiscalYear,
        CancellationToken cancellationToken)
    {
        return Ok(await _learningService.GetBudgetsAsync(fiscalYear, cancellationToken));
    }

    [HttpPost("budgets")]
    [RequirePermission("learning.compliance.manage")]
    public async Task<ActionResult<TrainingBudgetDto>> CreateBudget(
        [FromBody] CreateTrainingBudgetRequest request,
        CancellationToken cancellationToken)
    {
        TrainingBudgetDto created = await _learningService.CreateBudgetAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetBudgets), new { id = created.Id }, created);
    }

    [HttpGet("compliance-reports/thai-skill-dev")]
    [RequirePermission("portal.learning.read")]
    public async Task<ActionResult<IReadOnlyList<TrainingComplianceReportDto>>> GetThaiSkillDevReports(
        [FromQuery] int? reportingYear,
        CancellationToken cancellationToken)
    {
        return Ok(await _learningService.GetThaiSkillDevReportsAsync(reportingYear, cancellationToken));
    }

    [HttpPost("compliance-reports/thai-skill-dev")]
    [RequirePermission("learning.compliance.manage")]
    public async Task<ActionResult<TrainingComplianceReportDto>> GenerateThaiSkillDevReport(
        [FromBody] GenerateThaiSkillDevReportRequest request,
        CancellationToken cancellationToken)
    {
        TrainingComplianceReportDto created = await _learningService.GenerateThaiSkillDevReportAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetThaiSkillDevReports), new { id = created.Id }, created);
    }
}
