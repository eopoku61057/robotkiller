using System;
using Robocode.TankRoyale.BotApi;
using Robocode.TankRoyale.BotApi.Events;
using Robocode.TankRoyale.BotApi.Graphics;

// ------------------------------------------------------------------
// RoboKillersTeamBSniperBot - Precision Shooter
// ------------------------------------------------------------------
// Long-range precision bot that picks off enemies from a distance.
// Uses predictive targeting and optimal positioning.
// ------------------------------------------------------------------
public class RoboKillersTeamBSniperBot : Bot
{
    private bool inPosition = false;
    private int shots = 0;

    static void Main(string[] args)
    {
        new RoboKillersTeamBSniperBot().Start();
    }

    public override void Run()
    {
        // Set blue sniper colors
        BodyColor = Color.RoyalBlue;
        TurretColor = Color.DodgerBlue;
        BulletColor = Color.DeepSkyBlue;

        // Move to sniping position
        FindSnipePosition();

        // Main sniper loop
        while (IsRunning)
        {
            if (inPosition)
            {
                // Precise scanning
                TurnGunRight(15);
            }
            else
            {
                // Still moving to position
                Forward(50);
            }
        }
    }

    private void FindSnipePosition()
    {
        // Move to center area for optimal coverage
        var centerX = 500;
        var centerY = 500;
        
        var bearing = BearingTo(centerX, centerY);
        TurnRight(bearing);
        Forward(200);
        
        inPosition = true;
    }

    public override void OnScannedBot(ScannedBotEvent evt)
    {
        if (IsTeammate(evt.ScannedBotId))
            return;

        var distance = DistanceTo(evt.X, evt.Y);
        
        // Optimal sniper range is medium to long distance
        if (distance > 100)
        {
            // Precise targeting
            var gunBearing = GunBearingTo(evt.X, evt.Y);
            TurnGunRight(gunBearing);

            // High-precision shots
            if (Math.Abs(gunBearing) < 3 && GunHeat == 0)
            {
                if (distance > 300)
                    Fire(1); // Long range - light shot
                else if (distance > 150)
                    Fire(2); // Medium range power
                    
                shots++;
            }
        }
        else
        {
            // Too close - reposition
            inPosition = false;
            Back(100);
            TurnRight(90);
        }
    }

    public override void OnTeamMessage(TeamMessageEvent evt)
    {
        var message = evt.Message?.ToString() ?? "";
        
        if (message.Contains("UNDER FIRE"))
        {
            // Provide sniper support
            TurnGunRight(30); // Quick scan for threats
        }
        else if (message.Contains("EVASIVE"))
        {
            // Relocate to safer position
            inPosition = false;
        }
    }

    public override void OnHitByBullet(HitByBulletEvent evt)
    {
        // Quick reposition
        var bearing = CalcBearing(evt.Bullet.Direction);
        TurnRight(90 - bearing);
        Forward(100);
        inPosition = false;
    }

    public override void OnHitWall(HitWallEvent evt)
    {
        // Wall bounce
        TurnRight(90);
        Forward(50);
    }

    public override void OnHitBot(HitBotEvent evt)
    {
        // Close combat - fire and retreat
        if (Energy > 20)
        {
            Fire(3);
            Back(50);
        }
        else
        {
            Back(100);
        }
    }
}
