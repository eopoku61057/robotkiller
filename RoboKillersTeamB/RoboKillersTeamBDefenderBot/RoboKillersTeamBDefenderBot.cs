using System;
using Robocode.TankRoyale.BotApi;
using Robocode.TankRoyale.BotApi.Events;
using Robocode.TankRoyale.BotApi.Graphics;

// ------------------------------------------------------------------
// RoboKillersTeamBDefenderBot - Corner Defense Specialist
// ------------------------------------------------------------------
// Defensive bot that holds corners and provides covering fire.
// Uses smart positioning and defensive tactics.
// ------------------------------------------------------------------
public class RoboKillersTeamBDefenderBot : Bot
{
    private int corner = 0;
    private bool inPosition = false;

    static void Main(string[] args)
    {
        new RoboKillersTeamBDefenderBot().Start();
    }

    public override void Run()
    {
        // Set blue defensive colors
        BodyColor = Color.MidnightBlue;
        TurretColor = Color.SteelBlue;
        BulletColor = Color.CornflowerBlue;

        // Choose initial corner
        corner = ChooseCorner();

        // Main defensive loop
        while (IsRunning)
        {
            if (!inPosition)
            {
                // Move to chosen corner
                MoveToCorner();
            }
            else
            {
                // Defensive scanning
                TurnGunRight(20);
            }
        }
    }

    private int ChooseCorner()
    {
        // Choose corner based on starting position
        if (X < 200 && Y < 200) return 0; // Top-left
        if (X > 800 && Y < 200) return 90; // Top-right
        if (X < 200 && Y > 800) return 270; // Bottom-left
        return 180; // Bottom-right
    }

    private void MoveToCorner()
    {
        var targetX = corner == 0 || corner == 270 ? 50 : 950;
        var targetY = corner == 0 || corner == 90 ? 50 : 950;
        
        var bearing = BearingTo(targetX, targetY);
        TurnRight(bearing);
        Forward(100);
        
        if (DistanceTo(targetX, targetY) < 50)
        {
            inPosition = true;
        }
    }

    public override void OnScannedBot(ScannedBotEvent evt)
    {
        if (IsTeammate(evt.ScannedBotId))
            return;

        var distance = DistanceTo(evt.X, evt.Y);
        
        // Stop and engage
        Stop();
        
        // Smart firing based on distance
        if (distance > 200 || Energy < 15)
            Fire(1);
        else if (distance > 50)
            Fire(2);
        else
            Fire(3);
            
        Rescan();
        Resume();
    }

    public override void OnTeamMessage(TeamMessageEvent evt)
    {
        var message = evt.Message?.ToString() ?? "";
        
        if (message.Contains("UNDER FIRE"))
        {
            // Move to help teammate
            Forward(100);
        }
        else if (message.Contains("EVASIVE"))
        {
            // Choose new corner if current one is compromised
            corner = (corner + 90) % 360;
            inPosition = false;
        }
    }

    public override void OnHitByBullet(HitByBulletEvent evt)
    {
        // Quick evasive movement
        var bearing = CalcBearing(evt.Bullet.Direction);
        TurnRight(90 - bearing);
        Forward(50);
    }

    public override void OnHitWall(HitWallEvent evt)
    {
        Back(20);
    }

    public override void OnHitBot(HitBotEvent evt)
    {
        // Ram attack if we have energy
        if (Energy > 20)
        {
            Fire(3);
            Forward(20);
        }
        else
        {
            Back(30);
        }
    }
}
