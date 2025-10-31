using api.Endpoints.user.dto;

namespace api.Endpoints.user
{
    public static class UserHandlers
    {
        public static IResult GetById(string id)
        {
            var svc = new UserService();
            var res = svc.GetById(id);
            return Results.Ok(res);
        }

        public static IResult List()
        {
            var svc = new UserService();
            var list = svc.List();
            return Results.Ok(list);
        }

        public static IResult Create(UserRequest request)
        {
            var svc = new UserService();
            var created = svc.Create(request);
            return Results.Created($"/user/{created.Id}", created);
        }

        public static IResult Update(string id, UpdateUserRequest request)
        {
            var svc = new UserService();
            var ok = svc.Update(id, request);
            return ok.Equals(true) ? Results.Ok(new { message = "Updated" }) : Results.Ok(new { message = "Updated Failed" });
        }

        public static IResult Delete(string id)
        {
            var svc = new UserService();
            var ok = svc.Delete(id);
            return ok.Equals(true) ? Results.Ok(new { message = "Deleted" }) : Results.Ok(new { message = "Deleted Failed" });
        }

        public static IResult ToggleStatus(string id)
        {
            var svc = new UserService();
            var ok = svc.ToggleStatus(id);
            return ok.Equals(true) ? Results.Ok(new { message = "Status Toggled" }) : Results.Ok(new { message = "Toggle Failed" });
        }
    }
}
