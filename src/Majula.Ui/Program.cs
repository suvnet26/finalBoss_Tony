
using HelperLib;
using Majula.Ui.Menus;
using Majula.Infrastructure.SqlRepositories;
using Majula.Core.Services;
using Majula.Core.Interfaces;

//Kontraktet Interfacet  = Val av implementation 

// Steg 1: Välj Repo
IGuestRepository guestRepository = new GuestSqlRepository();
IBookingRepository bookingRepository = new BookingSqlRepository();
IRoomRepository roomRepository = new RoomSqlRepository();

// Steg 2: Injecta valt repo till rätt service.
RoomService roomService = new(roomRepository);
GuestService guestService = new(guestRepository);
BookingService bookingService = new(bookingRepository);

// Steg 3: Injecta service till meny
GuestMenu guestMenu = new(guestService);
BookingMenu bookingMenu = new(bookingService, guestService, roomService, guestMenu);
RoomMenu roomMenu = new(roomService, bookingService);

ReceptionMeny receptionMeny = new(bookingMenu, guestMenu, roomMenu, bookingService);

receptionMeny.ShowReceptionMeny();
