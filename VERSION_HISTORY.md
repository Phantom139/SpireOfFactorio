## Version History
0.8.83 -> 0.8.84
* Bugfixes
  * Fixed the error in Pallisades preventing it from being played 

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

0.8.81 -> 0.8.82
* Misc
  * Raised BaseLib requirement to 3.4.9 
* UI
  * Adjusted the scrap icon on cards to use the larger resolution image so it appears clearer 
  * Adjusted the Scrap Counter UI to use the built in BaseLib tools rather than the older custom version I had before 

0.8.8 -> 0.8.81
* Bugfixes
  * Fixed the bug where Deeper Research could generate multiple colorless cards per activation. 
  * Fixed the bug where the Covering Fire power effects were uninentionally passing on to other players. 
  * Adjusted Efficient Powering Network to now trigger after Overload is applied at the start of a turn. 
* New Content:
  * UI
	* Reworked most of the current power icons
	* Replaced the scrap icon with a more unique variant to not be a direct Factorio clone
* Balance:
  * Adjustment: Deeper Research
	* When playing in multiplayer, only the first colorless card played each turn by another player will trigger the effect.
	* The original behavior will remain unchanged afterwards (Any non-token colorless cards you play will generate a card)
	* NOTE: Our prior run with two players with this power was looping an absolutely ridiculous amount of colorless cards (See 80+ cards in the discard pile)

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

0.8.71 -> 0.8.72:
* Bugfixes
  * Addressed the Transpiler error associated with the v0.114 release
  * Addressed the Harmony Patch error associated with the construct interaction from a changed function signature in v0.114 
  * Power cards drawn to the player's hand on turn one will now also be auto-played by portable fission reactor.
	* The player will draw cards equal to the number of played cards.

0.8.7 -> 0.8.71:
* Bugfixes
  * Fixed the bug where Portable Fission Reactor was trying to play the power cards too soon, resulting in the relic not properly functioning
  * Fixed an edge-case error with the Logistics Robot that could lead to a discard pile desync issue
  * Adjusted the interaction patch logic for ConstructLib to allow other players on the same side to see all friendly constructs
	* This needs testing, but it should allow all construct interaction cards to now properly target allied constructs 
* Misc:
  * Brought up ConstructLib to parity with the original MinionLib 

0.8.63 -> 0.8.7:
* Bugfixes:
  * Fixed the localization string on The Fool version of Assembled Strike missing its extra effect
  * Grid Crash now properly applies overclock to all allied constructs, not just the owning player's constructs 
  * Cards and powers that grant Logistics+ will now show a preview of Logistics+ instead of Logistics 
  * Fixed the bug introduced in 0.8.1 with the Assembling Machine event's card preview not capturing the enchantment effects 
  * Removed the word 'additional' which appeared twice on the Railgun Shot card 
* New Content
  * UI
	* Updated additional panel UI elements to use the Engineer icon instead of the Ironclad
* Balance
  * Adjustment: Gunsmith
	* All players now add a random Engineer Rare Card from the pool to their hand.
	* Energy Cost reduced to 2.
	  * This is a temporary reduction (See the below note) 
	* Note: I will likely go back to the original behavior when I figure out the non-blocking nature of the context system, but for now this should stop those awkward moments when it takes Jensen 30+ seconds to choose his card >:|
	  * Get called out in the patch notes son... lol. 
  * Adjustment / Buff: Long-Handed Inserter
	* Changed to: At the end of your turn, move a random card from your exhaust pile to your discard pile.
	* NOTE: The first relic made for this mod, and unfortunately one that has been "power crept" by all the others. This tweak should give it a fun little gimmick to make it more interesting.
  * Adjustment / Buff: Recycler
	* Cards that exhaust now also contribute to the relic counter and can be upgraded / re-added by the relic.
	* NOTE: In the same spirit as the Long-Handed Inserter buff, this should make Recycler more useful for the characters that struggle with discard but are better at exhaust. 
  * Adjustment / Buff: Portable Fission Reactor
	* Changed to: At the start of combat auto-play all power cards in your deck, lose 3 strength and 3 dexterity.
	* NOTE: I still think this has almost a zero take rate, so getting to the point on the power play effect should make this a bit more potent. I did tweak up the penalty a slight bit in response since this could be incredibly powerful.
  * Buff: Convey
	* Now Gains 7 (10) Block and 2 (3) Logistics
	* Note: This card was essentially pointless with Work For It giving slightly more block, scrap, and the ability to get Logistics+. This change will get the power a bit closer and show the focus of this card to be more towards getting more copies of Logistics
* Misc
  * Adjusted version numbering internally
	* This version internally will read 0.8.70 to bump ordering over 0.8.63
  * Adjusted the logic in Deeper Research to exclude cards flagged as "Token" insead of just a list of "Generated cards".
	* You should not notice any behavior change, but this should "future proof" the card in the event new character(s) use Token generated cards to also match the current implementation.

0.8.62 -> 0.8.63:
* Misc
  * I added a few missing patch notes to some of the earlier 0.8.6 releases that I forgot
* Balance
  * Adjustment: The Rail Event
	* The default success chance has been lowered back to 40% (Was 45%)
	* You may now donate 25 gold to increase your chance of success by 10% repeatidly :)
	  * Will you please the locomotive gods? Or take your chances? 
  * Buff (Note): Big Mining Drill
	* The resource gain has been increased from 25% to 50%
	* Reduced the text of the localization string
	* NOTE: The original release note did say 50%, but I forgot I reduced it to 25% for a test of the functionality. I have restored the 50% to see how it feels.
  * Speed Module: Nerf
	* Cards that have been played automatically and zero cost cards no longer contribute to the relic counter
	* Note: Can't catch a break, can I? lol. This should be the final necessary adjustment to get Speed Module into a "fair" position

0.8.61 -> 0.8.62:
* Bugfixes:
  * Fixed another NRE with Big Mining Drill
  * Fixed the bugs in Targeting Routine
	* Targeting Routine will now correctly force the enemy targing
	* Targeting Routine will now correctly apply a damage buff to the construct firing at the targeted enemy
* New Content
  * Assembled Strike
	* Added a "Gold Gem" version of the card for The Fool
	  * Gain 1 Arrow and 1 copy of "The Shot" (+)
	  * Gain 1 Joy (+)

0.8.6 -> 0.8.61:
* Bugfixes:
  * Fixed the missing power tag on the upgraded Factory Floor power
  * Logistics is now correctly included in the "Non-Generated Cards" for Deeper Research 
  * Fixed a NullReferenceException in the Big Mining Drill when drawning a card that had a scrap cost attached to it then nulled 

0.8.5 -> 0.8.6:
* Bugfixes:
  * Fixed a missing localization string for the Engineer version of the Sea Glass ancient relic
  * Fixed a typo on the First Gear relic localization string 
  * Fixed a hard-lock which would occur with the Big Mining Drill power 
* Misc:
  * Reworked construct actions to use a context driven system
	* This allows for modifications to be made much more easily, and for cards to trigger construct actions 
