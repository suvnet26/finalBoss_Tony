Förslag på tester xUnit.

1.  Datumchecka så man inte kan boka med ett checkOut <= CheckIn
2.  Skall ej kunna gå att boka rum med 0 gäster
3.  Bokningar skall ej kunna understiga 0 :- men det skall gå att boka 
    ett rum för just 0:- (Typ ägaren eller något annat fall)
4.  Sätta upp några regler för dubbelbokningar (Överlappande tider)
5.  Någon form av Prisberäkning kolla så att värden stämmer..


////////
    Testområde	    Testfall	                    Förväntat resultat
    Datum	        Checkout före CheckIn	        Nekas
    Datum	        Checkout samma dag som CheckIn	Nekas
    Datum	        Checkout efter CheckIn	        Godkänns
    Gäster	        0 gäster	                    Nekas
    Gäster	        Fler gäster än antalet bäddar	Nekas
    Pris	        Negativt pris	                Nekas
    Pris	        0 kr	                        Godkänns
    Pris	        Positivt pris	                Godkänns
    Pris            Beräkna priser manuellt
                    (i testet) och kolla
                    om det matchar                  Godkänns
    Dubbelbokning	Överlappande datum för samma rum    
                                                    Nekas
    Dubbelbokning	Incheckning samma dag som 
                    föregående gäst checkar ut      Godkänns
    	                                    
///////////////
Todo:

1: skapa menyn, med alla submenyer (egna menyer ?)

//////////////
SideQuests:

1:  Skapa en kalender för att kunna snabbt kunna 
    överblicka rumstillgänglighet. 
    Kanske även en kalender för enskilda rum ?

2: Anonyminserings tjänst för Gäster GDPR.
