
using HelperLib;
using Majula.Ui.Menus;
using Majula.Infrastructure.Repositories;
using Majula.Core.Services;
using Majula.Core.Interfaces;

//Kontraktet                    = Val av implementation 
IGuestRepository guestRepository = new GuestRepository();
GuestService guestService = new(guestRepository);
GuestMenu guestMenu = new(guestService);

IRoomRepository roomRepository = new RoomRepository();
RoomService roomService = new(roomRepository);
RoomMenu roomMenu = new(roomService);

IBookingRepository bookingRepository = new BookingRepository();
BookingService bookingService = new(bookingRepository);
BookingMenu bookingMenu = new(bookingService,guestService,roomService,guestMenu);

ReceptionMeny receptionMeny = new(bookingMenu,guestMenu,roomMenu,bookingService);

receptionMeny.ShowReceptionMeny();
