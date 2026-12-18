using queiz.Domain._common;
using queiz.Domain.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace queiz.Services.Interface
{
    public interface ICardService
    {
        Result<CardDto> GetCard(string cardNumber);
    }
}
