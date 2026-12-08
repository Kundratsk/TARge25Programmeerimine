using TARge25shop.Core.Dto;
using TARge25shop.Core.ServiceInterface;
using TARge25shop.Core.Dto;
using TARge25shop.Core.ServiceInterface;
using TARge25shopRealEstateTest;
using Microsoft.EntityFrameworkCore;
using TARge25shop.Data;
using TARge25shop.Core.Domain;
using Xunit.Sdk;

namespace TARge25Shop.RealEstateTest
{
    public class RealEstateTest : TestBase
    {
        [Fact]
        public async Task ShouldNot_AddEmptyRealEstate_WhenReturnResult()
        {
            //arrange
            RealestateDto dto = new()
            {
                Area = 120.5,
                Location = "Test location",
                RoomNumber = 1,
                BuildingType = "House",
                CreatedAt = DateTime.Now,
                ModifiedAt = DateTime.Now,
            };

            //act
            var result = await Svc<IRealestateServices>().Create(dto);

            //assert
            Assert.NotNull(result);
        }

        //testime detailAsync. Ei leia andmebaasist ülesse ankeeti

        [Fact]
        public async Task ShouldNot_GetByIdRealEstate_WhenReturnsNotEqual()
        {
            //arrange
            var first = await Svc<IRealestateServices>().Create(MockRealEstateData());
            var second = await Svc<IRealestateServices>().Create(MockRealEstateData());

            //act
            var realResult = await Svc<IRealestateServices>().DetailAsync((Guid)second.Id);

            //assert
            Assert.NotNull(realResult);
            Assert.NotEqual(first.Id, realResult.Id);
        }


        [Fact]
        public async Task ShouldGet_GetByIdRealEstate_WhenReturnsEqual()
        {
            //arrange
            var first = await Svc<IRealestateServices>().Create(MockRealEstateDataWithGuid());

            //act
            var realResult = await Svc<IRealestateServices>().DetailAsync((Guid)first.Id);

            //assert
            Assert.NotNull(first);
            Assert.Equal(first.Id, realResult.Id);
        }

        [Fact]
        public async Task ShouldGetDataById_DeleteByIdRealEstate_WhenDeleteRealEstate()
        {
            //arrange
            //var first = await Svc<IRealEstateServices>().Create(MockRealEstateDataWitGuid());
            RealestateDto dto = MockRealEstateData();

            //act
            var addRealEstate = await Svc<IRealestateServices>().Create(dto);
            var delete = await Svc<IRealestateServices>().Delete((Guid)addRealEstate.Id);

            //assert         
            Assert.Equal(addRealEstate.Id, delete.Id);
        }

        //teha Delete testimine nr 2 ja Assert.NotEqual
        //ei kustuta valet ankeeti
        [Fact]
        public async Task ShouldNot_DeleteByWrongIdRealEstate_WhenDidNotDeleteRealEstate()
        {
            //arrange
            var first = await Svc<IRealestateServices>().Create(MockRealEstateData());
            var second = await Svc<IRealestateServices>().Create(MockRealEstateData());

            //act
            var delete = await Svc<IRealestateServices>().Delete((Guid)second.Id);
            var details2 = await Svc<IRealestateServices>().DetailAsync((Guid)second.Id);
            var details1 = await Svc<IRealestateServices>().DetailAsync((Guid)first.Id);

            //assert
            //kontrollisime ega ei kustutanud esimest teise asemel
            Assert.NotEqual(first.Id, delete.Id);
            //tahame teada, kas ikka kustutas details2 ära
            Assert.Null(details2);
            //details1 ei tohtinud ära kustutada
            Assert.NotNull(details1);
        }

        //Create testimine, aga NULL väärtustega sisestada andmed
        //BuildingType ja Location tuleb korda teha
        [Fact]
        public async Task ShouldNot_AddNullRealEstate_WhenDidNotAddData()
        {
            //arrange, act

            var first = MockRealEstateWithNullData();

            await Assert.ThrowsAsync<DbUpdateException>(() => Svc<IRealestateServices>().Create(first));
        }


