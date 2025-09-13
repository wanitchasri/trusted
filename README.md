**TRUSTED** <br />
Online multiplayer social deduction game inspired by “The Ultimate Werewolf” <br />
Gameplay DEMO: https://youtu.be/b57yVLu-DtY <br />
Portfolio: https://wanitchasri.wordpress.com/trusted/ 

Remark: This project was implemented as a part of Senior Project II course at VMS ABAC.
Project Contributor (Previous version): Sutisan Nilrattanakul

---
**Game Setup** 
* 8 players per game
* 2 teams of informed minority (reapers) and uninformed majority (sinners) Informed minority know who their teammates are, whereas uninformed majority don't. 
* Players on sinner team (uninformed majority) are assigned with different roles with unique abilities. 
* There are 6 sinner roles including Butcher, Druid, Knight, Shaman, Stalker, and Wizard. 
* A round of games is called a circle of life. A circle of life is divided into 3 states: Threat (player elimination), Trust (ability hunting), and Truth (suspect election & execution). 
* Uninformed majority team wins when all players on the opposing team are eliminated. Informed minority team wins when both teams have equal remaining number of players.

---
**How to Play** <br />
Player Control: Key W,A,D. <br />
Press W to move forward. Press W along with A or D to shift the direction, where A means going left and D means going right.

<ins>State 1: Threat</ins> <br />
Meaning: Reapers threaten the sinners by taking one of their lives.
1) Team Reaper: Discuss and vote a sinner to kill.
   - Discussion among reapers can be done via chatbox. Only players on the reaper team will be able to see sent messages.
   - If both reapers are alive, the number of votes need to be unanimous for the murder to succeed.
   - Unable to move 
2) Team Sinner: Separately stay inside their own house. <br />
For Knight, Shaman, Stalker: Use special ability if is alive.
   - Able to walk inside the house 
   - Unable to see the chatbox.
3) Souls: Unable to discuss, vote, or use special ability. Able to move freely.

<ins>State 2: Trust</ins> This state can be skipped if no one has been murdered from the previous state. <br />
Meaning: All players can see each other's soul body, although without their real body nor name, they know who to 'trust'. <br />
The dead sinner becomes "target soul", meaning that the soul is targeted by the reapers. In this state, all players are in their soul body but their names will not be shown, making each of them anonymous. 
1) Team Reaper: Hunt the target soul.  
2) Team Sinner: Protect the target soul. <br />
For Butcher, Druid, Wizard: Use special ability if is alive.
3) Target Soul: Run. Hide.
4) Other Souls: Wander. Mess with the opposing team.

Ability Control: 
- To attack: Left-click 
- To use special ability: Right-click

<ins>State 3: Truth</ins> <br />
Meaning: Gather around. Let's vote. Someone needs to be executed. The truth will be revealed. 
1) Team Reaper: Disguise. Talk. Stay silent. Do whatever. Just don't get caught. 
2) Team Sinner: Find out who the reapers are. Talk. Ask questions. See what others have to say. Create trust.   

**How to Win** <br />
Team Reaper: The remaining number of reapers is equal to the remaining number of sinners.
Team Sinner: All reapers are executed.

---
**Game Components** <br />
Player elimination and Soul 
* There are 2 types of player elimination, either murdered by the reapers or elected to be executed by all players. 
* A dead player becomes a soul. A soul will not be able to use any ability if possessing one. A soul can wander around in the scene but will not be able to use the same chatbox as those who are alive. 
* A soul that is to be hunted by reapers during the state of Trust is called "target soul". Target soul is red and marked by a cross up on the sky. 
* If the target soul is hit by a reaper, the soul becomes "taken soul" and the soul ability is taken.
* A soul can be revived by Shaman. 


Attack <br />
During the state of Trust, reapers give all sinners another chance to protect their friend, the target soul. All players have basic ability to attack the opposing team when needed.
Different teams have different attacking effects. Since the reaper team has no special ability and they are less in number, their ability is designed to be quite advantageous.  
1) Team Reaper
   - Speed: 1.0
   - Attack Effect: Stunt 
2) Team Sinner
   - Speed: 0.8
   - Attack Effect: Slow 

Special Ability <br />
Each sinner's soul is uniquely binded with a special ability. There are two times which these abilities are activated; during the state of Threat and Trust. Three sinners activate their abilities during Threat and the other, during Trust. <br />
Sinners with ability in Threat: Knight, Shaman, Stalker <br />
- Knight: Choose a player to protect from reapers that night. 
- Shaman:  Choose a soul to revive. This ability will only be activated once a sinner is dead. 
- Stalker: Choose a player to see their role. 

Sinners with ability in Trust: Butcher, Druid, Wizard <br />
Note that these abilities have cool down time, meaning that they last for only a certain period of time.
- Butcher: Run at 1.5x pace. 
- Druid: Instantly heal from reaper's attack.
- Wizard: Swap body with target soul. 

Timer <br />
* A circle of life (round of game) runs in accordance with the timer.
* Each state has different time limit. Whereas Threat and Truth ends within 30 seconds. Trust ends within 120 seconds if the target soul is not caught, otherwise the state ends immediately once the target soul is taken.

Trusted Map <br />
* The map is divided into 2 sides; World of the Dead and World of the Living. 
* There is a Bridge between Two Worlds connecting both sides together. This bridge will appear only during the state of Trust. 
* The state of Threat takes place at night before midnight. Reapers will be in the World of the Dead and sinners will be in the World of the Living. 
Specifically, the reapers will be doing their rituals in the graveyard while the sinners separately lock themselves in their houses. 
* The state of Trust takes place at midnight. Each player will be first spawned at the edge of their world in front of the bridge facing the other team. 
* The state of Truth takes place during the day, specifically at noon. All players get together in the church for the suspect election and execution. 

Character Body <br />
* All players have 2 bodies; human body and soul body. 
* The body changes due to the state of life they are in. 
* Reapers can be in their human body only during the day, during the state of Truth. 
* Sinners can be in their soul body only during the state of Trust when the Bridge between Two Worlds appear. 

Chat box 
1) Threat: Chat box is available only for reapers. 
2) Truth: Chat box is available for everyone.
