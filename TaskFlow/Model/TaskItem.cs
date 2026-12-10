using System.ComponentModel.DataAnnotations;

namespace TaskFlow.Models;

/// Custom validation attribute that prevents users from selecting
/// a due date earlier than the current date.
public class FutureDateAttribute : ValidationAttribute
{
    public override bool IsValid(object? value)
    {
        if (value is DateTime date)
        {
            return date.Date >= DateTime.Today;
        }

        return false;
    }
}

/// Represents a task created by a user in the TaskFlow application.
/// Contains task details, scheduling information, priority, and status.
public class TaskItem
{

    public int Id { get; set; }

    public int UserId { get; set; }

    public DateTime CreatedTime { get; set; }

    [Required(ErrorMessage = "Please select a due date.")]
    [FutureDate(ErrorMessage = "Due date cannot be in the past.")]

    public DateTime DueDate { get; set; } = DateTime.Today;

    [Required(ErrorMessage = "Please enter a task title.")]
    [StringLength(100, ErrorMessage = "Title cannot exceed 100 characters.")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please enter a task description.")]
    [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters.")]

    public string Description { get; set; } = string.Empty;

    [EnumDataType(typeof(Priority))]

    public Priority Priority { get; set; } = (Priority)(-1);

    [EnumDataType(typeof(Status))]

    public Status Status { get; set; } = (Status)(-1);
}
