Console.WriteLine("-----Comparison Operators in C# ------");
int m = 10;
int n = 20;

// Equal
Console.WriteLine(m == n); // false

// Not Equal
Console.WriteLine(m != n); // true

// Magiore di
Console.WriteLine(m > n); // false

// Minore di
Console.WriteLine(m < n); // true

// Magiore o uguale 
Console.WriteLine(m >= n); // false

// Minore o uguale 
Console.WriteLine(m <= n); // true
Console.WriteLine(m >= n); // false

// Condizoni multiple con operatori logici e di confronto 
int age = 18;
if ((age >= 18))
{
    Console.WriteLine("sei maggiorenne");
}
else
{
    Console.WriteLine("sei minorenne");
}

Console.WriteLine("-----Ternary Operator in C# ------");



// Ternary Operator
// un operatore che prende tre operandi e restituisce un valore basato su una condizione.
// Esempio: if else in una sola riga
int eta = 18;
string eligibility = (eta >= 18) ? "Eligible to vote" : "Not eligible to vote";
Console.WriteLine(eligibility);

Console.WriteLine(eta >= 18 ? "Eligible to vote" : "Not eligible to vote");

// Fa la stessa cosa di sopra
//if (eta >= 18)
//{
//    Console.WriteLine("Eligible to vote");
//}
//else
//{
//    Console.WriteLine("Not eligible to vote");
//}

Console.WriteLine(
    eta >= 18
        ? "Eligible to vote"
        : eta >= 16
            ? "Eligible for a learner's permit"
            : "Not eligible to vote or for a learner's permit"
);

// Fa la stessa cosa di sopra
//if (eta >= 18)
//{
//    Console.WriteLine(
//    "Eligible to vote"
//);
//}
//else
//{
//    Console.WriteLine(
//    eta >= 16
//            ? "Eligible for a learner's permit"
//            : "Not eligible to vote or for a learner's permit"
//);

Console.WriteLine(age >= 18 ? "Eligible to vote" : "Not eligible to vote");

// Fa la stessa cosa di sopra
//if (age >= 18)
//{
//    Console.WriteLine("Eligible to vote");
//}
//else
//{
//    Console.WriteLine("Not eligible to vote");
//}

// Gli Array in C# sono collezioni di elementi dello stesso tipo
int[] numeri = { 1, 2, 3, 4, 5 }; // Dichiarazione e inizializzazione di un array di interi
string[] nomi = { "Alice", "Bob", "Charlie" }; // Dichiarazione e inizializzazione di un array di stringhe
double[] prezzi = new double[5]; // Dichiarazione di un array di double con 5 elementi
char[] caratteri = new char[] { 'a', 'b', 'c' }; // Dichiarazione e inizializzazione di un array di char

// Accesso agli elementi dell'array
Console.WriteLine(numeri[0]); // Stampa il primo elemento dell'array numeri (1)
Console.WriteLine(nomi[1]); // Stampa il secondo elemento dell'array nomi (Bob)
Console.WriteLine(prezzi.Length); // Stampa la lunghezza dell'array prezzi (5)
Console.WriteLine(caratteri[2]); // Stampa il terzo elemento dell'array caratteri (c)

// Modifica di un elemento dell'array
numeri[0] = 10; // Modifica il primo elemento dell'array numeri
Console.WriteLine(numeri[0]); // Stampa il primo elemento modificato dell'array numeri (10)

// Modifica di un elemento dell'array
caratteri[0] = 'z'; // Modifica il primo elemento dell'array caratteri
Console.WriteLine(caratteri[0]); // Stampa il primo elemento modificato dell'array caratteri (z)

// Modifica di un elemento dell'array
nomi[2] = "David"; // Modifica il terzo elemento dell'array nomi
Console.WriteLine(nomi[2]); // Stampa il terzo elemento modificato dell'array nomi (David)

// Iterazione sugli elementi dell'array
foreach (int numero in numeri)
{
    Console.WriteLine(numero); // Stampa ogni elemento dell'array numeri
}

// Iterazione sugli elementi dell'array
foreach (string nome in nomi)
{
    Console.WriteLine(nome); // Stampa ogni elemento dell'array nomi
}

// Ciclo for per iterare sugli elementi dell'array
for (int i = 0; i < prezzi.Length; i++)
{
    prezzi[i] = i * 10.5; // Assegna un valore a ogni elemento dell'array prezzi
    Console.WriteLine(prezzi[i]); // Stampa ogni elemento dell'array prezzi
}

// Ciclo for per iterare sugli elementi dell'array e stampare gli indici e i valori
for (int i = 0; i < caratteri.Length; i++)
{
    Console.WriteLine($"Indice: {i}, Valore: {caratteri[i]}"); // Stampa l'indice e il valore di ogni elemento dell'array caratteri
}

// Lunghezza dell'array
Console.WriteLine($"Lunghezza dell'array numeri: {numeri.Length}"); // Stampa la lunghezza dell'array numeri
Console.WriteLine($"Lunghezza dell'array nomi: {nomi.Length}"); // Stampa la lunghezza dell'array nomi
Console.WriteLine($"Lunghezza dell'array prezzi: {prezzi.Length}"); // Stampa la lunghezza dell'array prezzi
Console.WriteLine($"Lunghezza dell'array caratteri: {caratteri.Length}"); // Stampa la lunghezza dell'array caratteri

