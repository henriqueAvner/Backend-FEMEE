using System;
using System.Collections.Generic;

namespace FEMEE_BACKEND.Controllers.DTOs
{
    public class NoticiaDTO
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public string? Content { get; set; }
        public string? Slug { get; set; }
    }

    public class NoticiaPagedDTO
    {
        public List<NoticiaDTO>? Data { get; set; }
        public int Total { get; set; }
    }
}
