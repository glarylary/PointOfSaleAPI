using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs
{
    public record CategoryDto(int Id, string Name);
    public record SaveCategoryRequest([Required, StringLength(100)] string Name);
}
