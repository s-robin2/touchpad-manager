using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RawInput.Touchpad
{
	public struct TouchpadContact : IEquatable<TouchpadContact>
	{
		public int ContactId { get; }
		public int X { get; }
		public int Y { get; }
        public int Width { get; }
        public int Height { get; }
        public int Count { get; }

        public TouchpadContact(int contactId, int x, int y, int Width , int Height ,int Count) =>
			(this.ContactId, this.X, this.Y,this.Width,this.Height,this.Count) = (contactId, x, y,Width,Height,Count);

		public override bool Equals(object obj) => (obj is TouchpadContact other) && Equals(other);

		public bool Equals(TouchpadContact other) =>
			(this.ContactId == other.ContactId) && (this.X == other.X) && (this.Y == other.Y) && (this.Width == other.Width) && (this.Height == other.Height);

		public static bool operator ==(TouchpadContact a, TouchpadContact b) => a.Equals(b);
		public static bool operator !=(TouchpadContact a, TouchpadContact b) => !(a == b);

		public override int GetHashCode() => (this.ContactId, this.X, this.Y,this.Width,this.Height).GetHashCode();

		public override string ToString() => $"Contact ID:{ContactId} Point:{X},{Y} Width:{Width} Height:{Height} Count:{Count}";


    }
	internal class TouchpadContactCreator
	{
		public int? ContactId { get; set; }
		public int? X { get; set; }
		public int? Y { get; set; }
        public int? Width { get; set; }
        public int? Height { get; set; }
        public int? Count { get; set; }

        public bool TryCreate(out TouchpadContact contact)
		{
			if (ContactId.HasValue && X.HasValue && Y.HasValue )
			{
				contact = new TouchpadContact(ContactId.Value, X.Value, Y.Value, Width ?? 0,Height ?? 0, Count ?? 0 );

                return true;
			}
			contact = default;
			return false;
		}

		public void Clear()
		{
			ContactId = null;
			X = null;
			Y = null;
			Width = null;
			Height = null; 
			Count = null;
		}
    }
}