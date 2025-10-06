using cis.Data;
using cis.Models;
using Microsoft.EntityFrameworkCore;

namespace cis.Repository;

public class TopicRepository : ITopicRepository
{
    private readonly AppDbContext _context;

    public TopicRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Topic>> GetAllTopicsAsync()
    {
        return await _context.Topics.ToListAsync();
    }
    
    public async Task<Topic?> GetTopicByIdAsync(Guid id)
    { 
        return await _context.Topics.FindAsync(id); 
    }
    
    public async Task<Topic?> GetTopicByTitleAsync(string title)
    { 
        return await _context.Topics.FirstOrDefaultAsync(t => t.Title == title);
    }

    public async Task<bool> ExistsTopicByTitleAsync(string title)
    {
        return await _context.Topics.AnyAsync(t => t.Title == title);
    }
    
    public async Task<bool> ExistsTopicByTitleAndIdAsync(string title, Guid id)
    {
        return await _context.Topics.AnyAsync(t => t.Title == title && t.Id != id);
    }
    
    public async Task<Topic> AddTopicAsync(Topic topic) {
        await _context.Topics.AddAsync(topic);
        await _context.SaveChangesAsync();
        return topic;
    }

    public async Task<Topic> UpdateTopicAsync(Topic topic)
    {
        _context.Topics.Update(topic);
        await _context.SaveChangesAsync();
        return topic;
    }
    
    public async Task<bool> DeleteTopicAsync(Guid id)
    {
        var topic = await _context.Topics
            .Include(t => t.Ideas)
            .ThenInclude(i => i.Votes)
            .FirstOrDefaultAsync(t => t.Id == id);
            
        if (topic == null)
            return false;
            
        _context.Topics.Remove(topic);
        await _context.SaveChangesAsync();
        return true;
    }
}