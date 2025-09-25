using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RedeSocialPet.Domain.Entities
{
    public class Analysis
    {
        public Guid Id { get; set; }
        public Guid PostId { get; set; }
        public string Label { get; set; } = null!; // "ansioso","feliz",...
        public double Confidence { get; set; }
        public string Advice { get; set; } = string.Empty;
        public DateTime AnalyzedAt { get; set; } = DateTime.UtcNow;
    }
}
