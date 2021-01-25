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


        public async Task<IEnumerable<WinchFox>> GetFoxesAsync()
        {
            List<WinchFox> retVal = new List<WinchFox>();

            //AddDebugFoxes(retVal);

            await Task.Run(() =>
            {
                foreach (var fox in context.Foxes)
                {
                    retVal.Add(CreateFoxDto(fox));
                }
            });

            return retVal;
        }

        private WinchFox CreateFoxDto(DbFox fox)
        {
            WinchFox dto = new WinchFox();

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
            dto.LastRssi = fox.LastRssi;

            return dto;
        }


        public async Task ProcessFoxUpdateAsync(UplinkPost post)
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

        private void UpdateExistingFox(DbFox existing, WinchFox update)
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
            existing.LastRssi = update.LastRssi;
        }

        public async Task<WinchFox> GetFoxAsync(string id)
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


    }
}
