using Maza.Domain.Catalog;
using Maza.Domain.Gamification;
using Maza.Domain.Geo;
using Maza.Domain.Identity;
using Maza.Domain.Menu;
using Maza.Domain.Reviews;
using Maza.Domain.Venues;
using Microsoft.EntityFrameworkCore;
using NetTopologySuite.Geometries;

namespace Maza.Infrastructure.Persistence.Seed;

public static class DataSeeder
{
    private static readonly GeometryFactory Geo = new(new PrecisionModel(), 4326);

    public static async Task SeedAsync(MazaDbContext db)
    {
        var roles = await SeedRolesAsync(db);
        var cities = await SeedCitiesAsync(db);
        await SeedDistrictsAsync(db, cities);
        var categories = await SeedVenueCategoriesAsync(db);
        var cuisines = await SeedCuisinesAsync(db);
        var features = await SeedFeaturesAsync(db);
        var dishes = await SeedDishesAsync(db);
        await SeedBadgesAsync(db);

        var dushanbe = cities["dushanbe"];
        var admin = await SeedUserAsync(db, "+992900000001", "admin", roles["SuperAdmin"], dushanbe.Id);
        var manager = await SeedUserAsync(db, "+992900000002", "venue_manager", roles["VenueManager"], dushanbe.Id);
        var reviewer1 = await SeedUserAsync(db, "+992900000003", "shabnam", roles["User"], dushanbe.Id);
        var reviewer2 = await SeedUserAsync(db, "+992900000004", "farrukh", roles["User"], dushanbe.Id);
        await SeedUserAsync(db, "+992900000005", "moderator", roles["Moderator"], dushanbe.Id);
        await SeedUserAsync(db, "+992900000006", "content_manager", roles["ContentManager"], dushanbe.Id);

        var dushanbeDistricts = await db.Districts.Where(d => d.CityId == dushanbe.Id).ToListAsync();
        await SeedVenuesAsync(db, dushanbe, GetDushanbeVenues(), categories, cuisines, features, dishes, dushanbeDistricts, manager, reviewer1, reviewer2);

        foreach (var cityKey in new[] { "khujand", "bokhtar", "kulob", "khorog", "istaravshan" })
        {
            var city = cities[cityKey];
            var districts = await db.Districts.Where(d => d.CityId == city.Id).ToListAsync();
            await SeedVenuesAsync(db, city, GetRegionalVenues(cityKey), categories, cuisines, features, dishes, districts, manager, reviewer1, reviewer2);
        }

        await db.SaveChangesAsync();
    }

    private static async Task<Dictionary<string, Role>> SeedRolesAsync(MazaDbContext db)
    {
        var codes = new[] { "User", "Expert", "VenueManager", "Moderator", "ContentManager", "Admin", "SuperAdmin" };
        var existing = await db.Roles.ToDictionaryAsync(r => r.Code);
        foreach (var code in codes)
        {
            if (!existing.ContainsKey(code))
            {
                var role = new Role { Code = code, Name = code };
                db.Roles.Add(role);
                existing[code] = role;
            }
        }
        await db.SaveChangesAsync();
        return existing;
    }

    private static async Task<Dictionary<string, City>> SeedCitiesAsync(MazaDbContext db)
    {
        var data = new[]
        {
            ("dushanbe", "Душанбе", "Душанбе", "Dushanbe", "DU"),
            ("khujand", "Худжанд", "Хуҷанд", "Khujand", "SU"),
            ("bokhtar", "Бохтар", "Бохтар", "Bokhtar", "KT"),
            ("kulob", "Куляб", "Кӯлоб", "Kulob", "KT"),
            ("khorog", "Хорог", "Хоруғ", "Khorog", "GB"),
            ("istaravshan", "Истаравшан", "Истаравшан", "Istaravshan", "SU"),
        };

        var existing = await db.Cities.ToDictionaryAsync(c => c.NameEn.ToLowerInvariant());
        var result = new Dictionary<string, City>();
        foreach (var (code, ru, tj, en, region) in data)
        {
            if (!existing.TryGetValue(en.ToLowerInvariant(), out var city))
            {
                city = new City { NameRu = ru, NameTj = tj, NameEn = en, RegionCode = region };
                db.Cities.Add(city);
            }
            result[code] = city;
        }
        await db.SaveChangesAsync();
        return result;
    }

