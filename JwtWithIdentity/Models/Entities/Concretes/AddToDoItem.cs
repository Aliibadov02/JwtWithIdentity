using JwtWithIdentity.Models.Entities.Common;

namespace JwtWithIdentity.Models.Entities.Concretes
{
    public class AddToDoItem : BaseEntity
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public bool IsCompleted { get; set; } = false;

        public DateTime ExpireDate { get; set; }

        // Background service eyni item ucun 2-ci defe mail atmasin
        public bool IsMailSent { get; set; } = false;
        public string UserId { get; set; }


        public User User { get; set; }
    }
}
