using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace OOPAss02
{
    internal sealed class Duration : IEquatable<Duration>, IComparable<Duration>
    {

        private readonly long _TotalSeconds;


        public int Hours
            {
            get { return (int)(_TotalSeconds / 3600); }
            }
        public int Minutes => (int)((_TotalSeconds % 3600)/60);
        public int Seconds => (int)(_TotalSeconds % 60);


        public Duration(int hours , int minutes, int seconds)
        {
            long total = (long) hours *3600 + (long)minutes * 60 + seconds;
            _TotalSeconds = Math.Max(0,total);
        }

        public Duration(long seconds)
        {
            _TotalSeconds = Math.Max(0, seconds);

        }


        public override string ToString()
        {
            if (Hours > 0)
                return $"Hours:{Hours},Minutes:{Minutes},Seconds:{Seconds}";
            else if(Minutes > 0)
                return $"Minutes:{Minutes},Seconds:{Seconds}";
            else
                return $"Seconds:{Seconds}";
        }

        public override int GetHashCode()
        {
            return _TotalSeconds.GetHashCode();
        }






        public bool Equals(Duration? other) // Interface implementation
        {
           return other is not null && _TotalSeconds == other._TotalSeconds;
        }

        public override bool Equals(object? obj)
        {
            return obj is Duration d && Equals(d);
        }



        public int CompareTo(Duration? other)
        {
            if (other == null) return -1;
            int result = _TotalSeconds.CompareTo(other._TotalSeconds);
            return result;
        }


        public static bool operator true(Duration a)
        {
            if(a._TotalSeconds > 0)
                return true;
            else return false;
        }
        public static bool operator false(Duration a)
        {
            if (a._TotalSeconds == 0)
                return false;
            else
                return true;

        }

        public static bool operator >(Duration a , Duration b)
        {
            return a._TotalSeconds > b._TotalSeconds;
        }
        public static bool operator <(Duration a , Duration b)
        {
            return a._TotalSeconds < b._TotalSeconds;
        }
        public static bool operator >= (Duration a , Duration b)
        {
            return a._TotalSeconds >= b._TotalSeconds;
        }
        public static bool operator <= (Duration a , Duration b)
        {
            return a._TotalSeconds <= b._TotalSeconds;
        }







        public static bool operator ==(Duration a, Duration b)
        {
            if(ReferenceEquals(a,b))
                return true;
            if(a is not null && b is not null && a._TotalSeconds == b._TotalSeconds)
                return true;
            return false;
        }
        public static bool operator !=(Duration a , Duration b)
        {
            return !(a == b);
        }

        public static Duration operator +(Duration a, Duration b)
        {
           return new Duration ( a._TotalSeconds + b._TotalSeconds);
        }
        public static Duration operator +(Duration a, int seconds)
        {
           return new Duration ( a._TotalSeconds + seconds);
        }
        public static Duration operator +( int seconds , Duration a)
        {
           return new Duration ( a._TotalSeconds + seconds);
        }

        public static Duration operator -(Duration a, Duration b)
        {
            return new Duration(Math.Max(0, a._TotalSeconds - b._TotalSeconds));
        }

        public static Duration operator ++(Duration d)
        {
            return new Duration(d._TotalSeconds+60);
        }
        public static Duration operator --(Duration d)
        {
            return new Duration( Math.Max(0 , d._TotalSeconds - 60));
        }





        public static explicit operator DateTime(Duration d)
        {
            return DateTime.Today.AddSeconds(d._TotalSeconds);
        }


    }
}
