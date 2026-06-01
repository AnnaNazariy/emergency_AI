using EmergencyDispatchSystem.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace EmergencyDispatchSystem.Data;

public static class SeedData
{
    public static async Task InitializeAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();

        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        await context.Database.EnsureCreatedAsync();

        await SeedRolesAsync(roleManager);
        await SeedUsersAsync(userManager);
        await SeedSettingsAsync(context);
        await SeedEmergencyUnitsAsync(context);
        await SeedResponseRulesAsync(context);
        await SeedIncidentsAndAssignmentsAsync(context);
        await SeedVehicleTelemetryAsync(context);
    }

    private static async Task SeedRolesAsync(RoleManager<IdentityRole> roleManager)
    {
        string[] roles =
        [
            "Admin",
            "Dispatcher",
            "Manager"
        ];

        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }
    }

    private static async Task SeedUsersAsync(UserManager<ApplicationUser> userManager)
    {
        await CreateUserAsync(userManager, "admin@emergency.local", "Admin123!", "Системний адміністратор", "Admin");
        await CreateUserAsync(userManager, "dispatcher@emergency.local", "Dispatcher123!", "Черговий диспетчер", "Dispatcher");
        await CreateUserAsync(userManager, "manager@emergency.local", "Manager123!", "Менеджер служби", "Manager");
    }

    private static async Task CreateUserAsync(
        UserManager<ApplicationUser> userManager,
        string email,
        string password,
        string fullName,
        string role)
    {
        var user = await userManager.FindByEmailAsync(email);

        if (user != null)
        {
            return;
        }

        user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            EmailConfirmed = true,
            FullName = fullName,
            CreatedAt = DateTime.UtcNow,
            IsBlocked = false
        };

        var result = await userManager.CreateAsync(user, password);

        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(user, role);
        }
    }

    private static async Task SeedSettingsAsync(ApplicationDbContext context)
    {
        if (await context.SystemSettings.AnyAsync())
        {
            return;
        }

        context.SystemSettings.Add(new SystemSettings
        {
            AiServiceBaseUrl = "http://127.0.0.1:8000",
            AutoRecommendUnit = true,
            AutoRecommendVehicle = true,
            MaxSearchDistanceKm = 30,
            MinAiConfidence = 0.6,
            DefaultCity = "Чернівці",
            DefaultRegion = "Чернівецька область",
            DefaultCountry = "Україна",
            UpdatedAt = DateTime.UtcNow
        });

        await context.SaveChangesAsync();
    }

    private static async Task SeedEmergencyUnitsAsync(ApplicationDbContext context)
    {
        if (await context.EmergencyUnits.AnyAsync())
        {
            return;
        }

        var fireUnit = new EmergencyUnit
        {
            Name = "Пожежно-рятувальна частина №1",
            UnitType = UnitType.Fire,
            Address = "м. Чернівці, вул. Головна 120",
            Latitude = 48.2915,
            Longitude = 25.9358,
            IsActive = true
        };

        var medicalUnit = new EmergencyUnit
        {
            Name = "Станція екстреної медичної допомоги",
            UnitType = UnitType.Medical,
            Address = "м. Чернівці, вул. Руська 248",
            Latitude = 48.2864,
            Longitude = 25.9828,
            IsActive = true
        };

        var gasUnit = new EmergencyUnit
        {
            Name = "Аварійна газова служба",
            UnitType = UnitType.Gas,
            Address = "м. Чернівці, вул. Комарова 7",
            Latitude = 48.2678,
            Longitude = 25.9442,
            IsActive = true
        };

        var rescueUnit = new EmergencyUnit
        {
            Name = "Рятувальний підрозділ №2",
            UnitType = UnitType.Rescue,
            Address = "м. Чернівці, вул. Хотинська 43",
            Latitude = 48.3121,
            Longitude = 25.9351,
            IsActive = true
        };

        var utilityUnit = new EmergencyUnit
        {
            Name = "Комунальна аварійна служба",
            UnitType = UnitType.Utility,
            Address = "м. Чернівці, вул. Садова 6",
            Latitude = 48.2882,
            Longitude = 25.9287,
            IsActive = true
        };

        context.EmergencyUnits.AddRange(fireUnit, medicalUnit, gasUnit, rescueUnit, utilityUnit);
        await context.SaveChangesAsync();

        var fireVehicleA = new Vehicle
        {
            Name = "Пожежна машина 101-А",
            PlateNumber = "CE1010AA",
            VehicleType = UnitType.Fire,
            Status = VehicleStatus.Available,
            CurrentLatitude = fireUnit.Latitude,
            CurrentLongitude = fireUnit.Longitude,
            LastTelemetryAt = DateTime.UtcNow.AddMinutes(-10),
            EmergencyUnitId = fireUnit.Id
        };

        var fireVehicleB = new Vehicle
        {
            Name = "Пожежна машина 101-Б",
            PlateNumber = "CE1011AA",
            VehicleType = UnitType.Fire,
            Status = VehicleStatus.Available,
            CurrentLatitude = 48.2921,
            CurrentLongitude = 25.9362,
            LastTelemetryAt = DateTime.UtcNow.AddMinutes(-18),
            EmergencyUnitId = fireUnit.Id
        };

        var medicalVehicleA = new Vehicle
        {
            Name = "Швидка допомога 103-А",
            PlateNumber = "CE1030AA",
            VehicleType = UnitType.Medical,
            Status = VehicleStatus.Available,
            CurrentLatitude = medicalUnit.Latitude,
            CurrentLongitude = medicalUnit.Longitude,
            LastTelemetryAt = DateTime.UtcNow.AddMinutes(-7),
            EmergencyUnitId = medicalUnit.Id
        };

        var medicalVehicleB = new Vehicle
        {
            Name = "Швидка допомога 103-Б",
            PlateNumber = "CE1031AA",
            VehicleType = UnitType.Medical,
            Status = VehicleStatus.Available,
            CurrentLatitude = 48.2871,
            CurrentLongitude = 25.9805,
            LastTelemetryAt = DateTime.UtcNow.AddMinutes(-21),
            EmergencyUnitId = medicalUnit.Id
        };

        var gasVehicle = new Vehicle
        {
            Name = "Газова аварійна 104-А",
            PlateNumber = "CE1040AA",
            VehicleType = UnitType.Gas,
            Status = VehicleStatus.Available,
            CurrentLatitude = gasUnit.Latitude,
            CurrentLongitude = gasUnit.Longitude,
            LastTelemetryAt = DateTime.UtcNow.AddMinutes(-15),
            EmergencyUnitId = gasUnit.Id
        };

        var rescueVehicle = new Vehicle
        {
            Name = "Рятувальна машина 102-А",
            PlateNumber = "CE1020AA",
            VehicleType = UnitType.Rescue,
            Status = VehicleStatus.Available,
            CurrentLatitude = rescueUnit.Latitude,
            CurrentLongitude = rescueUnit.Longitude,
            LastTelemetryAt = DateTime.UtcNow.AddMinutes(-11),
            EmergencyUnitId = rescueUnit.Id
        };

        var utilityVehicle = new Vehicle
        {
            Name = "Аварійна комунальна 105-А",
            PlateNumber = "CE1050AA",
            VehicleType = UnitType.Utility,
            Status = VehicleStatus.Available,
            CurrentLatitude = utilityUnit.Latitude,
            CurrentLongitude = utilityUnit.Longitude,
            LastTelemetryAt = DateTime.UtcNow.AddMinutes(-9),
            EmergencyUnitId = utilityUnit.Id
        };

        var offlineVehicle = new Vehicle
        {
            Name = "Резервна машина 105-Б",
            PlateNumber = "CE1051AA",
            VehicleType = UnitType.Utility,
            Status = VehicleStatus.Offline,
            CurrentLatitude = utilityUnit.Latitude,
            CurrentLongitude = utilityUnit.Longitude,
            LastTelemetryAt = DateTime.UtcNow.AddHours(-4),
            EmergencyUnitId = utilityUnit.Id
        };

        context.Vehicles.AddRange(
            fireVehicleA,
            fireVehicleB,
            medicalVehicleA,
            medicalVehicleB,
            gasVehicle,
            rescueVehicle,
            utilityVehicle,
            offlineVehicle
        );

        await context.SaveChangesAsync();

        var fireCrewA = new Crew { Name = "Екіпаж пожежної служби №1", Status = CrewStatus.Available, EmergencyUnitId = fireUnit.Id };
        var fireCrewB = new Crew { Name = "Екіпаж пожежної служби №2", Status = CrewStatus.Available, EmergencyUnitId = fireUnit.Id };
        var medicalCrewA = new Crew { Name = "Медичний екіпаж №1", Status = CrewStatus.Available, EmergencyUnitId = medicalUnit.Id };
        var medicalCrewB = new Crew { Name = "Медичний екіпаж №2", Status = CrewStatus.Available, EmergencyUnitId = medicalUnit.Id };
        var gasCrew = new Crew { Name = "Газовий аварійний екіпаж №1", Status = CrewStatus.Available, EmergencyUnitId = gasUnit.Id };
        var rescueCrew = new Crew { Name = "Рятувальний екіпаж №1", Status = CrewStatus.Available, EmergencyUnitId = rescueUnit.Id };
        var utilityCrew = new Crew { Name = "Комунальний аварійний екіпаж №1", Status = CrewStatus.Available, EmergencyUnitId = utilityUnit.Id };

        context.Crews.AddRange(fireCrewA, fireCrewB, medicalCrewA, medicalCrewB, gasCrew, rescueCrew, utilityCrew);
        await context.SaveChangesAsync();

        context.CrewMembers.AddRange(
            new CrewMember { FullName = "Іван Петренко", Position = "Командир екіпажу", PhoneNumber = "+380501111111", IsActive = true, CrewId = fireCrewA.Id },
            new CrewMember { FullName = "Микола Савчук", Position = "Рятувальник", PhoneNumber = "+380501111112", IsActive = true, CrewId = fireCrewA.Id },

            new CrewMember { FullName = "Олександр Лисенко", Position = "Командир екіпажу", PhoneNumber = "+380501111113", IsActive = true, CrewId = fireCrewB.Id },
            new CrewMember { FullName = "Денис Марчук", Position = "Рятувальник", PhoneNumber = "+380501111114", IsActive = true, CrewId = fireCrewB.Id },

            new CrewMember { FullName = "Олег Коваль", Position = "Фельдшер", PhoneNumber = "+380502222222", IsActive = true, CrewId = medicalCrewA.Id },
            new CrewMember { FullName = "Марія Бойко", Position = "Водій швидкої", PhoneNumber = "+380502222223", IsActive = true, CrewId = medicalCrewA.Id },

            new CrewMember { FullName = "Наталія Кравчук", Position = "Лікар", PhoneNumber = "+380502222224", IsActive = true, CrewId = medicalCrewB.Id },
            new CrewMember { FullName = "Роман Гнатюк", Position = "Водій швидкої", PhoneNumber = "+380502222225", IsActive = true, CrewId = medicalCrewB.Id },

            new CrewMember { FullName = "Андрій Мельник", Position = "Інженер аварійної служби", PhoneNumber = "+380503333333", IsActive = true, CrewId = gasCrew.Id },
            new CrewMember { FullName = "Петро Данилюк", Position = "Технік газової служби", PhoneNumber = "+380503333334", IsActive = true, CrewId = gasCrew.Id },

            new CrewMember { FullName = "Сергій Кравець", Position = "Рятувальник", PhoneNumber = "+380504444444", IsActive = true, CrewId = rescueCrew.Id },
            new CrewMember { FullName = "Юрій Ткачук", Position = "Водій", PhoneNumber = "+380504444445", IsActive = true, CrewId = rescueCrew.Id },

            new CrewMember { FullName = "Василь Мороз", Position = "Майстер аварійної бригади", PhoneNumber = "+380505555555", IsActive = true, CrewId = utilityCrew.Id },
            new CrewMember { FullName = "Ігор Павлюк", Position = "Слюсар", PhoneNumber = "+380505555556", IsActive = true, CrewId = utilityCrew.Id }
        );

        await context.SaveChangesAsync();
    }

    private static async Task SeedResponseRulesAsync(ApplicationDbContext context)
    {
        if (await context.ResponseRules.AnyAsync())
        {
            return;
        }

        context.ResponseRules.AddRange(
            new ResponseRule
            {
                EventType = "fire",
                UrgencyLevel = UrgencyLevel.CRITICAL,
                RequiredUnitType = UnitType.Fire,
                Priority = 1,
                IsActive = true,
                Description = "Критична пожежа потребує негайного направлення пожежно-рятувального підрозділу."
            },
            new ResponseRule
            {
                EventType = "fire",
                UrgencyLevel = UrgencyLevel.HIGH,
                RequiredUnitType = UnitType.Fire,
                Priority = 2,
                IsActive = true,
                Description = "Пожежа з високою небезпекою потребує направлення пожежної машини."
            },
            new ResponseRule
            {
                EventType = "medical",
                UrgencyLevel = UrgencyLevel.CRITICAL,
                RequiredUnitType = UnitType.Medical,
                Priority = 1,
                IsActive = true,
                Description = "Критична медична ситуація потребує направлення швидкої допомоги."
            },
            new ResponseRule
            {
                EventType = "medical",
                UrgencyLevel = UrgencyLevel.HIGH,
                RequiredUnitType = UnitType.Medical,
                Priority = 2,
                IsActive = true,
                Description = "Медична ситуація високої терміновості потребує медичного екіпажу."
            },
            new ResponseRule
            {
                EventType = "medical",
                UrgencyLevel = UrgencyLevel.MEDIUM,
                RequiredUnitType = UnitType.Medical,
                Priority = 3,
                IsActive = true,
                Description = "Медична ситуація середньої терміновості потребує перевірки медичним екіпажем."
            },
            new ResponseRule
            {
                EventType = "gas_leak",
                UrgencyLevel = UrgencyLevel.CRITICAL,
                RequiredUnitType = UnitType.Gas,
                Priority = 1,
                IsActive = true,
                Description = "Критичний витік газу потребує негайного направлення аварійної газової служби."
            },
            new ResponseRule
            {
                EventType = "gas_leak",
                UrgencyLevel = UrgencyLevel.HIGH,
                RequiredUnitType = UnitType.Gas,
                Priority = 2,
                IsActive = true,
                Description = "Витік газу потребує направлення аварійної газової служби."
            },
            new ResponseRule
            {
                EventType = "traffic_accident",
                UrgencyLevel = UrgencyLevel.CRITICAL,
                RequiredUnitType = UnitType.Rescue,
                Priority = 1,
                IsActive = true,
                Description = "Критичне ДТП потребує направлення рятувального підрозділу."
            },
            new ResponseRule
            {
                EventType = "traffic_accident",
                UrgencyLevel = UrgencyLevel.HIGH,
                RequiredUnitType = UnitType.Rescue,
                Priority = 2,
                IsActive = true,
                Description = "ДТП з ризиком для людей потребує рятувального реагування."
            },
            new ResponseRule
            {
                EventType = "flood",
                UrgencyLevel = UrgencyLevel.HIGH,
                RequiredUnitType = UnitType.Utility,
                Priority = 2,
                IsActive = true,
                Description = "Серйозне затоплення потребує направлення комунальної аварійної служби."
            },
            new ResponseRule
            {
                EventType = "flood",
                UrgencyLevel = UrgencyLevel.MEDIUM,
                RequiredUnitType = UnitType.Utility,
                Priority = 3,
                IsActive = true,
                Description = "Затоплення середньої терміновості потребує аварійної комунальної служби."
            }
        );

        await context.SaveChangesAsync();
    }

    private static async Task SeedIncidentsAndAssignmentsAsync(ApplicationDbContext context)
    {
        if (await context.Incidents.AnyAsync())
        {
            return;
        }

        var fireUnit = await context.EmergencyUnits.FirstAsync(x => x.UnitType == UnitType.Fire);
        var medicalUnit = await context.EmergencyUnits.FirstAsync(x => x.UnitType == UnitType.Medical);
        var gasUnit = await context.EmergencyUnits.FirstAsync(x => x.UnitType == UnitType.Gas);
        var rescueUnit = await context.EmergencyUnits.FirstAsync(x => x.UnitType == UnitType.Rescue);
        var utilityUnit = await context.EmergencyUnits.FirstAsync(x => x.UnitType == UnitType.Utility);

        var fireVehicleA = await context.Vehicles.FirstAsync(x => x.Name == "Пожежна машина 101-А");
        var fireVehicleB = await context.Vehicles.FirstAsync(x => x.Name == "Пожежна машина 101-Б");
        var medicalVehicleA = await context.Vehicles.FirstAsync(x => x.Name == "Швидка допомога 103-А");
        var medicalVehicleB = await context.Vehicles.FirstAsync(x => x.Name == "Швидка допомога 103-Б");
        var gasVehicle = await context.Vehicles.FirstAsync(x => x.Name == "Газова аварійна 104-А");
        var rescueVehicle = await context.Vehicles.FirstAsync(x => x.Name == "Рятувальна машина 102-А");
        var utilityVehicle = await context.Vehicles.FirstAsync(x => x.Name == "Аварійна комунальна 105-А");

        var fireCrewA = await context.Crews.FirstAsync(x => x.Name == "Екіпаж пожежної служби №1");
        var fireCrewB = await context.Crews.FirstAsync(x => x.Name == "Екіпаж пожежної служби №2");
        var medicalCrewA = await context.Crews.FirstAsync(x => x.Name == "Медичний екіпаж №1");
        var medicalCrewB = await context.Crews.FirstAsync(x => x.Name == "Медичний екіпаж №2");
        var gasCrew = await context.Crews.FirstAsync(x => x.Name == "Газовий аварійний екіпаж №1");
        var rescueCrew = await context.Crews.FirstAsync(x => x.Name == "Рятувальний екіпаж №1");
        var utilityCrew = await context.Crews.FirstAsync(x => x.Name == "Комунальний аварійний екіпаж №1");

        var now = DateTime.UtcNow;

        var incidents = new List<Incident>
        {
            new()
            {
                OriginalText = "На вулиці Головній 45 горить квартира на четвертому поверсі. Люди не можуть вийти.",
                Transcript = "На вулиці Головній 45 горить квартира на четвертому поверсі. Люди не можуть вийти.",
                EventType = "fire",
                EventTypeUk = "Пожежа",
                UrgencyLevel = UrgencyLevel.CRITICAL,
                Confidence = 0.96,
                DetectedAddress = "вулиця Головна 45",
                Latitude = 48.2917,
                Longitude = 25.9346,
                Source = IncidentSource.Text,
                Status = IncidentStatus.Assigned,
                CreatedAt = now.AddMinutes(-55)
            },
            new()
            {
                OriginalText = "Чоловік втратив свідомість біля магазину АТБ на проспекті Незалежності 96.",
                Transcript = "Чоловік втратив свідомість біля магазину АТБ на проспекті Незалежності 96.",
                EventType = "medical",
                EventTypeUk = "Медична ситуація",
                UrgencyLevel = UrgencyLevel.HIGH,
                Confidence = 0.91,
                DetectedAddress = "проспект Незалежності 96",
                Latitude = 48.2757,
                Longitude = 25.9421,
                Source = IncidentSource.Text,
                Status = IncidentStatus.InProgress,
                CreatedAt = now.AddMinutes(-40)
            },
            new()
            {
                OriginalText = "У під'їзді будинку на вулиці Комарова 7 сильний запах газу.",
                Transcript = "У під'їзді будинку на вулиці Комарова 7 сильний запах газу.",
                EventType = "gas_leak",
                EventTypeUk = "Витік газу",
                UrgencyLevel = UrgencyLevel.HIGH,
                Confidence = 0.89,
                DetectedAddress = "вулиця Комарова 7",
                Latitude = 48.2678,
                Longitude = 25.9442,
                Source = IncidentSource.Audio,
                Status = IncidentStatus.Assigned,
                CreatedAt = now.AddMinutes(-30)
            },
            new()
            {
                OriginalText = "На перехресті Руської та Головної сталася аварія, є постраждалі.",
                Transcript = "На перехресті Руської та Головної сталася аварія, є постраждалі.",
                EventType = "traffic_accident",
                EventTypeUk = "ДТП",
                UrgencyLevel = UrgencyLevel.CRITICAL,
                Confidence = 0.93,
                DetectedAddress = "перехрестя Руської та Головної",
                Latitude = 48.2902,
                Longitude = 25.9458,
                Source = IncidentSource.Api,
                Status = IncidentStatus.Assigned,
                CreatedAt = now.AddMinutes(-25)
            },
            new()
            {
                OriginalText = "Підвал будинку на вулиці Південно-Кільцевій 3 затопило водою після дощу.",
                Transcript = "Підвал будинку на вулиці Південно-Кільцевій 3 затопило водою після дощу.",
                EventType = "flood",
                EventTypeUk = "Затоплення",
                UrgencyLevel = UrgencyLevel.MEDIUM,
                Confidence = 0.84,
                DetectedAddress = "вулиця Південно-Кільцева 3",
                Latitude = 48.2549,
                Longitude = 25.9522,
                Source = IncidentSource.Text,
                Status = IncidentStatus.New,
                CreatedAt = now.AddMinutes(-17)
            },
            new()
            {
                OriginalText = "На АЗС ОККО на Хотинській сталася пожежа після ДТП.",
                Transcript = "На АЗС ОККО на Хотинській сталася пожежа після ДТП.",
                EventType = "fire",
                EventTypeUk = "Пожежа",
                UrgencyLevel = UrgencyLevel.HIGH,
                Confidence = 0.86,
                DetectedAddress = "вулиця Хотинська",
                Latitude = 48.3094,
                Longitude = 25.9355,
                Source = IncidentSource.Api,
                Status = IncidentStatus.New,
                Warning = "Подія містить ознаки кількох типів: пожежа та ДТП.",
                CreatedAt = now.AddMinutes(-12)
            },
            new()
            {
                OriginalText = "Дитина має високу температуру і судоми у квартирі на вулиці Героїв Майдану 18.",
                Transcript = "Дитина має високу температуру і судоми у квартирі на вулиці Героїв Майдану 18.",
                EventType = "medical",
                EventTypeUk = "Медична ситуація",
                UrgencyLevel = UrgencyLevel.CRITICAL,
                Confidence = 0.95,
                DetectedAddress = "вулиця Героїв Майдану 18",
                Latitude = 48.2799,
                Longitude = 25.9371,
                Source = IncidentSource.Audio,
                Status = IncidentStatus.Assigned,
                CreatedAt = now.AddMinutes(-8)
            },
            new()
            {
                OriginalText = "На вулиці Калинівській велике підтоплення, автомобілі не можуть проїхати.",
                Transcript = "На вулиці Калинівській велике підтоплення, автомобілі не можуть проїхати.",
                EventType = "flood",
                EventTypeUk = "Затоплення",
                UrgencyLevel = UrgencyLevel.HIGH,
                Confidence = 0.81,
                DetectedAddress = "вулиця Калинівська",
                Latitude = 48.3106,
                Longitude = 25.9483,
                Source = IncidentSource.Text,
                Status = IncidentStatus.Completed,
                CreatedAt = now.AddHours(-3)
            },
            new()
            {
                OriginalText = "Щось гучно вибухнуло біля гаражів на вулиці Коломийській.",
                Transcript = "Щось гучно вибухнуло біля гаражів на вулиці Коломийській.",
                EventType = "unknown",
                EventTypeUk = "Невідомий тип події",
                UrgencyLevel = UrgencyLevel.MEDIUM,
                Confidence = 0.42,
                DetectedAddress = "вулиця Коломийська",
                Latitude = 48.2672,
                Longitude = 25.9075,
                Source = IncidentSource.Text,
                Status = IncidentStatus.Cancelled,
                Warning = "Низька впевненість AI. Потрібна ручна перевірка.",
                CreatedAt = now.AddHours(-5)
            }
        };

        context.Incidents.AddRange(incidents);
        await context.SaveChangesAsync();

        var fireIncident = incidents[0];
        var medicalHighIncident = incidents[1];
        var gasIncident = incidents[2];
        var accidentIncident = incidents[3];
        var medicalCriticalIncident = incidents[6];
        var floodCompletedIncident = incidents[7];

        var assignments = new List<DispatchAssignment>
        {
            new()
            {
                IncidentId = fireIncident.Id,
                EmergencyUnitId = fireUnit.Id,
                VehicleId = fireVehicleA.Id,
                CrewId = fireCrewA.Id,
                Status = AssignmentStatus.Sent,
                DistanceKm = 0.38,
                DispatcherComment = "Підтверджено пожежу у квартирі, направлено перший екіпаж.",
                CreatedAt = now.AddMinutes(-53),
                ConfirmedAt = now.AddMinutes(-51)
            },
            new()
            {
                IncidentId = medicalHighIncident.Id,
                EmergencyUnitId = medicalUnit.Id,
                VehicleId = medicalVehicleA.Id,
                CrewId = medicalCrewA.Id,
                Status = AssignmentStatus.Accepted,
                DistanceKm = 3.15,
                DispatcherComment = "Екіпаж прийняв виклик, рухається до місця.",
                CreatedAt = now.AddMinutes(-38),
                ConfirmedAt = now.AddMinutes(-36)
            },
            new()
            {
                IncidentId = gasIncident.Id,
                EmergencyUnitId = gasUnit.Id,
                VehicleId = gasVehicle.Id,
                CrewId = gasCrew.Id,
                Status = AssignmentStatus.Arrived,
                DistanceKm = 0.12,
                DispatcherComment = "Екіпаж прибув, перевіряє під'їзд.",
                CreatedAt = now.AddMinutes(-29),
                ConfirmedAt = now.AddMinutes(-27)
            },
            new()
            {
                IncidentId = accidentIncident.Id,
                EmergencyUnitId = rescueUnit.Id,
                VehicleId = rescueVehicle.Id,
                CrewId = rescueCrew.Id,
                Status = AssignmentStatus.Confirmed,
                DistanceKm = 2.74,
                DispatcherComment = "Потрібне рятувальне реагування через постраждалих.",
                CreatedAt = now.AddMinutes(-24),
                ConfirmedAt = now.AddMinutes(-23)
            },
            new()
            {
                IncidentId = medicalCriticalIncident.Id,
                EmergencyUnitId = medicalUnit.Id,
                VehicleId = medicalVehicleB.Id,
                CrewId = medicalCrewB.Id,
                Status = AssignmentStatus.Recommended,
                DistanceKm = 4.08,
                DispatcherComment = "Рекомендовано другий медичний екіпаж, очікує підтвердження.",
                CreatedAt = now.AddMinutes(-7)
            },
            new()
            {
                IncidentId = floodCompletedIncident.Id,
                EmergencyUnitId = utilityUnit.Id,
                VehicleId = utilityVehicle.Id,
                CrewId = utilityCrew.Id,
                Status = AssignmentStatus.Completed,
                DistanceKm = 2.95,
                DispatcherComment = "Підтоплення локалізовано, проїзд відновлено.",
                CreatedAt = now.AddHours(-3).AddMinutes(5),
                ConfirmedAt = now.AddHours(-3).AddMinutes(7),
                CompletedAt = now.AddHours(-2).AddMinutes(-10)
            }
        };

        context.DispatchAssignments.AddRange(assignments);

        fireVehicleA.Status = VehicleStatus.Busy;
        medicalVehicleA.Status = VehicleStatus.Busy;
        gasVehicle.Status = VehicleStatus.Busy;
        rescueVehicle.Status = VehicleStatus.Busy;

        fireCrewA.Status = CrewStatus.Busy;
        medicalCrewA.Status = CrewStatus.Busy;
        gasCrew.Status = CrewStatus.Busy;
        rescueCrew.Status = CrewStatus.Busy;

        await context.SaveChangesAsync();
    }

    private static async Task SeedVehicleTelemetryAsync(ApplicationDbContext context)
    {
        if (await context.VehicleTelemetries.AnyAsync())
        {
            return;
        }

        var vehicles = await context.Vehicles.ToListAsync();
        var now = DateTime.UtcNow;

        var telemetry = new List<VehicleTelemetry>();

        foreach (var vehicle in vehicles.Where(x => x.CurrentLatitude.HasValue && x.CurrentLongitude.HasValue))
        {
            telemetry.Add(new VehicleTelemetry
            {
                VehicleId = vehicle.Id,
                Latitude = vehicle.CurrentLatitude!.Value,
                Longitude = vehicle.CurrentLongitude!.Value,
                SpeedKmh = vehicle.Status == VehicleStatus.Busy ? 42 : 0,
                VehicleStatus = vehicle.Status,
                RecordedAt = now.AddMinutes(-20)
            });

            telemetry.Add(new VehicleTelemetry
            {
                VehicleId = vehicle.Id,
                Latitude = vehicle.CurrentLatitude!.Value + 0.001,
                Longitude = vehicle.CurrentLongitude!.Value + 0.001,
                SpeedKmh = vehicle.Status == VehicleStatus.Busy ? 38 : 0,
                VehicleStatus = vehicle.Status,
                RecordedAt = now.AddMinutes(-10)
            });

            telemetry.Add(new VehicleTelemetry
            {
                VehicleId = vehicle.Id,
                Latitude = vehicle.CurrentLatitude!.Value + 0.0015,
                Longitude = vehicle.CurrentLongitude!.Value + 0.0015,
                SpeedKmh = vehicle.Status == VehicleStatus.Busy ? 35 : 0,
                VehicleStatus = vehicle.Status,
                RecordedAt = now.AddMinutes(-3)
            });
        }

        context.VehicleTelemetries.AddRange(telemetry);
        await context.SaveChangesAsync();
    }
}