using AutoMapper;
using MediatR;
using PMS.Application.Interfaces.Repositories;
using PMS.Domain.Entities.Reporting;

namespace PMS.Application.Features.Reports.GetClientWisePerformance
{
    public class GetClientWisePerformanceQuery : IRequest<IList<ReportResultClientWisePerformance>>
    {
        public DateTime? StartDate { get; init; } = DateTime.Today;
    }

    internal class GetClientWisePerformanceQueryHandler : IRequestHandler<GetClientWisePerformanceQuery, IList<ReportResultClientWisePerformance>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetClientWisePerformanceQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IList<ReportResultClientWisePerformance>> Handle(GetClientWisePerformanceQuery query, CancellationToken cancellationToken)
        {
            var reportData = await _unitOfWork.ReportRepository.ReportResultClientWisePerformanceData(query.StartDate.Value,  cancellationToken);

            return reportData.ToList();
        }
    }
}
