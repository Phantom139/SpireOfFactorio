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
0.8.72 -> 0.8.8:
* Note
  * All versions prior to this release will now have their patch notes saved in VERSION_HISTORY.md
* Bugfixes
  * All characters may now pass block to constructs (Will help with the multiplayer construct cards)
  * Fixed the bug where having the Wuppy ally dead on the field would prevent block from being passed to constructs 
  * Fixed the bug that prevented Overload from properly applying when Overclock constructs perform an action 
  * Fixed the UI bug on the Shock Power showing an incorrect stun chance percent when fighting multiple enemies 
* Balance
  * NOTE: The bulk of this balance pass is a character alignment to bring Engineer's energy costs in line with the other characters
  * Adjustment: Big Mining Drill
	* Changed: Draw one extra card, gain 1 energy if the scrap cost is higher and 1 scrap if the energy cost is higher. Gain one of each if the card has an X cost or equal costs.
	* NOTE: Right now there are surprisingly few energy triggers out there and I want this power to be a bit more worth it.
  * Adjustment / Rework: Defensive Perimeter
	* Energy cost reduced from 2 > 1
	* Behavior Changed: Construct a single Quality Gun Turret, this card can be upgraded any number of times.
	* NOTE: In the spirit of the Dagger from the Hidden Waterfall event I wanted to try my hand at an infinitely upgrading construct card. Each level grants 5 more HP and 3 more damage. 
	  * As of right now, the construct itself does not display the level on it. I may change this in the future. 
  * Buff: Efficient Powering Network
	* Energy cost reduced from 2 > 1
	* NOTE: I will eventually get around to fixing Overload, this card should be in a good place at that point 
  * Adjustment: Power Impact
	* Energy cost reduced from 2 > 1
	* Base damage reduced from 13 (16) to 10 (12)
	* NOTE: Power impact is already a very strong card, so while reducing the energy cost, I feel like the power should come down a tiny little bit.
  * Buff: Incinerate
	* Energy cost reduced from 2 > 1
	* NOTE: I always felt this cost was a bit too steep, and in this alignment update I want to try lowering it to see how it plays.
  * Adjustment: Missile Launcher
	* Energy cost reduced from 2 > 1
	* Base damage reduced from 15 ( 18) to 12 ( 15)
	* NOTE: Same as the above, just tweaking some numbers around.
  * Buff: Off The Press
	* Energy cost reduced from 2 > 1
  * Buff: Discharge Defense
	* Energy cost reduced from 2 > 1
  * Buff: Improvised Defense
	* Energy cost reduced from 2 > 1
  * Buff: Fission Reactor / Fusion Reactor
	* Energy cost reduced from 2 > 1
  * Nerf: Slow Grenade
	* Strength and Dexterity loss changed from 2 (3) to 1 (2)
	* NOTE: As hilarious as it was having the Knowledge Demon doing zero damage due to having a Replay 6 Slow Grenade, I think we can all agree that this needed to be changed ;)
  * Buff: Forge Form
	* The scrap play counter no longer resets each turn.
	* NOTE: Sometimes it can be hard to play 3 scrap in a single turn, so this will now make it a bit easier to trigger the effects of Forge Form.

=====
## Known Bugs

* Overclock sometimes fails to edit damage and buff values
* Multiplayer Desyncs:
  * Recorded multiplayer desync when enemy turn began (Final boss - Queen) related to Power