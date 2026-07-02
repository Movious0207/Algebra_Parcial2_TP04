using UnityEngine;
using CustomMath;
using System;
using Unity.VisualScripting;
using System.Numerics;

namespace CustomMath
{
    public struct Mat4x4 : IEquatable<Mat4x4>
    {
        #region Variables

        public float m00, m10, m20, m30; 
        public float m01, m11, m21, m31;
        public float m02, m12, m22, m32;
        public float m03, m13, m23, m33;

        private const float epsilon = 1e-05f;

        #endregion

        #region Properties
        public static Mat4x4 Zero
        {
            get
            {
                return new Mat4x4(Vector4.Zero,Vector4.Zero,Vector4.Zero,Vector4.Zero);
            }
        }
        public static Mat4x4 Identity
        {
            get
            {
                new Mat4x4(
                new Vector4(1, 0, 0, 0),
                new Vector4(0, 1, 0, 0),
                new Vector4(0, 0, 1, 0),
                new Vector4(0, 0, 0, 1)
                );
            }
        }
        public Mat4x4 inverse
        {
          get
            {
                return Inverse(this);
            }  
        } 
        public float determinant
        {
          get
            {
                return Determinant(this);
            }  
        } 
        public float isIdentity
        {
          get
            {
                return this == Identity;
            }  
        } 
        public Quat rotation
        {
          get
            {
                return this.rotation;
            }  
        }
        public Vec3 lossyScale
        {
          get
            {
                return this.lossyScale;
            }  
        } 
        public Mat4x4 transpose
        {
          get
            {
                return transpose(this);
            }  
        } 
        #endregion

        #region Constructors 
        public Mat4x4(Vector4 column0, Vector4 column1, Vector4 column2, Vector4 column3)
        {
            m00 = column0.x; m10 = column0.y; m20 = column0.z; m30 = column0.w;
            m01 = column1.x; m11 = column1.y; m21 = column1.z; m31 = column1.w;
            m02 = column2.x; m12 = column2.y; m22 = column2.z; m32 = column2.w;
            m03 = column3.x; m13 = column3.y; m23 = column3.z; m33 = column3.w;
        }

        public Mat4x4(Matrix4x4 unityMatrix)
        {
            m00 = unityMatrix.m00; m10 = unityMatrix.m10; m20 = unityMatrix.m20; m30 = unityMatrix.m30;
            m01 = unityMatrix.m01; m11 = unityMatrix.m11; m21 = unityMatrix.m21; m31 = unityMatrix.m31;
            m02 = unityMatrix.m02; m12 = unityMatrix.m12; m22 = unityMatrix.m22; m32 = unityMatrix.m32;
            m03 = unityMatrix.m03; m13 = unityMatrix.m13; m23 = unityMatrix.m23; m33 = unityMatrix.m33;
        }
        #endregion

        #region Operators
        public static Vector4 operator *(Mat4x4 lhs, Vector4 vector)
            {
                return new Vector4(
                    lhs.m00 * vector.x + lhs.m01 * vector.y + lhs.m02 * vector.z + lhs.m03 * vector.w,
                    lhs.m10 * vector.x + lhs.m11 * vector.y + lhs.m12 * vector.z + lhs.m13 * vector.w,
                    lhs.m20 * vector.x + lhs.m21 * vector.y + lhs.m22 * vector.z + lhs.m23 * vector.w,
                    lhs.m30 * vector.x + lhs.m31 * vector.y + lhs.m32 * vector.z + lhs.m33 * vector.w
                );
            }

