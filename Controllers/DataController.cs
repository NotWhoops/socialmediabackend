using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace socialmediabackend.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class dataController : ControllerBase
    {
        [HttpGet("TotalFollowers")]
        public int TotalFollowers()
        {
            return 23004;
        }
        [HttpGet("Facebook")]
        public int Facebook()
        {
            return 1987;
        }
        [HttpGet("FacebookToday")]
        public int FacebookToday()
        {
            return 12;
        }
        [HttpGet("Twitter")]
        public int Twitter()
        {
            return 1044;
        }
        [HttpGet("TwitterToday")]
        public int TwitterToday()
        {
            return 99;
        }
        [HttpGet("Instagram")]
        public int Instagram()
        {
            return 11;
        }
        [HttpGet("InstagramToday")]
        public int InstagramToday()
        {
            return 1099;
        }
        [HttpGet("Youtube")]
        public int Youtube()
        {
            return 8239;
        }
        [HttpGet("YoutubeToday")]
        public int YoutubeToday()
        {
            return 144;
        }
        [HttpGet("FacebookViews")]
        public int FacebookViews()
        {
            return 87;
        }
        [HttpGet("FacebookViewsPercent")]
        public int FacebookViewsPercent()
        {
            return 3;
        }
        [HttpGet("FacebookLikes")]
        public int FacebookLikes()
        {
            return 52;
        }
        [HttpGet("FacebookLikesPercent")]
        public int FacebookLikesPercent()
        {
            return 2;
        }
        [HttpGet("InstagramViews")]
        public int InstagramViews()
        {
            return 52;
        }
        [HttpGet("InstagramViewsPercent")]
        public int InstagramViewsPercent()
        {
            return 2257;
        }
        [HttpGet("InstagramLikes")]
        public int InstagramLikes()
        {
            return 5462;
        }
        [HttpGet("InstagramLikesPercent")]
        public int InstagramLikesPercent()
        {
            return 1375;
        }
        [HttpGet("TwitterRetweets")]
        public int TwitterRetweets()
        {
            return 52;
        }
        [HttpGet("TwitterRetweetsPercent")]
        public int TwitterRetweetsPercent()
        {
            return 303;
        }
        [HttpGet("TwitterLikes")]
        public int TwitterLikes()
        {
            return 5462;
        }
        [HttpGet("TwitterLikesPercent")]
        public int TwitterLikesPercent()
        {
            return 553;
        }
        [HttpGet("YoutubeViews")]
        public int YoutubeViews()
        {
            return 1407;
        }
        [HttpGet("YoutubeViewsPercent")]
        public int YoutubeViewsPercent()
        {
            return 19;
        }
        [HttpGet("YoutubeLikes")]
        public int YoutubeLikes()
        {
            return 107;
        }
        [HttpGet("YoutubeLikesPercent")]
        public int YoutubeLikesPercent()
        {
            return 12;
        }
    }
}