using api.Endpoints.notification.dto;

namespace api.Endpoints.notification
{
    public static class NotificationHandlers
    {
        public static IResult GetById(string id)
        {
            var svc = new NotificationService();
            var res = svc.GetById(id);
            return Results.Ok(res);
        }

        public static IResult List()
        {
            var svc = new NotificationService();
            var list = svc.List();
            return Results.Ok(list);
        }

        public static IResult Create(NotificationRequest request)
        {
            var svc = new NotificationService();
            var created = svc.Create(request);
            return Results.Created($"/notification/{created.Id}", created);
        }

        public static IResult Update(string id, UpdateNotificationRequest request)
        {
            var svc = new NotificationService();
            var ok = svc.Update(id, request);
            return ok.Equals(true)
                ? Results.Ok(new { message = "Updated" })
                : Results.Ok(new { message = "Updated Failed" });
        }

        public static IResult SeenNotification(string id)
        {
            var svc = new NotificationService();
            var ok = svc.SeenNotification(id);
            return ok.Equals(true)
                ? Results.Ok(new { message = "Status Updated" })
                : Results.Ok(new { message = "Status Update Failed" });
        }

        public static IResult MarkAllSeen(string userId)
        {
            var svc = new NotificationService();
            var ok = svc.MarkAllAsSeen(userId);
            return ok.Equals(true)
                ? Results.Ok(new { message = "All Marked As Seen" })
                : Results.Ok(new { message = "Mark All Failed" });
        }

        public static IResult Delete(string id)
        {
            var svc = new NotificationService();
            var ok = svc.Delete(id);
            return ok.Equals(true)
                ? Results.Ok(new { message = "Deleted" })
                : Results.Ok(new { message = "Deleted Failed" });
        }
    }
}