using Domain.Enums;

namespace Application_B_Logic.Dtos
{
    public class BeneficiaryDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public BeneficiaryType Type { get; set; }
        
    }
}