* New Content:
  * Engineer Cards
	* Logistics
	  * 0 Cost Token Card
	  * Draw 1 Card. Exhaust
		* Upgrade: The drawn card's cost is reduced for this turn
	  * Note: Engineer is the only character that cannot generate 0-cost cards currently, this will be the Engineer's version, which will be used to tackle one of his current weaknesses.
	* Convey
	  * 1 Cost Skill - Common
	  * Gain 6 (8) Block, Generate 1 (2) Logistics 
	* Grid Redirection
	  * Note: This card now returns with a new function
	  * Select a construct, it immediately performs its construct action for the turn. If the construct has overclock, it immediately loses all Overclock
	* Factory Floor
	  * 2 Cost Power - Uncommon
	  * Whenever you spend scrap, generate 1 Logistics (+) to your hand
	* Off The Press
	  * 2 (1) Cost Skill - Uncommon (Multiplayer)
	  * All players generate 1 (2) Logistics 
  * UI
	* The Engineer now has a profile image on the Character Selection Screen
	* The Engineer's hand images have been added for multiplayer segments
* Balance / Adjustments:
  * Adjustment / Buff: Work For It
	* Now also generates 1 Logistics (+) to your hand

0.8.43 -> 0.8.5:
* Notices:
  * Bumped mod required game version to v0.113.0 (Beta Release: 11/12/2026)
	* A significant amount of code has been adjusted in the mod to move to the new version
  * Bumped BaseLib to 3.4.8
* Bugfixes:
  * Fixed the bug which allowed creatures with shock resist to still be stunnable in an edge case

0.8.42 -> 0.8.43:
* Bugfixes:
  * Fixed the missing default value of multiplicative damage and block on the new constuct context which was preventing constructs from dealing damage
  * Fixed the error with the new construct power application being a non-mutable Power instance

0.8.41 -> 0.8.42
* Bugfixes:
  * Fixed the bug where productivity module was counting card plays from other players.
  * Fixed a bug where Efficiency Module would count a same card played by another player against your two reduced cost cards for a turn. 
  * Fixed a bug where the Portable Fission Reactor would remove the cost of powers in the hands of other players. 
  * Fixed the bug with Targeting Routine not applying a multiplicative damage buff to constructs. 
* Misc:
  * The Train gods have seen suffering afflicted on allies, and will now dispense wrath (justice) on those who knowingly do so. 
  * Reworked a substantial portion of construct damage and power model logic to allow for more hook based adjustments. 
  * Adjusted the construct targeting hook from Targeting Routine to use less memory 
  * Tweaked the RNG instance used for Shock
	* I'm testing a different RNG set to see if this addresses the longstanding bug with Shock generating the exact same roll for all creatures on the field

0.8.4 -> 0.8.41
* Note: Going to start doing releases like this as needed, essentially this is a "hotfix" release focues on quickly hitting the issues from a play-test session.
* Bugfixes:
  * Adjusted the call stack in Assembled Strike for the two defect effects (Orbs) to properly await the calls, which should address the desync issue when the created orbs trigger an evoke.
  * Adjusted the logic of the upgraded Shiv version of Assembled Strike to not block the game with a sychronous .Result call, which should address the issue with the user's game seemingly "freezing" when playing this card. 
  * Fixed the bug where the Overload debuff was applying to ALL players instead of just the player with the debuff

0.8.3 -> 0.8.4:
* Bugfixes
  * Addressed the bug in the new construct targeting function leading to ArgumentNullException when the final enemy died with remaining construct actions queued.
  * Fixed the bug in the Fusion and Fission reactors that allowed players to accumulate ungodly amounts of construct slots.
	* Hopefully for real this time (I thought I got this one back in 0.7.5, but apparently an extra condition snuck in)
  * Adjusted the player context in the Gunsmith card so all players must now pick their card at the same time and nobody can play cards until all choices have been made. 
  * Removed the OnDowngrade function from the Conductor card which was triggering an unintended infinite loop (Causing a hard crash of the game).
	* Unsure why this was here in the first place, perhaps some old code?
* Balance:
  * Adjustment / Buff: Gun Turret Construct
	* Damage logic changed from 5 (8) damage to a single random enemy to 3x2, 3x3 damage to random targets.
	* Note: I wanted to flex that new targeting function a bit while also giving the starting construct some potential to be strong even into Act 2 when using Vulnerable effects.
  * Nerf (Again, lol): Speed Module
	* Power Cards can no longer be enhanced by Speed Module
	* Note: We're getting closer to a "fair" speed module, I think this should be the last adjustment needed for a while (if at all), but looping powers was absolutely busted (See me having 50+ construct slots by Replay 5+ on Fission Reactor+)
  * Buff: Missile Launcher
	* When striking an enemy with Block, the target will now also lose 1 (2) Dexterity
	* Note: Missile Launcher is sort of in an odd spot right now, it's an early-game 2-cost card that can hit hard, but given that building into 2-cost cards early is tough enough already, I wanted to give a little more incentive to increase the take rate.

0.8.2 -> 0.8.3:
* New Content
  * Engineer Cards:
	* Big Mining Drill
	  * Rare Power (2 Energy)
	  * At the start of your turn, draw 1 additional card. Gain scrap equal to half of the energy cost on the card, or energy equal to half of the scrap cost on the card for whichever is higher.
	* Forge Form
	  * Rare Power (3 Energy)
	  * Exhaust a card in your hand, whenever you spend 3 or more scrap in a single turn, play a random card in your exhaust pile.
	* Targeting Routine
	  * Rare Skill (1 Energy)
	  * Select an enemy, all allied offensive constructs will force-target this enemy this turn, dealing 15% additional damage to it.
	  * NOTE: I designed this card concept back for the 0.7 release, but only got around to the necessary backend code changes for it with this release, enjoy! 
* Bugfixes:
  * Fixed the owner bug in First Gear / Pristine Gear (See Balance Section for more info)
	* You would think I would catch this one by default by now ;) 
* Balance: 
  * Scrap Costs:
	* Relic: First Gear
	  * The extra free scrap is now awarded only on the first three turns.
	  * Note: There was a bug that counted all players instead of just the owning player when granting scrap, additionally getting a scrap each turn makes the scrap gain cards feel a little too weak, so this is my first "dial back" change
    * Relic: Pristine Gear
	  * The extra scrap gain each turn has been reduced to 1 from 2
		* There is no turn limit on Pristine Gear
	  * Note: I had to dial this back after the last update, gaining 2 scrap each turn effectively makes the scrap gain cards pointless, and that's not the idea here.
  * Buff: Assembled Strike
	* The upgraded version of the card now applies upgraded effects to the bonus as well as the existing upgrade
	  * Strength: Adds 1 (From 2)
	  * Heal: Increases to 10% (From 5%)
	  * Shivs: Adds 1 and upgrades generated Shivs (From 2 unupgraded)
	  * Poison: Adds 3 (From 5) 
	  * Minion Strike: Adds 1 and upgrades generated Minion Strike(s) (From 1 Unupgraded) 
	  * Forge: Adds 5 (From 7) 
	  * Summon: Adds 3 (From 5)
	  * Doom: Adds 4 (From 5)
	  * Lightning / Plasma: Add +1 to orb count
	  * Scorch: Adds 3 (From 7)
	  * Shock: Adds 5 (From 10) 
	* Note: I want this to be a worthwhile pursuit / upgrade for a deck.
  * Buff: Cargo Delivery
	* Weak damage bonus increased from 10% (15%) to 15% (25%)
	* Note: I think the reward for firing this card off from successfully building a lot of Weak should be a lot more significant, this should help
  * Buff: Force Redirection
	* Reduced base cost to 2, upgrade cost remains at 2
	* Upgraded damage increased from 27 -> 30
	* Note: The base version of this card is a bit too much high-risk / high-reward right now, so I'm lowering that just a tad bit 
