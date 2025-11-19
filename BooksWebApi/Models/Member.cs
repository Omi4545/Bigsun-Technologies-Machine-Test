using System;
using System.ComponentModel.DataAnnotations;

namespace BooksWebApi.Models
{
    public class Member
    {
        public int MemberId { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required, EmailAddress, StringLength(150)]
        public string Email { get; set; } = string.Empty;

        [Phone, StringLength(20)]
        public string? Phone { get; set; }

        public DateTime JoinDate { get; set; }
    }
}
