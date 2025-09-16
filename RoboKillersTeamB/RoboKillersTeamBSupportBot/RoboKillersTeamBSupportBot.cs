using System;
using Robocode.TankRoyale.BotApi;
using Robocode.TankRoyale.BotApi.Events;
using Robocode.TankRoyale.BotApi.Graphics;

// ------------------------------------------------------------------
// RoboKillersTeamBSupportBot - Mobile Support
// ------------------------------------------------------------------
// Mobile support bot that provides covering fire and assistance.
// Uses hit-and-run tactics and team coordination.
// ------------------------------------------------------------------
public class RoboKillersTeamBSupportBot : Bot
{
    private bool isSupporting = false;
    private int patrolDirection = 1;

    static void Main(string[] args)
    {
        new RoboKillersTeamBSupportBot().Start();
    }

    public override void Run()
    {
        // Set blue support colors
        BodyColor = Color.Teal;
        TurretColor = Color.Cyan;
        BulletColor = Color.LightBlue;

        // Main support loop
        while (IsRunning)
        {
            if (!isSupporting)
            {
                // Mobile patrol pattern
                PatrolMovement();
            }
            else
            {
                // Support mode - scan for threats
                TurnGunRight(20);
            }
        }
    }

    private void PatrolMovement()
    {
        // Mobile patrol
        Forward(80);
        TurnRight(10 * patrolDirection);
        TurnGunRight(15);
    }

    public override void OnScannedBot(ScannedBotEvent evt)
    {
        if (IsTeammate(evt.ScannedBotId))
            return;

        isSupporting = true;
        var distance = DistanceTo(evt.X, evt.Y);

        // Support engagement - medium distance preferred
        if (distance > 50 && distance < 250)
        {
            var gunBearing = GunBearingTo(evt.X, evt.Y);
            TurnGunRight(gunBearing);

            // Rapid suppressive fire
            if (Math.Abs(gunBearing) < 8 && GunHeat == 0)
            {
                Fire(1); // Light but rapid shots for suppression
            }

            // Maintain optimal support distance
            if (distance < 100)
            {
                Back(30);
            }
            else if (distance > 200)
            {
                var bearing = BearingTo(evt.X, evt.Y);
                TurnRight(bearing);
                Forward(50);
            }
            else
            {
                // Optimal range - strafe
                var bearing = BearingTo(evt.X, evt.Y);
                TurnRight(bearing + 90);
                Forward(40);
            }
        }
        else if (distance <= 50)
        {
            // Too close - emergency retreat
            Back(80);
            if (GunHeat == 0) Fire(2);
        }
    }

    public override void OnTeamMessage(TeamMessageEvent evt)
    {
        var message = evt.Message?.ToString() ?? "";
        
        if (message.Contains("UNDER FIRE"))
        {
            // Rush to provide support
            isSupporting = true;
            Forward(100);
        }
        else if (message.Contains("ENEMY CONTACT"))
        {
            // Move to support position
            isSupporting = true;
        }
        else if (message.Contains("EVASIVE"))
        {
            // Switch to evasive support mode
            isSupporting = false;
            patrolDirection *= -1;
        }
    }

    public override void OnHitByBullet(HitByBulletEvent evt)
    {
        // Quick evasive movement
        var bearing = CalcBearing(evt.Bullet.Direction);
        TurnRight(90 - bearing);
        Forward(80);
        isSupporting = false;
    }

    public override void OnHitWall(HitWallEvent evt)
    {
        // Wall bounce
        TurnRight(90);
        patrolDirection *= -1;
    }

    public override void OnHitBot(HitBotEvent evt)
    {
        // Hit and run
        if (Energy > 20)
        {
            Fire(2);
            Back(50);
        }
        else
        {
            Back(100);
        }
    }
}
