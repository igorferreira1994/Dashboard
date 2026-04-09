using Dashboard.Application;
using Dashboard.Application.Interface;
using Dashboard.Controllers;
using Dashboard.Domain;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace Dashboard.Test
{
    public class ReportsControllerTests
    {
        private readonly Mock<ITaskService> _serviceMock;
        private readonly ReportsController _controller;

        public ReportsControllerTests()
        {
            _serviceMock = new Mock<ITaskService>();
            _controller = new ReportsController(_serviceMock.Object);
        }

        [Fact]
        public async Task GetByStatus_Success()
        {
            _serviceMock.Setup(s => s.GetTasksByStatusAsync()).ReturnsAsync(new List<object>());
            Assert.IsType<OkObjectResult>(await _controller.GetByStatus());
        }

        [Fact]
        public async Task GetByStatus_Empty()
        {
            _serviceMock.Setup(s => s.GetTasksByStatusAsync()).ReturnsAsync(new List<object>());
            var result = await _controller.GetByStatus() as OkObjectResult;
            Assert.Empty((IEnumerable<object>)result.Value);
        }

        [Fact]
        public async Task GetByResponsible_Success()
        {
            _serviceMock.Setup(s => s.GetTasksByResponsibleAsync()).ReturnsAsync(new List<object>());
            Assert.IsType<OkObjectResult>(await _controller.GetByResponsible());
        }

        [Fact]
        public async Task GetByResponsible_Empty()
        {
            _serviceMock.Setup(s => s.GetTasksByResponsibleAsync()).ReturnsAsync(new List<object>());
            var result = await _controller.GetByResponsible() as OkObjectResult;
            Assert.Empty((IEnumerable<object>)result.Value);
        }
        [Fact]
        public async Task GetOverdue_Success()
        {
            // O erro acontece porque você usou List<object>. Use o DTO real do seu projeto.
            var mockList = new List<TaskResponse>();
            _serviceMock.Setup(s => s.GetOverdueTasksAsync()).ReturnsAsync(mockList);

            var result = await _controller.GetOverdue();

            Assert.IsType<OkObjectResult>(result);
        }

        [Fact]
        public async Task GetOverdue_Empty()
        {            
            _serviceMock.Setup(s => s.GetOverdueTasksAsync()).ReturnsAsync(new List<TaskResponse>());
            var result = await _controller.GetOverdue() as OkObjectResult;
            Assert.Empty((IEnumerable<TaskResponse>)result.Value);
        }

        [Fact]
        public async Task GetAverageTime_Success()
        {
            _serviceMock.Setup(s => s.GetAverageCompletionTimeAsync()).ReturnsAsync(5.0);
            var result = await _controller.GetAverageTime() as OkObjectResult;
            Assert.NotNull(result);
        }

        [Fact]
        public async Task GetAverageTime_Zero_WhenNoTasks()
        {
            
            _serviceMock.Setup(s => s.GetAverageCompletionTimeAsync()).ReturnsAsync(0.0);
            var result = await _controller.GetAverageTime() as OkObjectResult;
            var val = result.Value.GetType().GetProperty("AverageTimeHours").GetValue(result.Value);
            Assert.Equal(0.0, (double)val);
        }
    }
}