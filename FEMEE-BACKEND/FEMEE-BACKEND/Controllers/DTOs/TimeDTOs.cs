using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace FEMEE_BACKEND.Controllers.DTOs
{
    public class TimeDTO
    {
        public int Id { get; set; }

        [Required]
        public string? Name { get; set; }

        [Required]
        public string? Slug { get; set; }
    }

    public class TimePagedDTO
    {
        public List<TimeDTO>? Data { get; set; }
        public int Total { get; set; }
    }
}
