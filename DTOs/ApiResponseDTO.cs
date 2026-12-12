using System;
using System.Collections.Generic;
using System.Text;

namespace StorySpoiler.Tests.DTOs
{
    public class ApiResponseDTO
    {
        public string Msg { get; set; } = "";
        public string? StoryId { get; set; }
    }
}
