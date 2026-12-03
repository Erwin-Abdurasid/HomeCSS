namespace HomeCSS.Mappers;

public static class DtoMappers
{
    public static List<HomeCareServiceListDto>? ToDto(this List<HomeCareServiceModel>? models)
    {
        if (models == null) return null;

        return [.. from model in models
               select new HomeCareServiceListDto
               {
                   Id = model.Id,
                   Name = model.Name,
                   Description = model.Description,
                   Image = model.Image
               }];
    }

    public static HomeCareServiceListDto? ToDto(this HomeCareServiceModel? model, bool toHomeCareServiceListDto)
    {
        if (toHomeCareServiceListDto == false) return null;
        if (model == null) return null;

        return new HomeCareServiceListDto
        {
            Id = model.Id,
            Name = model.Name,
            Image = model.Image,
            Description = model.Description
        };
    }

    public static HomeCareServiceModel? FromDto(this HomeCareServiceListDto? dto)
    {
        if (dto == null) return null;

        return new HomeCareServiceModel
        {
            Id = dto.Id,
            Name = dto.Name,
            Image = dto.Image,
            Description = dto.Description
        };
    }

    public static HomeCareServiceDto? ToDto(this HomeCareServiceModel? model)
    {
        if (model == null) return null;

        return new HomeCareServiceDto
        {
            Name = model.Name,
            Image = model.Image,
            Description = model.Description,
            Applicants = [.. from apl in model.Applicants
                         select new ApplicantListDto
                         {
                             Id = apl.Id,
                             Image = apl.AppUser?.Image,
                             Name = apl.AppUser?.Name,
                             Address = apl.AppUser?.Address,
                             Price = apl.Price
                         }]
        };
    }

    public static ApplicantDto? ToDto(this Applicant? model)
    {
        if (model == null) return null;

        return new ApplicantDto
        {
            Id = model.Id,
            AppUserId = model.AppUserId,
            Name = model.AppUser?.Name,
            ContactNumber = model.AppUser?.PhoneNumber,
            Email = model.AppUser?.Email,
            Address = model.AppUser?.Address,
            CategoryName = model.HomeCareServiceModel?.Name,
            DOB = (DateTime)model.AppUser?.DOB!,
            Image = model.AppUser?.Image,
            IsNotAvailable = model.IsNotAvailable,
            IsPerson = model.IsPerson,
            Price = model.Price,
            HomeCareServiceModelId = model.HomeCareServiceModelId
        };
    }

    public static List<ApplicantDto>? ToDto(this List<Applicant>? models)
    {
        if (models == null) return null;

        return [.. from model in models
               select new ApplicantDto
                {
                    Id = model.Id,
                    AppUserId = model.AppUserId,
                    Name = model.AppUser?.Name,
                    ContactNumber = model.AppUser?.PhoneNumber,
                    Email = model.AppUser?.Email,
                    Address = model.AppUser?.Address,
                    CategoryName = model.HomeCareServiceModel?.Name,
                    DOB = (DateTime)model.AppUser?.DOB!,
                    Image = model.AppUser?.Image,
                    IsNotAvailable = model.IsNotAvailable,
                    IsPerson = model.IsPerson,
                    Price = model.Price,
                    HomeCareServiceModelId = model.HomeCareServiceModelId
                }];
    }

    public static Applicant? FromDto(this ApplicantDto? dto)
    {
        if (dto == null) return null;

        return new Applicant
        {
            Id = dto.Id,
            Price = dto.Price,
            IsPerson = dto.IsPerson,
            IsNotAvailable = dto.IsNotAvailable,
            AppUserId = dto.AppUserId,
            HomeCareServiceModelId = dto.HomeCareServiceModelId
        };
    }

    public static Notification? FromDto(this NotificationDto? dto)
    {
        if (dto == null) return null;

        return new Notification
        {
            BookingModelId = dto.BookingModelId,
            IsRead = dto.IsRead,
            MessageContent = dto.MessageContent,
            MessageTitle = dto.MessageTitle,
            ReceiverId = dto.ReceiverId,
            SenderId = dto.SenderId,
            TargetUrl = dto.TargetUrl,
            TimeStamp = dto.TimeStamp,
            BookingModel = null
        };
    }

    public static List<NotificationListDto>? ToListDto(this List<Notification>? models)
    {
        if (models == null) return null;

        return [.. from model in models
                   select new NotificationListDto
                {
                    Id = model.Id,
                    BookingModelId = model.BookingModelId,
                    IsRead = model.IsRead,
                    MessageContent = model.MessageContent,
                    MessageTitle = model.MessageTitle,
                    ReceiverId = model.ReceiverId,
                    SenderId = model.SenderId,
                    TargetUrl = model.TargetUrl,
                    TimeStamp = model.TimeStamp,
                }];
    }

    public static NotificationListDto? ToDto(this Notification? model)
    {
        if (model == null) return null;

        return new NotificationListDto
                {
                    Id = model.Id,
                    BookingModelId = model.BookingModelId,
                    IsRead = model.IsRead,
                    MessageContent = model.MessageContent,
                    MessageTitle = model.MessageTitle,
                    ReceiverId = model.ReceiverId,
                    SenderId = model.SenderId,
                    TargetUrl = model.TargetUrl,
                    TimeStamp = model.TimeStamp,
                };
    }

    public static BookingModel? FromDto(this BookingDto? dto)
    {
        if (dto == null) return null;

        return new BookingModel
        {
            Id = dto.Id,
            ApplicantId = dto.ApplicantId,
            BookAt = dto.BookAt,
            Is1Time = dto.Is1Time,
            Location = dto.Location,
            Status = dto.Status,
            WorkingDate = dto.WorkingDate
        };
    }

    public static BookingDto? ToDto(this BookingModel? model)
    {
        if (model == null) return null;

        return new BookingDto
        {
            Id = model.Id,
            ApplicantId = model.ApplicantId,
            ApplicantName = model.Applicant?.AppUser?.Name,
            BookAt = model.BookAt,
            Is1Time = model.Is1Time,
            Location = model.Location,
            Status = model.Status,
            WorkingDate = model.WorkingDate,
        };
    }

    public static List<BookingDto>? ToDto(this List<BookingModel>? models)
    {
        if (models == null) return null;

        return [.. from model in models
                   select new BookingDto
                    {
                        Id = model.Id,
                        ApplicantId = model.ApplicantId,
                        ApplicantName = model.Applicant?.AppUser?.Name,
                        BookAt = model.BookAt,
                        Is1Time = model.Is1Time,
                        Location = model.Location,
                        Status = model.Status,
                        WorkingDate = model.WorkingDate,
                    }
               ];
    }
}
