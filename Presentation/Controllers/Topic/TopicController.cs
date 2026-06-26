
using Microsoft.AspNetCore.Mvc;
using forum.Presentation.DTO_s;
using forum.Application;
namespace forum.Presentation.Controllers.Topic;
[ApiController]
[Route("api/[controller]")]
public class TopicController : ControllerBase
{
    private readonly ILogger<TopicController> _logger;
    private readonly ForumRepository _repository;
    public TopicController(ILogger<TopicController> logger, ForumRepository repository)
    {
        _logger = logger;
        _repository = repository;
    }

    [HttpGet("/GetTopic")]
    public async Task<IActionResult> GetTopic([FromQuery]TopicDto topicDto)
    {
        try
        {
            if  (topicDto.TopicId == 0)
            {
                
                return BadRequest(404);
            }
            if(!ModelState.IsValid) return BadRequest(ModelState);

            await _repository.GetTopic(topicDto.TopicId, topicDto.TopicTitle);
        }
        catch (Exception ex)
        {
            throw new Exception("Cant GetTopic", ex);
        }
        _logger
            .LogInformation("Topic Retrieved");
        return Ok(200);
    }

    [HttpDelete("/DeleteTopic")]
    public async Task<IActionResult> DeleteTopic([FromBody]TopicDto topicDto)
    {
        try
        {
            if (topicDto.TopicId == 0) return BadRequest(404);
            if(!ModelState.IsValid) return BadRequest(ModelState);
            await _repository.DeleteTopic(topicDto.TopicId);
        }
        catch (Exception ex)
        {
            throw new Exception("Cant DeleteTopic, because its didnt exist or you written id has been already deleted", ex);
        }
        _logger
            .LogInformation("Topic Deleted");
        return Ok(200);

    }

    [HttpPost("/AddThemas")]
    public async Task<IActionResult> AddTopic([FromBody] TopicDto topicDto, CancellationToken ct =  default)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                _logger.LogError("Something went wrong");
                return BadRequest(ModelState);
            }

            await _repository.CreateTopic(topicDto.TopicTitle, topicDto.TopicDescription, ct);
        }
        catch (Exception ex)
        {
           return StatusCode(500, "Something went wrong");
            
        }
        _logger
            .LogInformation("Topic Added");
        return Ok(topicDto);
    }

    [HttpPatch("/UpdateTopic")]
    public async Task<IActionResult> UpdateTopic([FromBody]TopicDto topicDto, CancellationToken ct)
    {
        try
        {
            await _repository.UpdateTopic(topicDto.TopicId, topicDto.TopicTitle, topicDto.TopicDescription, ct); 
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
        _logger
            .LogInformation("Topic Updated");
        return Ok(topicDto);
    }
}