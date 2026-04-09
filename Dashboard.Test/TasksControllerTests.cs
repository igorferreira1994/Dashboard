using Moq;
using Xunit;
using Microsoft.AspNetCore.Mvc;
using Dashboard.Controllers;
using Dashboard.Application.Interface;
using Dashboard.Application;
using Dashboard.Domain;

namespace Dashboard.Test
{
    public class TasksControllerTests
    {
        private readonly Mock<ITaskService> _serviceMock;
        private readonly TasksController _controller;

        public TasksControllerTests()
        {
            _serviceMock = new Mock<ITaskService>();
            _controller = new TasksController(_serviceMock.Object);
        }

        [Fact]
        public async Task Get_Success()
        {
            _serviceMock.Setup(s => s.GetFilteredAsync(null, null, null, null)).ReturnsAsync(new List<TaskResponse>());
            Assert.IsType<OkObjectResult>(await _controller.Get(null, null));
        }

        [Fact]
        public async Task Get_Empty()
        {
            _serviceMock.Setup(s => s.GetFilteredAsync(null, null, null, null)).ReturnsAsync(new List<TaskResponse>());
            var result = await _controller.Get(null, null) as OkObjectResult;
            Assert.Empty((IEnumerable<TaskResponse>)result.Value);
        }
        [Fact]
        public async Task Create_Success()
        {          
            var req = new TaskRequest("titulo", "desc", Priority.High, "igor", DateTime.UtcNow.AddDays(1));
           
            var fakeResponse = new TaskResponse(
                Guid.NewGuid(),                    
                "titulo",                           
                "desc",                            
                "Pending",       
                Priority.High.ToString(),         
                "igor",                            
                DateTime.UtcNow,                   
                DateTime.UtcNow.AddDays(1),        
                null                               
            );           
            _serviceMock.Setup(s => s.CreateAsync(It.IsAny<TaskRequest>()))
                        .ReturnsAsync(fakeResponse);

            var result = await _controller.Create(req);

            Assert.IsType<OkObjectResult>(result);
        }

        [Fact]
        public async Task Create_ReturnsId()
        {
            var id = Guid.NewGuid();
            var req = new TaskRequest("titulo", "desc", Priority.High, "igor", DateTime.UtcNow.AddDays(1));

         
            var fakeResponse = new TaskResponse(
                id,                                
                "titulo", "desc",
                "Pending",
                Priority.High.ToString(),
                "igor",
                DateTime.UtcNow,
                DateTime.UtcNow.AddDays(1),
                null
            );

            _serviceMock.Setup(s => s.CreateAsync(It.IsAny<TaskRequest>()))
                        .ReturnsAsync(fakeResponse);

            var result = await _controller.Create(req) as OkObjectResult;

           
            var responseData = Assert.IsType<TaskResponse>(result.Value);
            Assert.Equal(id, responseData.Id);
        }

        [Fact]
        public async Task Update_Success()
        {
            var id = Guid.NewGuid();
            var req = new TaskRequest("titulo", "desc", Priority.High, "igor", DateTime.UtcNow.AddDays(1));

            _serviceMock.Setup(s => s.UpdateAsync(id, It.IsAny<TaskRequest>())).ReturnsAsync(true);

            var result = await _controller.Update(id, req);
            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task Update_NotFound()
        {
            var id = Guid.NewGuid();
            var req = new TaskRequest("titulo", "desc", Priority.High, "igor", DateTime.UtcNow.AddDays(1));

            _serviceMock.Setup(s => s.UpdateAsync(id, It.IsAny<TaskRequest>())).ReturnsAsync(false);

            var result = await _controller.Update(id, req);
            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task Delete_Success()
        {
            _serviceMock.Setup(s => s.DeleteAsync(It.IsAny<Guid>())).ReturnsAsync(true);
            Assert.IsType<NoContentResult>(await _controller.Delete(Guid.NewGuid()));
        }

        [Fact]
        public async Task Delete_NotFound()
        {
            _serviceMock.Setup(s => s.DeleteAsync(It.IsAny<Guid>())).ReturnsAsync(false);
            Assert.IsType<NotFoundResult>(await _controller.Delete(Guid.NewGuid()));
        }

        [Fact]
        public async Task Complete_Success()
        {
            _serviceMock.Setup(s => s.CompleteTaskAsync(It.IsAny<Guid>())).ReturnsAsync(true);
            Assert.IsType<NoContentResult>(await _controller.Complete(Guid.NewGuid()));
        }

        [Fact]
        public async Task Complete_NotFound()
        {
            _serviceMock.Setup(s => s.CompleteTaskAsync(It.IsAny<Guid>())).ReturnsAsync(false);
            Assert.IsType<NotFoundResult>(await _controller.Complete(Guid.NewGuid()));
        }
    }
}