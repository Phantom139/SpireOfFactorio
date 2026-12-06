# SpireOfFactorio
Spire of Factorio mod for Slay The Spire 2

NOTE: If you're here outside of my Steam Friends List, welcome! Feel free to browse the code / work to help you in your own development of mods for StS2. Please note that this repository alone will not allow you to drop in / play this mod as I did not include any of the art files (General community sentiment around AI stuff and the like). 

General gist, yes I know there are a few Factorio themed mods already out there, I guess there's a lot of Factorio fans in the StS2 community ( Myself included :) ). While I do like the idea from some of the other engineer character mods out there, I wanted my take on it to be a bit more unique, so my version actually "builds" constructs to the field that are fully interactible objects, not just rips of the existing Orb / Osty mechanic.

## Development
- Author: Phantom139
- Thanks To:
  * Slay The Spire 2 Modding Discord
  * BaseLib Team
  * FuYnAloft (MinionLib)

## Roadmap

### 1.0 & Beyond
* Public Release?
  * This will more than likely need Art 2.0/3.0 to the point where I feel good enough for a public release
* Additional Content
  * As StS2 continues, I will likely be able to integrate what Engineer currently has into the toolkit to keep him up to date and in line with the characters 

### 0.9+
* Construct UI
  * Add a UI element to the HUD to show the player's current construct count relative to their limit
* Art 2.0 
  * Re-do Engineer Character / Constructs to use pure 3D models instead of rendered 2D "effects"
  * Possibly make card art of my own instead of just all AI?
* Timeline / Epochs
  * A new "Chapter" will be added specifically for all the Factorio elements 
  * Factorio Events: 
	* Ch. 1. Complete Ascension 1 on all characters to unlock 'The Rail' event.
	* Ch. 2. Win runs with three Factorio Relics to unlock 'The Lost Engineer' event.
	* Ch. 3. Win runs with seven Factorio Relics to unlock 'The Engineer's Proposal' quest.
  * Engineer Quest from Lost Engineer Event
	* Ch. 4. As already present in the game, find the Engineer Event, take the quest card and win a run with the card.
	  * Winning a run with the quest card in hand will unlock the Engineer epoch, and The Engineer character
  * Relic, Card, Potions?
	* I will analyze the current suite of cards to pick which ones will go into the standard unlock requirements
	* The relics will follow the base game unlock proceedure 

### 0.8+
* Engineer Potions
* More Engineer Cards
* Maybe more constructs?
* Factorio Encounters
  * Biter / Pentapod Encounter Room (?)
  * Demolisher Boss (?)
  * Biter Egg Quest (?)
	* This was posed to me, could make it work.
  * Additional Events (?)
	* Not sure what I would do for additional Factorio themed events, but it's a possibility  

### Changelog (Current)
0.8.81 -> 0.8.82
* Misc
  * Raised BaseLib requirement to 3.4.9 
* UI
  * Adjusted the scrap icon on cards to use the larger resolution image so it appears clearer 
  * Adjusted the Scrap Counter UI to use the built in BaseLib tools rather than the older custom version I had before 

=====
## Known Bugs

* Overclock sometimes fails to edit damage and buff values
  * Perhaps some type of rounding error? 
* Multiplayer Desyncs:
  * Recorded multiplayer desync when enemy turn began (Final boss - Queen) related to unknown power
    * This is a legacy bug and has not replicated itself since the first occurrence. It may be an old BaseLib / Base Game bug that got patched a while ago, but I'm leaving this note here just in case it comes back. 