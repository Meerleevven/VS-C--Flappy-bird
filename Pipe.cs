using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TerAA_FlappyBird
{
    internal class Pipe
    {
        int height = 0;
        string orientation = "Top";
        int speed = 0;

        public Pipe(int c_height, string c_orientation, int c_speed)
        {
            height = c_height;
            orientation = c_orientation;
            speed = c_speed;
        }

        public int GetPipeSpeed()
        {
            return speed;
        }

        public void SetPipeSpeed(int newSpeed)
        {
            speed = newSpeed;
        }

        public int GetPipeHeight()
        {
            return height;
        }

        public void SetPipeHeight(int newHeight)
        {
            height = newHeight;
        }
    }
}
