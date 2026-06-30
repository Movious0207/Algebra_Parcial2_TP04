using UnityEngine;
using CustomMath;
using System;

namespace CustomMath
{
    public struct Quat : IEquatable<Quat>
    {
        #region Variables
        private float x;
        private float y;
        private float z;
        private float w;

        private const float epsilon = 1e-05f;
        #endregion

        #region Properties
        public static Quat identity
        {
            get
            {
                return Quat.identity;
            }
        }
        public Vec3 eulerAngles
        {
            get
            {
                return new Vec3();
            }
        }
        public Quat normalized
        {
            get
            {
                float length = Mathf.Sqrt(w * w + x * x + y * y + z * z);
        
                // Evita la división por cero
                if (length == 0f) return identity;

                return new Quat(x / length, y / length, z / length, w / length);
            }
        }
        #endregion

        #region Constructors 
        public Quat (float x, float y, float z, float w)
        {
            this.x = x;
            this.y = y;
            this.z = z;
            this.w = w;
        }
    
        public Quat (Quat quat)
        {
            this.x = quat.x;
            this.y = quat.y;
            this.z = quat.z;
            this.w = quat.w;
        }

        public Quat (Quaternion quat)
        {
            this.x = quat.x;
            this.y = quat.y;
            this.z = quat.z;
            this.w = quat.w;
        }
        #endregion

        #region Operators
        public bool Equals(Quat other)
        {
            return x == other.x && y == other.y && z == other.z && w == other.w;
        }
        
        public static bool operator ==(Quat lhs, Quat rhs)
        {
            float difX = lhs.x - rhs.x;
            float difY = lhs.y - rhs.y;
            float difZ = lhs.z - rhs.z;
            float difW = lhs.w - rhs.w;

            return difX * difX + difY * difY + difZ * difZ + difW * difW < epsilon * epsilon;
        }
        public static bool operator !=(Quat lhs, Quat rhs)
        {
            return !(lhs == rhs);
        }
        public static Quat operator *(Quat rotation, Vec3 point)
        {
            return Quat.identity;
        }
        public static Quat operator *(Quat lhs, Quat rhs)
        {
            return Quat.identity;
        }
        public static implicit operator Quaternion(Quat myQuat)
        {
            return new Quaternion(myQuat.x,myQuat.y,myQuat.z,myQuat.w);
        }
        public static implicit operator Quat(Quaternion quat)
        {
            return new Quat(quat.x,quat.y,quat.z,quat.w);
        }
        #endregion


        #region StaticMethods
        public static float Angle(Quat a, Quat b)
        {
            return 0f;
        }
        public static Quat AngleAxis(float angle, Vec3 axis)
        {
            return new Quat();
        }
        public static float Dot(Quat a, Quat b)
        {
            return 0f;
        }
        public static Quat Euler(Vec3 euler)
        {
            return new Quat();
        }
        public static Quat EulerAngles(Vec3 euler)
        {
            return new Quat();
        }
        public static Quat EulerRotation(Vec3 euler)
        {
            return new Quat();
        }
        public static Quat FromToRotation(Vec3 fromDirection, Vec3 toDirection)
        {
            return new Quat();
        }
        public static Quat Inverse(Quat rotation)
        {
            return new Quat();
        }
        public static Quat Lerp(Quat a, Quat b, float t)
        {
            return new Quat();
        }
        public static Quat LerpUnclamped(Quat a, Quat b, float t)
        {
            return new Quat();
        }
        public static Quat LookRotation(Vec3 forward)
        {
            return new Quat();
        }
        public static Quat LookRotation(Vec3 forward, Vec3 upwards)
        {
            return new Quat();
        }
        public static Quat Normalize(Quat q)
        {
            return new Quat();
        }
        public static Quat RotateTowards(Quat from, Quat to, float maxDegreesDelta)
        {
            return new Quat();
        }
        public static Quat Slerp(Quat a, Quat b, float t)
        {
            return new Quat();
        }
        public static Quat SlerpUnclamped(Quat a, Quat b, float t)
        {
            return new Quat();
        }
        public static Vec3 ToEulerAngles(Quat rotation)
        {
            return new Vec3();
        }
        #endregion

        #region InstanceMethods
        public void Normalize()
        {
            
        }
        public void Set(float newX, float newY, float newZ, float newW)
        {
            
        }
        public void SetAxisAngle(Vec3 axis, float angle)
        {
            
        }
        public void SetEulerAngles(Vec3 euler)
        {
            
        }
        public void SetEulerRotation(Vec3 euler)
        {
            
        }
        public void SetFromToRotation(Vec3 fromDirection, Vec3 toDirection)
        {
            
        }
        public void SetLookRotation(Vec3 view)
        {
            
        }
        public void SetLookRotation(Vec3 view, Vec3 up)
        {
            
        }
        public void ToAngleAxis(out float angle, out Vec3 axis)
        {
            this.ToAngleAxis(out angle, out axis);
        }
        public Vec3 ToEuler()
        {
            return new Vec3();
        }
        #endregion
    }
}