* Misc
  * Removed Grid Redirection from the mod for now while I come up with an idea on a suitable replacement for this card. 
  * Added a large new backend function methodology for construct targeting to allow for advanced selection logic for construct events. 
  * More backend work on TimelineLib for the 0.9 cycle 

0.8.1 -> 0.8.2:
* New Content:
  * Potions
	* One of the big things I wanted to do for some time now was introduce potions to the mod!
	* This version adds five new potions to the game. Three are Engineer exclusive, the other two are general
	* General Potions:
	  * Scorching Jelly: Common Potion, Apply 15 Scorch to an enemy
	  * Conductive Fluid: Uncommon Potion, Apply 25 Shock to an enemy
	* Engineer Potions:
	  * Scrap Solution: Common Potion, Gain 3 Scrap
	  * Power Cell: Uncommon Potion, All allied constructs gain 3 Overclock
	  * Tinkerer's Gamble: Rare Potion, Assemble a random upgraded construct 
* Bugfixes:
  * Fixed the percent display on the Shock debuff UI
  * Undid the 0.8.1 refactor for construct counts, it was causing all sorts of oddities in the calculations 
  * Fixed a bug with Speed Module's counter also counting cards played from other players. 
* Balance:
  * Adjustment: Speed Module
	* Cards with replay granted by the Speed Module no longer add to the relic counter.
	* The replay count awarded on the return card is overwritten instead of added.
	* Note: Still needs a bit more tuning, our last A10 run still had Replay values well over 50 possible, this should significantly reduce the "game breakyness" on the relic, but still make it powerful enough to be worth taking.
  * Buff: Voltaic Inferno
	* Reduced energy cost from 3 to 1
	* Note: This power is very expensive but can be looped very effectively with a Tesla Turret build, but like before, having two rare cards in a deck is quite hard enough to pull already, this should make non-tesla turret builds with this card a bit easier to play.
  * Scrap Costs:
	* This is probably the bigger aspect of this tuning pass. One of the continued weaknesses I have seen with Engineer compared to Regent is how punishing not having Scrap can be in the late game with a substantial amount of cards requiring Scrap to play. 
	* This will be my first "swing" at this problem to see how it works out with more tuning likely to come.
	* Relic: First Gear
	  * Now grants 1 Scrap at the start of each turn
	* Relic Pristine Gear
	  * Now grants 2 Scrap at the start of each turn
    * Card: Gun Turret 
	  * Reduced base Scrap cost to 1, the upgraded card now becomes a zero cost 
	* Card: Defensive Perimeter
	  * Reduced base Scrap cost to 1, the upgrade still does not reduce cost further 
	* Card: Laser Turret
	  * Reduced base Scrap cost to 1, the upgraded card no longer reduces scrap cost 
	* Card: Flamethrower Turret
	  * Reduced base Scrap cost to 2, the upgrade still reduces cost by 1 additional scrap 
    * Card: Shock and Awe
	  * Reduced base Scrap cost to 3, the upgraded card no longer reduces the cost further
	  * Note: Artillery Turret is very powerful already, this should make it a little less punishing to play. 
    * Card: Tesla Turret
	  * Reduced base Scrap cost to 3, the upgraded card still reduces cost by 1 additional scrap 
    * Card: Quick Getaway
	  * Removed the Scrap cost on the card. 

0.8.0 -> 0.8.1:
* Bugfixes
  * Assembled Strike
	* Fixed the 'Strength' version of the card from being unplayable
	  * Do you always have to find the one case I didn't test for Zeke? (lol) 
* Balance:
  * The Rail Event:
	* Bumped the success chance up slightly to 45% from 40%
	* Note: See last night's playtest :)
	  * Jokes aside, it's still sucks to get whacked with 7 misses in a row (Especially two that miss the roll by 3 or less). I'm still considering changing it to a percentage HP loss, but for now I'll leave the damage alone. 
  * Speed Module: OBVIOUS Nerf (lol) 
	* Replay from the stored card no longer counts toward the stack on the relic
	* Note: As comical as it was, Replay 300+ is downright silly. It's still possible, it just requires a lot more user input, which was the intent for this relic's rework.
  * Buff: Hunker Down
	* The base 'Disabled' is now only one turn
	* Note: Disabled for multiple turns can be absolutely deadly for a construct focused deck, this should make the card a bit more competitive. I am considering a rework adjustment to Grid Redirection due to this, but we'll see.
  * Buff: Fission Reactor
	* Now gain energy if half of your construct slots are empty at the start of your turn.
	* The amount of energy gained is equal to the stack count of Fission Reactor
	* Note: Setting up constructs and their respective powers / buffs can take quite a lot, so cards like this are usually ignored. This change should make it worth grabbing.
  * Buff: Power Armor
	* Titanium amount changed to 4 (6) from 3 (5).
	* Note: After a few more playtests, I think moving it down to 3 was a bit too much. I still want to encourage the use of block cards, but the passive block gain should still be worth it.
* Misc
  * Assembling Machine
	* The added bonuses step now applies to the card as enchantments instead of using the internal upgrades
	* This should ensure that things like the Hex Knight's upgrade removal debuff does not negate these effects
	* I am currently aware of the bug with the event's card preview not showing the effect on the preview card, it works, just not for the preview right yet (I'll get around to this during the 0.8 cycle)
  * Scorch adjustments
	* With 'Overheat' being the first card / interaction that can Scorch a player, I made some adjustments to the Scorch Logic
	* Player-based scorch applies at the end of the turn like all other damage debuffs, instead of at the beginning like scorch usually does.
	* Additional code checks were added to stop Refined Flammables and Plasma Fuel from affecting Scorch applied to yourself from Overheat.
  * Internal
	* Added internal quick-accessor functions for construct counts, and refactored old code to use these new functions.

