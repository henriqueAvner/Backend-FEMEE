using System.Collections.Generic;

namespace FEMEE_BACKEND.Controllers.DTOs
{
    public class RankingDTO
    {
        public string? TeamName { get; set; }
        public int Score { get; set; }
    }

    public class RankingListDTO
    {
        public List<RankingDTO>? Rankings { get; set; }
    }
}
