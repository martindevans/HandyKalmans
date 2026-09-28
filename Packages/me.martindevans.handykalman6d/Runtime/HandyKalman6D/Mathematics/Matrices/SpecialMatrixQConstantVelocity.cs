using HandyKalman6D.Mathematics.Vectors;
using Unity.Mathematics;

namespace HandyKalman6D.Mathematics.Matrices
{
    /// <summary>
    ///   <para>
    ///     Compact type for the constant-velocity 6x6 process noise
    ///     covariance matrix Q:
    ///   </para>
    ///   <code>
    ///     [ q_pos    0        0        q_cross  0        0       ]
    ///     [ 0        q_pos    0        0        q_cross  0       ]
    ///     [ 0        0        q_pos    0        0        q_cross ]
    ///     [ q_cross  0        0        q_vel    0        0       ]
    ///     [ 0        q_cross  0        0        q_vel    0       ]
    ///     [ 0        0        q_cross  0        0        q_vel   ]
    ///   </code>
    ///   <para>
    ///     Q describes how much uncertainty the dynamics model injects
    ///     every step - the accelerations and manoeuvres the model doesn't
    ///     know about. q is the per-axis acceleration noise rate, with
    ///     q_pos = q * dt^4 / 4, q_cross = q * dt^3 / 2 and
    ///     q_vel = q * dt^2. Only q and dt vary, so they are the only
    ///     things stored; this type exists so operations can special-case
    ///     it.
    ///   </para>
    /// </summary>
    public struct SpecialMatrixQConstantVelocity
    {
        public double3 q;
        public double dt;

        public SpecialMatrixQConstantVelocity(in double3 q, double dt)
        {
            this.q = q;
            this.dt = dt;
        }

        public static explicit operator double6x6(SpecialMatrixQConstantVelocity a)
        {
            return (double6x6)(doubleSymmetric6x6)a;
        }

        public static explicit operator doubleSymmetric6x6(SpecialMatrixQConstantVelocity a)
        {
            var dt2 = a.dt * a.dt;
            var dt3 = dt2 * a.dt;
            var dt4 = dt2 * dt2;

            return new doubleSymmetric6x6(
                a.q.x * dt4 * 0.25,
                0,                  a.q.y * dt4 * 0.25,
                0,                  0,                  a.q.z * dt4 * 0.25,
                a.q.x * dt3 * 0.5,  0,                  0,                  a.q.x * dt2,
                0,                  a.q.y * dt3 * 0.5,  0,                  0,           a.q.y * dt2,
                0,                  0,                  a.q.z * dt3 * 0.5,  0,           0,           a.q.z * dt2
            );
        }
    }
}