    private static async Task SeedDistrictsAsync(MazaDbContext db, Dictionary<string, City> cities)
    {
        var districtsByCity = new Dictionary<string, (string Ru, string Tj, string En)[]>
        {
            ["dushanbe"] = new[]
            {
                ("Сино", "Сино", "Sino"),
                ("Исмоили Сомони", "Исмоили Сомонӣ", "Ismoili Somoni"),
                ("Фирдавси", "Фирдавсӣ", "Firdavsi"),
            },
            ["khujand"] = new[]
            {
                ("Центральный", "Марказӣ", "Central"),
                ("Северный", "Шимолӣ", "Northern"),
                ("Промзона", "Минтақаи саноатӣ", "Industrial"),
            },
            ["bokhtar"] = new[]
            {
                ("Центральный", "Марказӣ", "Central"),
                ("Южный", "Ҷанубӣ", "Southern"),
            },
            ["kulob"] = new[]
            {
                ("Центральный", "Марказӣ", "Central"),
                ("Восточный", "Шарқӣ", "Eastern"),
            },
            ["khorog"] = new[]
            {
                ("Центральный", "Марказӣ", "Central"),
                ("Шохдара", "Шохдара", "Shokhdara"),
            },
            ["istaravshan"] = new[]
            {
                ("Центральный", "Марказӣ", "Central"),
                ("Старый город", "Шаҳри куҳна", "Old Town"),
            },
        };

        foreach (var (cityKey, data) in districtsByCity)
        {
            var city = cities[cityKey];
            var existing = await db.Districts.Where(d => d.CityId == city.Id).Select(d => d.NameEn).ToListAsync();
            foreach (var (ru, tj, en) in data)
            {
                if (!existing.Contains(en))
                {
                    db.Districts.Add(new District { CityId = city.Id, NameRu = ru, NameTj = tj, NameEn = en });
                }
            }
        }
        await db.SaveChangesAsync();
    }

    private static async Task<Dictionary<string, VenueCategory>> SeedVenueCategoriesAsync(MazaDbContext db)
    {
        var data = new[]
        {
            ("restaurant", "Ресторан", "Тарабхона", "Restaurant"),
            ("teahouse", "Чойхона", "Чойхона", "Teahouse"),
            ("banquet_hall", "Тойхона", "Тойхона", "Banquet hall"),
            ("recreation", "Зона отдыха", "Истироҳатгоҳ", "Recreation area"),
            ("cafe", "Кофейня", "Кафе", "Cafe"),
            ("bakery", "Кондитерская", "Қанноди", "Bakery"),
            ("fastfood", "Фастфуд", "Фастфуд", "Fastfood"),
        };
        return await SeedCodedDictionaryAsync(db, db.VenueCategories, data, (code, ru, tj, en) => new VenueCategory { Code = code, NameRu = ru, NameTj = tj, NameEn = en });
    }

    private static async Task<Dictionary<string, Cuisine>> SeedCuisinesAsync(MazaDbContext db)
    {
        var data = new[]
        {
            ("tajik", "Таджикская", "Тоҷикӣ", "Tajik"),
            ("uzbek", "Узбекская", "Ӯзбекӣ", "Uzbek"),
            ("european", "Европейская", "Аврупоӣ", "European"),
            ("asian", "Азиатская", "Осиёӣ", "Asian"),
            ("fastfood", "Фастфуд", "Фастфуд", "Fastfood"),
            ("coffee", "Кофе", "Қаҳва", "Coffee"),
            ("pamiri", "Памирская/бадахшонская", "Помирӣ/Бадахшонӣ", "Pamiri"),
        };
        return await SeedCodedDictionaryAsync(db, db.Cuisines, data, (code, ru, tj, en) => new Cuisine { Code = code, NameRu = ru, NameTj = tj, NameEn = en });
    }

