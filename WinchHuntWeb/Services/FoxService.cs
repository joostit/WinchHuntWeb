using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Security.Cryptography.Xml;
using System.Threading.Tasks;
using WinchHuntWeb.Models;
using WinchHuntWeb.Models.Db;
using WinchHuntWeb.Models.Dto;

namespace WinchHuntWeb.Services
{
    public class FoxService : IFoxService
    {

        private readonly WinchHuntContext context;

        public FoxService(WinchHuntContext ctx)
        {
            context = ctx;
        }


        public async Task<IEnumerable<WinchHuntDevice>> GetFoxesAsync()
        {
            List<WinchHuntDevice> retVal = new List<WinchHuntDevice>();

            AddDebugFoxes(retVal);



            await Task.Run(() =>
            {
                foreach (var fox in context.Foxes)
                {
                    retVal.Add(CreateFoxDto(fox));
                }
            });

            return retVal;
        }

        private WinchHuntDevice CreateFoxDto(DbFox fox)
        {
            WinchHuntDevice dto = new WinchHuntDevice();

            dto.Gps.Latitude = fox.Latitude;
            dto.Gps.Longitude = fox.Longitude;
            dto.Gps.Satellites = fox.Satellites;
            dto.Gps.Speed = fox.Speed;
            dto.Gps.Altitude = fox.Altitude;
            dto.Gps.Hdop = fox.Hdop;
            dto.Gps.HasFix = fox.HasFix;
            dto.Device.Name = fox.Name;
            dto.Device.Id = fox.DeviceId;
            dto.Device.Hardware = fox.Hardware;
            dto.Device.Version = fox.Version;
            dto.Device.DeviceType = fox.DeviceType;
            dto.LastUpdate = fox.LastUpdate;

            return dto;
        }


        public async Task ProcessFoxUpdateAsync(FoxPost post)
        {

            List<DbFox> foxesToRemove = new List<DbFox>();

            foreach (var existing in context.Foxes)
            {
                bool containsInUpdate = post.Devices.Where(d => existing.DeviceId.Equals(d.Device.Id)).SingleOrDefault() != null;

                if (!containsInUpdate)
                {
                    foxesToRemove.Add(existing);
                }
            }


            foreach (var teRemove in foxesToRemove)
            {
                context.Foxes.Remove(teRemove);
            }


            foreach (var update in post.Devices)
            {
                DbFox existing = context.Foxes.Where(f => f.DeviceId.Equals(update.Device.Id)).SingleOrDefault();

                if (existing == null)
                {
                    existing = new DbFox();
                    context.Foxes.Add(existing);
                }

                UpdateExistingFox(existing, update);
            }

            await context.SaveChangesAsync();
        }

        private void UpdateExistingFox(DbFox existing, WinchHuntDevice update)
        {
            existing.Latitude = update.Gps.Latitude;
            existing.Longitude = update.Gps.Longitude;
            existing.Satellites = update.Gps.Satellites;
            existing.Speed = update.Gps.Speed;
            existing.Altitude = update.Gps.Altitude;
            existing.Hdop = update.Gps.Hdop;
            existing.HasFix = update.Gps.HasFix;
            existing.Name = update.Device.Name;
            existing.DeviceId = update.Device.Id;
            existing.Hardware = update.Device.Hardware;
            existing.Version = update.Device.Version;
            existing.DeviceType = update.Device.DeviceType;
            existing.LastUpdate = update.LastUpdate;
        }

        public async Task<WinchHuntDevice> GetFoxAsync(string id)
        {
            var dbObject = await context.Foxes.Where(f => f.DeviceId.Equals(id)).FirstOrDefaultAsync();

            if (dbObject != null)
            {
                return CreateFoxDto(dbObject);
            }
            else
            {
                return null;
            }
        }





        [Conditional("DEBUG")]
        private void AddDebugFoxes(List<WinchHuntDevice> retVal)
        {

            retVal.Add(
                new WinchHuntDevice()
                {
                    Device = new DeviceInfo()
                    {
                        DeviceType = DeviceTypes.Fox,
                        Hardware = "V1.2",
                        Id = "112233",
                        Name = "FakeFox1",
                        Version = 1
                    },
                    Gps = new GpsInfo()
                    {
                        Altitude = 35,
                        HasFix = true,
                        Hdop = 2.1,
                        Satellites = 6,
                        Speed = 0.01,                      
                        Latitude = 52.278721,
                        Longitude = 6.898578
                    },
                    LastUpdate = DateTime.UtcNow
                });

            //retVal.Add(
            //    new WinchHuntDevice()
            //    {
            //        Device = new DeviceInfo()
            //        {
            //            DeviceType = DeviceTypes.Fox,
            //            Hardware = "V1.2",
            //            Id = "AABBCC",
            //            Name = "FakeFox2",
            //            Version = 1
            //        },
            //        Gps = new GpsInfo()
            //        {
            //            Altitude = 35,
            //            HasFix = true,
            //            Hdop = 2.1,
            //            Satellites = 6,
            //            Speed = 0.01,                       
            //            Latitude = 52.278655,
            //            Longitude = 6.898686
            //        },
            //        LastUpdate = DateTime.UtcNow
            //    });

            //retVal.Add(
            //    new WinchHuntDevice()
            //    {
            //        Device = new DeviceInfo()
            //        {
            //            DeviceType = DeviceTypes.Fox,
            //            Hardware = "V1.2",
            //            Id = "55EE66",
            //            Name = "FakeFox3",
            //            Version = 1
            //        },
            //        Gps = new GpsInfo()
            //        {
            //            Altitude = 35,
            //            HasFix = true,
            //            Hdop = 2.1,
            //            Satellites = 6,
            //            Speed = 0.01,
            //            Latitude = 52.271880,
            //            Longitude = 6.882657
            //        },
            //        LastUpdate = DateTime.UtcNow
            //    });

            //retVal.Add(
            //    new WinchHuntDevice()
            //    {
            //        Device = new DeviceInfo()
            //        {
            //            DeviceType = DeviceTypes.Fox,
            //            Hardware = "V1.2",
            //            Id = "77FF88",
            //            Name = "FakeFox4",
            //            Version = 1
            //        },
            //        Gps = new GpsInfo()
            //        {
            //            Altitude = 35,
            //            HasFix = true,
            //            Hdop = 2.1,
            //            Satellites = 6,
            //            Speed = 0.01,
            //            Latitude = 52.275661,
            //            Longitude = 6.894856
            //        },
            //        LastUpdate = DateTime.UtcNow
            //    });
        }

    }
}
