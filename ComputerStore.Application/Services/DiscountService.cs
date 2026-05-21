using ComputerStore.Application.Common;
using ComputerStore.Application.Dtos;
using ComputerStore.Application.Interfaces;

namespace ComputerStore.Application.Services;

public class DiscountService : IDiscountService
{
    private const decimal DiscountRate = 0.05m;

    private readonly IStoreRepository _repository;

    public DiscountService(IStoreRepository repository)
    {
        _repository = repository;
    }

    public async Task<ServiceResult<BasketDiscountResult>> CalculateAsync(BasketDiscountRequest request)
    {
        if (request.Items.Count == 0)
        {
            return ServiceResult<BasketDiscountResult>.Fail("Basket cannot be empty.");
        }

        if (request.Items.Any(item => item.Quantity <= 0))
        {
            return ServiceResult<BasketDiscountResult>.Fail("Every basket item must have a quantity greater than zero.");
        }

        var productIds = request.Items.Select(item => item.ProductId).Distinct().ToList();
        var products = await _repository.GetProductsByIdsAsync(productIds);
        if (products.Count != productIds.Count)
        {
            return ServiceResult<BasketDiscountResult>.Fail("One or more products in the basket do not exist.", 404);
        }

        foreach (var item in request.Items)
        {
            var product = products.Single(product => product.Id == item.ProductId);
            if (item.Quantity > product.Quantity)
            {
                return ServiceResult<BasketDiscountResult>.Fail(
                    $"There is not enough stock for '{product.Name}'. Available: {product.Quantity}, requested: {item.Quantity}.");
            }
        }

        var totalQuantity = request.Items.Sum(item => item.Quantity);
        var categoryQuantities = BuildCategoryQuantities(request, products);

        var response = new BasketDiscountResult();
        foreach (var item in request.Items)
        {
            var product = products.Single(product => product.Id == item.ProductId);
            var lineSubtotal = product.Price * item.Quantity;
            var discount = ShouldDiscountProduct(product.Id, categoryQuantities, products, totalQuantity)
                ? product.Price * DiscountRate
                : 0m;

            discount = decimal.Round(discount, 2);

            response.Items.Add(new BasketLineResult
            {
                ProductId = product.Id,
                ProductName = product.Name,
                Quantity = item.Quantity,
                UnitPrice = product.Price,
                Discount = discount,
                LineTotal = decimal.Round(lineSubtotal - discount, 2)
            });

            response.Subtotal += lineSubtotal;
            response.DiscountTotal += discount;
        }

        response.Subtotal = decimal.Round(response.Subtotal, 2);
        response.DiscountTotal = decimal.Round(response.DiscountTotal, 2);
        response.Total = decimal.Round(response.Subtotal - response.DiscountTotal, 2);

        return ServiceResult<BasketDiscountResult>.Ok(response);
    }

    private static Dictionary<int, int> BuildCategoryQuantities(BasketDiscountRequest request, List<Domain.Entities.Product> products)
    {
        var quantities = new Dictionary<int, int>();

        foreach (var item in request.Items)
        {
            var product = products.Single(product => product.Id == item.ProductId);
            foreach (var productCategory in product.ProductCategories)
            {
                if (!quantities.ContainsKey(productCategory.CategoryId))
                {
                    quantities[productCategory.CategoryId] = 0;
                }

                quantities[productCategory.CategoryId] += item.Quantity;
            }
        }

        return quantities;
    }

    private static bool ShouldDiscountProduct(
        int productId,
        Dictionary<int, int> categoryQuantities,
        List<Domain.Entities.Product> products,
        int totalQuantity)
    {
        if (totalQuantity == 1)
        {
            return false;
        }

        var product = products.Single(product => product.Id == productId);
        return product.ProductCategories.Any(productCategory =>
            categoryQuantities.TryGetValue(productCategory.CategoryId, out var quantity) && quantity > 1);
    }
}
