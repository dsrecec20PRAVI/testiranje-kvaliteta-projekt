using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;
using Moq;
using BusinessLayer.Services;
using DataLayer.Repositories;

namespace MacrosManagerTests.UnitTests {
    public class BiometricsLogsServiceTests {

        private readonly Mock<IBiometricsLogsRepository> _mockRepository;
        private readonly BiometricsLogsService _service;

        public BiometricsLogsServiceTests() {
            _mockRepository = new Mock<IBiometricsLogsRepository>();
            _service = new BiometricsLogsService(_mockRepository.Object);
        }
    }
}