0.7.14 -> 0.8.0
* New Content:
  * New Event: The Assembling Machine
	* Note: Another Factorio themed event (Yep, gotta keep it rolling), this event will be similar to the "Mad Scientist" event in which you get to "build" a custom card
	* The difference is that the custom created card can access "elements" of another character
	* When the event begins you will randomly get to choose between three "Colors", referring to the characters:
	  * Red: Ironclad
	  * Green: Silent
	  * Yellow: Regent
	  * Purple: Necrobinder
	  * Blue: Defect
	  * Orange: Engineer
	* After this first phase, you may pay gold for an additional effect:
	  * 50 Gold: Increase card's base damage by 3
	  * 100 Gold: Reduce energy cost of card by 1
	  * 150 Gold: Add Replay to the card
	* You then recieve one "Assembled Strike" with one of two possible effects from the selected character 
  * Cards
	* Event Card
	  * Assembled Strike (2) [Upgrade: 1]: Deal 6 (9) Damage
		* Gains an additional effect based on the selection from The Assembling Machine event
		* Possible Effects:
		  * Gain 2 Strength
		  * Heal for 5% of your Max HP
		  * Apply 5 Poison
		  * Add 2 Shivs into your hand
		  * Transform a card in your hand into Minion Strike
		  * Forge 7 
		  * Summon 5 
		  * Apply 5 Doom
		  * Channel 2 Lightning
		  * Channel 1 Plasma 
		  * Apply 7 Scorch
		  * Apply 10 Shock
	* Engineer Cards
	  * Pallisades: Uncommon Skill 
		* Cost: X Scrap
		* Gain X times 7 (10) Block, next turn gain half of the block gained from this card.
	  * Force Redirection: Rare Attack
		* Cost: 3 (2) Energy
		* Deals 22 (27) Damage, Gain block for each stack of Weak, Vulnerable, Shock, and Scorch on the enemy.
	  * Overheat: Rare Attack
		* Cost 2 (1) Energy
		* Deal 14 (17) Damage and apply 20 (25) Scorch to all enemies, but apply 10 (7) Scorch to yourself.
* Balance:
  * Nerf / Adjustment: Gunsmith
	* Removed 'The Nuclear Option' as an option from this card
	* Replaced with 'Force Redirection', a new Rare Engineer Attack added in this version
	* Additionally, if the player is not an Engineer, they will now have access to 'Overheat', another new Rare Engineer Attack added in this version
	* Note: One of our prior playtests had me upgrade this card and three people looping it through an almost zero resistance A10 Act 2, so let's not do that again :P

0.7.13 -> 0.7.14:
* Note:
  * I'm moving timeline to 0.9 and instead moving the next batch of mod content forward to 0.8, this will be the final 0.7 release and then I'll move to the 0.8 content.
* Misc
  * Shock now displayes the true stun percent chance in the text. 
  * Removed the Radar option from 'The Lost Engineer' from now, it will return in 0.9 with the Timeline update 
  * Updated Construct Targeting such that constructs can now be targeted by allies as well (See changes below in the Balance section) 
* Bugfixes:
  * Fixed the bug in the Scorch logic which prevented the Refined Flammables relic from properly applying.
  * Fixed the end-of-combat trigger heal for Gift of Gleba 
* Balance:
  * Adjustment / Buff: Speed Module
	* Store information on the first card played, each additional card played that turn adds one to the relic counter. At the start of your next turn add a copy of the original card to your hand with an increased cost, but Replay equal to the counter on the relic. Then reset the counter to 0.
	* Note: Speed module to me always felt like a "cheaper" version of Unceasing Top, if not less fun to use, so I wanted to give it a completely new gimmick.
  * Nerf: Efficiency Module
	* The relic now has a counter (2), which decreases by one when a reduced cost card is played. When the counter hits zero, all reduced cost cards in hand return to full cost. Restores to 2 each turn.
	* Note: Get your pitchforks out, but let's be real, this thing has a 100% take rate, it needs to be reigned in :)
  * Nerf / Adjustment: Power Armor
	* Base changed to +3 Titanium
	* Upgrade now moves to the original +5 Titanium
	* Note: With Speed Module 2.0 now a thing, the existing Power Armor can easily become busted. Adding more dexterity will push users more towards playing block instead of relying on the Titanium.
  * Buff: Not My Problem
	* Now gain scrap equal to the energy cost of the card(s) exhausted.
	* Note: Just wanted to give this card something to differentiate it a bit more from Purity, and this makes taking it a little more worth it.
  * Adjustment: The Nuclear Option
	* Now applies Shock based on the number of multiplayer players to guarantee a stun (e.g., 2 players = 110, 3 players = 120, etc.)
	* Note: This card is supposed to guarantee a Shock (As long as not already shocked), but in multiplayer, 100 shock is not 100%
  * Buff (Indirect): Grid Crash
	* The effect now applies to ALL allied constructs (Including other players)
  * Buff: Repair Kit
	* You can now target another player's construct and repair it
  * Buff: Overdrive
	* You can now target another player's construct and apply Overclock to it
  * Buff: Oil Slick
	* You can now target another player's construct and apply Slippery to it
  * Buff: Grid Redirection
	* You can now target another player's construct and remove Disabled from it

0.7.12 -> 0.7.13:
* Bugfixes:
  * Overload from Overclock now properly applies and is not immediately removed on turn change (Specifically for constructs that attack at the end of the turn)
  * Disabled the on add function for Utility Science Pack while I investigate why this is not working.

0.7.11 -> 0.7.12:
* Balance
  * Redesign: Overclock (2.0)
	* Note: Even with the continued adjustments to Overclock, I still don't like where it sits so I'm going to try something new.
	* New Overclock:
	  * Each stack of Overclock grants 50% output bonus to the Construct (Damage, Block, Status, etc)
	  * Whenever an 'Overclocked' construct performs an action, apply 1 stack of 'Overload' to the owning player, then the constuct loses one stack of 'Overclock'.
	* Overload:
	  * Half of the stacks of Overload are now lost when you end your turn, one stack is lost per card played
	  * The effect of Overload is unchanged (Extra cost on all cards) 
    * Disabled:
	  * This effect is now reserved for specific card actions (e.g., Hunker Down) 
	* Additional changes as a result of this adjustment:
	  * Fusion Reactor: Constructs no longer lose Overclock when performing an action, and you do not gain Overload from their actions. 
	  * Efficient Powering Network: At the start of your turn, lose (3, 5 - Upgrade) stacks of Overload
	  * Supercapacitor: Constructs with two or fewer stacks of Overclock do not apply Overload to you when acting 

0.7.10 -> 0.7.11:
* Misc
  * Bumped minimum BaseLib to 3.4.7 for 'X' cost card support. 
  * The rest of the changes in this update are compatibility updates to align with the new BaseLib 3.4.7 features that I originally wrote workarounds for. 

0.7.9 -> 0.7.10
* Bugfixes
  * Fixed the Entomancer (again, lol) 
  * Fixed the comical Scrap duplication bug from the Pristine Gear relic
  * Fixed a bug with the Utility Science pack when large quantities (Read 8+) of status cards would be added at once leading to a race condition with the AddedCard Hook. 
* Misc
  * Fixed the lovely spelling error on the 'Titanium' power. 
 
0.7.8 -> 0.7.9
* Decided to do another update before the Timeline stuff
* Bugfixes
  * Fixed the issue where the Entomancer's Dazed card would try to pass to Constructs, causing a softlock 
  * Shock Resist now lasts for the intended two turns instead of three. 
  * The Reduced Scrap Cost power no longer flashes excessively on the player. 