            public static Mat4x4 operator *(Mat4x4 lhs, Mat4x4 rhs)
            {
                Mat4x4 res;
                res.m00 = lhs.m00 * rhs.m00 + lhs.m01 * rhs.m10 + lhs.m02 * rhs.m20 + lhs.m03 * rhs.m30;
                res.m01 = lhs.m00 * rhs.m01 + lhs.m01 * rhs.m11 + lhs.m02 * rhs.m21 + lhs.m03 * rhs.m31;
                res.m02 = lhs.m00 * rhs.m02 + lhs.m01 * rhs.m12 + lhs.m02 * rhs.m22 + lhs.m03 * rhs.m32;
                res.m03 = lhs.m00 * rhs.m03 + lhs.m01 * rhs.m13 + lhs.m02 * rhs.m23 + lhs.m03 * rhs.m33;

                res.m10 = lhs.m10 * rhs.m00 + lhs.m11 * rhs.m10 + lhs.m12 * rhs.m20 + lhs.m13 * rhs.m30;
                res.m11 = lhs.m10 * rhs.m01 + lhs.m11 * rhs.m11 + lhs.m12 * rhs.m21 + lhs.m13 * rhs.m31;
                res.m12 = lhs.m10 * rhs.m02 + lhs.m11 * rhs.m12 + lhs.m12 * rhs.m22 + lhs.m13 * rhs.m32;
                res.m13 = lhs.m10 * rhs.m03 + lhs.m11 * rhs.m13 + lhs.m12 * rhs.m23 + lhs.m13 * rhs.m33;

                res.m20 = lhs.m20 * rhs.m00 + lhs.m21 * rhs.m10 + lhs.m22 * rhs.m20 + lhs.m23 * rhs.m30;
                res.m21 = lhs.m20 * rhs.m01 + lhs.m21 * rhs.m11 + lhs.m22 * rhs.m21 + lhs.m23 * rhs.m31;
                res.m22 = lhs.m20 * rhs.m02 + lhs.m21 * rhs.m12 + lhs.m22 * rhs.m22 + lhs.m23 * rhs.m32;
                res.m23 = lhs.m20 * rhs.m03 + lhs.m21 * rhs.m13 + lhs.m22 * rhs.m23 + lhs.m23 * rhs.m33;

                res.m30 = lhs.m30 * rhs.m00 + lhs.m31 * rhs.m10 + lhs.m32 * rhs.m20 + lhs.m33 * rhs.m30;
                res.m31 = lhs.m30 * rhs.m01 + lhs.m31 * rhs.m11 + lhs.m32 * rhs.m21 + lhs.m33 * rhs.m31;
                res.m32 = lhs.m30 * rhs.m02 + lhs.m31 * rhs.m12 + lhs.m32 * rhs.m22 + lhs.m33 * rhs.m32;
                res.m33 = lhs.m30 * rhs.m03 + lhs.m31 * rhs.m13 + lhs.m32 * rhs.m23 + lhs.m33 * rhs.m33;
                return res;
            }

            public static bool operator ==(Mat4x4 lhs, Mat4x4 rhs)
            { 
                lhs.Equals(rhs);
            }
            public static bool operator !=(Mat4x4 lhs, Mat4x4 rhs)
            { 
                !lhs.Equals(rhs);
            }

            public static implicit operator Matrix4x4(Mat4x4 m)
            {
                Matrix4x4 unityMat = new Matrix4x4();
                unityMat.m00 = m.m00; unityMat.m10 = m.m10; unityMat.m20 = m.m20; unityMat.m30 = m.m30;
                unityMat.m01 = m.m01; unityMat.m11 = m.m11; unityMat.m21 = m.m21; unityMat.m31 = m.m31;
                unityMat.m02 = m.m02; unityMat.m12 = m.m12; unityMat.m22 = m.m22; unityMat.m32 = m.m32;
                unityMat.m03 = m.m03; unityMat.m13 = m.m13; unityMat.m23 = m.m23; unityMat.m33 = m.m33;
                return unityMat;
            }

            public static implicit operator Mat4x4(Matrix4x4 m) 
            { 
                return new Mat4x4(m);
            }
        #endregion


