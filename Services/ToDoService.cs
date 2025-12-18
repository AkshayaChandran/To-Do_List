using System;
using ToDoList.Models;
using ToDoList.Data;
using Microsoft.EntityFrameworkCore;

namespace ToDoList.Services;

public class ToDoService : IToDoService
{
    private readonly AppDbContext _context;

    public ToDoService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<ToDoItem>> GetAllAsync()
    {
        return await _context.ToDoItems
            .OrderByDescending(t => t.CreatedDate)
            .ToListAsync();
    }

    public async Task<ToDoItem> GetByIdAsync(int id)
    {
#pragma warning disable CS8603 // Possible null reference return.
        return await _context.ToDoItems.FindAsync(id);
#pragma warning restore CS8603 // Possible null reference return.
    }

    public async Task AddAsync(ToDoItem item)
     {
        item.CreatedDate = DateTime.Now;
        _context.ToDoItems.Add(item);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(ToDoItem item)
    {
        _context.ToDoItems.Update(item);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var item = await GetByIdAsync(id);
        if(item != null)
        {
            _context.ToDoItems.Remove(item);
            await _context.SaveChangesAsync();
        }   
    }

    public async Task ToggleCompleteAsync(int id)
    {
        var item = await GetByIdAsync(id);
        if(item != null)
        {
            item.IsCompleted = !item.IsCompleted;
            await UpdateAsync(item);
        }
    }

    public async Task SeedDatabaseAsync()
    {
        if(!await _context.ToDoItems.AnyAsync())
        {
            var seedItems = new List<ToDoItem>
            {
                new ToDoItem
                {   
                Title="Learn .NET Core",
                Description="Complete the .NET Core tutorial on Microsoft Learn",   
                IsCompleted=false,
                CreatedDate=DateTime.Now.AddDays(-2),
                },
                new ToDoItem
                {
                    Title="Grocery Shopping",
                    Description="Buy groceries for the week: milk, bread, eggs, and vegetables",
                IsCompleted=true,
                   CreatedDate=DateTime.Now.AddDays(-3),
                },
                new ToDoItem 
                { 
                    Title = "Add Database", 
                    Description = "Implement Entity Framework Core",
                    CreatedDate = DateTime.Now
                }
            };  

            await _context.ToDoItems.AddRangeAsync(seedItems);
            await _context.SaveChangesAsync();
        }
    }

    public List<ToDoItem> GetAll()
    {
        throw new NotImplementedException();
    }

    public ToDoItem GetById(int id)
    {
        throw new NotImplementedException();
    }

    public void Add(ToDoItem item)
    {
        throw new NotImplementedException();
    }

    public void Update(ToDoItem item)
    {
        throw new NotImplementedException();
    }

    public void Delete(int id)
    {
        throw new NotImplementedException();
    }

    public void ToggleComplete(int id)
    {
        throw new NotImplementedException();
    }
}