* New Content:
  * Card: Hellfire
	* Apply 10 (14) Scorch to a target. Scorch amount is increased by 20% (33%) for each stack of Vulnerable on the enemy.
  * Card: Security Detail
	* Multiplayer Card
	* All players assemble a Gun Turret (Gun Turret+) construct
  * Card: Pinpoint Regimen
	* Multiplayer Card
	* All players assemble a Laser Turret (Laser Turret+) construct
  * Slow Grenade
	* The target enemy loses 2 (3) Strength and Dexterity. Apply 10 (15) Shock to all enemies
  * Power Impact
	* Deal 13 (16) damage. Damage is increased by 1 (2) for each Block, Plating, and Titanium you have
  * Gunsmith
	* Multiplayer Card
	* All players select a Rare Engineer Attack card and add it to their hand. If upgraded, the added card is free to play this turn
  * Voltaic Inferno
	* Whenever you or your constructs apply Shock to an enemy, apply 5 (10) Scorch to that enemy
* Balance
  * The Nuclear Option
	* Reduced card cost to 4 (Upgrade reduces to 3)
	* Note: I originally designed this card around the Beacon, but getting two rare cards together in a deck is very hard, so this should make it easier to add to a deck and use.
  * Buff: Logistic Robot
	* The card you take is now free to play on that turn
	* If upgraded, the card you take is upgraded and also upgraded for the player you took it from.
	* Note: In the prior play session, I would say ~80% of the time, I could not play the card I took on the same turn and it felt counterproductive.
  * Buff: Robotics Assembly Routine
	* The upgraded card now adds upgraded robot cards to your hand.
  * Buff / Adjustment: Cargo Delivery
	* The "Weak Damage Adjustment" is now a 10% damage increase PER STACK of Weak on the target
	* Note: I want to try something different so I'm taking a wild swing at this card. This could prove to be an exceptionally lethal card with the right build.
  * Buff: Conductor
	* Each time you play Conductor during combat, its damage will now increase by 5 (7).
	* Note: In the spirit of building into more card longevity, this should help with looping builds
  * Buff: Railgun Shot
	* Now properly triggers block removal effects (e.g., Tunneler's Burrowed Buff)
	* Now removes all block when fired
	* Note: I wanted to give this card just a little more power behind it, this should put it in a perfect spot.
  * Buff: Overclock
	* At the end of the turn, only half of the amount of Overclock now becomes Disabled
	  * Note: I'm not sure I'm planning on keeping Disabled from Overclock much longer with how it feels, it may need a more significant rework, but for now this will reduce the impact of it.
	* Increased the base Overclock Percentage from 25% to 50%
	  * Note: Overclock still feels like it can do so much more, especially given the limited sources to build it up quickly on one turn. This should give it a more impactful hit. 
* Misc
  * When scrap with a value of 4 or more is printed on a card / relic it now shows a number and a single scrap icon instead of X scrap icons, following the behavior of other icon elements in the game.
  * Wall Block Gain now does so under the 'Fast' flag, which should make the end-of-turn block stacking much more quick 

0.7.7 -> 0.7.8
* Prior playtest showed that a round of balance adjustments would be nice to have right now since 0.8 will take a bit of time to finish.
* Bugfixes
  * Added an additional conditional check to ensure Utility Science Pack transforms status cards generated into your hand
	* Note: It should have been fine, but this is to 100% "zeke proof" things :)
  * Created a BaseLib Local Patch for 'X' cost CustomResource Cards not Working
	* Locally, this fixes BaseLib Issue #386 in the mod (https://github.com/Alchyr/BaseLib-StS2/issues/386)
	* This fix addresses "Rain of Trash" being unplayable and Softlocking the game
* New Content:
  * Card: Limitless Production
	* Convert all cards energy cost in your hand to scrap cost for that turn only
* Balance:
  * Adjustment: The Rail
	* Train Strike damage is now fixed at 8 and no longer increases on subsequent failures.
	* Note: See the last playtest, this should make things a little less punishing. I am thinking about making this a HP percentage instead of a fixed number, but let's see how this plays out first.
  * Buff: Scorch
	* Adjusted Scorch logic so the buff is removed if stacks are less than 5 before the reduction instead of after. 
	* Note: A handful of early game scorch appliers weren't able to stack up on multiple turns, this should make it much easier to build Scorch stacks effectively
  * Buff: Shock (Multiplayer)
	* The Shock per-player increase is now only 10 instead of 50 (e.g., Two Players: 110 = 100%, Three Players: 120 = 100%)
	* Note: The pendulum swing on shock was a bit too hard and with four players, it didn't fire off a single time, this should pull it back a bit.
  * Buff: All Constructs
	* Block passed from cards increased to 75%
	* Note: Prior playtest on higher ascension made this a "pain point" of the run, losing constructs on the same turn due to not having enough block. I still want players to need to play around lower block on them, but this should feel less punishing.
  * Buff: Gun Turret
	* Damage increased from 4 (6) to 5 (8)
	* Initial HP increased from 15 (22) to 20 (26)
	* Note: I felt like the gun turrets don't really pull enough slack in the later parts of Act 1, so this should make them feel a little better.
  * Buff: Quality Gun Turret
	* Damage increased from 5 (7) to 7 (10)
	* Initial HP increased from 20 (30) to 27 (34)
	* Note: Same as the regular gun turret, especially given this is an ancient upgrade card.
  * Buff: Laser Turret
	* Damage increased from 8 (10) to 10 (13)
	* Initial HP on the unupgraded laser turret increased to 27 (Upgraded unchanged from 35)
	* Note: The laser turret needed a little bump, while the upgraded turret is fine health wise, some more damage was needed.
  * Buff: Flamethrower Turret
	* Damage increased from 6 (8) to 8 (10)
	* Increased the HP on the unupgraded flamethrower turret to 30 (from 25)
	* Note: Similar to the laser turret, the base turret needed a little help, the upgrade was fine. Also wanted to slightly bump up damage.
  * Buff: Wall
	* Initial HP increased from 20 (27) to 30 (36)
	* Note: The wall is supposed to be your defensive construct, so it makes sense for it to be a little beefier.
  * Buff / Adjustment: Cargo Delivery
	* Swapped the energy / scrap cost (Now 2 Energy, 1 Scrap)
	* The upgrade now reduces the energy cost to 1, and also increases the Weak Damage bonus from 25% to 33%.
  * Buff: Harvest
	* Now gives 2 scrap at base value (Up from 1)
	* Note: Lining things up with Regent a bit more.
  * Buff: Electric Furnace
	* Increased Scrap gained from 3 (5) to 4 (7)
	* Note: This is meant to be a stronger ugprade compared to Harvest, and with Harvest getting a small bump, its only natural that this card also gets a bump.
  * Buff: Power Armor
	* Now grants 'Titanium' instead of 'Plating', which is 'Plating' that does not decrease each turn.
	* Power Armor+ now gives 2 extra Titanium (Up to 7)
  * Buff: Flashbang Grenade
	* Now gives 2 Vulnerable at base instead of 1.
	* Note: Buffing this up slightly to line up with the other direct application card (Suppressing Fire)
  * Buff: Reinforced Plating
	* Energy cost set to 0 (Was 1)
	* Scrap cost set to 1 (Was 2)
	* HP Increase has been increase from 5 (10) to 7 (14).
	* Note: Conceptually, I like this idea for a card, but I never once took it or played it. It just felt way too weak and too much of a cost for a small HP bump on the construct. This should make it a more competitive choice.
  * Buff: Repait Kit
	* Energy cost set to 0 (Was 1)
	* Scrap cost set to 1 (Was 1)
	* Similar to the above, it felt "too expensive" of a card. With the upgrade removing the scrap cost, this should be a really powerful mid to late game card in a construct focused deck.
  * Buff: Fusion Reactor
	* Energy cost reduced to 2
	* Note: Lines up with Fission Reactor now, technically the improved version from Dusty Tome, which is already rare enough of a find; Should make it easier to play this card
  * Buff: Gift of Gleba
	* Base HP Restore increased to 15 (Was 10)
	* Energy cost reduced to 2
	* Heal will now also trigger if combat ends before the turn count runs out.
	* Note: One bad turn can ruin this card's effect immediately, so making it a little more beefer of a heal and easier to play should make the risk/reward payout better.
