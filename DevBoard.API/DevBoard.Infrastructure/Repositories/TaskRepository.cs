using DevBoard.Application.Interfaces;
using DevBoard.Infrastructure.Persistence;
using DevBoard.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DevBoard.Infrastructure.Repositories
{
    public class TaskRepository : ITaskRepository
    {
        private readonly DevBoardDbContext _context;

        public TaskRepository(DevBoardDbContext context)
        {
            _context = context;
        }

        public async Task<ProjectTask?> GetByIdAsync(Guid id)
        {
            return await _context.Tasks.FindAsync(id);
        }

        public async Task<List<ProjectTask>> GetAllProjectTasksAsync(Guid projectId)
        {
            return await _context.Tasks
                .Where(t => t.ProjectId == projectId)
                .ToListAsync();
        }

        public async Task<List<ProjectTask>> GetAllProjectTasksByUserAsync(Guid userId)
        {
            return await _context.Tasks
                .Where(t => t.AssignedToId == userId)
                .ToListAsync();
        }

        public async Task SaveAsync(ProjectTask task)
        {
            _context.Tasks.Add(task);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var task = await _context.Tasks.FindAsync(id);
            if (task != null)
            {
                _context.Tasks.Remove(task);
                await _context.SaveChangesAsync();
            }
        }
    }
}