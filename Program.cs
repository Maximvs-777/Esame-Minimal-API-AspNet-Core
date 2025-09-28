using Esame_Minimal_API.Classi;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configurazione policy CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy
            .AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader();
    });
});

var app = builder.Build();

// Implementazione Swagger/OpenAPI
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

#region Mock Autori
var collAutori = new List<Autore>
{
    new Autore
    {
        Id = 1,
        Nome = "John Ronald Reuel",
        Cognome = "Tolkien"
    },

    new Autore
    {
        Id = 2,
        Nome = "George",
        Cognome = "Orwell"
    },

    new Autore
    {
        Id = 3,
        Nome = "Jane",
        Cognome = "Austen"
    },

    new Autore
    {
        Id = 4,
        Nome = "Dan",
        Cognome = "Brown"
    },

    new Autore
    {
        Id = 5,
        Nome = "Joanne",
        Cognome = "Rowling"
    }
};
#endregion

#region Mock libri
var collLibri = new List<Libro>
{
    new Libro
    {
        Id = 1,
        Titolo = "Il Signore degli Anelli",
        Genere = "Fantasy",
        Anno = 1954,
        Autore = new List<Autore> { new Autore { Id = 1 }}
    },

    new Libro
    {
        Id = 2,
        Titolo = "1984",
        Genere = "Distopia",
        Anno = 1949,
        Autore = new List<Autore> { new Autore { Id = 2 }}
    },

    new Libro
    {
        Id = 3,
        Titolo = "Orgoglio e Pregiudizio",
        Genere = "Romanzo",
        Anno = 1813,
        Autore = new List<Autore> { new Autore { Id = 3 }}
    },

    new Libro
    {
        Id = 4,
        Titolo = "Il Codice Da Vinci",
        Genere = "Thriller",
        Anno = 2003,
        Autore = new List<Autore> { new Autore { Id = 4 }}
    },

    new Libro
    {
        Id = 5,
        Titolo = "Harry Potter e la Pietra Filosofale",
        Genere = "Fantasy",
        Anno = 1997,
        Autore = new List<Autore> { new Autore { Id = 5 }}
    }
};
#endregion


//-----------Endpoint personalizzati-----------\\

#region Operazioni GET

#region GET Libri
// GET per visualizzare i libri
app.MapGet("/collezione", () =>
{
    var LibroDTO = collLibri.Select(l => new
    {
        l.Id,
        l.Titolo,
        l.Genere,
        l.Anno,
        Autore = l.Autore.Select(a => collAutori.FirstOrDefault(al => al.Id == a.Id))
    });

    return Results.Ok(LibroDTO);
    //return Results.Ok(collLibri);
});

// GET per ricercare i libri per Id
app.MapGet("/collezione/{libroId}", (int libroId) =>
{
    var lib = collLibri.FirstOrDefault(l => l.Id == libroId);
    if (lib is null)
        return Results.NotFound("Libro Inesistente");

    var LibroDTO = new
    {
        lib.Titolo,
        lib.Genere,
        lib.Anno,
        Autore = lib.Autore.Select(a => collAutori.FirstOrDefault(al => al.Id == a.Id))
    };

    return Results.Ok(LibroDTO);
    //return Results.Ok(lib);
});

// GET per ricercare i libri per Id Autore
app.MapGet("/collezione/autore/{autoreId}", (int autoreId) =>
{
    var libriAutore = collLibri.Where(l => l.Autore.Any(a => a.Id == autoreId));
    if (libriAutore.Any())
    {
        var LibriAutoreDTO = libriAutore.Select(l => new
        {
            l.Titolo,
            l.Genere,
            l.Anno
        });

        return Results.Ok(LibriAutoreDTO);
    }

    return Results.NotFound("Nessun libro per quest'autore");
});
#endregion

#region GET Autori
// GET per visualizzare gli Autori
app.MapGet("/autori", () =>
{
    var AutoreDTO = collAutori.Select(a => new
    {
        a.Id,
        a.Nome,
        a.Cognome
    });

    return Results.Ok(AutoreDTO);
    //return Results.Ok(autori);
});

// GET per ricercare gli autori per Id
app.MapGet("/autori/{autId}", (int autId) =>
{
    var aut = collAutori.FirstOrDefault(a => a.Id == autId);
    if (aut is not null)
        return Results.Ok(aut);

    return Results.NotFound("Autore Inesistente");
});
#endregion

