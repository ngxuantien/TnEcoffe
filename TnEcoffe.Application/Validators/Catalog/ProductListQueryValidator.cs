using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;
using TnEcoffe.Application.Dtos.Catalog;

namespace TnEcoffe.Application.Validators.Catalog;

internal class ProductListQueryValidator : AbstractValidator<ProductListQuery>
{
    public ProductListQueryValidator()
    {
        RuleFor(x => x.Kind)
            .IsInEnum().WithMessage("Loại sản phẩm không hợp lệ.");

        RuleFor(x => x.Limit)
            .InclusiveBetween(1, 48).WithMessage("Số lượng phải từ 1 đến 48.");

        RuleFor(x => x.Category)
            .MaximumLength(170).WithMessage("Mã danh mục quá dài.");

        RuleFor(x => x.Search)
            .MaximumLength(100).WithMessage("Từ khoá tối đa 100 ký tự.");
    }
}