* Misc
  * Fixed some grammatical issues in the localization text. 

0.7.6 -> 0.7.7:
* Small bugfix update prior to 0.8
* Bugfixes
  * Fixed Shock Resist applying to all enemies on the field
  * Fixed Shock Resist not decreasing correctly 

0.7.5 -> 0.7.6:
* Bugfixes
  * Fixed a logic error in the 'Complex Recipe' card, it now properly gives 2 block for each additional copy in your hand instead of a flat 4 block. 
* New Content
  * Scorch now has a "Health Bar Forecast" which displays expected damage at the end of a turn, similar to Poison
  * Added Localization strings for all of the Ancients for The Engineer 
* Balance
  * Buff: Utility Science Pack
	* Status cards are now transformed when added to your hand
	* Note: Some status effects were getting around Utility Science Pack, this should now make sure ALL of them are properly countered.
  * Nerf: Scorch
	* Removed the 'Unblockable' flag from Scorch damage, enemy block will now affect final output damage 
	* In conjunction with the Flamethrower Turret adjustment, this should make Scorch a bit more fair
  * Nerf: Flamethrower Turret
	* Reduced output Scorch to 6 (9) from 10 (15).
	* Note: Our last playtest is all the evidence needed here ( You haven't even found the 'Scorch Relic' yet Zeke ;) )
  * Adjustment / Nerf: Shock
	* Shock now scales based on the number of players in a session.
	* The calculation is based on a numerical factor between 0 - 100, which increasingly scales 50 each additional player.
	  * e.g., Two players bases the stack count up to 150 = 100% instead of 100 = 100%
	* When an enemy is stunned by Shock, they now gain 2 turns of 'Shock Resist'
	  * Internally you will see 3 appear initially, but one stack will be lost as it counts the stun as the first "turn" 
	  * All shock applications will be cut to 25% and a creature cannot be Stunned by Shock while this buff is active
    * Note: Shock on paper was a support tool for Engineer, but recent playtests have turned it into an offensive juggernaut, especially when multiple Tesla Turrets hit the field. I still want Shock to be "good", just not completely dominant as it was.
  * Misc
	* Adjusted the internal code structure in preparation for 0.8
	* Moved the Libraries out of the SpireOfFactorioCode namespace and into their own 'Libraries' namespace for cleaner differentiation within code files
	* Cleaned up unused Using statements from all files

0.7.4 -> 0.7.5:
* Bugfixes
  * Fixed a comical bug that allowed Fission Reactor and Fusion Reactor to endlessly grant more construct slots every turn
	* This addresses the bug with the Mining Drill power giving "exuberant" amounts of scrap each turn
  * Scrap Shield: Fixed the broken Localization Tag and it only giving one block instead of the intended block equal to the number of scrap held
  * Railgun / The Nuclear Option: Fixed the bug that prevented the damage being dealt from being 'Unblockable'. These attacks will now penetrate block correctly
  * Fixed the Logistics Robot Card
* New Content 
  * Card: Oil Slick
	* Add 'Slippery' to the targeted construct
  * Card: Blueprint
	* Your next 2 (3) scrap cost cards have reduced cost.
  * Card: Hunker Down
	* All constructs gain 20 (25) block, but are disabled for 2 (1) turn(s).
  * Card: Emergency Recall
	* Deconstruct the selected construct. Add its card to your hand with Retain and set its scrap cost to free until replayed. If the Construct is Disabled you gain Overloaded 
  * Card / Power: Discharge Defense
	* Whenever an enemy attacks you, apply 10 (15) shock to it.
  * Card: Junk to Riches
	* Convert 2 Scrap to 2 (3) Energy. Exhaust (Remove Exhaust).
  * Card / Power: Gift of Gleba
	* Adds a "Crop Growth" power to you that has 10 (15) stacks. Stacks are lost when taking damage. After 3 (2) turns, heal equal to the amount of stacks.
* Balance
  * Nerf: Rocket Fuel
	* The energy gained each turn is now only half the amount on the relic
	* Note: A recent playtest I did with Necrobinder combo'd this relic with the Ivory Tile to generate absolutely comical levels of energy. This needs to be toned down... quite a bit (I may need to do more here)
  * Misc: Railgun
	* Added 'Burrowed' to the list of powers railgun strips.
  * Buff: Incinerate
	* Increased Scorch Damage to 7 (10)
	* Note: While Incinerate is an early card pick option, for 2 energy it needed to be more "worth it", this gives some looping capability on the Scorch debuff.
  * Buff: Covering Fire
	* Buffed values to 25% (Was 10%) -> 35% (Was 15%).
	* Note: In the existing form this card was effectively useless for everything except the Artillery Turret. I'll need to monitor in case this is stupid OP, but this should help the lower tier turrets.
  * Buff: Temporary Barricades
 	* Reduced base scrap cost to 1 (Was 2)
	* Increased upgraded block from 17 to 20.
	* Note: I was pushing for a similar card to Regent's Glitterstream minus the block next turn, but this card felt a little too expensive for a one-off block card.

0.7.3 -> 0.7.4:
* Bugfixes
  * Addressed the softlock with the Scorch Power incorrectly trying to adjust strength / dexterity when the applying player did not have the Plasma Fuel relic
  * Addressed the bug where existing constructs would lose interactability when a new construct was spawned
  * Moved the Laser Turret position to 'Front' such that when multiple turrets are spanwed you can still interact with them
  * Adjusted the spawn positioning logic to make constructs have tighter positioning around the Engineer 
* New Content:
  * Card: Logistics Robot
	* First multiplayer card for the mod!
	* Select another player, add one card from that player's discard pile to your hand. When upgraded, a copy of the selected card is added to the top of the original player's draw pile.
  * Card: Robotics Assembly Routine
	* Add two robot cards (Construction Robot / Logistics Robot) to your hand. They are free to play this turn.
* Balance:
  * Nerf / Adjustment: Beacon Construct
	* Beacon will now only give 25% of scrap as energy. 
	* Only Beacon+ will now translate energy to allies and only 25% of the amount you gain will be passed to allies.
	* Note: Our last play session had me passing 5+ energy to everyone with only 12 Scrap, which is very easily gained. Given the existing of Mining Drill, this needed to be reigned in.
  * Nerf: Wall Construct
	* Block gained is now 7 (10) down from 10 (15)
	* Note: As hilarious as it is to loop this with Beacon of Hope and gain 100+ block each turn, that's clearly busted. :)
  * Buff: Overclock Power
	* Now grants 25% per stack up from 20%
	* Note: Overclock takes a bit to build into, so having it ramp up a little faster would be nice.
  * Buff / Adjustment: Railgun Strike
	* Now, if a target has 'Plating', 'Artifact', 'Slippery', 'Hardened Shell', or 'Hard to Kill', deals 15 extra damage and strips that respective buff immediately.
	* The card upgrade now also grants 5 extra damage to the base and extra bonus damage values.
	* Note: There, happy now Zeke?

0.7.2 -> 0.7.3:
* Bugfixes
  * Fixed the NCard UI to now show the correct scrap costs on cards.
	* BaseLib has an error in NCard duplication which must be fixed for X cost scrap cards to work on the UI (See: https://github.com/Alchyr/BaseLib-StS2/issues/386)
* New Content:
  * Added 'Covering Fire' Card / Power
	* 10% (15% Upgraded) of construct damage dealt is applied to you as block.
  * Added 'Efficient Powering Network' Card / Power
	* Constructs now lose 2 (3) stacks of 'Disabled' each turn.
  * Added 'Prompt Critical' Card
	* Select a construct, it gains 10 (15) stacks of 'Overclock'. Upon performing an action, it explodes, dealing 10 (15) damage to all enemies, then dies.
* Balance:
  * Adjustment / Buff: Flamethrower Turret
	* Flipped the direct damage / scorch debuff values.
	* Notes: The flamethrower turret should be a great early find to build up stacks of scorch. Right now it struggles to do so and whenever 2+ enemies are on the field, it just takes one turn to lose the debuff if the turret switches targets.
  * Buff: Laser Turret (Card)
	* Reduced Scrap Cost From 3 > 2.
	* Note: Laser Turret is meant to be a very common Construct card to find, so it doesn't make sense to swipe the entire base load of scrap to spawn one in.
  * Buff: Overdrive
	* Energy cost reduced (2 > 1), Now Grants 2 (3) Overclock instead of 1.
	* Note: Overdrive is supposed to be the early pick for Overclock, but 2 energy for a 20% buff to a construct for one turn felt very bad, so I took a big swing at this in the positive direction.
  * Buff: Defensive Perimeter
	* Reduced the scrap cost from 3 > 2
	* Note: This is the ancient upgrade to Gun Turret, and while the three Quality Gun Turrets are quite strong, losing all of your initial scrap to fire this off on an early turn doesn't feel like an "upgrade".
  * Buff: Power Armor
	* Reduced the scrap cost from 2 > 1
	* Power armor itself is already in a "good" spot on what it does, but I felt like it was a tad too expensive on the scrap side.
  * Buff: Grenade Toss
	* Added 'Apply 1 Weak'
	* Notes: In all of our playtests, Grenade Toss was only ever used as a "5% lols Shock" card. Suppressing Fire is a great one-off for weak (See below), so I felt Engineer needed a more direct damage route to Weak.
  * Buff: Suppressing Fire
	* Now applies 2 (3) Weak.
	* Note: With grenade toss doing damage + weak, it felt like the direct Weak card needed a little more "omph" to it.
  * Buff: Cargo Delivery
	* Reduced energy and scrap cost (Energy: 1 (Was 2), Scrap: 2 (Was 3)). 
	* Note: This card felt only slightly more powerful than the missile launcher card, but was so much more expensive due to the 3 scrap cost. This is meant to be a card to build with Suppressing Fire, so it makes sense to have it so both can be played on the same turn.
  * Buff: Rain of Trash
	* Now Deals 9 (13) Damage (Up from 7 (10)).
	* Note: Regent's 'Heavenly Drill' deals 8 (10) and gets doubled when X is more than 4. Rain of Trash doesn't get this second upgrade, so I felt it needed to do more damage at its base level.
  * Buff: Grid Redirection
	* Energy Cost Reduced to 1 (From 2)
	* Added 'Retain' to the Upgraded Card
  * Buff: Grid Crash 
	* Now gives 3(5) stacks of Overclock to all constructs

0.7.1 -> 0.7.2:
* Bugfixes:
  * Fixed Rain of Trash being unplayable
	* 0.7.5 Note: This fixed the incorrect scrap cost logic, however another bug was found that still makes this unplayable.
  * Shock now correctly persists for a set number of turns following application.
* New Content:
  * Redid all the existing Factorio Relic Art so it's not just copied from Factorio.
  * Added seven new relics to the mod for the Engineer, Go find them and break the game in more comical ways! :)
	* Scrap Shield 
	* Lightning Rod
	* Supercapacitor
	* Refined Flammables
	* Fulgoran Tesla Cell
	* Recovery Manual
	* Plasma Fuel

0.7.0 -> 0.7.1:
* Bugfixes:
  * Addressed a race condition in construct targeting logic that could lead to a softlock if an enemy died as a construct targeted it.
* New Content:
  * New Constructs:
	* Flamethrower Turret: Damages a random enemy 10 (15) and applies scorch 6 (8) to it.
	* Tesla Turret: Damages a random enemy 15 (20) and applies shock 25 (35) to it.
	* Artillery Turret: Damages the enemy with the highest health 30 (35) and applies shock 10 (20) to it.
  * New Cards: 
	* Flamethrower Turret: Spawns a flamethrower turret construct
	* Tesla Turret: Spawns a tesla turret construct
	* Shock and Awe: Spawns an artillery turret construct

0.6.7 -> 0.7.0:
* Bugfixes:
  * Fixed the invalid targeting condition in Shotgun Strike 
* New Content:
  * New Powers:
 	* Overclock: Provides a stacking bonus (20% * Stack) to construct output, then flips to an equal number of stacks of Disabled next turn
	* Disabled: The construct is unable to act for a number of turns equal to the stack count. One stack lost each turn.
	* Overload: Increase the cost required to play cards by 1. Each card played or turn passed reduces the stack count. Given when trying to Recycle a Disabled construct.
  * New Cards:
	* Overdrive
      * Gives 1(2) stacks of Overclock to the selected construct
	* Grid Redirection
	  * Removes 1(2) stacks of Disabled from the selected construct 
	* Grid Crash
	  * Gives 2(3) stacks of Overclock to all constructs. Exhaust
	* Fusion Reactor
	  * Note: This is the other Ancient Card, given by the Dusty Tome from Darv.
	  * Grants two construct slots. All constructs spawn with one overclock and can no longer be Disabled. 

0.6.6 -> 0.6.7:
* Bugfixes:
  * Fixed a display bug with some of the scrap cost elements on cards
	* Note: There is something going on with X cost right now, will investigate
* New Content: 
  * New Construct: Beacon
	* At the start of your turn, half of your current scrap number is added to you as energy. Half of that number is added to all allies.
  * New Card: Not My Problem
	* Exhaust 2(3) cards from your hand
  * New Card: Shotgun Strike
	* Deal damage to all enemies
  * New Card: Rain of Trash
	* First X card for scrap
	* Deal damage to all enemies X times
  * New Card: Mining Drill
	* Gain scrap for each open construct slot at the start of your turn
  * New Card: Fission Reactor
	* Gain 1 (2) construct slot(s)

0.6.5 -> 0.6.6:
* Bugfixes:
  * Addressed the softlock caused when scorch was being removed triggering a null object exception
  * Addressed the null object exception on targeting from the Laser Turret when multiple enemies were flagged as the "weakest" target 
* New Content:
  * Took an initial swing at putting Scrap cost on the cards
  * New Card: Resource Discovery
	* Gain scrap this turn and additional scrap the following turn
	* Note: Zeke, you can stop whining about scrap now, I have planned cards coming to fix this problem already :|

0.6.1 -> 0.6.5:
* Bugfixes:
  * Constructs are now in a "playable" state
    * Addressed the interaction bug on constructs
    * Addressed the bug preventing constructs from taking damage
* New Content:
  * Added a Scrap UI element next to the energy meter to show your current Scrap counter 
  * Added 8 more engineer cards
	* I forgot to document this. 
  * New Construct: Wall
	* Gives 10 (15) Block to all allies at the end of your turn.
	* Note: Wall Block cannot apply to itself or other wall(s).
  * New Construct: Laser Turret
	* Targets the weakest enemy and damages it and applies Scorch 
* Misc:
  * Added the 'Construct' keywork to Engineer cards to indicate which ones are used for spawning / interacting with constructs
  * Constructs now correctly gain 50% of Block from played cards 

0.6.0 -> 0.6.1:
* Bugfixes:
  * Addressed a bug with Efficiency Module softlocking the game 
  * ConstructLib:
	* Fixed the bug causing Constructs to be one with the darkness :)
