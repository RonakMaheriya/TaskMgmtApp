using System.ComponentModel.DataAnnotations;
public enum TaskStatus { Pending = 0, InProgress = 1, Completed = 2 }

namespace TaskMgmtApp.Models
{
    public class TaskItem
    {
        public int Id { get; set; }

        [Required, StringLength(200)]
        public string Title { get; set; } = null!;

        public string? Description { get; set; }

        [Required]
        public string AssignedUserId { get; set; } = null!;
        public ApplicationUser? AssignedUser { get; set; }

        public TaskStatus Status { get; set; } = TaskStatus.Pending;

        [Required]
        public DateTime DueDate { get; set; }

        public string? AttachmentPath { get; set; }

        public DateTime CreatedAt { get; set; }
        public string? CreatedByUserId { get; set; }

        public DateTime? ModifiedAt { get; set; }
        public string? ModifiedByUserId { get; set; }
    }
}
