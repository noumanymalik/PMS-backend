using AutoMapper;
using MediatR;
using Microsoft.Extensions.Configuration;
using PMS.Application.Interfaces.Repositories;
using PMS.Application.Interfaces.Services;
using PMS.Domain.Entities.Reporting;

namespace PMS.Application.Features.Reports.GetClientWisePerformanceExcel
{
    public class GetClientWisePerformanceExcelQuery : IRequest<Dictionary<string, byte[]>>
    {
        public DateTime? StartDate { get; init; } = DateTime.Today;
    }

    public class GetClientWisePerformanceExcelQueryHandler : IRequestHandler<GetClientWisePerformanceExcelQuery, Dictionary<string, byte[]>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IConfiguration _configuration;
        private readonly IExcelDocumentGenerator _excelExport;

        public GetClientWisePerformanceExcelQueryHandler(IUnitOfWork unitOfWork, IMapper mapper, IConfiguration configuration, IExcelDocumentGenerator excelExporter)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _configuration = configuration;
            _excelExport = excelExporter;
        }

        public async Task<Dictionary<string, byte[]>> Handle(GetClientWisePerformanceExcelQuery request, CancellationToken cancellationToken)
        {
            var excelResult = new Dictionary<string, byte[]>();

            var reportData = await _unitOfWork.ReportRepository.ReportResultClientWisePerformanceData(request.StartDate.Value, cancellationToken);

            var report = _mapper.Map<IList<ReportResultClientWisePerformance>>(
                reportData.ToList());

            var fileBytes = await _excelExport.ExportToExcel(
                report,
                new List<string>
                {
                    "Code",
                    "Names",
                    "Designation",
                    "JoiningDate",
                    "Department",
                    "Supervisor",
                    "LeadSupervisor",
                    "Week1",
                    "Week2",
                    "Week3",
                    "Week4",
                    "Week5",
                    "Average"
                },
                r => new object[]
                {
                    r.Code,
                    r.Names,
                    r.Designation,
                    r.JoiningDate,
                    r.Department,
                    r.Supervisor,
                    r.LeadSupervisor,
                    r.Week1,
                    r.Week2,
                    r.Week3,
                    r.Week4,                    
                    r.Week5,                              
                    r.Average,
                },
                "Client Wise Performance");

            excelResult.Add("ExcelData", fileBytes);

            return excelResult;
        }
    }
}
