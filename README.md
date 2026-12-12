# BrainRush

Application Android de mini-défis intellectuels réalisée avec .NET MAUI et C#.

## Prérequis
- .NET 10 SDK avec workload MAUI Android
- Android SDK et un émulateur ou téléphone Android

## Restaurer et compiler
Depuis le dossier contenant `BrainRush.csproj` :

```bash
dotnet workload install maui-android
dotnet restore
dotnet build -f net10.0-android
```

Pour lancer sur un appareil Android connecté ou un émulateur :

```bash
dotnet build -t:Run -f net10.0-android
```

## Fonctionnalités
- Accueil sombre et quatre modes de jeu
- Questions à choix multiples, chronomètre et score
- Écran de résultat
- Historique et meilleur score stockés localement avec SQLite

## État
Version MVP hors ligne. Le classement est local à l'appareil. Le projet cible `net10.0-android` et nécessite le SDK .NET 10 et le workload MAUI Android.
