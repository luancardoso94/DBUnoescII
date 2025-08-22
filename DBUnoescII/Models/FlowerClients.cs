using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using DBUnoescII.Models;
using Microsoft.EntityFrameworkCore;

namespace DBUnoescII.Models
{
    [PrimaryKey(nameof(ClientID), nameof(FlowerID))]
    public class FlowerClients
    {
        public int ClientID { get; set; }


        // Proprety Navigatios
        [ForeignKey(nameof(ClientID))]
        public Clients? Client { get; set; }

        public int FlowerID { get; set; }

        [ForeignKey(nameof(FlowerID))]
        public Flower? Course { get; set; }
    }
}
    