        #region StaticMethods
        public static float Determinant(Mat4x4 m) 
        {
            float s0 = m.m00 * m.m11 - m.m10 * m.m01;
            float s1 = m.m00 * m.m21 - m.m20 * m.m01;
            float s2 = m.m00 * m.m31 - m.m30 * m.m01;
            float s3 = m.m10 * m.m21 - m.m20 * m.m11;
            float s4 = m.m10 * m.m31 - m.m30 * m.m11;
            float s5 = m.m20 * m.m31 - m.m30 * m.m21;

            float c0 = m.m02 * m.m13 - m.m12 * m.m03;
            float c1 = m.m02 * m.m23 - m.m22 * m.m03;
            float c2 = m.m02 * m.m33 - m.m32 * m.m03;
            float c3 = m.m12 * m.m23 - m.m22 * m.m13;
            float c4 = m.m12 * m.m33 - m.m32 * m.m13;
            float c5 = m.m22 * m.m33 - m.m32 * m.m23;

            return s0 * c5 - s1 * c4 + s2 * c3 + s3 * c2 - s4 * c1 + s5 * c0;
        }
        public static Mat4x4 Inverse(Mat4x4 m) 
        {
            Mat4x4 det = m.determinant;

            float invDet = 1.0f / det;
            Mat4x4 res;

            res.m00 = (m.m11 * c5 - m.m21 * c4 + m.m31 * c3) * invDet;
            res.m01 = (-m.m01 * c5 + m.m21 * c2 - m.m31 * c1) * invDet;
            res.m02 = (m.m01 * c4 - m.m11 * c2 + m.m31 * c0) * invDet;
            res.m03 = (-m.m01 * c3 + m.m11 * c1 - m.m21 * c0) * invDet;

            res.m10 = (-m.m10 * c5 + m.m20 * c4 - m.m30 * c3) * invDet;
            res.m11 = (m.m00 * c5 - m.m20 * c2 + m.m30 * c1) * invDet;
            res.m12 = (-m.m00 * c4 + m.m10 * c2 - m.m30 * c0) * invDet;
            res.m13 = (m.m00 * c3 - m.m10 * c1 + m.m20 * c0) * invDet;

            res.m20 = (m.m13 * s5 - m.m23 * s4 + m.m33 * s3) * invDet;
            res.m21 = (-m.m03 * s5 + m.m23 * s2 - m.m33 * s1) * invDet;
            res.m22 = (m.m03 * s4 - m.m13 * s2 + m.m33 * s0) * invDet;
            res.m23 = (-m.m03 * s3 + m.m13 * s1 - m.m23 * s0) * invDet;

            res.m30 = (-m.m12 * s5 + m.m22 * s4 - m.m32 * s3) * invDet;
            res.m31 = (m.m02 * s5 - m.m22 * s2 + m.m32 * s1) * invDet;
            res.m32 = (-m.m02 * s4 + m.m12 * s2 - m.m32 * s0) * invDet;
            res.m33 = (m.m02 * s3 - m.m12 * s1 + m.m22 * s0) * invDet;

            return res;
        }

        public static Mat4x4 Transpose(Mat4x4 m)
        {
            Mat4x4 res = Zero;
            res.m00 = m.m00; res.m01 = m.m10; res.m02 = m.m20; res.m03 = m.m30;
            res.m10 = m.m01; res.m11 = m.m11; res.m12 = m.m21; res.m13 = m.m31;
            res.m20 = m.m02; res.m21 = m.m12; res.m22 = m.m22; res.m23 = m.m32;
            res.m30 = m.m03; res.m31 = m.m13; res.m32 = m.m23; res.m33 = m.m33;
            return res;
        }

        public static Mat4x4 LookAt(Vec3 from, Vec3 to, Vec3 up)
        {
            Vec3 zAxis = Vec3.Normalize(from - to);
            Vec3 xAxis = Vec3.Normalize(Vec3.Cross(up, zAxis));
            Vec3 yAxis = Vec3.Cross(zAxis, xAxis);

            Mat4x4 res = Identity;
            res.m00 = xAxis.x; res.m01 = xAxis.y; res.m02 = xAxis.z; res.m03 = -Vec3.Dot(xAxis, from);
            res.m10 = yAxis.x; res.m11 = yAxis.y; res.m12 = yAxis.z; res.m13 = -Vec3.Dot(yAxis, from);
            res.m20 = zAxis.x; res.m21 = zAxis.y; res.m22 = zAxis.z; res.m23 = -Vec3.Dot(zAxis, from);
            return res;
        }

        public static Mat4x4 Rotate(Quat q) 
        {
            Mat4x4 res = Identity;
            float x2 = q.x + q.x; float y2 = q.y + q.y; float z2 = q.z + q.z;
            float xx = q.x * x2;  float xy = q.x * y2;  float xz = q.x * z2;
            float yy = q.y * y2;  float yz = q.y * z2;  float zz = q.z * z2;
            float wx = q.w * x2;  float wy = q.w * y2;  float wz = q.w * z2;

            res.m00 = 1.0f - (yy + zz); res.m01 = xy - wz;          res.m02 = xz + wy;
            res.m10 = xy + wz;          res.m11 = 1.0f - (xx + zz); res.m12 = yz - wx;
            res.m20 = xz - wy;          res.m21 = yz + wx;          res.m22 = 1.0f - (xx + yy);
            return res;
        }

        public static Mat4x4 Scale(Vec3 vector) 
        {
            Mat4x4 res = Identity;
            res.m00 = vector.x;
            res.m11 = vector.y;
            res.m22 = vector.z;
            return res;
        }

        public static Mat4x4 Translate(Vec3 vector)
        {
            Mat4x4 res = Identity;
            res.m03 = vector.x;
            res.m13 = vector.y;
            res.m23 = vector.z;
            return res;
        }

