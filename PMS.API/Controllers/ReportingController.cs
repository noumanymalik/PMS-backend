using MediatR;
using Microsoft.AspNetCore.Mvc;
using PMS.Application.Features.Reports.GetClientTransferActivity;
using PMS.Application.Features.Reports.GetClientTransferActivityExcel;
using PMS.Application.Features.Reports.GetClientWisePerformance;
using PMS.Application.Features.Reports.GetClientWisePerformanceExcel;
using PMS.Application.Features.Reports.GetDailyOutboundSales;
using PMS.Application.Features.Reports.GetDailyProductivityandTimeAllocationMatrix;
using PMS.Application.Features.Reports.GetExcelTriumvirateTangoOfTelephony;
using PMS.Application.Features.Reports.GetOutboundSalesSummary;
using PMS.Application.Features.Reports.GetTriumvirateTangoOfTelephony;

namespace PMS.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReportingController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ReportingController(IMediator mediator) => _mediator = mediator;

        [HttpGet]
        [Route("[action]")]
        public async Task<ActionResult> GetTriumvirateTangoOfTelephonyReport([FromQuery] GetTriumvirateTangoOfTelephonyQuery query, CancellationToken cancellationToken)
            => Ok(await _mediator.Send(query));

        [HttpGet("TriumvirateTangoOfTelephony/download-excel")]
        public async Task<IActionResult> ExcelTriumvirateTangoOfTelephony([FromQuery] GetExcelTriumvirateTangoOfTelephonyQuery query, CancellationToken cancellationToken)
        {
            var excelResponse = await _mediator.Send(query, cancellationToken);

            string fileName = "TriumvirateTangoOfTelephony.xlsx";

            return File(
                excelResponse["ExcelData"],
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                fileName);
        }

        [HttpGet]
        [Route("[action]")]
        public async Task<ActionResult> GetDailyProductivityandTimeAllocationMatrixReport([FromQuery] GetDailyProductivityandTimeAllocationMatrixQuery query, CancellationToken cancellationToken)
            => Ok(await _mediator.Send(query));

        [HttpGet]
        [Route("[action]")]
        public async Task<ActionResult> GetDailyOutboundSalesQueryReport([FromQuery] GetDailyOutboundSalesQuery query, CancellationToken cancellationToken)
            => Ok(await _mediator.Send(query));

        [HttpGet]
        [Route("[action]")]
        public async Task<ActionResult> GetOutboundSalesSummaryQueryReport([FromQuery] GetOutboundSalesSummaryQuery query, CancellationToken cancellationToken)
            => Ok(await _mediator.Send(query));

        [HttpGet]
        [Route("[action]")]
        public async Task<ActionResult> GetClientTransferActivityReport([FromQuery] GetClientTransferActivityQuery query, CancellationToken cancellationToken)
            => Ok(await _mediator.Send(query));

        [HttpGet("ClientTransferActivity/download-excel")]
        public async Task<IActionResult> ClientTransferActivity([FromQuery] GetClientTransferActivityExcelQuery query, CancellationToken cancellationToken)
        {
            var excelResponse = await _mediator.Send(query, cancellationToken);

            string fileName = "ClientTransferActivity.xlsx";

            return File(
                excelResponse["ExcelData"],
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                fileName);
        }

        [HttpGet]
        [Route("[action]")]
        public async Task<ActionResult> GetClientWisePerformanceReport([FromQuery] GetClientWisePerformanceQuery query, CancellationToken cancellationToken)
            => Ok(await _mediator.Send(query));

        [HttpGet("ClientWisePerformance/download-excel")]
        public async Task<IActionResult> ClientWisePerformance([FromQuery] GetClientWisePerformanceExcelQuery query, CancellationToken cancellationToken)
        {
            var excelResponse = await _mediator.Send(query, cancellationToken);

            string fileName = "ClientWisePerformance.xlsx";

            return File(
                excelResponse["ExcelData"],
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                fileName);
        }
    }
}
