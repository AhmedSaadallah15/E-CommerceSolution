using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Shared.DTOs.BasketDTOs;

public record CustomerBasketDTO(string id , ICollection<BasketItemDTO> Items);

