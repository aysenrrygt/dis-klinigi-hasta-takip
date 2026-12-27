using DisKlinigi.Models;
using DisKlinigi.Repositories;

namespace DisKlinigi.Services
{
    // Formların branş listesi için konuştuğu sınıf (doktor ve randevu ekranındaki ComboBox'lar).
    // Branşlar SQL dosyasından geldiği için ekleme/silme yoktur, bu yüzden Validator'a da gerek yoktur.
    public class BransService
    {
        private BransRepository bransRepository;

        public BransService()
        {
            bransRepository = new BransRepository();
        }

        // Tüm branşları ada göre sıralı getirir.
        public List<Brans> Listele()
        {
            return bransRepository.Listele();
        }
    }
}
