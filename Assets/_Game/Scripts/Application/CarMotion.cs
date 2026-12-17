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
        private readonly int rate;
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
            // Chỉ khởi hành lại nếu thực sự đã dừng hoặc đã hãm tới vạch.
            launchFromLine = WaitReason != null || brakingToLine;
            PassedLine = true;
            HoldLine(null);
        }

        internal CarMotion(MovePlan plan, CarView car, bool gated, int cellsPerSecond)
        {
            this.gated = gated;
            rate = cellsPerSecond;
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
        private const double Nose = .5 - CarView.HalfLength;
        private const long StopApproachUs = 40000;
        private bool launch, stop, brakingToLine, launchFromLine;
        private Cell following;
        private bool turnStarted;
        internal int LandingSlot => landingSlot;

        private long EdgeDuration(int i) =>
            ((i + 1L) * 1000000 + rate / 2) / rate - (i * 1000000L + rate / 2) / rate;

        // Hermite theo thời gian tuyệt đối. Đạo hàm ở hai đầu là tốc độ
        // vào/ra (ô mỗi microgiây nhân với thời gian cạnh), không phụ thuộc fps.
        private static double Curve(double t, double start, double end) =>
            t + t * (1 - t) * ((start - 1) * (1 - t) + (1 - end) * t);

        private double Distance(long elapsed)
        {
            if (gated && Current.Y == 2 && Next.Y == 1)
            {
                if (elapsed <= boundaryUs)
                {
                    double t = elapsed / (double)boundaryUs;
                    return Nose * (brakingToLine ? t * (2 - t) : launch ? t * t : t);
                }
                double rest = (elapsed - boundaryUs) / (double)(edgeUs - boundaryUs);
                return Nose + (1 - Nose) * Curve(rest, launchFromLine ? 0 : 1, 1);
            }
            double speed = edgeUs * (rate / 1000000d);
            // Đoạn cuối 0,09 ô hãm đều trong 40 ms, nối cùng vận tốc tại tâm ô.
            double end = brakingToLine ? 2 * Nose * edgeUs / StopApproachUs : stop ? 0 : 1;
            return Curve(elapsed / (double)edgeUs, launch ? 0 : speed, end);
        }

        private long TailTime()
        {
            // z + nửa dài * scale(z) <= 0,5. Tìm microgiây đầu tiên
            // thỏa theo đúng đường giảm tốc dùng để vẽ xe.
            double clear = (.5 + CarView.HalfLength) /
                (1 + CarView.HalfLength * (1 - CarView.ParkScale));
            long lo = 0, hi = edgeUs;
            while (lo < hi)
            {
                long mid = (lo + hi) / 2;
                if (Distance(mid) < clear)
                    lo = mid + 1;
                else
                    hi = mid;
            }
            return lo;
        }

        private void BeginEdge(List<CarMotion> pending, int index, ParkingBayView bay,
            TrafficCycle traffic, long now)
        {
            car.BeginEdge();
            edgeUs = EdgeDuration(waypoint);
            following = Next;
            turnStarted = false;
            stop = Entering;
            if (Next.Y >= 2)
            {
                following = Plan.Path[waypoint + 2];
                for (int i = 0; i < index; i++)
                    stop |= pending[i].Needs(following);
                if (following.Y == 1 && !gated)
                    stop = index != 0;
                if (following.Y == 1 && gated)
                {
                    long approach = (long)System.Math.Ceiling(EdgeDuration(waypoint + 1) * Nose);
                    long arrival = now + edgeUs + approach;
                    // Dự báo chỉ để hãm. ResolveTraffic vẫn quyết định tại vạch.
                    brakingToLine = index != 0 || traffic.ClosedAt(arrival) ||
                        bay.SlideTimeUs() > arrival - now;
                    if (brakingToLine)
                        edgeUs -= StopApproachUs - approach;
                }
            }

            if (gated && Current.Y == 2 && Next.Y == 1)
            {
                long approach = (long)System.Math.Ceiling(edgeUs * Nose);
                boundaryUs = brakingToLine ? StopApproachUs : launch ? 2 * approach : approach;
                edgeUs += boundaryUs - approach;
            }
            else
            {
                if (Next.Y < 2)
                    brakingToLine = false;
                if (gated && Entering)
                    boundaryUs = TailTime();
            }
            remainingUs = edgeUs;
        }

        // Chốt quyền đi của cả hàng trước khi dịch bất kỳ xe nào.
        internal long Prepare(List<CarMotion> pending, int index, ParkingBayView bay, bool aligned,
            TrafficCycle traffic, long now)
        {
            if (Arrived)
                return long.MaxValue;
            if (AtLine)
                return long.MaxValue;
            if (Current == Next)
            {
                launch = waypoint == 0 || stop || WaitReason != null;
                WaitReason = ChooseStep(pending, index, bay, aligned);
                if (WaitReason != null)
                    return long.MaxValue;

                BeginEdge(pending, index, bay, traffic, now);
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
            float fraction = remainingUs == 0 ? 1f :
                System.Math.Min(.99999994f, (float)Distance(edgeUs - remainingUs));
            // Khi chờ vạch, lệnh khác vẫn có thể dời đích. Chỉ chốt hướng
            // ngay lúc bắt đầu cua. Sau đó nối từ góc hiện tại tại waypoint.
            if (Next.Y == 1 && !turnStarted && fraction > CarView.TurnStart)
            {
                turnStarted = true;
                int dx = System.Math.Sign((int)bay.Target(Id).x - Next.X);
                following = dx == 0 ? new Cell(Next.X, 0) : new Cell(Next.X + dx, 1);
            }
            car.Advance(Current, Next, following, fraction, stop);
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
