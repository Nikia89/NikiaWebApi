# Nikia Walters Web API

ASP.NET Core Web API assignment using .NET 10, Entity Framework Core Code First, SQLite, Git, and NSwag.

## Tables

### StudentInfos
- Id
- FullName
- CollegeProgram
- YearInProgram
- FavoriteMajorCourse
- FavoriteElectiveCourse

### Favorites
- Id
- Fireworks
- FavoriteBands
- FavoriteNascarDrivers
- FavoriteFootballTeam
- FavoriteRollerCoasters

## How to run

1. Open the folder in Visual Studio.
2. Make sure .NET 10 SDK is installed.
3. Restore NuGet packages if Visual Studio asks.
4. Press the green Run button.
5. Open the NSwag page at:

```text
/swagger
```

## CRUD endpoints

### StudentInfoController
- GET `/api/StudentInfo`
- GET `/api/StudentInfo/0`
- GET `/api/StudentInfo/1`
- POST `/api/StudentInfo`
- PUT `/api/StudentInfo/1`
- DELETE `/api/StudentInfo/1`

### FavoritesController
- GET `/api/Favorites`
- GET `/api/Favorites/0`
- GET `/api/Favorites/1`
- POST `/api/Favorites`
- PUT `/api/Favorites/1`
- DELETE `/api/Favorites/1`

If the GET id is blank, null, or 0, the API returns the first five records.
If a real id is entered, the API returns that one record.
