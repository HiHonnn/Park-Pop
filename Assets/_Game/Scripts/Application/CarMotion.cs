using System.Collections.Generic;
using CarMatch.Domain;
using CarMatch.Presentation;

namespace CarMatch.Application
{
    internal sealed class MovePlan
    {
        internal readonly int Session;
        internal readonly int Seq;
        internal readonly MoveResult Move;
        internal readonly IReadOnlyList<Cell> Path;
        internal bool ClosesGroup => Move.MatchedCarIds.Count != 0 || Move.Status != GameStatus.Playing;

        internal MovePlan(int session, int seq, MoveResult move, IReadOnlyList<Cell> path)
        {
            Session = session;
            Seq = seq;
            Move = move;
            Path = path;
        }
    }

    // Tách đường lúc nhận lệnh khỏi vị trí đang chiếm và đích có thể thay đổi.
    internal sealed class CarMotion
    {
        internal readonly MovePlan Plan;
        private readonly CarView car;
        private int waypoint;
        internal int Id => Plan.Move.SelectedCarId;
        internal Cell Current { get; private set; }
        internal Cell Next { get; private set; }
        internal string WaitReason { get; private set; }
        internal bool Entering => Current.Y == 1 && Next.Y == 0;
        internal bool Arrived => Current.Y == 0;
        private int landingSlot;
        private long boundaryUs;
        private readonly bool gated;
        internal bool AtLine => gated && Current.Y == 2 && Next.Y == 1 &&
            !PassedLine && edgeUs - remainingUs == boundaryUs;
        internal bool PassedLine { get; private set; }
        internal bool TailClear => Entering && edgeUs - remainingUs >= boundaryUs;

        internal void HoldLine(string reason)
        {
            WaitReason = reason;
            car.ShowWaiting(reason != null, 0);
        }

        internal void EnterLane()
        {
            PassedLine = true;
            HoldLine(null);
        }

        internal CarMotion(MovePlan plan, CarView car, bool gated)
        {
            this.gated = gated;
            Plan = plan;
            this.car = car;
            Current = Next = plan.Path[0];
        }

        // Giữ cả hai đầu cạnh cho đến khi chạm waypoint. Đường của lệnh trước
        // không thể chứa ô xuất phát của lệnh sau (khi đó xe sau còn trên bàn).
        // Xe sau chỉ vào ô đã được mọi lệnh trước đi qua lần cuối, nên không
        // thể chặn ngược xe trước hay tạo vòng chờ.
        private bool Needs(Cell cell)
        {
            if (Current.Y < 2)
                return false;
            for (int i = waypoint; i < Plan.Path.Count && Plan.Path[i].Y >= 2; i++)
                if (Plan.Path[i] == cell)
                    return true;
            return false;
        }

        private string ChooseStep(List<CarMotion> pending, int index, ParkingBayView bay, bool aligned)
        {
            if (Current.Y >= 2)
            {
                Cell destination = Plan.Path[waypoint + 1];
                if (destination.Y == 1 && index != 0 && !gated)
                    return "Lane";
                for (int i = 0; i < index; i++)
                    if (pending[i].Needs(destination))
                        return "Shared cell";
                Next = destination;
                return null;
            }

            // Chỉ đầu hàng vào làn. Từ đây bám đích mới tại mỗi tâm ô,
            // không quay lại puzzle và không đổi hướng giữa cạnh.
            int targetX = (int)bay.Target(Id).x;
            if (Current.X != targetX)
            {
                Next = new Cell(Current.X + System.Math.Sign(targetX - Current.X), 1);
                return null;
            }
            if (!aligned)
                return "Shifting";
            landingSlot = bay.ReservedIndex(Id);
            Next = new Cell(targetX, 0);
            return null;
        }

        private long remainingUs;
        private long edgeUs;
        internal int LandingSlot => landingSlot;

        // Chốt quyền đi của cả hàng trước khi dịch bất kỳ xe nào.
        internal long Prepare(List<CarMotion> pending, int index, ParkingBayView bay, bool aligned)
        {
            if (Arrived)
                return long.MaxValue;
            if (AtLine)
                return long.MaxValue;
            if (Current == Next)
            {
                WaitReason = ChooseStep(pending, index, bay, aligned);
                if (WaitReason != null)
                    return long.MaxValue;

                // 7 ô/giây. Lấy hiệu hai mốc tuyệt đối để giữ phần lẻ qua các cạnh.
                edgeUs = remainingUs = ((waypoint + 1L) * 1000000 + 3) / 7 - (waypoint * 1000000L + 3) / 7;
                // Vạch z=1,5. Mũi tới vạch sau 0,5 trừ nửa chiều dài xe.
                // Khi rẽ vào bãi, z + nửa dài * scale(z) = 0,5 là lúc đuôi ra.
                if (gated && Current.Y == 2 && Next.Y == 1)
                    boundaryUs = (long)System.Math.Ceiling(edgeUs * (.5 - CarView.HalfLength));
                if (gated && Entering)
                {
                    double clear = (.5 + CarView.HalfLength) /
                        (1 + CarView.HalfLength * (1 - CarView.ParkScale));
                    boundaryUs = (long)System.Math.Ceiling(edgeUs * clear);
                }
            }
            if (gated && ((Current.Y == 2 && Next.Y == 1 && !PassedLine) || (Entering && !TailClear)))
                return boundaryUs - (edgeUs - remainingUs);
            return remainingUs;
        }

        internal bool Step(ParkingBayView bay, long deltaUs)
        {
            if (Arrived)
                return false;
            car.ShowWaiting(WaitReason != null, deltaUs / 1000000f);
            if (WaitReason != null)
                return false;
            remainingUs -= deltaUs;
            float fraction = (edgeUs - remainingUs) / (float)edgeUs;
            car.Advance(Current, Next, AtLine ? (float)(.5 - CarView.HalfLength) : fraction);
            if (remainingUs == 0)
            {
                Current = Next;
                waypoint++;
                if (Arrived)
                    bay.Arrive(car, landingSlot);
            }
            return true;
        }
    }
}
