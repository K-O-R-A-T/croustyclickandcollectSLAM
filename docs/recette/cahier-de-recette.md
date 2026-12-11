# Cahier de recette

> Un **test de recette** se fait à la main, dans le navigateur, comme le ferait un client. On écrit à l'avance ce qu'on fait et ce qu'on doit voir, puis on note le résultat. À compléter à chaque sprint : on ajoute des lignes, on ne supprime jamais les anciennes. Avant chaque fin de sprint, on **rejoue tous les tests** : si un test qui passait ne passe plus, c'est une **régression** à corriger en priorité.

| N° | Sprint | Ce que je fais | Ce que je dois voir | Résultat (date, OK / KO) |
| --- | --- | --- | --- | --- |
| 1 | 1 | J'ouvre la page d'accueil | « ✔️ Base de données connectée : 9 produits trouvés » | 11/12/2026 - OK |
| 2 | 1 | Je clique sur « La carte » | 9 produits, avec leur prix au format 9,00 € | 11/12/2026 - OK |
| 3 | 2 | Je clique sur « Commander » (liste des restaurants) | Les restaurants s'affichent avec leur adresse et leurs horaires | 11/12/2026 - OK |
| 4 | 3 | Je choisis un restaurant et j'ajoute un produit (avec sauce) au panier | Le panier affiche le produit, la sauce, la quantité et le total calculé | 11/12/2026 - OK |
| 5 | 4 | Je clique sur « Valider mon panier » sans remplir le prénom ni le téléphone | Un message d'erreur s'affiche et la commande n'est pas enregistrée | 11/12/2026 - OK |
| 6 | 4 | Je renseigne un prénom, un téléphone, je choisis un créneau et je valide | Page de confirmation avec le numéro de commande et un code de retrait à 4 chiffres | 11/12/2026 - OK |
| 7 | 4 | Je clique sur « Suivre ma commande » puis sur « Annuler ma commande » | L'état de la commande passe à « Annulée » et le bouton d'annulation disparaît | 11/12/2026 - OK |
