# Emberfall: the design the course builds towards

The owner is making a big single-player text RPG, planned with a design bible ("The Textbound Atlas").
This file summarises the systems and numbers in it, so lessons teach how to build exactly that game.
Use these systems to theme examples and exercises wherever they fit, and keep the numbers consistent
with the targets below when a lesson uses them. The bible's sample names are placeholders: invent your
own names in lessons.

The game is offline and single-player. Never teach or theme anything around online play.

It's made in Unity, for PC only. It stays a text game: a scrolling log of prose with simple Unity UI around
it (buttons, menus and a few panels), nothing fancier. The game's rules live in plain C#, apart from Unity,
so they can be written and tested on a phone and then used by the Unity project unchanged.

## The idea

- A World of Warcraft-sized world told in text: the player's imagination does the rendering, so scale
  costs paragraphs, not art. Text must work harder at orientation (where am I, what threatens me, what
  can I do), pace (summaries, skippable flavour) and feedback (numbers and strong verbs).
- Five pillars, used as tie-breakers:
  1. The world was here before you: ruins have builders, prices have causes, no chosen-one opening.
  2. Every hour makes you more someone: something visibly grows every session.
  3. Choice is remembered: small choices get receipts (a changed greeting, a closed road, a codex entry).
  4. Solitude, not emptiness: no other humans, but plenty of other people.
  5. Respect the reader's time: never the same paragraph twice without a reason.
- Three nested loops. Minute loop (30 s to 3 min): act and be answered. Session loop (45 min to 2 h): go
  out, grow, come home to sort, spend and show off. Campaign loop (10 to 40 h): change the world.
  A solo game's loops must be about twice as generous as an MMO's.
- Built in horizons, each a finished game: H0 prototype (one fight, one conversation, ten minutes),
  H1 vertical slice (one zone, levels 1 to 10, town, wilds, dungeon, one companion), H2 starter game
  (levels 1 to 20, 4 to 5 zones, 4 to 6 classes, 3 companions, a raid finale), H3 full game (levels
  1 to 60, 3 continents), then expansions.

| Content | Starter slice | Full game |
| --- | --- | --- |
| Zones | 4-5 | 40-60 |
| Levels | 1-20 | 1-60 |
| Main quests / side quests | 25-35 / 120-180 | 250-400 / 4,000-6,000 |
| Dungeons / raids | 3 / 0-1 | 25-40 / 8-12 |
| Races / classes | 3-4 / 4-6 | 8-12 / 9-12 (2-3 specs each) |
| Distinct enemies | 60-80 | 800-1,200 |
| Items | 600-900 | 15,000-25,000 |
| Books and lore objects | 80 | 1,500+ |
| Companions | 3 | 12-20 |

## World

- Cosmology answered as laws (where magic comes from, what it costs, what it can never do, what death
  means, how fast news travels). Exceptions are rarer and dearer than the law.
- Continents in one sentence each (climate, power, wound). Danger grows with distance from home.
- Every zone uses one template: name and epithet, level band, one-line fantasy, a prose palette (3
  colours, 2 smells, 2 sounds, 1 taste), a central conflict where both sides have a point, an arc (hook,
  three beats, climax, visible aftermath), a quest budget, a signature place, a signature enemy, a
  dungeon, a reward identity and a reason to return. Each zone teaches one new thing.
- Playable races: a starting zone, a body in the prose, one active and one passive trait, naming
  patterns and a tension inside the culture.
- Factions: creed, what they control, friends and rivals (reputation with one moves another), 5 to 7
  ranks that each unlock something, and a demand that costs the player. Reputation can be spent, every
  gain names its reason in the log, and at least two factions can turn hostile with a road back.

## Characters

- Classes sell a fantasy and differ by core verb, resource and designed weakness. Archetypes: guardian
  (rage built by danger), oath-knight (faith), ranger (focus and a beast), shade (energy and combos),
  ley-mage (mana that overheats), cleric (devotion), binder (soul debt), stormcaller (elemental favour),
  warden (forms and seasons), gravewright (corpses and blight). Each also has a non-combat gift that
  opens quest solutions.
- 2 to 3 specs per class, each changing the core verb and resource rhythm. Talent rows of three choices
  every 5 levels. Respec free in towns but costs time or a favour.
- An ability sheet per ability: name and rank scaling, unlock source, cost and cooldown, exact effect,
  three prose variants each for hit, miss and crit, counterplay. Per class by the cap: 28 to 40 actives,
  8 to 12 passives and a capstone. Every level grants something nameable.
- Stats: Might, Finesse, Lore, Will, Vigour, and Armour/Ward shown as a percentage in plain words.
- Formulas: health = base + level × 14 + Vigour × 10. Same-level hits land at least 75% of the time.
  XP to the next level grows about 8-12% per level (165 XP for level 2, about 41,000 at the cap, about
  a million in total). Quests give 70-80% of a zone's XP. Main quest 18-25% of a level, side 6-10%,
  hidden 10-14%, repeatable 3-4%; an even-level kill about 1.2%, elite 4%, boss 12-18%. Rested XP adds
  50% to combat XP, pooled up to one level.

