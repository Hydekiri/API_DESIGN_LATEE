using api.Endpoints.notification.dto;
using System.Collections.Generic;

namespace api.Endpoints.notification
{
    public interface INotificationService
    {
        NotificationResponse GetById(string id);
        IEnumerable<NotificationResponse> List();
        NotificationResponse Create(NotificationRequest request);
        bool Update(string id, UpdateNotificationRequest request);
        bool Delete(string id);
    }

    public class NotificationService : INotificationService
    {
        public NotificationResponse GetById(string id)
        {
            return new NotificationResponse
            {
                Id = id,
                Description = $"Notification {id}",
                Status = "unread",
                CreatedAt = System.DateTime.UtcNow.AddMinutes(-30),
                SenderId = System.Guid.NewGuid().ToString(),
                ReceiverId = System.Guid.NewGuid().ToString()
            };
        }

        public IEnumerable<NotificationResponse> List()
        {
            return new[]
            {
                new NotificationResponse
                {
                    Id = "1", Description = "Notify 1", Status = "unread",
                    CreatedAt = System.DateTime.UtcNow.AddMinutes(-60), SenderId = System.Guid.NewGuid().ToString(),
                    ReceiverId = System.Guid.NewGuid().ToString()
                },
                new NotificationResponse
                {
                    Id = "2", Description = "Notify 2", Status = "read",
                    CreatedAt = System.DateTime.UtcNow.AddMinutes(-120), SenderId = System.Guid.NewGuid().ToString(),
                    ReceiverId = System.Guid.NewGuid().ToString()
                }
            };
        }

        public NotificationResponse Create(NotificationRequest request)
        {
            return new NotificationResponse
            {
                Id = System.Guid.NewGuid().ToString(),
                Description = request.Description,
                Status = request.Status,
                CreatedAt = System.DateTime.UtcNow,
                SenderId = request.SenderId,
                ReceiverId = request.ReceiverId
            };
        }

        public bool Update(string id, UpdateNotificationRequest request)
        {
            // TODO: implement update logic
            return true;
        }

        public bool SeenNotification(string id)
        {
            // TODO: set the status (seen/unseen) for the given notification id
            return true;
        }

        public bool MarkAllAsSeen(string userId)
        {
            // TODO: mark all notifications for the given userId as seen
            return true;
        }

        public bool Delete(string id)
        {
            // TODO: implement delete logic
            return true;
        }
    }
}