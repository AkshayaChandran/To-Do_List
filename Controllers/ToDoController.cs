using System;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Client;
using ToDoList.Models;
using ToDoList.Services;

namespace ToDoList.Controllers;
[Authorize]
public class ToDoController : Controller
{
    private readonly IToDoService _toDoService;

    public ToDoController(IToDoService toDoService)
    {
        _toDoService = toDoService;
    }  

    public async Task<IActionResult> Index()
    {
        var items= await _toDoService.GetAllAsync();
        return View("Index",items);
    }      

    public IActionResult Create()
    {
        return View("Create");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ToDoItem item)
    {
        if(ModelState.IsValid)
        {
            await _toDoService.AddAsync(item);
            return RedirectToAction(nameof(Index), "ToDo");
        }
        return View("Create",item);
    }

    public async Task<IActionResult> Edit(int id)
    {
        var item = await _toDoService.GetByIdAsync(id);
        if(item == null)
        {
            return NotFound();
        }
        return View("Edit",item);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(ToDoItem item)
    {
        if(ModelState.IsValid)
        {
            await _toDoService.UpdateAsync(item);
            return RedirectToAction(nameof(Index), "ToDo");
        }
        return View("Edit",item);
    }

    public async Task<IActionResult> Delete(int id)
    {
        var item = await _toDoService.GetByIdAsync(id);
        if(item == null)
        {
            return NotFound();
        }
        return View("Delete",item);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        await _toDoService.DeleteAsync(id);
        return RedirectToAction(nameof(Index), "ToDo");
    }

    [HttpPost]
    public async Task<IActionResult> ToggleComplete(int id)
    {
        await _toDoService.ToggleCompleteAsync(id);
        return RedirectToAction(nameof(Index), "ToDo");
    }
}