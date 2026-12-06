using AdminService.DTOs;
using AdminService.Models;

namespace AdminService.IServices;

public interface IMonitoringService
{
    Task<ActivityLogResponseDto> LogActivityAsync(CreateActivityLogDto dto);
    Task<List<ActivityLogResponseDto>> GetActivitiesAsync(string? serviceName, int limit);
    Task<TransactionResponseDto> RecordTransactionAsync(CreateTransactionDto dto);
    Task<List<TransactionResponseDto>> GetTransactionsAsync(TransactionStatus? status);
    Task<TransactionResponseDto?> UpdateTransactionStatusAsync(int id, TransactionStatus status);
}
