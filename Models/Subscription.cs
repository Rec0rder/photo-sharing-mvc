namespace Instagram.Models
{
    public class Subscription
    {
        public int Id { get; set; }

        public int? SubscriptionUserId { get; set; }
        public User SubscriptionUser { get; set; }

        public int? CheckUserId { get; set; }
        public User CheckUser { get; set; }
    }
}
