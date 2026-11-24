using Microsoft.EntityFrameworkCore;

namespace Community_Workshop_Booking.Data;

public static  class DataExtension
{
    //migrim automatike i ndryshimeve ne nisje 
    public static void MigrateDatabase(this WebApplication app)
    {
        //krijojme nje scope 
        using var scope = app.Services.CreateScope();
        //marrim instancen e Context
        var dbContext = scope.ServiceProvider.GetRequiredService<CommunityWorkshopContext>();
        //kontrollon migrimet e paperdorura dhe i aplikon automatikisht ne databaze
        dbContext.Database.Migrate();
    }
}