* New Content:
  * Added about 10 new Engineer cards, but work for now is focused on the ConstructLib stuff.

0.5.0 -> 0.6.0:
* New Content:
  * New Character: The Engineer
	* This is a very (WIP) early alpha version
	* The Engineer is a hybrid between The Regent and The Necrobinder, focusing on the deployment of "Constructs" to the field.
	* His strength will primarily be focused in support capabilities, and will lack in Deck management tools (Draw / Discard style cards)
  * New Power: Scorch
	* This is an offensive debuff applied by The Engineer, similar to Poison, however it stacks much more quickly and therefore drains faster
  * New Power: Shock
	* This is a support debuff applied by The Engineer. It is a 0-100 counter which denotes a chance. When rolled, the target is stunned. 
  * New Construct: Gun Turret
	* Deals damage to a random enemy at the end of your turn
  * New Construct: Quality Gun Turret
	* Deals damage to all enemies at the end of your turn
	* Note: This construct will only come from the Ancient Upgrade

0.4.1 -> 0.5.0:
* Note: This is a small update, primarily again just prep work for what is to come.
  * Internally: Finished the alpha version of ConstructLib 
* New Content:
  * The Lost Engineer and The Rail now have event art 

0.4.0 -> 0.4.1:
* Note: Most of this update was behind the scenes work in preparation for the mod's new Character
* Bugfixes:
  * Addressed the bug where The Rail's bottom and top selections were flipped in the text prompt.
  * Addressed the bug where The Lost Engineer event could be soft locked
  * 'Frantic Escape' is now blacklisted from Utility Science Pack to prevent you from dooming yourself in that boss fight ;) 