// Array bidimensionale
// Un array bidimensionale (matrice) è un array di array, dove ogni elemento è accessibile tramite due indici
int[,] matrice = { { 1, 2, 3 }, { 4, 5, 6 }, { 7, 8, 9 } }; // Dichiarazione e inizializzazione di un array bidimensionale
Console.WriteLine(matrice[0, 0]); // Stampa il primo elemento della matrice (1)
Console.WriteLine(matrice[1, 2]); // Stampa l'elemento alla seconda riga e terza colonna della matrice (6)
Console.WriteLine(matrice[2, 1]); // Stampa l'elemento alla terza riga e seconda colonna della matrice (8)

// Iterazione sugli elementi dell'array bidimensionale
for (int i = 0; i < 3; i++) // Ciclo per le righe della matrice
{
    for (int j = 0; j < 3; j++) // Ciclo per le colonne della matrice
    {
        Console.Write(matrice[i, j] + " "); // Stampa ogni elemento della matrice
    }
    Console.WriteLine(); // Nuova riga dopo ogni riga della matrice
}

// Modifica di un elemento dell'array bidimensionale
matrice[0, 0] = 10; // Modifica il primo elemento della matrice
Console.WriteLine(matrice[0, 0]); // Stampa il primo elemento modificato della matrice (10)

// Lunghezza dell'array bidimensionale
Console.WriteLine($"Numero di righe nella matrice: {matrice.GetLength(0)}"); // Stampa il numero di righe della matrice (3)
Console.WriteLine($"Numero di colonne nella matrice: {matrice.GetLength(1)}"); // Stampa il numero di colonne della matrice (3)

// Array tridimensionale
// Un array tridimensionale è un array di array di array, dove ogni elemento è accessibile tramite tre indici
// ecco un esempio di array tridimensionale 2x2x2
int[,,] array3D = {
                { { 1, 2 }, { 3, 4 } },
                { { 5, 6 }, { 7, 8 } }
            }; // Dichiarazione e inizializzazione di un array tridimensionale

Console.WriteLine(array3D[0, 0, 0]); // Stampa il primo elemento dell'array tridimensionale (1)
Console.WriteLine(array3D[1, 1, 1]); // Stampa l'elemento alla seconda "pagina", seconda riga e seconda colonna dell'array tridimensionale (8)
Console.WriteLine(array3D[0, 1, 1]); // Stampa l'elemento alla prima "pagina", seconda riga e seconda colonna dell'array tridimensionale (4)

// Ecco un esempio di array tridimensionale 3x3x3 che contiene la lista degli animali
string[,,] animali3D = {
                { {"Cane", "Gatto", "Topo"}, {"Elefante", "Leone", "Tigre"}, {"Orso", "Lupo", "Volpe"} },
                { {"Aquila", "Falco", "Gufo"}, {"Pinguino", "Squalo", "Delfino"}, {"Balena", "Polpo", "Stella Marina"} },
                { {"Rana", "Serpente", "Lucertola"}, {"Coccodrillo", "Iguana", "Camaleonte"}, {"Tartaruga", "Cervo", "Alce"} }
            }; // Dichiarazione e inizializzazione di un array tridimensionale

Console.WriteLine(animali3D[0, 0, 0]); // Stampa "Cane"
Console.WriteLine(animali3D[1, 1, 1]); // Stampa "Squalo"
Console.WriteLine(animali3D[2, 2, 2]); // Stampa "Alce"

// Iterazione sugli elementi dell'array tridimensionale
for (int i = 0; i < 3; i++) // Ciclo per le "pagine" dell'array tridimensionale
{
    for (int j = 0; j < 3; j++) // Ciclo per le righe della "pagina"
    {
        for (int k = 0; k < 3; k++) // Ciclo per le colonne della riga
        {
            Console.Write(animali3D[i, j, k] + " "); // Stampa ogni elemento dell'array tridimensionale
        }
        Console.WriteLine(); // Nuova riga dopo ogni riga della "pagina"
    }
    Console.WriteLine(); // Nuova riga dopo ogni "pagina"
}

// Modifica di un elemento dell'array tridimensionale
animali3D[0, 0, 0] = "Labrador"; // Modifica il primo elemento dell'array tridimensionale
Console.WriteLine(animali3D[0, 0, 0]); // Stampa il primo elemento modificato dell'array tridimensionale (Labrador)

// Lunghezza dell'array tridimensionale
Console.WriteLine($"Dimensione 0 dell'array tridimensionale: {animali3D.GetLength(0)}"); // Stampa la dimensione 0 dell'array tridimensionale (3)
Console.WriteLine($"Dimensione 1 dell'array tridimensionale: {animali3D.GetLength(1)}"); // Stampa la dimensione 1 dell'array tridimensionale (3)
Console.WriteLine($"Dimensione 2 dell'array tridimensionale: {animali3D.GetLength(2)}"); // Stampa la dimensione 2 dell'array tridimensionale (3)
