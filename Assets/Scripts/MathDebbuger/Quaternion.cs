using UnityEngine;
using CustomMath;
using System;
using Unity.VisualScripting;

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
                return new Quat(0,0,0,1);
            }
        }
        public Vec3 eulerAngles
        {
            get
            {
                float x = Mathf.Atan2(2*(this.w*this.x + this.y*this.z),1-2 *(this.x*this.x + this.y * this.y));
                float y = Mathf.Asin(2 * (this.w * this.y - this.x * this.z));
                float z = Mathf.Atan2(2*(this.w*this.z + this.x*this.y),1-2 *(this.y*this.y + this.z * this.z));
                return new Vec3();
            }
        }
        public Quat normalized
        {
            get
            {
                float length = Mathf.Sqrt(w * w + x * x + y * y + z * z);
        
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
        public static Vec3 operator *(Quat rotation, Vec3 point)
        {
            float x = rotation.x * 2f;
            float y = rotation.y * 2f;
            float z = rotation.z * 2f;
    
            float xx = rotation.x * x;
            float yy = rotation.y * y;
            float zz = rotation.z * z;
    
            float xy = rotation.x * y;
            float xz = rotation.x * z;
            float yz = rotation.y * z;
    
            float wx = rotation.w * x;
            float wy = rotation.w * y;
            float wz = rotation.w * z;

            Vec3 result;
            result.x = (1f - (yy + zz)) * point.x + (xy - wz) * point.y + (xz + wy) * point.z;
            result.y = (xy + wz) * point.x + (1f - (xx + zz)) * point.y + (yz - wx) * point.z;
            result.z = (xz - wy) * point.x + (yz + wx) * point.y + (1f - (xx + yy)) * point.z;

            return result;
        }
        public static Quat operator *(Quat lhs, Quat rhs)
        {
            float w = lhs.w * rhs.w - lhs.x * rhs.x - lhs.y * rhs.y - lhs.z * rhs.z;
            float x = lhs.w * rhs.x + lhs.x * rhs.w + lhs.y * rhs.z - lhs.z * rhs.y;
            float y = lhs.w * rhs.y - lhs.x * rhs.z + lhs.y * rhs.w + lhs.z * rhs.x;
            float z = lhs.w * rhs.z + lhs.x * rhs.y - lhs.y * rhs.x + lhs.z * rhs.w;
            return new Quat(x,y,z,w);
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
            float min = Mathf.Min(Mathf.Abs(Dot(a,b)), 1.0f);
    
            return Mathf.Acos(min) * 2f * 57.29578f;
        }
        public static Quat AngleAxis(float angle, Vec3 axis)
        {
            angle = angle * (Mathf.PI / 180);
            return new Quat(axis.x * Mathf.Sin(angle/2),axis.y * Mathf.Sin(angle/2),axis.z * Mathf.Sin(angle/2),Mathf.Cos(angle/2));
        }
        public static float Dot(Quat a, Quat b)
        {
            return a.x * b.x + a.y * b.y + a.z * b.z + a.w * b.w;
        }
        public static Quat Euler(Vec3 euler)
        {
            return EulerRotation(new Vec3 { x = euler.x * (float)Math.PI / 180f, y = euler.y * (float)Math.PI / 180f, z = euler.z * (float)Math.PI / 180f });
        }

        public static Quat EulerAngles(Vec3 euler)
        {
            return Euler(euler);
        }

        public static Quat EulerRotation(Vec3 euler)
        {
            float cy = (float)Math.Cos(euler.y * 0.5);
            float sy = (float)Math.Sin(euler.y * 0.5);
            float cp = (float)Math.Cos(euler.x * 0.5);
            float sp = (float)Math.Sin(euler.x * 0.5);
            float cr = (float)Math.Cos(euler.z * 0.5);
            float sr = (float)Math.Sin(euler.z * 0.5);

            return new Quat(
                cy * cp * sr - sy * sp * cr,
                sy * cp * sr + cy * sp * cr,
                sy * cp * cr - cy * sp * sr,
                cy * cp * cr + sy * sp * sr
            );
        }
        public static Quat FromToRotation(Vec3 fromDirection, Vec3 toDirection)
        {
            Vec3 axis = Vec3.Cross(fromDirection.normalized, toDirection.normalized).normalized;
    
            float angle = Vec3.Angle(fromDirection, toDirection);
    
            return Quat.AngleAxis(angle, axis);
        }
        public static Quat Inverse(Quat rotation)
        {
            Quat normal = rotation.normalized;
            return new Quat(-normal.x,-normal.y,-normal.z,normal.w);
        }
        public static Quat Lerp(Quat a, Quat b, float t)
        {
            return LerpUnclamped(a,b,Mathf.Clamp01(t));
        }
        public static Quat LerpUnclamped(Quat a, Quat b, float t)
        {
            if (Dot(a,b) < 0.0f)
            {
                b.x = -b.x;
                b.y = -b.y;
                b.z = -b.z;
                b.w = -b.w;
            }

            float x = a.x + (b.x - a.x) * t;
            float y = a.y + (b.y - a.y) * t;
            float z = a.z + (b.z - a.z) * t;
            float w = a.w + (b.w - a.w) * t;

            float length = (float)System.Math.Sqrt(x * x + y * y + z * z + w * w);

            if (length > 0.0f)
            {
                return new Quat(x / length, y / length, z / length, w / length);
            }

            return Quat.identity;
        }
        public static Quat LookRotation(Vec3 forward)
        {
            return LookRotation(forward,Vec3.Up);
        }
        public static Quat LookRotation(Vec3 forward, Vec3 upwards)
        {
            Vec3 newForward = forward.normalized;
            Vec3 newRight = Vec3.Cross(upwards, newForward).normalized;
            Vec3 newUp = Vec3.Cross(newForward, newRight).normalized;

            Mat4x4 mat = Mat4x4.identity;
            mat.SetColumn(0, newRight);
            mat.SetColumn(1, newUp);
            mat.SetColumn(2, newForward);

            Quat quat = Quat.identity;
            quat.w = Mathf.Sqrt(1.0f + mat.m00 + mat.m11 + mat.m22) / 2.0f;
            float q4 = quat.w * 4;
            quat.x = (mat.m21 - mat.m12) / q4;
            quat.y = (mat.m02 - mat.m20) / q4;
            quat.z = (mat.m10 - mat.m01) / q4;

            return quat;
        }
        public static Quat Normalize(Quat q)
        {
            return q.normalized;
        }
        public static Quat RotateTowards(Quat from, Quat to, float maxDegreesDelta)
        {
            float angle = Quat.Angle(from, to);
    
            if (angle == 0.0f) 
            {
                return to;
            }

            float t = Mathf.Min(1.0f, maxDegreesDelta / angle);
    
            return Quat.SlerpUnclamped(from, to, t);
        }
        public static Quat Slerp(Quat a, Quat b, float t)
        {
            return SlerpUnclamped(a,b,Mathf.Clamp01(t));
        }
        public static Quat SlerpUnclamped(Quat a, Quat b, float t)
        {
            float dot = Quat.Dot(a, b);

            if (dot > 0.9995f)
            {
                Quat lerpQuat = new Quat(
                   a.x + (b.x - a.x) * t,
                    a.y + (b.y - a.y) * t,
                    a.z + (b.z - a.z) * t,
                    a.w + (b.w - a.w) * t
                );
                return lerpQuat.normalized;
            }

            if (dot < 0f)
            {
                b = new Quat(-b.x, -b.y, -b.z, -b.w);
                dot = -dot;
            }

            float theta = Mathf.Acos(dot);
            float sinTheta = Mathf.Sin(theta);

            if (Mathf.Abs(sinTheta) < 0.001f)
            {
                return a;
            }

            float ratioA = Mathf.Sin((1f - t) * theta) / sinTheta;
            float ratioB = Mathf.Sin(t * theta) / sinTheta;

            Quat result = new Quat(
                ratioA * a.x + ratioB * b.x,
                ratioA * a.y + ratioB * b.y,
                ratioA * a.z + ratioB * b.z,
                ratioA * a.w + ratioB * b.w
            );

            return result.normalized;
        }
        public static Vec3 ToEulerAngles(Quat rotation)
        {
            return rotation.eulerAngles;
        }
        #endregion

        #region InstanceMethods
        public void Normalize()
        {
            this = normalized;
        }
        public void Set(float newX, float newY, float newZ, float newW)
        {
            this.x = newX;
            this.y = newY;
            this.z = newZ;
            this.w = newW;
        }
        public void SetAxisAngle(Vec3 axis, float angle)
        {
            float halfAngle = angle * 0.5f;
            float s = (float)Math.Sin(halfAngle);
    
            this.x = axis.x * s;
            this.y = axis.y * s;
            this.z = axis.z * s;
            this.w = (float)Math.Cos(halfAngle);
        }
        public void SetEulerAngles(Vec3 euler)
        {
            this = Euler(euler);
        }
        public void SetEulerRotation(Vec3 euler)
        {
            this = EulerRotation(euler);
        }
        public void SetFromToRotation(Vec3 fromDirection, Vec3 toDirection)
        {
            this = FromToRotation(fromDirection, toDirection);
        }
        public void SetLookRotation(Vec3 view)
        {
            this = LookRotation(view, Vec3.Up);
        }
        public void SetLookRotation(Vec3 view, Vec3 up)
        {
            this = LookRotation(view, up);
        }
        public void ToAngleAxis(out float angle, out Vec3 axis)
        {
            Quat q = this.w > 1.0f ? this.normalized : this;
            
            angle = 2.0f * (float)Math.Acos(q.w) * Mathf.Rad2Deg;
            float s = (float)Math.Sqrt(1.0f - q.w * q.w);

            if (s < 0.001f) 
            {
                axis = Vec3.Right;
            }
            else 
            {
                axis = new Vec3(q.x / s, q.y / s, q.z / s);
            }
        }
        public Vec3 ToEuler()
        {
            return new Vec3();
        }
        #endregion
    }
}