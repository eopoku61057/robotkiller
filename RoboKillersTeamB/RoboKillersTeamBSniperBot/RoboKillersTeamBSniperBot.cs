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
    protected double BattlefieldWidth { get; private set; } = 2;
    protected double BattlefieldHeight { get; private set; } = 2;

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

        FindSnipePosition();

        while (IsRunning)
        {
            if (inPosition)
            {
                // Precise scanning for enemies
                TurnGunRight(15);
                BroadcastTeamMessage($"SNIPER IN POSITION {X:F0},{Y:F0}");
            }
            else
            {
                // Move until in position
                Forward(30);
            }
        }
    }

    private void FindSnipePosition()
    {
        // Dynamic center area for any battlefield
        var centerX = BattlefieldWidth / 2.0;
        var centerY = BattlefieldHeight / 2.0;

        var bearing = BearingTo(centerX, centerY);
        TurnRight(bearing);
        Forward(Math.Min(150, DistanceTo(centerX, centerY)));

        inPosition = true;
    }

    public override void OnScannedBot(ScannedBotEvent evt)
    {
        if (IsTeammate(evt.ScannedBotId))
            return; // No friendly fire!

        var distance = DistanceTo(evt.X, evt.Y);
        var gunBearing = GunBearingTo(evt.X, evt.Y);

        // Snipe only at precision range
        if (distance > 100)
        {
            TurnGunRight(gunBearing);

            // Fire with precision if aim is fine and gun is ready
            if (Math.Abs(gunBearing) < 2 && GunHeat == 0)
            {
                if (distance > 300)
                    Fire(1); // Long range, light shot
                else if (distance > 175)
                    Fire(2); // Med-long range
                else
                    Fire(1.5);
                shots++;
                BroadcastTeamMessage($"SNIPER FIRED at {evt.X:F0},{evt.Y:F0} ({evt.ScannedBotId})");
            }
        }
        else
        {
            // Too close for sniping - retreat and reposition
            inPosition = false;
            Back(120);
            TurnRight(90);
        }
    }

    public override void OnTeamMessage(TeamMessageEvent evt)
    {
        var message = evt.Message?.ToString() ?? "";

        if (message.Contains("UNDER FIRE"))
        {
            // Scan rapidly for support
            TurnGunRight(45);
            BroadcastTeamMessage("SNIPER SUPPORTING - rapid scan engaged!");
        }
        else if (message.Contains("EVASIVE"))
        {
            // Relocate to center if requested
            inPosition = false;
            FindSnipePosition();
        }
        else if (message.Contains("POSITION"))
        {
            // Optionally react to teammate positions for covering fire
            // Extract coordinates, consider orienting gun if needed
        }
    }

    public override void OnHitByBullet(HitByBulletEvent evt)
    {
        // Quick reposition when hit
        var bearing = CalcBearing(evt.Bullet.Direction);
        TurnRight(90 - bearing);
        Forward(120);
        inPosition = false;
        FindSnipePosition();
    }

    public override void OnHitWall(HitWallEvent evt)
    {
        // Bounce and re-aim
        TurnRight(90);
        Forward(50);
        inPosition = false;
        FindSnipePosition();
    }

    public override void OnHitBot(HitBotEvent evt)
    {
        if (IsTeammate(evt.VictimId))
        {
            // Avoid shooting teammates! Back off and inform
            Back(50);
            BroadcastTeamMessage("COLLISION: Avoiding teammate " + evt.VictimId);
        }
        else
        {
            // Defensive close combat: fire and retreat
            if (Energy > 20)
            {
                Fire(3);
                Back(80);
                inPosition = false;
                FindSnipePosition();
            }
            else
            {
                Back(100);
                inPosition = false;
                FindSnipePosition();
            }
        }
    }
}