        [Fact]
        public async Task Should_AddValidRealEstate_WhenDataTypeIsValid()
        {

            RealestateDto dto = MockRealEstateData();

            var result = await Svc<IRealestateServices>().Create(dto);




            //IsType kasutada RoomNumber, Location ja createdAt

            Assert.IsType<int>(result.RoomNumber);
            Assert.IsType<string>(result.Location);
            Assert.IsType<DateTime>(result.CreatedAt);
        }

        [Fact]
        public async Task Should_DeleteRelatedImages_WhenDeleteRealEstate()
        {
            //arrange
            var dto = MockRealEstateData();
            var created = await Svc<IRealestateServices>().Create(dto);

            //lisate ankeedi DB ja alles siis lisanduvad pildid ankeedile juurde
            var db = Svc<TARge25ShopContext>();
            db.FileToDatabases.Add(new FileToDatabase
            {
                Id = Guid.NewGuid(),
                RealEstateId = created.Id,
                ImageTitle = "kitchen.jpg",
                ImageData = new byte[] {1, 2, 3}
            });
            db.FileToDatabases.Add(new FileToDatabase
            {
                Id = Guid.NewGuid(),
                RealEstateId = created.Id,
                ImageTitle = "livingroom.jpg",
                ImageData = new byte[] {1, 2, 3}
            });
            await db.SaveChangesAsync();

            //act
            //kustutame ankeedi koos piltidega ära
            await Svc<IRealestateServices>().Delete((Guid)created.Id);
            //assert kotnrollib, kas see on ära kustutatud
            var leftOvers = db.FileToDatabases.Where(x => x.RealEstateId == (Guid)created.Id).ToList();

            Assert.Empty(leftOvers);
        }

        [Theory]
        [InlineData(55.3, 2, "Tallinn", "Apartment")]
        [InlineData(120.0, 4, "Tartu", "House")]

        public async Task Should_CreateRealestate_WithProvidedValues(double area,int roomNumber, string location, string buildingType)
        {
            var dto = new RealestateDto
            {
                Area = area,
                RoomNumber = roomNumber,
                Location = location,
                BuildingType = buildingType
            };

            var result = await Svc<IRealestateServices>().Create(dto);

            Assert.NotNull(result);
            Assert.Equal(area, result.Area);
            Assert.Equal(roomNumber, result.RoomNumber);
            Assert.Equal(location, result.Location);
            Assert.Equal(buildingType, result.BuildingType);
            Assert.InRange(result.RoomNumber, 1, 20);
            
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]

        public async Task Should_ReturnRealEstate_WhenSearchById(bool objectExists)
        {
            //Arrange
            Guid id;

            if (objectExists)
            {
                var created = await Svc<IRealestateServices>().Create(
                    new RealestateDto
                    {
                        Area = 75.0,
                        RoomNumber = 3,
                        Location = "Mustamäe",
                        BuildingType = "House"
                    });

                id = (Guid)created.Id;
            }
            else
            {
                id = Guid.NewGuid();
            }
            //act
            var result = await Svc<IRealestateServices>().DetailAsync(id);

            //assert

            if (objectExists)
            {
                Assert.NotNull(result);
                Assert.Equal(id, result.Id);
                Assert.Equal("Mustamäe", result.Location);
            }
            else
            {
                Assert.Null(result);
            }
        }


        //TestAndmed
        private RealestateDto MockRealEstateData()
        {
            return new RealestateDto
            {
                Area = 150.0,
                Location = "Sample Location",
                RoomNumber = 1,
                BuildingType = "House",
                CreatedAt = DateTime.Now,
                ModifiedAt = DateTime.Now
            };
        }

        private RealestateDto MockRealEstateDataWithGuid()
        {
            return new RealestateDto
            {
                Id = Guid.Parse("bfb2060d-b6cf-454d-9721-9c7ea2240d79"),
                Area = 199.0,
                Location = "Guid Location",
                RoomNumber = 5,
                BuildingType = "Guid",
                CreatedAt = DateTime.Now,
                ModifiedAt = DateTime.Now
            };
        }

        private RealestateDto MockRealEstateWithNullData()
        {
            return new RealestateDto
            {
                Area = null,
                Location = null,
                RoomNumber = 0,
                BuildingType = null,
                CreatedAt = null,
                ModifiedAt = null
            };
        }
    }
}