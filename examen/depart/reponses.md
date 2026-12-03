## Question 1 · Factory Method

avant il fallait creer `ReservationFerry` + `GuichetFerry` et modifier le switch de `ServiceReservation`. maintenant je cree juste les 2 classes sans rien modifier, c'est le principe ouvert/fermé. limite: ca fait une classe guichet en plus a chaque nouveau type

## Question 2 · Builder

avec 8 parametres on peut facilement inverser 2 decimal sans erreur de compil. le builder nomme chaque etape, met des valeurs par defaut et `Construire()` verifie les regles donc pas de sejour incoherent. superflu pour un petit objet sans regle genre `RetardVol`

## Question 3 · Adapter

je modifie que `AdaptateurHotelio` (conversion dollars -> euros). les autres classes connaissent que `IFournisseurHebergement` qui reste en euros donc elles changent pas. inconvenient: une panne ressemble a "aucun hotel", on sait pas qu'hotelio est en panne

## Question 4 · Decorator

par heritage 2^3 - 1 = 7 classes, moi jen ai ecrit 4 (`Option` + les 3 options). pas le meme prix car l'assurance prend 4% de ce qu'elle enveloppe: `Transfert(Assurance(s))` = 880.80, `Assurance(Transfert(s))` = 884 (le transfert est assuré). pour imposer l'ordre on cree les formules a un seul endroit (une fabrique) qui applique toujours les options dans le meme ordre

## Question 5 · Observer

je cree `ServiceClient : IObservateurVol` et je l'abonne au vol mais je ne modifie pas `Vol`. si un abonné leve une exception le foreach sarrete donc les suivants sont pas prevenus. j'ai donc mis un try/catch autour de chaque `SurRetard` pour continuer

## Question 6 · Nouvelle exigence

adapter pour les 3 api des loueurs, decorator pour les options (gps, siege enfant, conducteur), observer pour prevenir le client si la voiture est plus dispo. on ajoute que des nouvelles classes, rien d'existant a modifier sauf `ConstructeurSejour`/`Sejour` si on veut mettre une voiture dans un sejour