    private static async Task<Dictionary<string, Feature>> SeedFeaturesAsync(MazaDbContext db)
    {
        var data = new (string Code, string Ru, string Tj, string En, string Icon)[]
        {
            ("parking", "Парковка", "Боргоҳ", "Parking", "parking"),
            ("wifi", "Wi-Fi", "Wi-Fi", "Wi-Fi", "wifi"),
            ("delivery", "Доставка", "Расонидан", "Delivery", "delivery"),
            ("terrace", "Терраса", "Тарраса", "Terrace", "terrace"),
            ("hookah", "Кальян", "Қалён", "Hookah", "hookah"),
            ("live_music", "Живая музыка", "Мусиқии зинда", "Live music", "music"),
            ("cabins", "Кабинки", "Кабинаҳо", "Private cabins", "cabin"),
            ("kids_zone", "Детская зона", "Гӯшаи кӯдакон", "Kids zone", "kids"),
            ("namozxona", "Намазхона", "Намозхона", "Prayer room", "prayer"),
            ("tapchan", "Тапчан", "Тапчан", "Tapchan", "tapchan"),
            ("river", "У реки", "Дар канори дарё", "By the river", "river"),
            ("pool", "Бассейн", "Ҳавз", "Pool", "pool"),
            ("night_open", "Работает ночью", "Шабона кор мекунад", "Open at night", "night"),
        };
        var existing = await db.Features.ToDictionaryAsync(f => f.Code);
        var result = new Dictionary<string, Feature>();
        foreach (var (code, ru, tj, en, icon) in data)
        {
            if (!existing.TryGetValue(code, out var feature))
            {
                feature = new Feature { Code = code, NameRu = ru, NameTj = tj, NameEn = en, Icon = icon };
                db.Features.Add(feature);
            }
            result[code] = feature;
        }
        await db.SaveChangesAsync();
        return result;
    }

    private static async Task<Dictionary<string, Dish>> SeedDishesAsync(MazaDbContext db)
    {
        var data = new[]
        {
            ("osh_palav", "Оши палав (плов)", "Оши палав", "Osh palav (pilaf)"),
            ("qurutob", "Куртоб", "Қурутоб", "Qurutob"),
            ("shakarob", "Шакароб", "Шакароб", "Shakarob"),
            ("mastoba", "Мастоба", "Мастоба", "Mastoba"),
            ("ugro", "Угро", "Угро", "Ugro"),
            ("manti", "Манты", "Манту", "Manti"),
            ("samboca", "Самбуса", "Самбӯса", "Samboca"),
            ("kabob", "Кабоб", "Кабоб", "Kabob"),
            ("lagman", "Лагман", "Лағман", "Lagman"),
            ("shurbo", "Шурбо", "Шӳрбо", "Shurbo"),
            ("chakka", "Чакка", "Чакка", "Chakka"),
            ("shir_choy", "Ширчой", "Ширчой", "Shir choy (milk tea)"),
            ("bichak", "Бичак", "Бичак", "Bichak"),
        };
        return await SeedCodedDictionaryAsync(db, db.Dishes, data, (code, ru, tj, en) => new Dish { Code = code, NameRu = ru, NameTj = tj, NameEn = en });
    }

