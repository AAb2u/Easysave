# **EasySave** 🔄

Outil de sauvegarde de fichiers multiplateforme avec interface console et GUI, supportant les sauvegardes complètes et différentielles.

## **Fonctionnalités principales**
- ✅ Sauvegardes complètes et différentielles
- ✅ Interface console (CLI) et graphique (WPF)
- ✅ Support multilingue (Français & Anglais)
- ✅ Logging détaillé des opérations
- ✅ Arguments CLI pour automatisation

## **Technologies**
- **.NET 10.0**
- **C#**
- **WPF** (interface graphique)

## **Installation & Utilisation**

### Console
```bash
EasySave.exe                # Mode interactif
EasySave.exe 1-3           # Exécute les jobs 1 à 3
EasySave.exe 1;3           # Exécute les jobs 1 et 3
```

### Interface GUI
Lancez `Easysave.interface.exe` pour l'interface graphique.

## **Structure du projet**
- `EasyLog/` - Bibliothèque de logging
- `Easysave/` - Core avec services de sauvegarde
- `Easysave.consol/` - Interface console
- `Easysave.interface/` - Interface WPF

## **Prérequis**
- .NET 10.0 ou supérieur
