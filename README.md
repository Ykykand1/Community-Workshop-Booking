🎨 Community Workshop Booking

Platformë ku organizatorët lokalë publikojnë workshop-e dhe komuniteti rezervon vendin e vet.

   

Thelbi • Funksionalitetet 

💡 Çfarë është

Community Workshop Booking është një sistem rezervimesh që lidh organizatorët lokalë me njerëzit që duan të marrin pjesë: një kurs qeramike, një takim programimi apo një seancë yoga.

Organizatori publikon aktivitetin, pjesëmarrësi regjistrohet dhe sistemi mban llogari për vendet.


💡 Thelbi

Një kurs qeramike, një takim programimi apo një seancë yoga kanë të njëjtin problem: vende të kufizuara dhe njerëz që duan të sigurojnë njërin prej tyre. Ky REST API menaxhon gjithë rrugën, nga krijimi i workshop-it te regjistrimi.

Ideja qendrore është Registration: jo thjesht një lidhje mes përdoruesit dhe workshop-it, por një rezervim me datë dhe status, mbi të cilin mbështeten rregullat e biznesit.

👥 Për kë është

Pjesëmarrësi -> Krijon llogari, shikon workshop-et dhe regjistrohet

Organizatori -> Krijon workshop-e dhe menaxhon të vetat

Administratori ->Menaxhon kategoritë, vendet e aktiviteteve dhe workshop-et

✨ Funksionalitetet

🎟️ Rezervimet

Vendet e lira në kohë reale: SeatsLeft llogaritet nga regjistrimet aktive.

Pa mbirezervim: një regjistrim aktiv refuzohet kur workshop-i është plot.

Pa dyfishime: kontroll në service dhe unique index mbi (UserId, WorkshopId).

🔐 Siguria dhe rolet

Llogari me ASP.NET Core Identity dhe tokena JWT (3 orë).

Tri role: Admin, Organizer, Attendee (roli fillestar).

Autorizim sipas pronësisë: organizatori ndryshon dhe fshin vetëm workshop-et e veta.

🗂️ Menaxhimi

CRUD për kategori, venue, workshop-e dhe regjistrime.

Statuset e workshop-it: Draft (0), Published (1), Completed (2), Cancelled (3).

Soft delete me EF Core global query filters.

✅ Validimet

Fillimi nuk mund të jetë në të kaluarën.

Mbarimi duhet të jetë pas fillimit.

Emri i kategorisë duhet të jetë unik.
