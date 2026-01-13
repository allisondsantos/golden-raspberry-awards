using Golden.Raspberry.Awards.WebAPI.Domain.Dto;
using Golden.Raspberry.Awards.WebAPI.Domain.Entities;
using Golden.Raspberry.Awards.WebAPI.Infra.Management;
using Microsoft.EntityFrameworkCore;

namespace Golden.Raspberry.Awards.WebAPI.Commands
{
    public sealed class AwardRangeCommandHandler
    {
        private readonly IUnitOfWork _unitOfWork;

        public AwardRangeCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<AwardRangeResponse> HandlerAsync(
            CancellationToken cancellationToken = default)
        {
            var winners = await GetWinnersAsync(cancellationToken)
                .ConfigureAwait(false);

            if (winners is null) throw new InvalidOperationException("No winners found.");

            var producersAwards = GetProducersAwards(winners);

            return new AwardRangeResponse
            {
                Min = producersAwards
                .Where(x => x.Interval == producersAwards.Min(x => x.Interval))
                .OrderBy(x => x.PreviousWin),
                Max = producersAwards
                .Where(x => x.Interval == producersAwards.Max(x => x.Interval))
                .OrderBy(x => x.PreviousWin),
            };
        }

        private async Task<IEnumerable<WinnerDto>?> GetWinnersAsync(CancellationToken cancellationToken = default)
        {
            var result = new List<WinnerDto>();
            var winners = await _unitOfWork.GetRepository<Movie>()
                .GetAll()
                .Where(m => m.Winner)
                .ToListAsync(cancellationToken)
                .ConfigureAwait(false);

            if (winners is null) return null;


            foreach (var winner in winners)
            {
                var producers = winner.Producer
                    .Replace(" and ", ",")
                    .Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .Select(p => p.Trim())
                    .Where(p => !string.IsNullOrWhiteSpace(p));

                foreach (var producer in producers)
                {
                    var dto = new WinnerDto
                    {
                        Producer = producer,
                        Year = winner.Year,
                    };
                    result.Add(dto);
                }
            }
            return result;
        }

        private IEnumerable<ProducerAwardDto> GetProducersAwards(IEnumerable<WinnerDto> winners)
        {
            var list = new List<ProducerAwardDto>();
            var groupedWinners = winners
                .GroupBy(w => w.Producer)
                .Select(g => g.OrderBy(w => w.Year));
            foreach (var winner in groupedWinners)
            {
                var listWinners = winner.ToList();
                if (listWinners.Count() < 2) continue;

                foreach (var item in listWinners)
                {
                    var next = Next(listWinners, item);
                    if (next is null) continue;

                    var awardInterval = new ProducerAwardDto
                    {
                        Producer = item.Producer,
                        Interval = next.Year - item.Year,
                        PreviousWin = item.Year,
                        FollowingWin = next.Year,
                    };

                    list.Add(awardInterval);
                }
            }
            list = list.OrderBy(x => x.Interval).ToList();

            return list;
        }

        private T? Next<T>(IList<T> collection, T current)
        {
            var index = collection.IndexOf(current);
            if (index < 0) return default;
            if (index == collection.Count - 1) return default;

            return collection[index + 1];
        }
    }
}