0.3.0 -> 0.4.0:
* Misc
  * The two Factorio events are now linked, so you won't get the same reward twice in a single run.
* Balance
  * Adjustment: The Rail Event
	* Success Chance adjusted to 60%
	* HP loss now starts at 10 instead of 15.
	* You now get to select between three relics instead of just being given one.
	* Note: It felt kind of bad to get the RNG luck only to get handed something you didn't want/need. Also felt the event was a little too unforgiving still, so I tweaked the numbers a bit.

0.2.0 -> 0.3.0:
* Note: All releases will now be published on Steam Workshop going forward.
* New Content:
  * Relic: Bioflix
	* Gain 4HP at the start of combat, if you lost any HP during combat, gain 3 HP at the end of combat.
  * Relic: Recycler
	* Whenever you discard a card, increase the relic counter. At 3 stacks the next discarded card is upgraded and returned to your hand.
* Balance:
  * Adjustment: Rocket Fuel
	* Now has a counter which increses when playing 3 Cost cards. Gain energy equal to the counter each turn.
	* Note: Needed a little differentiation from Ivory Tile, this will help
  * Adjustment: Portable Energy Shield
	* Now gain 3 Artifact (Down from 5) at the start of non-boss combat, but can gain more whenever you end a turn with 30+ block.
	* Note: I felt like having a way to get more Artifact would help this relic a bit.
  * Adjustment: Lost Engineer Event
	* Can now appear when all players have 50 gold, instead of 100.
	* Note: This event wasn't popping up during our test runs (Someone needs to stop spending money... Looking at you Jensen)
  * Adjustment: The Rail Event
 	* Success chance changed to 50% (Was 35%)
	* Note: Stop whining about getting murdered by Trains Zeke, they are OBVIOUSLY RIGGED tracks :)

0.1.1 -> 0.2.0:
* New Content:
  * Event: The Rail
	* The Apex Predator of Factorio has arrived in Slay the Spire, do you accept inevit- risk it for the loot?
  * Relic: Productivity Module
	* Whenever you play a card, any copy of the same card in your hand becomes cheaper, but becomes 20% less effective.
  * Relic: Speed Module
	* Whenever you play a card, draw a card, but the cost of that card will be increased.
  * Card: Complex Recipe
	* Status Card
	* Gain 1 Dexterity this turn, gain 2 block for each copy of Complex Recipe in your hand.
  * Relic: Utility Science Pack
	* Convert any status cards in your hand into Complex Recipe at the start of your turn.

0.1.0 -> 0.1.1:
* Balance
  * Nerf: Rocket Fuel
	* Changed to now only give one energy when playing a 3+ cost card.
	* Note: Yeah, this was absolutely busted.
  * Buff: Portable Fission Reactor
	* Reduced the strength and dexterity penalty to 2 from 4.
	* Note: This seems a little more fair.

0.0.2 -> 0.1.0:
* Bugfixes:
  * The Lost Engineer event can now be properly completed
* New Content:
  * Relic: Portable Energy Shield
	* Gain 5 Artifact at the start of all non-boss combat
  * Relic: Efficiency Module
	* Reduce the cost of all non-X cards by 1

0.0.1 -> 0.0.2:
* New Content:
  * Event: The Lost Engineer
	* Can randomly occur if all players have 100+ gold.
	* You will be offered a trade for three Factorio themed relics costing 50, 100, or 150 gold
  * Relic: Rocket Fuel
	* Whenever you play a card that costs three energy or more, gain two energy
  * Relic: Portable Fission Reactor
	* Powers no longer cost energy, lose four strength and dexterity at the start of combat 

0.0.1:
* First Release (Internal)
* BaseLib Intgration
* New Content:
  * Relic: Long-Handed Inserter  
	* A random card from your discard pile is returned to the top of your draw pile