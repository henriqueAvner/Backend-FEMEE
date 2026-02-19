using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace FEMEE_BACKEND.Controllers.DTOs
{
    public class CampeonatoDTO
    {
        public int Id { get; set; }

        [Required]
        public string? Name { get; set; }

        public string? Status { get; set; }

        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }

    public class CampeonatoListDTO
    {
        public List<CampeonatoDTO>? Campeonatos { get; set; }
    }
}
