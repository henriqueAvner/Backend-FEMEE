using System;
using System.Collections.Generic;

namespace FEMEE_BACKEND.Controllers.DTOs
{
    public class InscricaoDTO
    {
        public int? Id { get; set; }

        [System.ComponentModel.DataAnnotations.Required]
        public int CampeonatoId { get; set; }

        [System.ComponentModel.DataAnnotations.Required]
        public int TimeId { get; set; }

        [System.ComponentModel.DataAnnotations.Required]
        public string Status { get; set; } = string.Empty;
    }

}
