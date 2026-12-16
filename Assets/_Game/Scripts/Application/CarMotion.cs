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

        internal CarMotion(MovePlan plan, CarView car)
        {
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
                if (destination.Y == 1 && index != 0)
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

        internal bool Step(List<CarMotion> pending, int index, ParkingBayView bay, bool aligned, float distance)
        {
            if (Arrived)
                return false;

            if (Current == Next)
            {
                WaitReason = ChooseStep(pending, index, bay, aligned);
                car.ShowWaiting(WaitReason != null);
                if (WaitReason != null)
                    return false;
            }

            if (car.Advance(Next, distance))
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
