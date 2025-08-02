using Microsoft.AspNetCore.Mvc;
using PRG4_Quiz_2_003.Models;

namespace PRG4_Quiz_2_003.Controllers
{

    public class MakananController : Controller
    {

        private readonly Makanan _makananRepository;
        public MakananController(IConfiguration configuration)
        {
            _makananRepository = new Makanan(configuration);
        }
        public IActionResult Index()
        {
            return View(_makananRepository.getAllData());
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(MakananModel makananModel)
        {
            if (ModelState.IsValid)
            {
                _makananRepository.insertData(makananModel);
                TempData["SuccessMessage"] = "Data berhasil ditambahkan";
                return RedirectToAction("Index");
            }
            return View(makananModel);
        }
        [HttpPost]
        public IActionResult Delete(int id)
        {
            var response = new { success = false, message = "Gagal menghapus Makanan." };
            try
            {
                if (id != 0)
                {
                    _makananRepository.DeleteData(id);
                    response = new { success = true, message = "Makanan berhasil dihapus." };
                }
                else
                {
                    response = new { success = false, message = "Makanan tidak ditemukan." };
                }
            }
            catch (Exception ex)
            {
                response = new { success = false, message = ex.Message };
            }
            return Json(response);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            MakananModel makananModel = _makananRepository.getData(id);
            if (makananModel == null)
            {
                return NotFound();
            }
            return View(makananModel);
        }
        [HttpPost]
        public IActionResult Edit(MakananModel makananModel)
        {
            if (ModelState.IsValid)
            {
                MakananModel newmakananModel = _makananRepository.getData(makananModel.id);

                if (newmakananModel == null)
                {
                    return NotFound();
                }

                newmakananModel.nama = makananModel.nama;
                newmakananModel.jenis = makananModel.jenis;
                newmakananModel.tglproduksi = makananModel.tglproduksi;
                newmakananModel.tglkadaluarsa = makananModel.tglkadaluarsa;
                newmakananModel.stok = makananModel.stok;
                newmakananModel.harga = makananModel.harga;
                newmakananModel.status = makananModel.status;

                _makananRepository.updatetData(newmakananModel);
                TempData["SuccessMessage"] = "MakananModel Berhasil diUpdate";
                return RedirectToAction("Index");
            }
            return View(makananModel);
        }

    }
}
