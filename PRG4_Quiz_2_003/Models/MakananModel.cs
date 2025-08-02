using System.ComponentModel.DataAnnotations;

namespace PRG4_Quiz_2_003.Models
{
    public class MakananModel
    {
        public int id { get; set; }

        [Required(ErrorMessage = "Nama Makanan Wajib diisi.")]
        [MaxLength(100, ErrorMessage = "Nama Makanan maksimal 100 karakter.")]
        public string nama { get; set; }

        [Required(ErrorMessage = "Jenis Makanan Wajib diisi.")]
        [MaxLength(50, ErrorMessage = "Jenis Makanan maksimal 50 karakter.")]
        public string jenis { get; set; }

        [Required(ErrorMessage = "Tanggal Produksi wajib diisi.")]
        public DateTime tglproduksi { get; set; }

        [Required(ErrorMessage = "Tanggal Kadaluarsa wajib diisi.")]
        [CustomValidation(typeof(MakananModel), "ValidateTanggalKadaluarsa")]
        public DateTime tglkadaluarsa { get; set; }

        public static ValidationResult ValidateTanggalKadaluarsa(DateTime tanggalKadaluarsa, ValidationContext context)
        {
            MakananModel model = context.ObjectInstance as MakananModel;

            if (tanggalKadaluarsa < model.tglkadaluarsa)
            {
                return new ValidationResult("Tanggal Kadaluarsa tidak boleh lebih kecil dari Tanggal Produksi.");
            }

            if (tanggalKadaluarsa.Date < DateTime.Today.Date)
            {
                return new ValidationResult("Tanggal Kadaluarsa tidak boleh lebih kecil dari tanggal hari ini.");
            }

            return ValidationResult.Success;
        }


        [Required(ErrorMessage = "Stok Wajib diisi.")]
        [Range(0, int.MaxValue, ErrorMessage = "Stok tidak boleh kurang dari 0.")]
        public int stok { get; set; }

        [Required(ErrorMessage = "Harga Wajib diisi.")]
        [Range(0, int.MaxValue, ErrorMessage = "Harga tidak boleh kurang dari 0.")]
        public int harga { get; set; }

        public string status { get; set; } = "Aktif";
    }
}
