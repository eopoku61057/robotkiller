# RoboKillers - Advanced 5-Bot Robocode Team

## Overview
The RoboKillers is a lethal 5-bot team designed for Robocode Tank Royale, featuring specialized roles to maximize survivability and combat effectiveness against enemy teams.

## Team Composition & Strategy

### 1. RoboKillersTeamBCommanderBot (Team Leader)
- **Role**: Central command with radar scanning and team coordination
- **Color Theme**: Navy Blue (leadership)
- **Key Features**:
  - Maintains 360° radar coverage
  - Analyzes tactical situations and adapts strategy
  - Broadcasts enemy positions and formation orders
  - Switches between Defensive, Offensive, and Evasive formations based on team vs enemy count

### 2. RoboKillersTeamBDefenderBot (Defensive Specialist)
- **Role**: Guards strategic positions and provides protective cover
- **Color Theme**: Dark Green (protection)
- **Key Features**:
  - Uses corner tactics for maximum wall protection
  - Systematic gun sweeping while maintaining position
  - Responds to formation orders with appropriate defensive adjustments
  - Smart firing based on distance and energy conservation

### 3. RoboKillersTeamBAssaultBot (Aggressive Hunter)
- **Role**: Seeks out and destroys enemies with aggressive tactics
- **Color Theme**: Dark Red (assault)
- **Key Features**:
  - Multiple movement patterns: Aggressive approach, Circling attack, Charging attack
  - Predictive targeting with lead calculation
  - Adaptive behavior based on energy levels and formation orders
  - Anti-stuck mechanisms for maintaining mobility

### 4. RoboKillersTeamBSniperBot (Long-Range Specialist)
- **Role**: Precision shooter maintaining distance for accurate fire support
- **Color Theme**: Purple (precision)
- **Key Features**:
  - Strategic positioning system (corner, wall, center positions)
  - Advanced predictive targeting for moving targets
  - Target prioritization based on range, energy, and velocity
  - Automatic repositioning when accuracy drops below 30%

### 5. RoboKillersTeamBSupportBot (Versatile Support)
- **Role**: Mobile support providing covering fire, flanking, and adaptive battlefield support
- **Color Theme**: Teal/Cyan (versatility)
- **Key Features**:
  - Dynamic role adaptation: Covering, Flanking, Scouting, Defensive
  - Flanking maneuvers with coordinated positioning
  - Suppressive fire tactics
  - Situational awareness with automatic role switching

## Tactical Formations

### Defensive Formation
- **Trigger**: Equal or outnumbered by enemies
- **Strategy**: Corner control with overlapping fields of fire
- RoboKillersTeamBDefenderBot holds corner position
- RoboKillersTeamBSniperBot takes long-range overwatch
- RoboKillersTeamBAssaultBot provides mobile defense
- RoboKillersTeamBSupportBot gives covering fire
- RoboKillersTeamBCommanderBot maintains central coordination

### Offensive Formation  
- **Trigger**: Outnumber enemies
- **Strategy**: Coordinated assault with multiple attack vectors
- RoboKillersTeamBAssaultBot leads aggressive advance
- RoboKillersTeamBSupportBot executes flanking maneuvers
- RoboKillersTeamBSniperBot provides precision support fire
- RoboKillersTeamBDefenderBot advances to forward defensive positions
- RoboKillersTeamBCommanderBot maintains tactical oversight

### Evasive Formation
- **Trigger**: Heavy casualties or overwhelming enemy force
- **Strategy**: Hit-and-run tactics with preservation focus
- All bots switch to evasive movement patterns
- Maintain distance while seeking opportunities
- Regroup when tactical situation improves

## Communication System

The team uses a sophisticated message passing system:

### Message Types
- **EnemyContact**: Real-time enemy position and status updates
- **FormationOrder**: Strategic formation changes
- **TacticalMessage**: Urgent tactical communications
- **TeamColors**: Visual coordination

### Key Tactical Messages
- "COMMANDER UNDER FIRE - REQUESTING SUPPORT"
- "ENEMY [ID] ELIMINATED" 
- "DEFENSIVE FORMATION - EVASIVE MANEUVERS"
- "ASSAULT FORMATION - ATTACK"
- "BALANCED FORMATION - HOLD POSITIONS"

## Building and Running

### Prerequisites
- .NET 6.0 SDK
- Robocode Tank Royale installed

### Build Instructions
1. Navigate to the StrategicTeam directory
2. Run `build-all.cmd` to build all bots
3. Or build individually using `dotnet build` in each bot's directory

### Running the Team
1. Start Robocode Tank Royale GUI
2. Create a new battle
3. Add the RoboKillers.json file to include the entire team
4. Configure battle for team vs team combat (5v5 recommended)

## Strategic Advantages

### Coordinated Intelligence
- Real-time enemy tracking across all bots
- Dynamic formation switching based on battlefield conditions
- Overlapping fields of fire and mutual support

### Specialized Roles
- Each bot optimized for specific combat scenarios
- Complementary tactics that cover each other's weaknesses
- Adaptive behavior based on energy and battlefield conditions

### Advanced Targeting
- Predictive shooting with lead calculation
- Smart firepower selection based on distance and energy
- Priority targeting systems

### Defensive Depth
- Multiple defensive layers from corner control to mobile defense
- Evasive maneuvers and anti-ramming tactics
- Energy conservation strategies

## Counter-Strategies Against Enemy Teams

### Against Aggressive Teams
- Use Defensive Formation to leverage corner positions
- SniperBot picks off approaching enemies
- DefenderBot provides anchor point
- AssaultBot and SupportBot execute counter-attacks

### Against Defensive Teams
- Switch to Offensive Formation for coordinated assault
- SupportBot flanking maneuvers to break defensive lines
- AssaultBot frontal pressure
- SniperBot eliminates stationary targets

### Against Mixed Teams
- CommanderBot analyzes enemy composition
- Dynamic formation switching to counter enemy strategy
- Exploit enemy weaknesses through role specialization

## Performance Optimization

### Energy Management
- Conservative firing when energy is low
- Smart firepower selection based on tactical situation
- Energy-aware movement patterns

### Positioning
- Corner control for defensive advantage
- Sight line optimization for maximum coverage
- Escape route planning

### Accuracy Enhancement
- Predictive targeting algorithms
- Repositioning when accuracy drops
- Target prioritization for highest hit probability

This strategic team design provides maximum survivability through coordinated tactics, specialized roles, and adaptive intelligence while maintaining aggressive capability when opportunities arise.
