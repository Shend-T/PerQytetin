using PerQytetin.Api.Data.Reporting;
using PerQytetin.Api.DTOs.Reporting;

namespace PerQytetin.Api.Mappings;

public static class ReportPhotoMappings
{
    public static ReportPhotoResponse ToResponse(this ReportPhoto photo) =>
        new(photo.Id, photo.ReportId, photo.FileUrl, photo.ContentType, photo.UploadedAt);
}
