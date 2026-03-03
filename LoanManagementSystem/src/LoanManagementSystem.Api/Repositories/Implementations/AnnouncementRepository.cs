// using LaonManagementSystem.Api.Models;
// using LaonManagementSystem.Api.Repositories;
// using LoanManagementSystem.Api.Data;

// public class AnnouncementRepository : IAnnouncementRepository
// {
//     private readonly AppDbContext _context;

//     public AnnouncementRepository(AppDbContext context)
//     {
//         _context = context;
//     }

//     public async Task AddAsync(Announcement announcement)
//     {
//         _context.Announcements.Add(announcement);
//         await _context.SaveChangesAsync();
//     }

//     public async Task<List<Announcement>> GetAllAsync()
//     {
//         return await _context.Announcements
//             .OrderByDescending(x => x.CreatedDate)
//             .ToListAsync();
//     }
// }