    private static async Task SeedBadgesAsync(MazaDbContext db)
    {
        var data = new[]
        {
            ("first_review", "Первый отзыв", "Аввалин шарх", "First review", "star",
                "Оставьте свой первый отзыв о заведении", "Аввалин шарҳи худро дар бораи муассиса гузоред", "Leave your first review about a venue"),
            ("gourmand", "Гурман", "Хушхурок", "Gourmand", "trophy",
                "Оставьте 10 отзывов", "10 шарҳ гузоред", "Leave 10 reviews"),
            ("explorer", "Исследователь", "Кашшоф", "Explorer", "map",
                "Подтвердите визит в 5 разных заведениях", "Ташрифро дар 5 муассисаи гуногун тасдиқ кунед", "Verify a visit at 5 different venues"),
            ("dish_collector", "Коллекционер блюд", "Ҷамъкунандаи таом", "Dish collector", "passport",
                "Оцените 5 разных блюд в гастро-паспорте", "5 таоми гуногунро дар гастро-шиноснома баҳо диҳед", "Rate 5 different dishes in your gastro passport"),
        };

        var existingCodes = await db.Badges.ToDictionaryAsync(b => b.Code);
        foreach (var (code, ru, tj, en, icon, descRu, descTj, descEn) in data)
        {
            if (existingCodes.TryGetValue(code, out var existing))
            {
                existing.DescriptionRu ??= descRu;
                existing.DescriptionTj ??= descTj;
                existing.DescriptionEn ??= descEn;
            }
            else
            {
                db.Badges.Add(new Badge
                {
                    Code = code, NameRu = ru, NameTj = tj, NameEn = en, Icon = icon,
                    DescriptionRu = descRu, DescriptionTj = descTj, DescriptionEn = descEn,
                });
            }
        }
        await db.SaveChangesAsync();
    }

    private static async Task<Dictionary<string, T>> SeedCodedDictionaryAsync<T>(
        MazaDbContext db,
        DbSet<T> set,
        (string Code, string Ru, string Tj, string En)[] data,
        Func<string, string, string, string, T> factory)
        where T : class
    {
        var codeProp = typeof(T).GetProperty("Code")!;
        var existing = await set.ToListAsync();
        var existingCodes = existing.ToDictionary(e => (string)codeProp.GetValue(e)!);
        var result = new Dictionary<string, T>();
        foreach (var (code, ru, tj, en) in data)
        {
            if (!existingCodes.TryGetValue(code, out var entity))
            {
                entity = factory(code, ru, tj, en);
                set.Add(entity);
            }
            result[code] = entity;
        }
        await db.SaveChangesAsync();
        return result;
    }

    private static async Task<User> SeedUserAsync(MazaDbContext db, string phone, string nickname, Role role, long cityId)
    {
        var user = await db.Users.Include(u => u.UserRoles).FirstOrDefaultAsync(u => u.Phone == phone);
        if (user is null)
        {
            user = new User
            {
                Phone = phone,
                Nickname = nickname,
                DefaultCityId = cityId,
                Status = "active",
            };
            db.Users.Add(user);
            await db.SaveChangesAsync();
        }

        var hasRole = await db.UserRoles.AnyAsync(ur => ur.UserId == user.Id && ur.RoleId == role.Id);
        if (!hasRole)
        {
            db.UserRoles.Add(new UserRole { UserId = user.Id, RoleId = role.Id });
            await db.SaveChangesAsync();
        }

        return user;
    }

