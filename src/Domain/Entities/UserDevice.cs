using Domain.Primitives;

namespace Domain.Entities
{
    public class UserDevice : Entity
    {
        public string FCMToken { get; set; }

        public Guid UserID { get; set; }

        public User? User;

        public string Platform { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime LastUpdatedAt { get; set; }

        public UserDevice(Guid id, string fCMToken, Guid userID, string platform, DateTime createdAt, DateTime lastUpdatedAt) : base(id)
        {
            FCMToken = fCMToken;
            UserID = userID;
            Platform = platform;
            CreatedAt = createdAt;
            LastUpdatedAt = lastUpdatedAt;
        }

        public UserDevice() : base(new Guid()) { }
    }
}
