using System;
using System.Collections.Generic;
using System.Text;

namespace BussinessLogicLayer.UserModels
{
    public class ManageZoomLinkModel
    {
        public string ID { get; set; }
        public string ZoomDate { get; set; }
        public string Subject { get; set; }
        public string ZoomLink { get; set; }
        public string ZoomVideoSessionLink { get; set; }
        public string Description { get; set; }
        public string Mtype { get; set; }
        public string MeetingId { get; set; }
        public string MeetingPwd { get; set; }
        public string Timex { get; set; }

        public List<ManageZoomLinkModel> list { get; set; }
    }
}
