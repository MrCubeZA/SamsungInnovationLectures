using System;
using System.Collections.Generic;
using System.Text;

namespace ClassesExercises
{
    internal class Car
    {
        public int speed = 0;
        int topSpeed = 0;
       
        public Car(int carTopSpeed)
        {
            topSpeed = carTopSpeed;
        }

        public void DriveFaster(int acceleration)
        {
            if (speed + acceleration > topSpeed)
            {
                speed += acceleration;
            } 
            else
            {
                speed += acceleration;
            }
        }
        public void DriveSlower(int decceleration)
        {
            if (speed - decceleration < 0)
            {
                speed = 0;
            }
            else
            {
                speed -= decceleration;
            }
        }
    }
}
