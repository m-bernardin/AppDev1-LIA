# Codex
## User Guide
### A product by Mathieu Bernardin & Madeleine Siwick

## Introduction
***Codex*** is a product designed to help enjoyers of the *Magic: The Gathering* (MTG) Trading Card Game organize and manage their card collection. It allows users to organize cards in two distinct ways: binders & decks. Binders plainly group any number of cards together; decks additionally allow for checking legality within a predefined game format. For example, the *Commander* format requires exactly 100 cards be in a deck, one of which is designated as the deck's *commander*, all cards (excepting *basic lands*) must be unique, and all cards must respect the *commander*'s **colour identity**. However, another format, *Modern*, requires a deck of at least 60 cards, with no more than four copies of each unique card (once more, excepting *basic lands*). When evaluating a deck's legality, ***Codex*** accounts for all of these aspects. *Currently supported formats: Commander, Modern, and Standard*.

At the same time, ***Codex*** supports collectors by storing basic price history for every catalogued card. When a card is first catalogued, the card's current market price, according to *TCGPlayer* and *CardKingdom*. From then on, that card's price is refetched each time ***Codex*** is opened. When viewing a binder or deck, users may view each card's last known price, as well as the differrence in price from now to when it was first catalogued, both as a numeric value and as a change-percentage.

Additionally, ***Codex*** leverages the powerful *Scryfall* MTG search engine for most card searching purposes. When attempting to add new cards to the catalogue, ***Codex*** makes a call to *Scryfall*'s API, based off the user's inputed search parameters, then fills the view with the parsed return info. The *Scryfall* API is rate-limited to 2 calls per second, therefore in simpler search cases, such as searching the cards in a single binder, ***Codex*** instead uses local, *Scryfall*-like search syntax to execute the search.

***Codex*** is written in C# with *[Avalonia](https://avaloniaui.net)*.

To run this project, simply open the project in your IDE and type the command *dotnet run*.

## Feature List
- Card organization through Binders & Decks
- Card wishlist tracking
- Deck format legality checking
- Card price and price change tracking
- Easy card searching and importing 
    - Using *Scryfall* [search syntax](https://scryfall.com/docs/syntax) 
    - Search through anything using the tags *o:* and *t:* (o searches for rules text ex: o:draw, and t searches for type ex: t:dragon)
    - In collection or wishlist, find cards to add using the full *Scryfall* search syntax
    - Quick add from wishlist to collection
- Local SQLite database stores all app info
- Interface localized to Canadian English, Canadian French, and Spanish
- Themes for each of the colour of *Magic: The Gathering*

## Interface Guide
### Main window
- Clicking on card collection items opens them in a new window
- Clicking "add deck" or "add binder" will allow the user to enter a name and optionally a deck format for the new collection
- The refresh icon loads these changes
- The hand of cards icon loads the user's owned cards
- The shopping cart icon loads the users wishlist
- The cog icon allows for language switching
- The moneybag icon fetches the current prices of all cards, but this is very slow due to API call limits.
### Collection view
- "Add Card" allows the user to toggle between viewing and adding cards to the collection
- Toggling this button will load any changes to the collection (additions or removals of cards), or execution of a search.
- Cards to be added are searched from Scryfall for Collection and Wishlist, and from collection for other Binders and Decks
- The search bar allows to input either the name, t: followed by the card type or o: followed by rules text
-In the collection view, you can input a path to a csv file of cards, which will then be fetched from Scryfall
- For decks, there is a label that indicates if they are legal in the specific format
- Set face image sets this card as the face of the collection
- Set premier sets this card as a special category of card for its chosen deck format
