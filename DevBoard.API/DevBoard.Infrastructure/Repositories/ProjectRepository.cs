using DevBoard.Application.Interfaces;
using DevBoard.Infrastructure.Persistence;
using DevBoard.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DevBoard.Infrastructure.Repositories
{
    public class ProjectRepository : IProjectRepository
    {
        private readonly DevBoardDbContext _context;

        public ProjectRepository(DevBoardDbContext context)
        {
            _context = context;
        }

        public async Task <Project?> GetProjectByIdAsync(Guid id)
        {
            return (await _context.Projects.FindAsync(id));
        }

        public async Task<List<Project>> GetAllProjectsByUserIdAsync(Guid userId)
        {
            return await _context.Projects // start with alle projects
            .Where(p => _context.ProjectMembers // where the condition inside is true.
            .Any(pm => pm.ProjectId == p.Id && pm.UserId == userId)) // Any returns true if at least one matching row exists.
            .ToListAsync(); // Take all the filtered projects and return as list.
        }

        public async Task SaveAsync(Project p)
        {
            _context.Projects.Add(p);
            await _context.SaveChangesAsync();

        }

        public async Task DeleteAsync (Guid id) 
        {
            var project = await _context.Projects.FindAsync(id); // Finde the project by id end then deleted if it is there.
            if(project != null) 
            {
                _context.Projects.Remove(project);
                await _context.SaveChangesAsync();
            }
           

        }

    }
}



