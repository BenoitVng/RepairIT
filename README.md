# RepairIT

Application de gestion d'un prestataire de **vente et de réparation d'ordinateurs**, développée en microservices avec ASP.NET Core, Blazor WebAssembly et Entity Framework Core (projet ALTN71 – EFREI 2026-2027).

## Membres du groupe

- Benoit VONG A LAU
- Jérôme TRAN

> **Version actuelle : V3 – Gestion commerciale**
> Le service des ventes est opérationnel : enregistrement et historique des ventes, chiffre d'affaires, top produits, statistiques et données du tableau de bord.

---

## Sommaire
1. [Architecture](#architecture)
2. [Lancement](#lancement)
3. [Contenu de la V3](#contenu-de-la-v3)
4. [API REST](#api-rest)
5. [Modèles de base de données](#modèles-de-base-de-données)
6. [Choix techniques](#choix-techniques)
7. [Tests et couverture](#tests-et-couverture)
8. [Feuille de route](#feuille-de-route)

---

## Architecture

```
RepairIT/
├── RepairIT.sln
├── docker-compose.yml                    Conteneur PostgreSQL (port 5432)
├── start-all.bat                         Lance PostgreSQL puis tous les projets
├── run-tests.bat                         Tests + couverture de code
├── src/
│   ├── RepairIT.Shared/                  Bibliothèque partagée : entités, énumérations, DTO
│   ├── RepairIT.CatalogService/          Web API – catalogue d'ordinateurs   (base repairit_catalog)
│   ├── RepairIT.UserService/             Web API – utilisateurs              (base repairit_users)
│   ├── RepairIT.RepairService/           Web API – clients et réparations    (base repairit_repairs)
│   ├── RepairIT.SalesService/            Web API – ventes, tableau de bord   (base repairit_sales)
│   ├── RepairIT.AuthentificationService/ Web API – Keycloak        (squelette, V5)
│   ├── RepairIT.Gateway/                 Passerelle                (squelette, V4)
│   └── RepairIT.Client/                  Front Blazor WebAssembly
└── tests/
    ├── RepairIT.CatalogService.Tests/    xUnit + Moq + EF Core InMemory
    ├── RepairIT.UserService.Tests/       xUnit + Moq + EF Core InMemory
    ├── RepairIT.RepairService.Tests/     xUnit + Moq + EF Core InMemory
    └── RepairIT.SalesService.Tests/      xUnit + Moq + EF Core InMemory
```

| Projet | Type | Port | Rôle en V3 |
|---|---|---|---|
| RepairIT.Client | Blazor WASM | **5000** | Squelette de l'interface : thème, menu, pages |
| RepairIT.Gateway | Web | 5100 | Squelette (configuration prévue en V4) |
| RepairIT.CatalogService | Web API | 5101 | CRUD des ordinateurs |
| RepairIT.UserService | Web API | 5102 | Création et consultation des utilisateurs |
| RepairIT.RepairService | Web API | 5103 | Clients et réparations |
| RepairIT.SalesService | Web API | 5104 | **Ventes et tableau de bord commercial** |
| RepairIT.AuthentificationService | Web API | 5105 | Squelette (`GET /api/health`) |
| PostgreSQL (Docker) | Base de données | 5432 | Une base par microservice |
| RepairIT.Shared | classlib | – | Modèles communs |

## Lancement

Prérequis : **SDK .NET 10** et **Docker Desktop** démarré.

```bat
start-all.bat
```

Le script :
1. démarre le conteneur PostgreSQL (`docker compose up -d`) et attend qu'il soit prêt ;
2. compile la solution ;
3. ouvre une fenêtre par projet.

Ensuite :
- Interface : http://localhost:5000
- Swagger des APIs : http://localhost:5101/swagger à http://localhost:5105/swagger

Pour lancer seulement la base : `docker compose up -d`. Pour un seul projet : `dotnet run --project src/RepairIT.RepairService`.

Au démarrage, chaque service **crée sa base et applique ses migrations EF Core**, puis ajoute des données de démonstration si les tables sont vides : 8 ordinateurs, 1 administrateur et 4 gestionnaires, 4 clients, 3 réparations et 6 ventes. Pour repartir de zéro : `docker compose down -v`, qui supprime le volume de données.

Identifiants PostgreSQL (développement uniquement) : utilisateur `repairit`, mot de passe `repairit`.

## Contenu de la V3

| Attendu (énoncé V3) | Réalisation |
|---|---|
| Gestion des ventes (slide 20) : enregistrer, historique | `SalesService` – `/api/ventes` |
| Afficher / exporter le chiffre d'affaires | `/api/ventes/chiffre-affaires` et `/chiffre-affaires/export` (CSV) |
| Afficher / exporter les tops produits vendus | `/api/ventes/top-produits` et `/top-produits/export` (CSV) |
| Afficher les statistiques de ventes | `/api/ventes/statistiques` |
| Gestion du tableau de bord | `/api/tableau-de-bord` : statistiques, chiffre d'affaires, top ventes et dernières ventes en un seul appel |
| Modifier / ajouter les tests unitaires | 24 nouveaux tests pour SalesService, 95 au total |
| Injection de dépendances, Logging, Configuration | Voir [Choix techniques](#choix-techniques) |
| LINQ, async / await | `StatistiqueService` (`GroupBy`, `Sum`, `Average`, etc.), toutes les méthodes d'accès aux données des services sont asynchrones |
| Service ventes opérationnel | Testé en conditions réelles sur PostgreSQL |
| Script de lancement | `start-all.bat` |

Le front reste **en squelette**, car le branchement aux APIs est prévu en V4. Les APIs se testent avec Swagger.

## API REST

### CatalogService – `/api/ordinateurs`
| Méthode | Route | Description | Réponses |
|---|---|---|---|
| GET | `/api/ordinateurs` | Liste des ordinateurs | 200 |
| GET | `/api/ordinateurs/{id}` | Détail | 200 / 404 |
| POST | `/api/ordinateurs` | Création | 201 / 400 |
| PUT | `/api/ordinateurs/{id}` | Modification | 200 / 400 / 404 |
| DELETE | `/api/ordinateurs/{id}` | Suppression | 204 / 404 |

### UserService – `/api/utilisateurs`
| Méthode | Route | Description | Réponses |
|---|---|---|---|
| GET | `/api/utilisateurs` | Liste des utilisateurs | 200 |
| GET | `/api/utilisateurs/{id}` | Détail | 200 / 404 |
| POST | `/api/utilisateurs` | Création | 201 / 400 / 409 (email déjà utilisé) |

### RepairService – `/api/clients`
| Méthode | Route | Description | Réponses |
|---|---|---|---|
| GET | `/api/clients` | Liste des clients | 200 |
| GET | `/api/clients/{id}` | Détail | 200 / 404 |
| POST | `/api/clients` | Ajout | 201 / 400 |
| PUT | `/api/clients/{id}` | Modification | 200 / 400 / 404 |
| GET | `/api/clients/export` | Export CSV (`clients.csv`, séparateur `;`) | 200 |

Exemple de corps (POST/PUT) :
```json
{
  "nom": "Durand", "prenom": "Paul", "telephone": "0656789012",
  "email": "paul.durand@mail.fr", "adressePostale": "3 place Bellecour, 69002 Lyon"
}
```

### RepairService – `/api/reparations`
| Méthode | Route | Description | Réponses |
|---|---|---|---|
| GET | `/api/reparations` | Réparations en cours (`?archivees=true` pour les archives) | 200 |
| GET | `/api/reparations/{id}` | Détail | 200 / 404 |
| POST | `/api/reparations` | Enregistrement (statut `EnAttente`) | 201 / 400 (client inconnu ou données invalides) |
| PUT | `/api/reparations/{id}/cloturer` | Clôture avec le montant facturé | 200 / 400 (déjà clôturée) / 404 |
| PUT | `/api/reparations/{id}/archiver` | Archivage | 200 / 400 (pas clôturée ou déjà archivée) / 404 |

Exemples de corps :
```json
{ "type": "ChangementSsd", "description": "Disque trop lent", "clientId": 2, "ordinateurId": 5, "utilisateurId": 4 }
```
```json
{ "montant": 89.90 }
```

Cycle de vie d'une réparation : **enregistrée** (`EnAttente`) → **clôturée** (`Termine`, date de clôture et montant) → **archivée**, ce qui la retire de la liste courante.

### SalesService – `/api/ventes`
| Méthode | Route | Description | Réponses |
|---|---|---|---|
| GET | `/api/ventes` | Historique des ventes, les plus récentes en premier | 200 |
| GET | `/api/ventes/{id}` | Détail | 200 / 404 |
| POST | `/api/ventes` | Enregistrement | 201 / 400 |
| GET | `/api/ventes/chiffre-affaires` | Chiffre d'affaires par mois | 200 |
| GET | `/api/ventes/chiffre-affaires/export` | Export CSV (`chiffre-affaires.csv`) | 200 |
| GET | `/api/ventes/top-produits` | Ordinateurs les plus vendus | 200 |
| GET | `/api/ventes/top-produits/export` | Export CSV (`top-produits.csv`) | 200 |
| GET | `/api/ventes/statistiques` | Nombre de ventes, total, moyenne, minimum, maximum | 200 |

Exemple de corps (POST) :
```json
{ "montant": 349.90, "clientId": 4, "utilisateurId": 2, "ordinateurId": 7 }
```

### SalesService – `/api/tableau-de-bord`
| Méthode | Route | Description | Réponses |
|---|---|---|---|
| GET | `/api/tableau-de-bord` | Statistiques, chiffre d'affaires par mois, top produits et dernières ventes | 200 |

### État des services
`GET /api/health` sur RepairService (5103), SalesService (5104) et AuthentificationService (5105, encore en squelette).

## Modèles de base de données

Chaque microservice possède **sa propre base** sur le même serveur PostgreSQL.

### `repairit_catalog` – table `Ordinateurs`
| Colonne | Type | Contraintes |
|---|---|---|
| Id | integer | PK, auto-incrément |
| Marque | varchar(50) | obligatoire |
| Modele | varchar(100) | obligatoire |
| Processeur | varchar(100) | obligatoire |
| RamGo | integer | 1 – 1024 |
| StockageGo | integer | 1 – 100000 |
| Type | varchar(20) | `Portable`, `Fixe`, `AllInOne`, `Serveur` |
| Etat | varchar(20) | `Neuf`, `Reconditionne`, `Occasion` |
| Prix | numeric(10,2) | ≥ 0 |
| QuantiteStock | integer | ≥ 0 |
| DateAjout | timestamp with time zone | UTC, renseignée par le service |

### `repairit_users` – table `Utilisateurs`
| Colonne | Type | Contraintes |
|---|---|---|
| Id | integer | PK, identifiant technique |
| UserKeycloak | varchar(100) | `non-configure` par défaut (lien Keycloak en V5) |
| Nom | varchar(50) | obligatoire |
| Prenom | varchar(50) | obligatoire |
| Email | varchar(150) | obligatoire, **unique** |
| Role | varchar(20) | `Gestionnaire`, `Administrateur` |
| EstActif | boolean | `true` à la création |
| DateCreation | timestamp with time zone | UTC |

Aucun mot de passe n'est stocké : l'authentification sera entièrement déléguée à Keycloak (V5).

### `repairit_repairs` – table `Clients`
| Colonne | Type | Contraintes |
|---|---|---|
| Id | integer | PK, auto-incrément |
| Nom | varchar(50) | obligatoire |
| Prenom | varchar(50) | obligatoire |
| Telephone | varchar(20) | obligatoire |
| Email | varchar(150) | obligatoire, mis en minuscules |
| AdressePostale | varchar(250) | obligatoire |

### `repairit_repairs` – table `Reparations`
| Colonne | Type | Contraintes |
|---|---|---|
| Id | integer | PK, auto-incrément |
| DateDepot | timestamp with time zone | UTC, renseignée à l'enregistrement |
| DateCloture | timestamp with time zone | vide tant que la réparation n'est pas clôturée |
| Type | varchar(30) | `Diagnostic`, `ReinstallationWindows`, `NettoyageComplet`, `ChangementEcran`, `ChangementSsd`, `ChangementRam`, `ChangementBatterie`, `SuppressionVirus`, `RecuperationDonnees` |
| Statut | varchar(20) | `EnAttente`, `Diagnostic`, `EnCours`, `Termine`, `Livre`, `Annule` |
| Description | varchar(500) | facultative |
| Montant | numeric(10,2) | fixé à la clôture |
| EstArchivee | boolean | `false` à l'enregistrement |
| ClientId | integer | **FK → Clients.Id** (suppression restreinte) |
| OrdinateurId | integer | identifiant d'un ordinateur du CatalogService |
| UtilisateurId | integer | identifiant d'un utilisateur du UserService |

### `repairit_sales` – table `Ventes`
| Colonne | Type | Contraintes |
|---|---|---|
| Id | integer | PK, auto-incrément |
| DateVente | timestamp with time zone | UTC, renseignée à l'enregistrement |
| Montant | numeric(10,2) | > 0 |
| ClientId | integer | identifiant d'un client du RepairService |
| UtilisateurId | integer | identifiant d'un utilisateur du UserService |
| OrdinateurId | integer | identifiant d'un ordinateur du CatalogService |

Le chiffre d'affaires, le top produits et les statistiques ne sont pas stockés : ils sont calculés à partir de cette table.

## Choix techniques

- **Une base par microservice** : chaque service est autonome. Ils ne partagent que les modèles de `RepairIT.Shared`.
- **Clients dans le RepairService** : la V2 demande un service réparation opérationnel. Les clients vivent dans la même base que les réparations, ce qui permet une vraie clé étrangère `Reparations.ClientId → Clients.Id` et le refus d'une réparation pour un client inconnu.
- **Ordinateur et utilisateur référencés par identifiant** : ils appartiennent à d'autres services et à d'autres bases, donc il n'y a pas de clé étrangère possible. Les appels HTTP entre services pour les vérifier relèvent de l'intégration (V4).
- **Une vente = un ordinateur**, avec les champs de la slide 20. Le client, l'utilisateur et l'ordinateur sont de simples identifiants, comme pour les réparations. Leur vérification et la mise à jour du stock demandent des appels entre services, donc elles relèvent de l'intégration (V4).
- **Deux services dans SalesService** : `VenteService` enregistre et liste les ventes, `StatistiqueService` fait les calculs. Chacun garde ainsi un seul rôle.
- **Calculs en LINQ** traduits en SQL par EF Core : c'est PostgreSQL qui regroupe et additionne, on ne charge pas toutes les ventes en mémoire. Les mois sont calculés en UTC.
- **Top produits** : classement par nombre de ventes, puis par montant en cas d'égalité.
- **Types et statuts de réparation en énumérations**, avec les valeurs de la slide 19, stockés en texte en base comme en JSON.
- **Règles métier** : on ne clôture qu'une seule fois, et on n'archive qu'une réparation clôturée. Le service lève une `InvalidOperationException` et le contrôleur la transforme en réponse 400.
- **PostgreSQL via Docker** : `docker-compose.yml` ne contient que la base, la dockerisation complète étant prévue en V5. Les chaînes de connexion sont dans `appsettings.json` (`ConnectionStrings`).
- **Migrations EF Core** (`Data/Migrations`) régénérées pour PostgreSQL et appliquées au démarrage par les initialiseurs. Les données de démonstration ne sont insérées que si les tables sont vides et si `Database:SeedOnStartup` est activé.
- **Injection de dépendances** :
  - services métier derrière des interfaces (`IOrdinateurService`, `IUtilisateurService`, `IClientService`, `IReparationService`, `IVenteService`, `IStatistiqueService`) ;
  - `DbContext` et initialiseurs enregistrés dans `Program.cs`.
- **Logging** : `ILogger<T>` dans les contrôleurs, les services et les initialiseurs (ajout, modification, clôture, archivage, vente, export, identifiant introuvable, refus). Les niveaux se règlent dans `appsettings.json`.
- **Configuration** : chaînes de connexion, `DatabaseOptions`, `ServiceInfoOptions` et `TableauDeBordOptions` (taille du top produits et nombre de dernières ventes affichées), lues dans `appsettings.json`. Les classes d'options utilisent le pattern Options.
- **DTO de requête** (`ClientRequest`, `ReparationRequest`, `VenteRequest`, etc.) : le client ne fournit ni l'identifiant, ni les dates, ni le statut. La validation par DataAnnotations renvoie automatiquement 400.
- **Export CSV** : séparateur `;` et encodage UTF-8 avec BOM pour une ouverture directe dans Excel. Les montants ont une virgule décimale, pour qu'Excel en français les lise comme des nombres.
- **Pas d'authentification** pour l'instant : elle sera ajoutée en V5 (Keycloak).

## Tests et couverture

```bat
run-tests.bat
```

- **95 tests** xUnit : 20 pour CatalogService, 13 pour UserService, 38 pour RepairService et 24 pour SalesService.
- Les services sont testés avec **EF Core InMemory** : ajout, modification et export des clients, enregistrement, clôture et archivage des réparations, cas refusés, enregistrement des ventes et calculs du tableau de bord, initialisation de la base.
- Les contrôleurs sont testés avec des services simulés par **Moq** : codes 200, 201, 204, 400, 404 et 409.

Couverture de lignes mesurée par coverlet, sans compter le code généré (migrations, `Program.cs`) :

| Projet | Lignes | Branches |
|---|---|---|
| RepairIT.CatalogService | 96,7 % | 83,3 % |
| RepairIT.UserService | 95,9 % | 83,3 % |
| RepairIT.RepairService | 90,9 % | 83,3 % |
| RepairIT.SalesService | 87,6 % | 83,3 % |
| RepairIT.Shared | 100 % | 100 % |

Le front n'est pas testé, conformément à la stratégie de tests du projet.

## Feuille de route

| Version | Contenu | Date de rendu |
|---|---|---|
| V1 | Squelette, CRUD ordinateurs, création des utilisateurs, SQLite | 20/11/2026 |
| V2 | Clients, réparations, PostgreSQL | 06/12/2026 |
| **V3** | Ventes, tableau de bord commercial | 20/12/2026 |
| V4 | Intégration du front, Gateway, tableau de bord | 10/01/2027 |
| V5 | Keycloak, protection des endpoints, Docker | 24/01/2027 |
