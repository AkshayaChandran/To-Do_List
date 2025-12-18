using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ToDoList.Models;

public class ToDoItem
{
    public int Id{ get; set;}

    [Required(ErrorMessage = "Title is Required")]
    [StringLength(100,ErrorMessage =" Title cannot exceed 100 characters")]
    public required string Title{ get; set;}

    [StringLength(1000,ErrorMessage =" Description cannot exceed 1000 characters")]
    public string? Description{ get; set;}

    [Display(Name="Is Completed?" )]
    public bool IsCompleted{ get; set;}

    [Display(Name="Created Date")]
    [DataType(DataType.DateTime)]
    public DateTime CreatedDate{ get; set;} = DateTime.Now;

    [Display(Name="Due Date")]
    [DataType(DataType.Date)]
    public DateTime? DueDate{ get; set;}
}
