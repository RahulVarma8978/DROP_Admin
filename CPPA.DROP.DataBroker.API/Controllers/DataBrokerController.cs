using System.Linq.Expressions;
using System.Threading;
using Azure.Core;
using CPPA.Application.Common.CQRS;
using CPPA.Application.Common.CQRS.DataBroker;
using CPPA.Application.Common.Results;
using CPPA.Domain.Entities.CpaaAdmin;
using CPPA.SharedKernel.DTOs.Consumers;
using CPPA.SharedKernel.DTOs.DataBrokers;
using CPPA.SharedKernel.Filtering;
using CPPA.SharedKernel.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace CPPA.DROP.DataBroker.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class DataBrokerController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ICurrentUserService _currentUserService;
        private readonly ILogger<DataBrokerController> _logger;

        public DataBrokerController(IMediator mediator, ICurrentUserService currentUserService, ILogger<DataBrokerController> logger)
        {
            _mediator = mediator;
            _currentUserService = currentUserService;
            _logger = logger;
        }

        [HttpGet("user")]
        public async Task<IActionResult> GetDataBrokerUser(CancellationToken cancellationToken)
        {
            try
            {
                var userEmail = _currentUserService.Email;

                var predicates = new List<Expression<Func<DataBrokerUser, bool>>>
                {
                    u => u.LoginEmail == userEmail
                };

                var query = new GenericQuery<DataBrokerUser, DataBrokerUserDto>(
                    predicates: predicates
                );

                var userDto = await _mediator.Send(query, cancellationToken);

                if (userDto != null) 
                {
                    Expression<Func<CPPA.Domain.Entities.CpaaAdmin.DataBroker, object>>[] includes =
                    {
                        e => e.FinancialYear,
                        e => e.StatusCode,
                        e => e.DataBrokerKeys,
                        e => e.DatabrokerPayments,
                        e => e.DataBrokerQuestionAnswers,
                    };

                    var query2 = new GetEntityByIdQuery<CPPA.Domain.Entities.CpaaAdmin.DataBroker, DataBrokerDto>(userDto.DatabrokerId, includes);
                    userDto.Databroker = await _mediator.Send(query2, cancellationToken);
                }

                return Ok(userDto);
            }
            catch (Exception ex)
            {
                _logger.LogError($"DataBroker Get failed: {ex.Message}");
                return BadRequest(new { errorMessage = ex.Message });
            }
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetDataBroker(Guid id, CancellationToken cancellationToken)
        {
            try
            {
                Expression<Func<CPPA.Domain.Entities.CpaaAdmin.DataBroker, object>>[] includes =
                {
                    e => e.StatusCode,
                    e => e.DataBrokerKeys,
                    e => e.DatabrokerPayments,
                    e => e.DataBrokerQuestionAnswers,
                };

                var query = new GetEntityByIdQuery<CPPA.Domain.Entities.CpaaAdmin.DataBroker, DataBrokerDto>(id, includes);
                var dataBrokerDto = await _mediator.Send(query, cancellationToken);

                return Ok(dataBrokerDto);
            }
            catch (Exception ex)
            {
                _logger.LogError($"DataBroker Get failed: {ex.Message}");
                return BadRequest(new { errorMessage = ex.Message });
            }
        }

        [HttpPost("user")]
        public async Task<IActionResult> CreateDataBrokerUser([FromBody] DataBrokerUserCreateDto dataBrokerUserDto, CancellationToken cancellationToken)
        {
            if (dataBrokerUserDto == null)
            {
                return BadRequest(new { errorMessage = "Data Broker User DTO cannot be null." });
            }
            try
            {
                var predicates = new List<Expression<Func<DataBrokerUser, bool>>>
                {
                    u => u.OrganizationEinTin == dataBrokerUserDto.OrganizationEinTin
                };

                var includes = new List<Expression<Func<DataBrokerUser, object>>>
                {
                    u => u.Databroker,
                };

                //check if DataBroker with same EIN/TIN already registered
                var existingQuery = new GenericQuery<DataBrokerUser, DataBrokerUserDto>(predicates, includes);

                dataBrokerUserDto.Databroker.Address = JsonConvert.SerializeObject(dataBrokerUserDto.Databroker.AddressFields);

                var existingUserDto = await _mediator.Send(existingQuery, cancellationToken);
                if (existingUserDto != null)
                {
                    //link the existing DataBroker to the new DataBrokerUser
                    dataBrokerUserDto.DatabrokerId = existingUserDto.DatabrokerId;
                    dataBrokerUserDto.Databroker = null; // Clear DataBroker to avoid duplication

                    var command = new CreateEntityCommand<DataBrokerUser, DataBrokerUserCreateDto, Guid>(dataBrokerUserDto);
                    var result = await _mediator.Send(command, cancellationToken);
                    return Ok(result);
                }
                else
                {
                    //create a new DataBroker and link it to the DataBrokerUser
                    dataBrokerUserDto.Databroker.StatusCodeId = DataBrokerStatusIds.PendingApproval;
                    dataBrokerUserDto.Databroker.FinancialYearId = new Guid("AA1D3C92-BB8E-4BC7-B8DE-F5414E2A2B35"); //TODO: this line is hardcoded for now, need to remove after removing the column from DB
                    dataBrokerUserDto.Databroker.RegistrationDate = DateTime.Now.Date;

                    var command = new CreateEntityCommand<DataBrokerUser, DataBrokerUserCreateDto, Guid>(dataBrokerUserDto);
                    var result = await _mediator.Send(command, cancellationToken);
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"DataBroker Create failed: {ex.Message}");
                return BadRequest(new { errorMessage = ex.Message });
            }
        }

        [HttpPut]
        public async Task<IActionResult> UpdateDataBroker([FromBody] DataBrokerUpdateDto dataBrokerDto, CancellationToken cancellationToken)
        {
            if (dataBrokerDto == null)
            {
                return BadRequest(new { errorMessage = "Data Broker DTO cannot be null." });
            }
            try
            {
                var command = new UpdateEntityCommand<CPPA.Domain.Entities.CpaaAdmin.DataBroker, DataBrokerUpdateDto>(dataBrokerDto);
                var response = await _mediator.Send(command, cancellationToken);
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError($"DataBroker Create failed: {ex.Message}");
                return BadRequest(new { errorMessage = ex.Message });
            }
        }

        [HttpGet("snapshot/{id}")]
        public async Task<IActionResult> DataBrokerSnapshot(Guid id, CancellationToken cancellationToken = default)
        {
            try
            {
                var query = new DataBrokerSnapshotQuery(id);
                var result = await _mediator.Send(query, cancellationToken);

                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                _logger.LogError($"DataBroker Snapshot failed: {ex.Message}");
                return BadRequest(new { errorMessage = ex.Message });
            }
        }

        [HttpGet("annualregistrationquestions")]
        public async Task<IActionResult> GetAnnualRegistrationQuestions(CancellationToken cancellationToken = default)
        {
            //var userEmail = _currentUserService.Email;

            //var predicates = new List<Expression<Func<DataBrokerQuestion, bool>>>
            //    {
            //        u => !u.HasParentQuestion,
            //        u => u.FinancialYear.Year == DateTime.Now.Year
            //    };
            //var includes = new List<Expression<Func<DataBrokerQuestion, object>>>
            //    {
            //        u => u.ChildQuestions,
            //    };

            var yearQuery = new GenericQuery<FinancialYear, FinancialYearDto>(
                predicates: new List<Expression<Func<FinancialYear, bool>>>
                {
                    u => u.Year == DateTime.Now.Year
                }
            );

            var finYearDto = await _mediator.Send(yearQuery, cancellationToken);

            var filters = new List<FilterCondition>
            {
                new FilterCondition
                {
                    PropertyName = "HasParentQuestion",
                    Operator = FilterOperator.Equals,
                    Value = false,
                    LogicalConnector = "AND"
                },
                new FilterCondition
                {
                    PropertyName = "FinancialYearId",
                    Operator = FilterOperator.Equals,
                    Value = finYearDto.Id,
                }
            };

            Expression<Func<DataBrokerQuestion, object>>[] includes =
            {
                e => e.ChildQuestions,
            };

            var query = new ListEntitiesQuery<DataBrokerQuestion, DataBrokerQuestionDto>(
                pageNumber: 1,
                pageSize: 100,
                filters: filters,
                includes: includes);

            var result = await _mediator.Send(query, cancellationToken);

            return Ok(result.Items);
        }

        [HttpGet("annualregistrationanswers/{id}")]
        public async Task<IActionResult> GetAnnualRegistrationAnswers(Guid id, CancellationToken cancellationToken = default)
        {
            var yearQuery = new GenericQuery<FinancialYear, FinancialYearDto>(
                predicates: new List<Expression<Func<FinancialYear, bool>>>
                {
                    u => u.Year == DateTime.Now.Year
                }
            );

            var finYearDto = await _mediator.Send(yearQuery, cancellationToken);

            var filters = new List<FilterCondition>
            {
                new FilterCondition
                {
                    PropertyName = "DataBrokerId",
                    Operator = FilterOperator.Equals,
                    Value = id,
                    LogicalConnector = "AND"
                },
                new FilterCondition
                {
                    PropertyName = "FinancialYearId",
                    Operator = FilterOperator.Equals,
                    Value = finYearDto.Id,
                }
            };

            var query = new ListEntitiesQuery<DataBrokerQuestionAnswer, DataBrokerQuestionAnswerDto>(
                pageNumber: 1,
                pageSize: 100,
                filters: filters);

            var result = await _mediator.Send(query, cancellationToken);

            return Ok(result.Items);
        }

        [HttpPost("annualregistrationanswers")]
        public async Task<IActionResult> SaveAnnualRegistrationAnswers([FromBody] List<DataBrokerQuestionAnswerDto> answers, CancellationToken cancellationToken = default)
        {
            if (answers == null || answers.Count == 0)
            {
                return BadRequest(new { errorMessage = "No answers found." });
            }

            try
            {
                foreach (var answer in answers)
                {
                    if (Guid.Empty == answer.Id)
                    {
                        var command = new CreateEntityCommand<DataBrokerQuestionAnswer, DataBrokerQuestionAnswerDto, Guid>(answer);
                        var result = await _mediator.Send(command, cancellationToken);
                    }
                    else
                    {
                        var command = new UpdateEntityCommand<DataBrokerQuestionAnswer, DataBrokerQuestionAnswerDto>(answer);
                        var result = await _mediator.Send(command, cancellationToken);
                    }
                }

                return Ok(true);
            }
            catch (Exception ex)
            {
                _logger.LogError($"DataBroker Create failed: {ex.Message}");
                return BadRequest(new { errorMessage = ex.Message });
            }
        }

        [AllowAnonymous]
        [HttpGet("datapreferenceoptions")]
        public async Task<IActionResult> GetDataPreferenceOptions(CancellationToken cancellationToken = default)
        {

            var filters = new List<FilterCondition>
            {
                new FilterCondition
                {
                    PropertyName = "StatusTypeId",
                    Operator = FilterOperator.Equals,
                    Value = LookUpTypeIds.DataPreferenceCode,
                    LogicalConnector = ""
                }
            };

            var query = new ListEntitiesQuery<LookUpCode, LookUpCodeDto>(
                pageNumber: 1,
                pageSize: 100,
                filters: filters,
                includes: null);

            var result = await _mediator.Send(query, cancellationToken);

            return Ok(result.Items);
        }

        [HttpGet("requestkey/{id}")]
        public async Task<IActionResult> GetRequestKey(Guid id, CancellationToken cancellationToken = default)
        {
            Expression<Func<DataBrokerKey, object>>[] includes =
                {
                    e => e.DataBrokerKeyPreferences
                };

            var query = new GetEntityByIdQuery<DataBrokerKey, DataBrokerKeyDto>(id, includes);
            var result = await _mediator.Send(query, cancellationToken);

            return Ok(result);
        }

        [HttpPost("createrequestkey")]
        public async Task<IActionResult> CreateRequestKey([FromBody] DataBrokerKeyCreateDto brokerKey, CancellationToken cancellationToken = default)
        {
            if (brokerKey == null || brokerKey.DataBrokerKeyPreferences.Count == 0)
            {
                return BadRequest(new { errorMessage = "No preferences found." });
            }

            try
            {
                if (Guid.Empty == brokerKey.Id)
                {
                    brokerKey.BrokerKey = Guid.NewGuid().ToString();
                    brokerKey.StartDate = DateTime.Now.Date;
                    brokerKey.EndDate = DateTime.Parse($"{DateTime.Now.Year}-12-31"); //Last day in year, TODO: need to update on renewal
                    brokerKey.StatusCodeId = DataBrokerStatusIds.Approved; //TODO: Is there an approval process for this?

                    var command = new CreateEntityCommand<DataBrokerKey, DataBrokerKeyCreateDto, Guid>(brokerKey);
                    brokerKey.Id = await _mediator.Send(command, cancellationToken);
                }
                else
                {

                    //get existing keys
                    Expression<Func<DataBrokerKey, object>>[] includes =
                    {
                        e => e.DataBrokerKeyPreferences
                    };

                    var query = new GetEntityByIdQuery<DataBrokerKey, DataBrokerKeyDto>(brokerKey.Id, includes);
                    var result = await _mediator.Send(query, cancellationToken);

                    if (result != null)
                    {
                        //insert selections
                        foreach (var selected in brokerKey.DataBrokerKeyPreferences)
                        {
                            if (!result.DataBrokerKeyPreferences.Any(existing => existing.DataPreferenceCodeId == selected.DataPreferenceCodeId))
                            {
                                var command = new CreateEntityCommand<DataBrokerKeyPreference, DataBrokerKeyPreferenceDto, Guid>(selected);
                                await _mediator.Send(command, cancellationToken);
                            }
                        }

                        //delete unselected options
                        foreach (var existing in result.DataBrokerKeyPreferences)
                        {
                            if (!brokerKey.DataBrokerKeyPreferences.Any(selected => selected.DataPreferenceCodeId == existing.DataPreferenceCodeId))
                            {
                                var command = new DeleteEntityCommand<DataBrokerKeyPreference>(existing.Id);
                                await _mediator.Send(command, cancellationToken);
                            }
                        }
                    }
                    else
                    {
                        return BadRequest();
                    }
                }

                return Ok(true);
            }
            catch (Exception ex)
            {
                _logger.LogError($"DataBroker Create failed: {ex.Message}");
                return BadRequest(new { errorMessage = ex.Message });
            }
        }
    }
}
