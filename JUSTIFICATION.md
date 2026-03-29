# JUSTIFICATION

## SRP

La classe `Reservation` servait trois acteurs différents : la **réceptionniste** avec `Cancel()`, le **comptable** avec `CalculateTotal()` et `GenerateInvoiceLine()`, et la **gouvernante** avec `GetLinenChangeDays()`. Si le comptable veut changer le calcul de TVA, on ouvre le même fichier que celui du planning de ménage, ce qui n'a pas de sens. J'ai extrait `BillingCalculator` et `HousekeepingScheduler`, `Reservation` ne garde que les données et `Cancel()`.

`ReservationService` mélangeait le stockage en dur, les règles de validation et l'orchestration du workflow dans la même classe. J'ai créé `ReservationDomainService` pour les règles métier et utilisé `InMemoryReservationRepository` pour le stockage.

Pour `CheckInService`, `ProcessCheckIn` mettait côte à côte une règle métier de haut niveau et des détails comme la manipulation du cache ou l'envoi de SMS. J'ai extrait des méthodes privées (`UpdateCache`, `SendOccupancyNotification`, etc.) pour que la méthode principale reste lisible.

## OCP

`CancellationService` avait un `switch/case` sur une string de politique. Ajouter une nouvelle politique obligeait à modifier cette classe. J'ai créé l'interface `ICancellationPolicy` avec une implémentation par politique (`FlexiblePolicy`, `ModeratePolicy`, `StrictPolicy`, `NonRefundablePolicy`). On peut maintenant ajouter une politique sans toucher au service.

Le code contenait déjà trois bons exemples : `ReservationEventDispatcher` avec le pattern Observer (on ajoute un handler sans modifier le dispatcher), `SeasonalSurchargeDecorator` avec le pattern Decorator (nouvelles règles tarifaires empilables), et `ICleaningPolicy` avec le pattern Strategy (nouvelle politique = nouvelle classe uniquement).

## LSP

`NonRefundableReservation` implémentait `ICancellable` mais `Cancel()` lançait une exception. N'importe quel code appelant `Cancel()` sur un `ICancellable` pouvait crasher au runtime. J'ai séparé en `IReservation` (sans `Cancel`) et `ICancellableReservation` (avec `Cancel`). `NonRefundableReservation` n'implémente que `IReservation` — le compilateur empêche désormais d'appeler `Cancel()` dessus.

`CachedRoomRepository` ignorait les paramètres de date dans `GetAvailableRooms` et retournait des données périmées. `Save()` n'invalidait pas le cache. J'ai corrigé en déléguant au repository interne pour respecter le contrat, et en supprimant l'entrée du cache dans `Save()`.

## ISP

`IReservationRepository` exposait 9 méthodes alors que chaque consommateur n'en utilisait que 1 à 3. J'ai séparé en `IReservationQueryRepository` et `IReservationCommandRepository`, `BillingService` dépend maintenant uniquement des méthodes de lecture.

`INotificationService` avait 4 méthodes (email, SMS, push, Slack) alors que chaque consommateur n'en utilisait qu'une. J'ai créé `IEmailSender`, `ISmsSender`, `IPushNotifier`, `ISlackNotifier` séparément.

## DIP

`BookingService` instanciait directement `new InMemoryReservationStore()` et `new FileLogger()`. J'ai défini les interfaces `IReservationStore` et `ILogger` dans le namespace `Services` (appartiennent au consommateur, pas à l'infrastructure) et `BookingService` les reçoit par constructeur.

`HousekeepingService` avait `private readonly EmailSender _emailSender = new()` en dur. J'ai créé `ICleaningNotifier` côté domaine et `EmailCleaningNotifier` dans `Infrastructure` comme adaptateur. `HousekeepingService` ne connaît que l'interface.
