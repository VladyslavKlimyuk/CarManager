using AutoMapper;
using CarManager.API.Models.Car;
using CarManager.API.Models;
using CarManager.Application.DTOs;
using CarManager.Application.Interfaces.Services;
using CarManager.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CarManager.API.Controllers
{
    [Authorize]
    public class CarController : Controller
    {
        private readonly ICarService _carService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IMapper _mapper;

        public CarController(ICarService carService, UserManager<ApplicationUser> userManager, IMapper mapper)
        {
            _carService = carService;
            _userManager = userManager;
            _mapper = mapper;
        }

        public async Task<IActionResult> Index()
        {
            var cars = await _carService.GetAllAsync();

            if (User.IsInRole("User"))
            {
                cars = cars.Where(c => !c.IsSold).ToList();
            }

            var viewModels = _mapper.Map<List<CarViewModel>>(cars);
            return View(viewModels);
        }

        public async Task<IActionResult> Details(Guid id)
        {
            var carDto = await _carService.GetByIdAsync(id);
            if (carDto == null) return NotFound();

            var viewModel = _mapper.Map<CarViewModel>(carDto);
            return View(viewModel);
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            return View(new CarViewModel());
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CarViewModel viewModel)
        {
            if (!ModelState.IsValid) return View(viewModel);

            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            if (viewModel.ImageFile != null)
            {
                var fileName = Guid.NewGuid() + Path.GetExtension(viewModel.ImageFile.FileName);
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/cars", fileName);

                // Создаём папку, если нет
                Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await viewModel.ImageFile.CopyToAsync(stream);
                }

                // путь для отображения (без wwwroot)
                viewModel.ImageUrl = "/images/cars/" + fileName;
            }

            viewModel.OwnerId = user.Id;
            viewModel.IsSold = false;

            var dto = _mapper.Map<CarDto>(viewModel);
            await _carService.CreateAsync(dto);

            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(Guid id)
        {
            var carDto = await _carService.GetByIdAsync(id);
            if (carDto == null) return NotFound();

            var viewModel = _mapper.Map<CarViewModel>(carDto);
            return View(viewModel);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, CarViewModel viewModel)
        {
            if (id != viewModel.Id) return BadRequest();
            if (!ModelState.IsValid) return View(viewModel);

            viewModel.LastUpdatedAt = DateTime.UtcNow;

            var dto = _mapper.Map<CarDto>(viewModel);
            var updated = await _carService.UpdateAsync(dto);

            if (!updated) return NotFound();
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var carDto = await _carService.GetByIdAsync(id);
            if (carDto == null) return NotFound();

            var viewModel = _mapper.Map<CarViewModel>(carDto);
            return View(viewModel);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            await _carService.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "User")]
        [HttpPost]
        public async Task<IActionResult> Buy(Guid id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return Unauthorized();

            var success = await _carService.BuyCarAsync(id, user.Id);
            if (!success)
                return NotFound();

            TempData["Message"] = "Вы успешно приобрели автомобиль!";
            return RedirectToAction("Details", new { id });
        }

        [Authorize(Roles = "User")]
        public async Task<IActionResult> UserCars()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            var myCarsDto = await _carService.GetCarsByBuyerIdAsync(user.Id);
            var myCarsVm = _mapper.Map<List<CarViewModel>>(myCarsDto);
            return View(myCarsVm);
        }

        [Authorize(Roles = "User")]
        [HttpGet]
        public async Task<IActionResult> Sell(Guid id)
        {
            var car = await _carService.GetByIdAsync(id);
            if (car == null) return NotFound();
            var viewModel = _mapper.Map<CarViewModel>(car);
            return View(viewModel);
        }

        [Authorize(Roles = "User")]
        [HttpPost]
        public async Task<IActionResult> SellConfirmed(Guid id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return Unauthorized();

            var car = await _carService.GetByIdAsync(id);
            if (car == null || car.BuyerId != user.Id)
                return NotFound();

            car.BuyerId = null;
            car.IsSold = false;
            car.SoldAt = null;
            car.LastUpdatedAt = DateTime.UtcNow;

            await _carService.UpdateAsync(car);
            TempData["Message"] = "Автомобиль выставлен на продажу!";
            return RedirectToAction("UserCars");
        }
    }
}
