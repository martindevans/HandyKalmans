using HandyKalman6D.Mathematics.Vectors;

namespace HandyKalman6D.Mathematics.Matrices
{
    /// <summary>
    ///   <para>
    ///     Compact type for the constant-velocity 6x6 state transition
    ///     matrix F:
    ///   </para>
    ///   <code>
    ///     [ 1 0 0 dt 0  0  ]
    ///     [ 0 1 0  0 dt 0  ]
    ///     [ 0 0 1  0  0 dt ]
    ///     [ 0 0 0  1  0  0 ]
    ///     [ 0 0 0  0  1  0 ]
    ///     [ 0 0 0  0  0  1 ]
    ///   </code>
    ///   <para>
    ///     F advances a (position, velocity) state by the time step dt, so
    ///     F * x == (p + v * dt, v). Only dt varies, so it is the only thing
    ///     stored; this type exists so operations can special-case it.
    ///   </para>
    /// </summary>
    public struct SpecialMatrixFConstantVelocity
    {
        public double dt;

        public SpecialMatrixFConstantVelocity(double dt)
        {
            this.dt = dt;
        }

        public static explicit operator double6x6(SpecialMatrixFConstantVelocity a)
        {
            return double6x6.from_cols(
                new double6(1, 0, 0, 0, 0, 0),
                new double6(0, 1, 0, 0, 0, 0),
                new double6(0, 0, 1, 0, 0, 0),
                new double6(a.dt, 0, 0, 1, 0, 0),
                new double6(0, a.dt, 0, 0, 1, 0),
                new double6(0, 0, a.dt, 0, 0, 1)
            );
        }
    }

    /// <summary>
    ///   <para>
    ///     Compact type for the transpose of the constant-velocity 6x6 state
    ///     transition matrix F, a 6x6 matrix:
    ///   </para>
    ///   <code>
    ///     [ 1 0 0  dt 0  0  ]
    ///     [ 0 1 0  0  dt 0  ]
    ///     [ 0 0 1  0  0  dt ]
    ///     [ 0 0 0  1  0  0  ]
    ///     [ 0 0 0  0  1  0  ]
    ///     [ 0 0 0  0  0  1  ]
    ///   </code>
    ///   <para>
    ///     Only dt varies, so it is the only thing stored; this type exists
    ///     so operations can special-case it.
    ///   </para>
    /// </summary>
    public struct SpecialMatrixFConstantVelocityTranspose
    {
        public double dt;

        public SpecialMatrixFConstantVelocityTranspose(double dt)
        {
            this.dt = dt;
        }

        public static explicit operator double6x6(SpecialMatrixFConstantVelocityTranspose a)
        {
            return double6x6.from_cols(
                new double6(1, 0, 0, a.dt, 0, 0),
                new double6(0, 1, 0, 0, a.dt, 0),
                new double6(0, 0, 1, 0, 0, a.dt),
                new double6(0, 0, 0, 1, 0, 0),
                new double6(0, 0, 0, 0, 1, 0),
                new double6(0, 0, 0, 0, 0, 1)
            );
        }
    }
}
