# WebShop – E-handelsapplikation (ASP.NET Core)

En komplett e-handelswebbplats byggd i C# och ASP.NET Core MVC. Användare kan bläddra bland produkter, lägga dem i en kundvagn, registrera konto, logga in, betala och få en orderbekräftelse via e-post. Det finns även ett adminområde för att hantera produkter.

> Byggt som ett portföljprojekt för att visa fullstack-utveckling i .NET – från databas till gränssnitt, med fokus på säkerhet.

## 📸 Demo
<!-- Lägg till en skärmbild: spara den som demo.png i projektmappen och avkommentera raden nedan -->
<!-- ![WebShop](demo.png) -->

## ✨ Funktioner
- Startsida med kategori-navigering och animerad 3D-design
- Produktkatalog med bilder, kategorier och sökfunktion
- Produktdetaljsidor
- Kundvagn (sessionbaserad) – lägg till, ta bort, se totalsumma
- Användarkonton: registrering, inloggning och utloggning (ASP.NET Identity)
- Kassa med flera betalsätt: Swish, Kort, Klarna, Banköverföring (simulerade)
- Orderbekräftelse skickas automatiskt via e-post (MailKit)
- "Mina beställningar" – orderhistorik per inloggad användare
- Adminområde: skapa, ändra och ta bort produkter

## 🔐 Säkerhet
- Lösenord hashas (lagras aldrig i klartext) – ASP.NET Core Identity
- Kontolåsning efter 5 misslyckade inloggningar (skydd mot brute force)
- Starka lösenordskrav (längd + blandade tecken)
- CSRF-skydd (anti-forgery) på alla formulär
- HTTPS-omdirigering och HSTS i produktion
- Hemligheter (t.ex. e-postlösenord) lagras med .NET user-secrets – aldrig i koden eller på GitHub

## 🛠️ Tech stack
- Språk & ramverk: C# · ASP.NET Core MVC · .NET 8
- Databas: SQLite med Entity Framework Core (Code First + Migrations)
- Autentisering: ASP.NET Core Identity
- E-post: MailKit
- Frontend: Razor Views, Bootstrap, CSS 3D

## 🚀 Kom igång
Förutsätter .NET 8 SDK (https://dotnet.microsoft.com/download).

    git clone https://github.com/naveenbl1202/webshop.git
    cd webshop
    dotnet ef database update
    dotnet run

Öppna sedan adressen som visas i terminalen (t.ex. http://localhost:5063).

För att aktivera e-postutskick, lägg till SMTP-uppgifter via user-secrets:

    dotnet user-secrets set "Smtp:Host" "smtp.gmail.com"
    dotnet user-secrets set "Smtp:Port" "587"
    dotnet user-secrets set "Smtp:User" "din@email.com"
    dotnet user-secrets set "Smtp:Pass" "ditt-app-lösenord"

## 🧠 Vad jag lärde mig
- Bygga en fullständig MVC-applikation från databas till gränssnitt
- Datamodellering och relationer med Entity Framework Core (migrations)
- Säker användarhantering med ASP.NET Core Identity (hashning, kontolåsning)
- Sessionhantering (kundvagn), CRUD-operationer och e-postintegration
- Att hålla hemligheter borta från källkoden med user-secrets

## 🔭 Möjliga vidareutvecklingar
- Rollbaserad behörighet (separat admin-roll)
- Riktig betalning via en betaltjänst (t.ex. Stripe)
- Produktbilder via uppladdning i stället för URL

## 👤 Författare
Naveen Bangalore Lakshminarayan · Malmö · naveenbl1202@gmail.com
