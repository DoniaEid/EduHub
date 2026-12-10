public class Certificate
{
    public int Id { get; set; }

    [Required]
    public int StudentId { get; set; }
    public StudentProfile Student { get; set; }

    public int? CourseId { get; set; }
    public Course? Course { get; set; }

    [Required]
    public string CourseName { get; set; }

    [Required]
    public string InstructorName { get; set; }

    [Required]
    public string CertifierCredentialId { get; set; }

    public string? CertificateUrl { get; set; }

    public DateTime IssuedAt { get; set; }
}