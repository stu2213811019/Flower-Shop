using FlowerShop.BL.Interfaces;
using FlowerShop.Models.Dto;
using FlowerShop.Models.Requests;
using FlowerShop.Models.Responses;
using FluentValidation;
using MapsterMapper;
using Microsoft.AspNetCore.Mvc;

namespace FlowerShop.Host.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FlowersController : ControllerBase
    {
        private readonly IFlowerCrudService _flowerCrudService;
        private readonly IMapper _mapper;
        private readonly IValidator<AddFlowerRequest> _addValidator;

        public FlowersController(
            IFlowerCrudService flowerCrudService,
            IMapper mapper,
            IValidator<AddFlowerRequest> addValidator)
        {
            _flowerCrudService = flowerCrudService;
            _mapper = mapper;
            _addValidator = addValidator;
        }

        [HttpGet(nameof(GetById))]
        [ProducesResponseType(typeof(GetFlowerResponse), StatusCodes.Status200OK)]
        public IActionResult GetById([FromQuery] Guid id)
        {
            if (id == Guid.Empty)
            {
                return BadRequest("ID must be a valid Guid.");
            }

            var flower = _flowerCrudService.GetById(id);
            return Ok(new GetFlowerResponse { Flower = flower });
        }

        [HttpGet(nameof(GetAll))]
        [ProducesResponseType(typeof(GetFlowersResponse), StatusCodes.Status200OK)]
        public IActionResult GetAll()
        {
            var flowers = _flowerCrudService.GetAllFlowers();
            return Ok(new GetFlowersResponse { Flowers = flowers });
        }

        [HttpPost(nameof(Add))]
        [ProducesResponseType(typeof(AddFlowerResponse), StatusCodes.Status200OK)]
        public IActionResult Add([FromBody] AddFlowerRequest? request)
        {
            if (request == null)
            {
                return BadRequest("Flower data is null.");
            }

            var validation = _addValidator.Validate(request);
            if (!validation.IsValid)
            {
                return BadRequest(validation.Errors);
            }

            var flower = _mapper.Map<Flower>(request);
            _flowerCrudService.AddFlower(flower);

            return Ok(new AddFlowerResponse { Flower = flower });
        }

        [HttpPut(nameof(Update))]
        [ProducesResponseType(typeof(UpdateFlowerResponse), StatusCodes.Status200OK)]
        public IActionResult Update([FromBody] UpdateFlowerRequest? request)
        {
            if (request == null)
            {
                return BadRequest("Flower data is null.");
            }

            if (request.Id == Guid.Empty)
            {
                return BadRequest("ID must be a valid Guid.");
            }

            var flower = _mapper.Map<Flower>(request);
            var updated = _flowerCrudService.UpdateFlower(flower);

            if (updated == null)
            {
                return NotFound($"Flower with ID {request.Id} not found.");
            }

            return Ok(new UpdateFlowerResponse { Flower = updated });
        }

        [HttpDelete(nameof(Delete))]
        [ProducesResponseType(typeof(DeleteFlowerResponse), StatusCodes.Status200OK)]
        public IActionResult Delete([FromQuery] Guid id)
        {
            if (id == Guid.Empty)
            {
                return BadRequest("ID must be a valid Guid.");
            }

            var deleted = _flowerCrudService.DeleteFlower(id);
            return Ok(new DeleteFlowerResponse { Deleted = deleted });
        }
    }
}