    private static async Task SeedVenuesAsync(
        MazaDbContext db,
        City city,
        VenueSeed[] demoVenues,
        Dictionary<string, VenueCategory> categories,
        Dictionary<string, Cuisine> cuisines,
        Dictionary<string, Feature> features,
        Dictionary<string, Dish> dishes,
        List<District> districts,
        User manager,
        User reviewer1,
        User reviewer2)
    {
        if (await db.Venues.AnyAsync(v => v.CityId == city.Id))
        {
            return;
        }

        // Districts have no stored geo-boundaries in the seed data, so venues are assigned to a
        // district by a simple round-robin split (sensible enough to demo the district filter end to end).
        var districtByIndex = districts.OrderBy(d => d.Id).ToArray();

        var reviewTexts = new[]
        {
            ("Очень понравилось, кухня на высоте!", (short)5, (short)5, (short)4, (short)4, (short)5),
            ("Хорошее место, но немного дорого.", (short)4, (short)3, (short)4, (short)3, (short)4),
        };

        for (var venueIndex = 0; venueIndex < demoVenues.Length; venueIndex++)
        {
            var v = demoVenues[venueIndex];
            var district = districtByIndex.Length > 0 ? districtByIndex[venueIndex % districtByIndex.Length] : null;

            var venue = new Venue
            {
                Name = v.Name,
                CategoryId = categories[v.CategoryCode].Id,
                CityId = city.Id,
                DistrictId = district?.Id,
                OwnerId = manager.Id,
                Description = $"{v.Name} — заведение в г. {city.NameRu}.",
                Address = district is not null ? $"г. {city.NameRu}, р-н {district.NameRu}" : $"г. {city.NameRu}",
                Location = Geo.CreatePoint(new Coordinate(v.Lng, v.Lat)),
                AvgCheck = v.AvgCheck,
                PriceLevel = v.PriceLevel,
                Phone = "+992370000000",
                IsHalal = true,
                Status = "published",
                IsVerified = true,
            };

            foreach (var cuisineCode in v.CuisineCodes)
            {
                venue.VenueCuisines.Add(new VenueCuisine { CuisineId = cuisines[cuisineCode].Id });
            }
            foreach (var featureCode in v.FeatureCodes)
            {
                venue.VenueFeatures.Add(new VenueFeature { FeatureId = features[featureCode].Id });
            }
            for (short day = 0; day <= 6; day++)
            {
                venue.Hours.Add(new VenueHours { Weekday = day, OpenTime = new TimeOnly(9, 0), CloseTime = new TimeOnly(23, 0) });
            }
            // Roughly half of the (halal) venues also publish special Ramadan hours, giving the
            // isRamadanMenu filter real demo data (extended evening hours for iftar/suhoor).
            if (venue.IsHalal && venueIndex % 2 == 0)
            {
                for (short day = 0; day <= 6; day++)
                {
                    venue.Hours.Add(new VenueHours { Weekday = day, OpenTime = new TimeOnly(18, 0), CloseTime = new TimeOnly(2, 0), IsRamadan = true });
                }
            }
            for (var i = 0; i < 4; i++)
            {
                venue.Media.Add(new VenueMedia { Type = "photo", Url = $"https://picsum.photos/seed/{Uri.EscapeDataString(v.Name)}{i}/800/600", SortOrder = i, IsCover = i == 0 });
            }

            var menuCategory = new MenuCategory { NameRu = "Основные блюда", NameTj = "Хӯрокҳои асосӣ", NameEn = "Main dishes", SortOrder = 0 };
            venue.MenuCategories.Add(menuCategory);
            foreach (var dishCode in v.DishCodes)
            {
                var dish = dishes[dishCode];
                venue.MenuItems.Add(new MenuItem
                {
                    MenuCategory = menuCategory,
                    DishId = dish.Id,
                    Name = dish.NameRu,
                    Price = v.AvgCheck,
                    IsAvailable = true,
                });
            }

            db.Venues.Add(venue);
            await db.SaveChangesAsync();

            var reviewers = new[] { reviewer1, reviewer2 };
            for (var i = 0; i < reviewTexts.Length; i++)
            {
                var (text, food, service, atmosphere, price, clean) = reviewTexts[i];
                var review = new Review
                {
                    VenueId = venue.Id,
                    UserId = reviewers[i % reviewers.Length].Id,
                    Text = text,
                    RatingFood = food,
                    RatingService = service,
                    RatingAtmosphere = atmosphere,
                    RatingPrice = price,
                    RatingCleanliness = clean,
                    VisitVerified = true,
                    VisitLocation = venue.Location,
                    Status = "published",
                };
                db.Reviews.Add(review);
            }
            await db.SaveChangesAsync();

            var venueReviews = await db.Reviews.Where(r => r.VenueId == venue.Id).ToListAsync();
            venue.ReviewsCount = venueReviews.Count;
            venue.RatingOverall = Math.Round(
                (decimal)venueReviews.Average(r => (r.RatingFood + r.RatingService + r.RatingAtmosphere + r.RatingPrice + r.RatingCleanliness) / 5.0),
                2);
        }

        await db.SaveChangesAsync();
    }

