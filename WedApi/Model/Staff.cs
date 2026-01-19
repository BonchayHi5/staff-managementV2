using System;
using System.ComponentModel.DataAnnotations;

public class Staff
{
    [Required]
    [StringLength(8)]
    public string StaffId { get; set; }

    [Required]
    [StringLength(100)]
    public string FullName { get; set; }

    [Required]
    public DateTime Birthday { get; set; }

    /// <summary>
    /// 1 = Male, 2 = Female
    /// </summary>
    [Required]
    [Range(1, 2)]
    public int Gender { get; set; }
}