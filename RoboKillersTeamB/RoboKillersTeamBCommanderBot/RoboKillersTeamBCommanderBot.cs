using System;
using Robocode.TankRoyale.BotApi;
using Robocode.TankRoyale.BotApi.Events;
using Robocode.TankRoyale.BotApi.Graphics;

// ------------------------------------------------------------------
// RoboKillersTeamBCommanderBot - Strategic Team Leader
// ------------------------------------------------------------------
// Central command bot with radar scanning and team coordination.
// Maintains situational awareness and directs team tactics.
// ------------------------------------------------------------------
public class RoboKillersTeamBCommanderBot : Bot
{
    private int moveDirection = 1;
    private bool enemyNear = false;

    static void Main(string[] args)
    {
        new RoboKillersTeamBCommanderBot().Start();
    }

    public override void Run()
    {
        // Set command colors - Blue theme for leadership
        BodyColor = Color.Navy;
        TurretColor = Color.Blue;
        RadarColor = Color.Cyan;
        GunColor = Color.Silver;
        BulletColor = Color.White;
        ScanColor = Color.LightBlue;

        // Send team coordination message
        BroadcastTeamMessage("COMMANDER ACTIVE - DEFENSIVE FORMATION");

        // Main command loop with radar sweep
        while (IsRunning)
        {
            // Strategic movement pattern
            if (!enemyNear)
            {
                // Patrol movement
                Forward(100);
                TurnGunRight(10); // Continuous radar sweep
            }
            else
            {
                // Combat mode
                TurnGunRight(360); // Fast scan when enemy is near
            }
        }
    }

    public override void OnScannedBot(ScannedBotEvent evt)
    {
        // Ignore teammates
        if (IsTeammate(evt.ScannedBotId))
            return;

        enemyNear = true;

        // Broadcast enemy position to team
        var message = $"ENEMY CONTACT {evt.ScannedBotId} AT {evt.X:F0},{evt.Y:F0}";
        BroadcastTeamMessage(message);

        // Engage if close and gun is ready
        var distance = DistanceTo(evt.X, evt.Y);
        if (distance < 200 && GunHeat == 0)
        {
            var gunBearing = GunBearingTo(evt.X, evt.Y);
            TurnGunRight(gunBearing);
            
            if (Math.Abs(gunBearing) < 5)
            {
                Fire(2); // Medium power shot
            }
        }

        // Tactical decision making
        if (distance < 100)
        {
            BroadcastTeamMessage("CLOSE CONTACT - CONVERGE ON MY POSITION");
        }
        else if (EnemyCount > TeammateIds.Count)
        {
            BroadcastTeamMessage("OUTNUMBERED - EVASIVE MANEUVERS");
        }
        else
        {
            BroadcastTeamMessage("ENGAGE ENEMY - OFFENSIVE FORMATION");
        }
    }

    public override void OnHitByBullet(HitByBulletEvent evt)
    {
        // Evasive maneuvers
        BroadcastTeamMessage("COMMANDER UNDER FIRE - REQUESTING SUPPORT");
        
        // Turn perpendicular to bullet
        var bearing = CalcBearing(evt.Bullet.Direction);
        TurnRight(90 - bearing);
        Forward(100);
        enemyNear = true;
    }

    public override void OnHitWall(HitWallEvent evt)
    {
        // Wall avoidance
        Back(50);
        TurnRight(90);
        moveDirection *= -1;
    }

    public override void OnHitBot(HitBotEvent evt)
    {

        if (IsTeammate(evt.VictimId))
        {
            // Collision with teammate -- avoid!
            Back(50);
            BroadcastTeamMessage("COLLISION: Avoiding teammate " + evt.VictimId);
        }
        else
        {
            // When we hit another bot, assume it's an enemy and attack
            // (in team play, teammates should avoid each other)
            if (Energy > 20)
            {
                Fire(3);
                Forward(30);
            }
            else
            {
                Back(50);
            }
        }
    }

    public override void OnBotDeath(BotDeathEvent evt)
    {
        if (EnemyCount == 0)
        {
            BroadcastTeamMessage("ALL ENEMIES ELIMINATED - VICTORY");
        }
        else
        {
            BroadcastTeamMessage($"ENEMY ELIMINATED - {EnemyCount} REMAINING");
        }
    }
}