        public static Mat4x4 TRS(Vec3 pos, Quat q, Vec3 s) 
        {
            Mat4x4 r = Rotate(q);
            Mat4x4 res;

            res.m00 = r.m00 * s.x; res.m01 = r.m01 * s.y; res.m02 = r.m02 * s.z; res.m03 = pos.x;
            res.m10 = r.m10 * s.x; res.m11 = r.m11 * s.y; res.m12 = r.m12 * s.z; res.m13 = pos.y;
            res.m20 = r.m20 * s.x; res.m21 = r.m21 * s.y; res.m22 = r.m22 * s.z; res.m23 = pos.z;
            res.m30 = 0.0f;        res.m31 = 0.0f;        res.m32 = 0.0f;        res.m33 = 1.0f;
            return res;
        }

        #endregion

        #region InstanceMethods
        public Vec3 GetPosition() 
        {
            return new Vec3(m03, m13, m23);
        }
        public Vector4 GetRow(int index)
        {
            switch (index)
            {
                case 0: return new Vector4(m00, m01, m02, m03);
                case 1: return new Vector4(m10, m11, m12, m13);
                case 2: return new Vector4(m20, m21, m22, m23);
                case 3: return new Vector4(m30, m31, m32, m33);
            }
        }

        public Vec3 MultiplyPoint(Vec3 point)
        {
            Vec3 res;
            float w;
            res.x = m00 * point.x + m01 * point.y + m02 * point.z + m03;
            res.y = m10 * point.x + m11 * point.y + m12 * point.z + m13;
            res.z = m20 * point.x + m21 * point.y + m22 * point.z + m23;
            w     = m30 * point.x + m31 * point.y + m32 * point.z + m33;
        
            w = 1.0f / w;
            res.x *= w;
            res.y *= w;
            res.z *= w;
            return res;
        }

        public Vec3 MultiplyPoint3x4(Vec3 point)
        {
            return new Vec3(
                m00 * point.x + m01 * point.y + m02 * point.z + m03,
                m10 * point.x + m11 * point.y + m12 * point.z + m13,
                m20 * point.x + m21 * point.y + m22 * point.z + m23
            );
        }

        public Vec3 MultiplyVector(Vec3 vector)
        {
            return new Vec3(
                m00 * vector.x + m01 * vector.y + m02 * vector.z,
                m10 * vector.x + m11 * vector.y + m12 * vector.z,
                m20 * vector.x + m21 * vector.y + m22 * vector.z
            );
        }

        public void SetColumn(int index, Vector4 column)
        {
            switch (index)
            {
                case 0: m00 = column.x; m10 = column.y; m20 = column.z; m30 = column.w; break;
                case 1: m01 = column.x; m11 = column.y; m21 = column.z; m31 = column.w; break;
                case 2: m02 = column.x; m12 = column.y; m22 = column.z; m32 = column.w; break;
                case 3: m03 = column.x; m13 = column.y; m23 = column.z; m33 = column.w; break;
            }
        }

        public void SetRow(int index, Vector4 row)
        {
            switch (index)
            {
                case 0: m00 = row.x; m01 = row.y; m02 = row.z; m03 = row.w; break;
                case 1: m10 = row.x; m11 = row.y; m12 = row.z; m13 = row.w; break;
                case 2: m20 = row.x; m21 = row.y; m22 = row.z; m23 = row.w; break;
                case 3: m30 = row.x; m31 = row.y; m32 = row.z; m33 = row.w; break;
            }
        }

        public void SetTRS(Vec3 pos, Quat q, Vec3 s)
        {
            this = TRS(pos, q, s);
        }

        public bool ValidTRS()
        {
            return Mathf.Abs(determinant) > 1e-5f;
        }
        #endregion


            public bool Equals(Mat4x4 other)
            {
                return m00 == other.m00 && m10 == other.m10 && m20 == other.m20 && m30 == other.m30 &&
                       m01 == other.m01 && m11 == other.m11 && m21 == other.m21 && m31 == other.m31 &&
                       m02 == other.m02 && m12 == other.m12 && m22 == other.m22 && m32 = other.m32 &&
                       m03 == other.m03 && m13 == other.m13 && m23 == other.m23 && m33 == other.m33;
            }

            public override bool Equals(object obj) => obj is Mat4x4 other && Equals(other);

            public override int GetHashCode()
            {
                unchecked
                {
                    int hash = 17;
                    hash = hash * 23 + m00.GetHashCode(); hash = hash * 23 + m01.GetHashCode();
                    hash = hash * 23 + m02.GetHashCode(); hash = hash * 23 + m03.GetHashCode();
                    return ((Matrix4x4)this).GetHashCode();
                }
            }

            public override string ToString()
            {}
    }
}