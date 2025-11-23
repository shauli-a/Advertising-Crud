using AdvertisingCrud.Data;
using AdvertisingCrud.Models;
using Microsoft.AspNetCore.Mvc;

namespace AdvertisingCrud.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class AdsController : ControllerBase
    {
        private readonly AdsData _service;

        public AdsController(AdsData _adsData)
        {
            _service = _adsData;
        }

        [HttpGet]
        public IActionResult GetAll() => Ok(_service.GetAds());

        [HttpPost]
        public IActionResult Create([FromBody] Advertiesment ad)
        {
            var success = _service.AddAd(ad);
            //return CreatedAtAction(nameof(GetById), new { id = newAd.Id }, newAd);
            if (!success) return NotFound();
            return NoContent();
        }

        [HttpPost]
        [Route ("Update")]
        public IActionResult Update([FromBody] Advertiesment ad)
        {
            var success = _service.UpdateAd(ad);
            if (!success) return NotFound();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var success = _service.DeleteAd(id);
            if (!success) return NotFound();
            return NoContent();
        }
    }
}
