using System.Collections.Generic;

namespace MomentumCRM.domain.dtos
{
    // Sent with a 400 when validation fails
    public class ErrorResponse
    {
        public List<string> Errors { get; set; } = new List<string>();
    }
}