    private static VenueSeed[] GetDushanbeVenues() => new[]
    {
        new VenueSeed("Сафар Палов", "restaurant", new[] { "tajik" }, new[] { "parking", "wifi", "namozxona" }, 38.5598, 68.7870, 80, 2, new[] { "osh_palav", "shurbo", "chakka" }),
        new VenueSeed("Чойхона Рохат", "teahouse", new[] { "tajik" }, new[] { "tapchan", "wifi", "namozxona" }, 38.5728, 68.7793, 50, 1, new[] { "qurutob", "shakarob", "chakka" }),
        new VenueSeed("Дилкушо Чойхона", "teahouse", new[] { "tajik", "uzbek" }, new[] { "tapchan", "river" }, 38.5650, 68.7950, 45, 1, new[] { "osh_palav", "mastoba" }),
        new VenueSeed("Кохи Тойхона Шафран", "banquet_hall", new[] { "tajik", "european" }, new[] { "parking", "cabins", "live_music" }, 38.5500, 68.7700, 150, 3, new[] { "osh_palav", "kabob", "manti" }),
        new VenueSeed("Lagman House", "fastfood", new[] { "asian", "fastfood" }, new[] { "delivery", "wifi" }, 38.5790, 68.7800, 35, 1, new[] { "lagman", "manti", "samboca" }),
        new VenueSeed("Kabob Grill", "restaurant", new[] { "tajik", "uzbek" }, new[] { "parking", "terrace" }, 38.5610, 68.7920, 60, 2, new[] { "kabob", "lagman", "ugro" }),
        new VenueSeed("Coffee & Cake", "cafe", new[] { "coffee", "european" }, new[] { "wifi", "kids_zone" }, 38.5680, 68.7850, 40, 2, new[] { "samboca" }),
        new VenueSeed("Sweet Dushanbe Bakery", "bakery", new[] { "european" }, new[] { "wifi" }, 38.5740, 68.7700, 30, 1, new[] { "samboca" }),
        new VenueSeed("Истироҳат Боғ", "recreation", new[] { "tajik" }, new[] { "pool", "tapchan", "night_open" }, 38.5450, 68.8000, 70, 2, new[] { "osh_palav", "kabob" }),
        new VenueSeed("Хоросон Манту", "restaurant", new[] { "tajik", "asian" }, new[] { "wifi", "namozxona" }, 38.5820, 68.7750, 55, 2, new[] { "manti", "samboca", "ugro" }),
    };