## Combat

- A fixed round: (1) the state line first: health, resource and the enemy's intent in plain words;
  (2) 3 to 6 choices, always including defend, use an item, change range and flee or parley; (3)
  resolution as verb, then number, then consequence ("Your axe bites under the shield - 34 damage - his
  stance breaks."); (4) the enemy's turn reveals its pattern.
- Range in words: engaged, near, far. At most 6 to 8 status effects in the whole game, each with a prose
  state and a visible cure. Enemies wind up over a round and can be interrupted. Companions take orders
  (focus, protect, hold, unleash) every few rounds, not every round.
- Fleeing always works against non-bosses and always costs something in the story. Trivial fights can
  auto-resolve with the same maths, summarised in one line.
- Time to kill: 3 to 8 rounds for normal enemies, 7 to 18 for elites, by band. A normal hit costs 6-9%
  of the player's health, boss hits 12-18%, telegraphed specials 25-35%. Armour shows in the log ("Your
  coat turns 14 of the blow"). Healing restores 20-30% at a real cost. Three even fights back to back
  should leave 30-40% of resources.

| Band | Player HP | Enemy HP | Your hit | TTK normal | TTK elite |
| --- | --- | --- | --- | --- | --- |
| 1-9 | 90-220 | 40-110 | 12-28 | 3-4 | 7-9 |
| 20-29 | 560-980 | 360-700 | 75-140 | 4-6 | 10-13 |
| 40-49 | 1,850-2,900 | 1,500-2,400 | 280-470 | 5-7 | 12-15 |
| 60 | 4,800-6,500 | 4,300-5,800 | 880-1,250 | 6-8 | 14-18 |

- Enemies have a sheet: family (shared resistances and rules, such as undead never flee), where and
  why, look, sound and smell, pattern with one exploitable habit, a tell in the same words every time,
  loot that makes sense (pelts from beasts, never gold from wolves) and variants (elite, aged, named).
  25-35 families × 4-6 members × 3-4 variants. Each zone has 6-10 natives, 2 travellers and one rumour.
  Non-combat solutions (feeding, out-running, bargaining) work at every level.
- Bosses: an entrance worth reading, 2 to 3 phases announced by a change in prose, one mechanic taught
  safely before it can kill, a moment addressing the player's own past, a death paragraph, and loot
  named after the fight. After a defeat a boss adapts with one new move.
- Defeat costs time and durability, never XP or levels, and is often a story (captured, washed ashore,
  rescued by a companion). Difficulty is maths: Story, Classic, Heroic and Custom sliders. Lower it any
  time; raise it only at an inn.

## Items, loot and economy

| Rarity | Budget multiplier | Share of drops |
| --- | --- | --- |
| Common | 1.0 | about 55% |
| Uncommon | 1.35 | about 30% |
| Rare | 1.8 | about 11% |
| Epic | 2.4 | about 3% |
| Legendary | 3.2 plus a rule | named, never random |

- Item budget = level × rarity multiplier × slot weight, spent on 2 or 3 stats. Slot weights: weapon
  1.6, chest 1.2, head and legs 1.0, shoulders, hands, waist and feet 0.8, jewellery and trinkets 0.6.
  Example: a level 15 rare staff has 15 × 1.8 × 1.6 = 43 to spend. An upgrade one band up is +18-28%
  on its main stat. A coverage grid (slots × classes × bands) finds gaps. Generated names use culture
  pools (prefix, material, suffix). Rare and better items get a flavour line. Sets give 2- and 4-piece
  bonuses that change a verb. Legendaries and raid loot bind; everything else can be salvaged.
- Baseline drops for a normal even-level enemy: coin or trade goods 70% (beasts drop goods), common 22%,
  uncommon 6.5%, rare 1.4%, epic 0.1% (only from enemies flagged for it). Fairness rules, published in
  the codex: quest drops gain +15% per kill without one; after 40 eligible kills with no rare the next
  is uncommon or better, after 90 it's rare; the first kill of a new enemy type rolls twice and keeps
  the better; a duplicate rare becomes salvage worth three times its vendor price.
- Gold is a pacing tool: always almost enough. Income: quests about 45%, sold loot 30%, repeatables 15%,
  crafting sales 10% (vendors have daily purses). Sinks: training, mounts, repairs (scaled by rarity,
  not punishment), travel, housing, respecs. Small prices never move (an inn night is 1 gold at every
  level). At most 5 to 7 secondary currencies. A careful player ends each band able to afford its mount
  and training with one hard choice left. Test with three play styles: rusher, normal, completionist.
- Professions: 3-4 gathering (with rare nodes and prose events), 5-7 crafting (each can make a
  best-in-band item), secondary ones for everyone (cooking, fishing, first aid, archaeology). Recipes
  come from loot, reputation and discovery, plus experimenting. Mastery is proven by quests.

## Quests and story

- Nine quest types: kill, gather or deliver, escort, investigate, persuade, explore, craft, defend, and
  choose or judge. Every quest has a hook in the giver's voice, a reason the giver can't do it, one
  unscripted moment, a turn-in that reacts to how it was done, and rewards shown honestly. Failure and
  walking away are handled. IDs tell the truth: Z04-Q012 is zone 4, quest 12.
- Four storeys: saga (whole game), campaign (per continent), zone arc (3 to 6 hours), chain (3 to 7
  quests). The saga villain has a calendar of what happens at player levels 10, 25, 40 and 55. A
  promise ledger records every mystery raised, where it's paid off, and what replaces it if cut.

## Living world

- Settlements by tier: camp, village, town, capital, each with required services. Every named NPC has a
  want, a wound or a joke, and a relationship. NPC schedules are two well-written states (day and night,
  before and after an arc). Gossip pools: 60% true and useful, 25% true and dangerous, 15% false.
- The inn closes the session loop: rest, an autosave, letters, companion talk, dreams about recent
  choices, and a preview of tomorrow.
- Companions: a fantasy, a role and a doctrine (stances set between fights), a wound and a want,
  loyalty earned by witnessed choices, a personal questline of 4 to 6 beats, 8 to 12 camp conversations,
  disagreement with the player's choices, and exit terms. Dungeons take the player plus 2 companions,
  raids plus 4. Companions can be downed and rescued.
- Dungeons: 45 to 90 minutes, 3 to 5 bosses, a spine or wings, an optional boss behind a key, trash that
  teaches each boss's mechanic, marks so farming has a visible end, and a place that changes after
  victory. Raids: 6 to 10 bosses, saved between wings, attunement through the story, hard-mode retellings.
- Travel layers: walking (scenes and encounters), roads (short scenes, road events), caravans, ferries
  and flight paths (gold and a set piece), waystones (unlocked), and a way home on a cooldown. Mounts
  have temperaments and terrain truths. A world clock drives NPC states and enemy tables; each zone has
  6 to 10 weather states with gameplay effects; festivals have dates; world events are announced by
  rumour.

## Words and interface

- Second person. Room descriptions 40-90 words on a first visit and 12-25 on return; combat beats 8-20
  words; boss entrances up to 150. Rotate the leading sense, repeat one signature detail per place, put
  new information first. Verb banks per weapon and enemy, never repeated within a fight. Name kits per
  culture. Dialogue lines do two jobs; a player's line on a button matches what's said; class,
  profession and reputation lines are tagged.
- The cockpit, the same for 200 hours: a status strip (health, resource, level, zone, time of day), a
  scene panel (description, NPCs, exits in compass words), actions (context first, then Character, Map,
  Journal, Rest), a journal with the next step and what changed, a character sheet with a one-line
  identity, a codex with rationed unread markers, a map with rumoured places marked, and a recap on
  loading ("When last we left...").
- Input is hybrid: menus for story, typed commands for mastery, with a suggestion helper.
- Accessibility: text size, contrast, reading order, reading speed, content warnings and a gentler-prose
  setting that rewrites rather than hides.

## The long game

- Endgame pillars: mastery (hard modes, affixes, an arena ladder), collection (8 to 12 collection
  families with curators, 300 to 600 achievements in families, titles), expression (housing, a chronicle
  the player can export), echoes (the world keeps changing) and alts (different starts, a shared legacy
  journal). Optional oaths such as iron mode give titles. New Game+ carries some things over. A
  retirement ending writes an epilogue from the character's real deeds.
- Housing grows by story beats; trophies are receipts with their story attached. Pets have behaviours,
  not stats. Nothing is sold for power.

## Saves, data and testing

- Autosave at inns, zone entries and before bosses; manual saves outside combat; 3 rotating autosaves
  plus named saves; chapter bookmarks kept forever; iron mode in separate saves; the save's story
  exportable as readable text; backups, version stamps and a recovery message written in the game's
  voice.
- Seven master tables, one row per thing: WORLD (zones), PEOPLE (NPCs and companions), QUESTS, ITEMS,
  FOES, WORDS (books, rumours, inscriptions) and PROMISES. One source of truth per fact, a status on
  every row (Idea, Draft, Built, Tested, Locked), and IDs never reused (mark them RETIRED).
- Five playtests per zone (cold read, speed run, completionist, wrong build, alt) and named balance
  passes: time to kill from fight logs, income from gold ledgers, death maps for spikes, receipts against
  the promise ledger, and prose (rewrite the most-seen paragraphs first).
