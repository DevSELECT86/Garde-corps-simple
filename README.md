# Garde-corps simples v1.2

![Capture d'écran de l'application](<Capture d'écran 2026-11-29 222136.png>)


Application Windows Forms (.NET Framework 4.7.2) pour aider au dimensionnement d’un garde-corps simple, en proposant une répartition de barreaux et un entraxe (`EA`) au plus proche d’une valeur cible (110 mm par défaut).

## ✨ Fonctionnalités

- Saisie de **7 paramètres numériques** dans l’interface.
- Validation automatique des champs (bouton **ACTION** activé uniquement si les entrées sont valides).
- Recherche d’un **nombre de barreaux** (de 4 à 100) et d’un **EA** compatible avec la contrainte maximale.
- Affichage des résultats directement sur le schéma de l’interface.

## 🧮 Logique de calcul

Pour chaque valeur `nombre` entre 4 et 100 :

```text
EA = (TB6 - TB1 - TB5 - TB3 * TB4 - nombre * TB2) / (nombre + TB4 + 1)
```

Le résultat retenu est celui qui respecte :

- `EA > 0`
- `EA < TB8` (limite max, 110 par défaut)
- écart minimal avec la cible (`|EA - TB8|`)

## 🛠️ Stack technique

- **Langage** : C#
- **UI** : Windows Forms
- **Framework** : .NET Framework **4.7.2**
- **Type de projet** : application desktop (`WinExe`)


## ℹ️ Notes

- Les formats numériques affichés utilisent la culture système (`CultureInfo.CurrentCulture`).
- En cas de données invalides ou de combinaison impossible, un message d’erreur est affiché.