#endregion

#region Operazioni POST
// POST per creare un nuovo autore
app.MapPost("/autori", (Autore aut) =>
{
    if (string.IsNullOrWhiteSpace(aut.Nome))
        return Results.BadRequest("Inserisci il nome dell'autore");

    if (string.IsNullOrWhiteSpace(aut.Cognome))
        return Results.BadRequest("Inserisci il cognome dell'autore");

    if (collAutori.Any(a => a.Nome == aut.Nome && a.Cognome == aut.Cognome))
        return Results.Conflict("Autore già esistente");

    aut.Id = collAutori.Count + 1;
    collAutori.Add(aut);

    return Results.Ok($"Autore creato correttamente");
});


// POST per creare un nuovo libro
app.MapPost("/collezione", (Libro lib) =>
{
   if (string.IsNullOrWhiteSpace(lib.Titolo))
       return Results.BadRequest("Inserisci il titolo del libro");

   if (lib.Anno == 0)
       return Results.BadRequest("Inserisci l'anno di pubblicazione");

   if (lib.Autore is null || !lib.Autore.Any())
       return Results.BadRequest("Inserisci L'atuore del libro");

   foreach (var autore in lib.Autore)
   {
       var existingAuthor = collAutori.FirstOrDefault(a => a.Id == autore.Id);
       if (existingAuthor is null)
           return Results.BadRequest($"Autore con Id {autore.Id} non esistente");
   }

   lib.Id = collLibri.Count + 1;
   collLibri.Add(lib);

   return Results.Created($"/collezione/{lib.Id}" + lib.Titolo, null);
});
#endregion

#region Operazioni PUT
// PUT per aggiornare un libro esistente
app.MapPut("/collezione/{varId}", (int varId, Libro libold) =>
{
    if (string.IsNullOrWhiteSpace(libold.Titolo))
        return Results.BadRequest("Il titolo non può essere vuoto");

    var libNew = collLibri.FirstOrDefault(l => l.Id == varId);
    if (libNew is null)
        return Results.NotFound($"Libro con id {varId} non trovato");


    libNew.Titolo = libold.Titolo;
    libNew.Genere = libold.Genere;
    libNew.Anno = libold.Anno;
    libNew.Autore = libold.Autore;

    return Results.Ok(libNew);
});

// PUT per aggiornare un autore esistente
app.MapPut("/autori/{autId}", (int autId, Autore autOld) =>
{
    if (string.IsNullOrWhiteSpace(autOld.Nome))
        return Results.BadRequest("Il nome non può essere vuoto");

    if (string.IsNullOrWhiteSpace(autOld.Cognome))
        return Results.BadRequest("Il cognome non può essere vuoto");

    var autNew = collAutori.FirstOrDefault(a => a.Id == autId);
    if (autNew is null)
        return Results.NotFound($"Autore con id {autId} non trovato");

    autNew.Nome = autOld.Nome;
    autNew.Cognome = autOld.Cognome;

    return Results.Ok(autNew);
});

#endregion

#region Operazioni DELETE
// DELETE per eliminare un libro esistente
app.MapDelete("/collezione/{varId}", (int varId) =>
{
    var lib = collLibri.FirstOrDefault(l => l.Id == varId);

    if (lib is null)
        return Results.NotFound("libro non esistente");

    collLibri.Remove(lib);
    return Results.Ok($"Il libro con Id '{lib.Id}' ('{lib.Titolo}') è stato eliminato");

});

// DELETE per eliminare un autore esistente
app.MapDelete("/autori/{autId}", (int autId) =>
{
    var aut = collAutori.FirstOrDefault(a => a.Id == autId);

    if (aut is null)
        return Results.NotFound("Autore non esistente");

    if (collLibri.Any(l => l.Autore.Any(a => a.Id == autId)))
        return Results.Conflict("Impossibile eliminare l'autore. Ci sono libri associati a questo autore.");

    collAutori.Remove(aut);
    return Results.Ok($"L'autore con Id '{aut.Id}' ('{aut.Nome} {aut.Cognome}') è stato eliminato");
});
#endregion

app.UseCors("AllowAll");

app.Run();
