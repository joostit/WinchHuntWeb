using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WinchHuntWeb.Models.Db;
using WinchHuntWeb.Models.Dto;

namespace WinchHuntWeb.Services
{
    public class HunterService : IHunterService
    {


        private readonly WinchHuntContext context;

        public HunterService(WinchHuntContext ctx)
        {
            context = ctx;
        }



        public async Task<HunterDto> GetHunter()
        {
            HunterDto result = new HunterDto();
            DbHunter dbHunter = await context.Hunters.FirstOrDefaultAsync();
            
            if(dbHunter != null)
            {
                result.Hunter = CreateHunterDto(dbHunter);
            }

            return result;
        }


        public async Task SetHunter(WinchHunter hunter)
        {
            DbHunter dbHunter;

            // Just a safeguard in case of inconsistencies. There can be only one ;)
            if (context.Hunters.Count() > 1)
            {
                List<DbHunter> toRemove = context.Hunters.ToList();
                context.Hunters.RemoveRange(toRemove);
                await context.SaveChangesAsync();
            }

            if (context.Hunters.Count() == 0)
            {
                dbHunter = new DbHunter();
                UpdateHunter(dbHunter, hunter);
                context.Hunters.Add(dbHunter);
                await context.SaveChangesAsync();
            }
            else
            {
                dbHunter = context.Hunters.First();
                UpdateHunter(dbHunter, hunter);
                await context.SaveChangesAsync();
            }

            
        }


        private void UpdateHunter(DbHunter existing, WinchHunter update)
        {
            existing.Name = update.Device.Name;
            existing.DeviceId = update.Device.Id;
            existing.Hardware = update.Device.Hardware;
            existing.Version = update.Device.Version;
            existing.DeviceType = update.Device.DeviceType;
            existing.LastUpdate = update.LastUpdate;
        }


        private WinchHunter CreateHunterDto(DbHunter fox)
        {
            WinchHunter dto = new WinchHunter();

            dto.Device.Name = fox.Name;
            dto.Device.Id = fox.DeviceId;
            dto.Device.Hardware = fox.Hardware;
            dto.Device.Version = fox.Version;
            dto.Device.DeviceType = fox.DeviceType;
            dto.LastUpdate = fox.LastUpdate;

            return dto;
        }
    }
}
