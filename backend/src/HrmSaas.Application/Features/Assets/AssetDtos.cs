namespace HrmSaas.Application.Features.Assets;

public sealed record CompanyAssetDto(
    Guid Id,
    string AssetTag,
    string Name,
    string Category,
    string? SerialNumber,
    DateOnly? PurchaseDate,
    decimal? PurchaseCost,
    string Status,
    Guid? CurrentHolderEmployeeId,
    string? CurrentHolderName);

public sealed record CreateCompanyAssetRequest(
    string AssetTag,
    string Name,
    string Category,
    string? SerialNumber,
    DateOnly? PurchaseDate,
    decimal? PurchaseCost);

public sealed record AssignAssetRequest(
    Guid EmployeeId,
    DateOnly? ExpectedReturnDate,
    string ConditionOnAssign,
    string? Notes);

public sealed record ReturnAssetRequest(
    string ConditionOnReturn,
    bool SendToMaintenance,
    string? Notes);

public sealed record AssetAssignmentDto(
    Guid Id,
    Guid AssetId,
    string AssetTag,
    string AssetName,
    Guid EmployeeId,
    string EmployeeName,
    DateTimeOffset AssignedAt,
    DateOnly? ExpectedReturnDate,
    DateTimeOffset? ReturnedAt,
    string ConditionOnAssign,
    string? ConditionOnReturn,
    string? Notes);
