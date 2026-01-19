namespace WedApi.Properties;

public interface IStaffRepository
{
  //  int AddAsync(Staff staff);
    Task UpdateAsync(Staff staff);  // async Task
    Task<int> Create(Staff staff);
    Task DeleteAsync(string staffId);
    Task<IEnumerable<Staff>> GetAll();
    Task<Staff?> GetByIdAsync(string staffId);
    Task<IEnumerable<Staff>> SearchAsync(
        string? staffId,
        int? gender,
        DateTime? fromDate,
        DateTime? toDate);
}