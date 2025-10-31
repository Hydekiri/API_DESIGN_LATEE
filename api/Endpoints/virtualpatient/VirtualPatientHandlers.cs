using api.Endpoints.virtualpatient.dto;

namespace api.Endpoints.virtualpatient
{
    public static class VirtualPatientHandlers
    {
        public static IResult GetById(string id)
        {
            var svc = new VirtualPatientService();
            var res = svc.GetById(id);
            return Results.Ok(res);
        }

        public static IResult List()
        {
            var svc = new VirtualPatientService();
            var list = svc.List();
            return Results.Ok(list);
        }

        public static IResult Create(VirtualPatientRequest request)
        {
            var svc = new VirtualPatientService();
            var created = svc.Create(request);
            return Results.Created($"/virtual_patient/{created.Id}", created);
        }

        public static IResult Update(string id, UpdateVirtualPatientRequest request)
        {
            var svc = new VirtualPatientService();
            var ok = svc.Update(id, request);
            return ok.Equals(true) ? Results.Ok(new { message = "Updated" }) : Results.Ok(new { message = "Updated Failed" });
        }

        public static IResult Delete(string id)
        {
            var svc = new VirtualPatientService();
            var ok = svc.Delete(id);
            return ok.Equals(true) ? Results.Ok(new { message = "Deleted" }) : Results.Ok(new { message = "Deleted Failed" });
        }

        public static IResult ToggleStatus(string id)
        {
            var svc = new VirtualPatientService();
            var ok = svc.ToggleStatus(id);
            return ok.Equals(true) ? Results.Ok(new { message = "Status Toggled" }) : Results.Ok(new { message = "Toggle Failed" });
        }
    }
}
