using System;
using System.Collections.Generic;

namespace CarMatch.Domain
{
    public static class HolderRules
    {
        public static HolderResult Insert(LevelDefinition level, IReadOnlyList<int> holderCarIds, int carId)
        {
            CarColor color = level.GetCar(carId).Color;
            int insertAt = holderCarIds.Count;
            int sameColorCount = 0;

            for (int i = 0; i < holderCarIds.Count; i++)
            {
                if (level.GetCar(holderCarIds[i]).Color != color)
                    continue;

                insertAt = i + 1;
                sameColorCount++;
            }

            var inserted = new List<int>(holderCarIds.Count + 1);
            inserted.AddRange(holderCarIds);
            inserted.Insert(insertAt, carId);

            if (sameColorCount != 2)
                return new HolderResult(inserted, Array.Empty<int>(), inserted);

            // Khay hợp lệ đã nhóm màu, nên bộ ba kết thúc ngay tại xe vừa chèn.
            int groupStart = insertAt - 2;
            var matched = inserted.GetRange(groupStart, 3);
            var remaining = new List<int>(inserted);
            remaining.RemoveRange(groupStart, 3);
            return new HolderResult(inserted, matched, remaining);
        }
    }
}
