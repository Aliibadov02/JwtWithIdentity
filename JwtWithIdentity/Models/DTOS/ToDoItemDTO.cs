using JwtWithIdentity.Models.Entities.Concretes;

namespace JwtWithIdentity.Models.DTOS
{
    public class ToDoItemDTO
    {
        public string Title { get; set; }
        public string Description { get; set; }

        public DateTime ExpireDate { get; set; }
        public bool IsMailSent { get; set; } = false;
        
    }
}