    private static VenueSeed[] GetRegionalVenues(string cityKey) => cityKey switch
    {
        "khujand" => new[]
        {
            new VenueSeed("Чойхона Сугд", "teahouse", new[] { "tajik" }, new[] { "tapchan", "wifi", "namozxona" }, 40.2845, 69.6225, 45, 1, new[] { "qurutob", "shakarob" }),
            new VenueSeed("Леваки Хучанд", "restaurant", new[] { "tajik", "uzbek" }, new[] { "parking", "terrace" }, 40.2810, 69.6195, 65, 2, new[] { "osh_palav", "kabob", "lagman" }),
            new VenueSeed("Кохи Арбоб Тойхона", "banquet_hall", new[] { "tajik", "european" }, new[] { "parking", "cabins", "live_music" }, 40.2860, 69.6260, 140, 3, new[] { "osh_palav", "manti", "kabob" }),
            new VenueSeed("Сирдарьё Истироҳат", "recreation", new[] { "tajik" }, new[] { "river", "tapchan", "night_open" }, 40.2790, 69.6175, 70, 2, new[] { "shurbo", "kabob" }),
            new VenueSeed("Sugd Fast Food", "fastfood", new[] { "fastfood", "asian" }, new[] { "delivery", "wifi" }, 40.2830, 69.6240, 30, 1, new[] { "lagman", "samboca" }),
        },
        "bokhtar" => new[]
        {
            new VenueSeed("Чойхона Вахш", "teahouse", new[] { "tajik" }, new[] { "tapchan", "namozxona" }, 37.8350, 68.7825, 40, 1, new[] { "qurutob", "mastoba" }),
            new VenueSeed("Бохтар Гриль", "restaurant", new[] { "tajik", "uzbek" }, new[] { "parking", "terrace" }, 37.8310, 68.7775, 55, 2, new[] { "kabob", "osh_palav" }),
            new VenueSeed("Хатлон Тойхона", "banquet_hall", new[] { "tajik" }, new[] { "parking", "cabins" }, 37.8365, 68.7840, 120, 2, new[] { "osh_palav", "manti", "kabob" }),
            new VenueSeed("Пахта Кафе", "cafe", new[] { "coffee", "european" }, new[] { "wifi", "kids_zone" }, 37.8300, 68.7800, 35, 1, new[] { "samboca" }),
        },
        "kulob" => new[]
        {
            new VenueSeed("Чойхона Кулоб", "teahouse", new[] { "tajik" }, new[] { "tapchan", "wifi", "namozxona" }, 37.9130, 69.7860, 42, 1, new[] { "qurutob", "shakarob" }),
            new VenueSeed("Сангтуда Ресторан", "restaurant", new[] { "tajik" }, new[] { "parking", "terrace" }, 37.9090, 69.7815, 58, 2, new[] { "osh_palav", "kabob", "ugro" }),
            new VenueSeed("Кулоб Тойхона", "banquet_hall", new[] { "tajik", "european" }, new[] { "parking", "cabins", "live_music" }, 37.9140, 69.7870, 130, 3, new[] { "osh_palav", "manti" }),
            new VenueSeed("Бустон Истироҳат", "recreation", new[] { "tajik" }, new[] { "tapchan", "river" }, 37.9080, 69.7800, 65, 2, new[] { "shurbo", "chakka" }),
        },
        "khorog" => new[]
        {
            new VenueSeed("Помир Хона", "restaurant", new[] { "pamiri", "tajik" }, new[] { "river", "terrace" }, 37.4925, 71.5530, 60, 2, new[] { "shir_choy", "bichak", "chakka" }),
            new VenueSeed("Чойхона Гунчд", "teahouse", new[] { "pamiri", "tajik" }, new[] { "tapchan", "namozxona" }, 37.4895, 71.5495, 40, 1, new[] { "shir_choy", "qurutob" }),
            new VenueSeed("Бадахшон Дастархон", "restaurant", new[] { "pamiri" }, new[] { "parking", "wifi" }, 37.4940, 71.5560, 55, 2, new[] { "bichak", "mastoba", "chakka" }),
            new VenueSeed("Шохдара Истироҳат", "recreation", new[] { "pamiri", "tajik" }, new[] { "river", "tapchan", "night_open" }, 37.4880, 71.5475, 50, 2, new[] { "shir_choy", "samboca" }),
        },
        "istaravshan" => new[]
        {
            new VenueSeed("Чойхона Муғ", "teahouse", new[] { "tajik" }, new[] { "tapchan", "wifi", "namozxona" }, 39.9105, 69.0050, 38, 1, new[] { "qurutob", "shakarob" }),
            new VenueSeed("Калъаи Кухна Ресторан", "restaurant", new[] { "tajik", "uzbek" }, new[] { "parking", "terrace" }, 39.9075, 69.0010, 52, 2, new[] { "osh_palav", "kabob", "manti" }),
            new VenueSeed("Истаравшан Тойхона", "banquet_hall", new[] { "tajik" }, new[] { "parking", "cabins" }, 39.9115, 69.0065, 115, 2, new[] { "osh_palav", "manti", "kabob" }),
            new VenueSeed("Шарбати Бозор Кафе", "bakery", new[] { "european" }, new[] { "wifi" }, 39.9090, 69.0030, 28, 1, new[] { "samboca" }),
        },
        _ => Array.Empty<VenueSeed>(),
    };

    private record VenueSeed(
        string Name,
        string CategoryCode,
        string[] CuisineCodes,
        string[] FeatureCodes,
        double Lat,
        double Lng,
        int AvgCheck,
        short PriceLevel,
        string[] DishCodes);
}
