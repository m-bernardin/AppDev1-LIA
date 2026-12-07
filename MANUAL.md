# Codex
## User Guide
### A product by Mathieu Bernardin & Madeleine Siwick

## Introduction
***Codex*** is a product designed to help enjoyers of the *Magic: The Gathering* (MTG) Trading Card Game organize and manage their card collection. It allows users to organize cards in two distinct ways: binders & decks. Binders plainly group any number of cards together; decks additionally allow for checking legality within a predefined game format. For example, the *Commander* format requires exactly 100 cards be in a deck, one of which is designated as the deck's *commander*, all cards (excepting *basic lands*) must be unique, and all cards must respect the *commander*'s **colour identity**. However, another format, *Modern*, requires a deck of at least 60 cards, with no more than four copies of each unique card (once more, excepting *basic lands*). When evaluating a deck's legality, ***Codex*** accounts for all of these aspects. *Currently supported formats: Commander, Modern, and Standard*.

At the same time, ***Codex*** supports collectors by storing basic price history for every catalogued card. When a card is first catalogued, the card's current market price, according to *TCGPlayer* and *CardKingdom*. From then on, that card's price is refetched each time ***Codex*** is opened. When viewing a binder or deck, users may view each card's last known price, as well as the differrence in price from now to when it was first catalogued, both as a numeric value and as a change-percentage.

Additionally, ***Codex*** leverages the powerful *Scryfall* MTG search engine for most card searching purposes. When attempting to add new cards to the catalogue, ***Codex*** makes a call to *Scryfall*'s API, based off the user's inputed search parameters, then fills the view with the parsed return info. The *Scryfall* API is rate-limited to 2 calls per second, therefore in simpler search cases, such as searching the cards in a single binder, ***Codex*** instead uses local, *Scryfall*-like search syntax to execute the search.

***Codex*** is written in C# with *[Avalonia](https://avaloniaui.net)*.

## Feature List
- Card organization with Binders & Decks
- Deck format legality checking
- Card price and price change tracking
- Easy card searching and importing using the *Scryfall* API and search syntax
- Mass card import from CSV files
- Local SQLite database
- Interface localized to Canadian English, Canadian French, and Spanish
- Visual appearance customization
- Card wishlist tracking

## Interface Guide

### The Home Page

### The Collection Page
