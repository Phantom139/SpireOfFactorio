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
0.8.82 -> 0.8.83
* Bugfixes
  * The Wall construct once again properly gives block to non-wall allied constructs
	* The adjustment I made a few versions ago to allow non-Engineers to give block to multiplayer constructs broke this by mistake, sorry!	
  * Fixed the bug preventing block gained by Covering Fire from passing to the constructs as well  
* New Content
  * Engineer Cards
	* Tesla Shot
	  * 2 Energy (Uncommon) 
	  * Deal 10 (14) Damage and apply 25 (30) shock to the target. 50% (75%) of the applied damage and shock chains to all other enemies. 
	* Throwing Team
	  * 1 Energy, 2 Scrap (Uncommon - Multiplayer Only)
	  * All players add a random Engineer Grenade card to their hand, it is free to play this turn.
		* For non-Engineer players, the card will exhaust after played.
	  * Upgrade: The generated card is also upgraded 
	* Arc Charge
	  * 1 Energy, 1 Scrap (Uncommon)
	  * Deal 10 (12) Damage and apply 20 (25) shock to the target. 33% (50%) of the applied damage and shock chains to all other enemies.
	* Minefield
	  * 1 Energy, 2 (1) Scrap (Uncommon)
	  * Gain 10 (15) Landmines
	  * Landmines: Whenever an enemy hits you, the mine explodes, dealing damage equal to the stack count. All stacks are then lost. 
* Balance
  * Nerf: Work For It
	* Block gain reduced from 8 (11) to 6 (9)
	* The upgraded version no longer gives Logistics+
	* NOTE: This card is still really powerful for an early-game grab, and with Convey still feeling weaker with less benefits, I think its time to pull back on this one a little bit.
  * Buff: Convey
	* Block gain increased from 7 (10) to 8 (11)
	* The upgraded version now gives Logistics+
	* NOTE: A small buff here to give Convey the original value from Work For It. Also I switched Convey to be the primary source of Logistics+ for Engineer (It makes more sense)
  * Nerf: Grenade Toss
	* No longer applies Shock
	* NOTE: This time around I want to tune Shock a little more since it feels like most of our runs are relying on these "one-off" stun chances when Shock is meant to be a reward to build around instead of small hits.
  * Nerf: Flashbang Grenade
	* Shock reduced from 15 (20) to 10 (15)
	* NOTE: Similar to the above, Shock is now going to be focused primarily around the tesla based cards.
  * Nerf: Slow Grenade
	* Shock reduced from 10 (15) to 5 (10)
	* NOTE: Same as above.
  * Nerf: Electric Furnace
	* Scrap gain reduced from 4 (7) to 3 (5)
	* NOTE: This card was leading to some hilariously broken scrap shield and scrap X card interations, this will tame things a little bit.
  * Nerf / Adjustment: Incinerate
	* Scorch only now applies to the targeted enemy
	* NOTE: In a way this was acting more like Overheat without the scorch penalty under one enchantment, this will tune it back a little bit.
  * Nerf: Laser Turret
	* Scorch reduced from 3 > 2 on the base laser turret, and 5 > 3 on the upgraded laser turret
	* NOTE: Our little six player fiasco with Pinpoint Regimine should be explanation enough :)
  * Adjustment: Tesla Turret
	* Damage reduced from 15 (20) to 12 (15)
	* Shock increased from 25 (35) to 30 (45)
	* NOTE: This change should make the Tesla Turret more focused on applying Shock and firing off stuns instead of damage.
	  * For now I'm not going to touch the Artillery Turret, but I may do so in the next version if I think there needs to be some more shock distinction. 
  * Adjustment: Pallisades
	* New Behavior: Gain X Titanium, Exhaust.
	  * This is still an X-Scrap cost card 
	* New Upgrade Behavior: Add Retain
	* NOTE: I don't think I ever saw anyone take this card even though its a very powerful block card. This should make it a bit more enticing when played at the right moment.
* UI
  * Switched the remaining power icons (Except Complex Recipe) over to the new icon style
	* Complex recipe will remain as so for now :)

=====
## Known Bugs

* Overclock sometimes fails to edit damage and buff values
  * Perhaps some type of rounding error? 
* Multiplayer Desyncs:
  * Recorded multiplayer desync when enemy turn began (Final boss - Queen) related to unknown power
    * This is a legacy bug and has not replicated itself since the first occurrence. It may be an old BaseLib / Base Game bug that got patched a while ago, but I'm leaving this note here just in case it comes back. 