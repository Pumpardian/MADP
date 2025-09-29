using MediatR;
using Web_353501_Baskin.API.Data;

namespace Web_353501_Baskin.API.Use_Cases
{
    public sealed record DeleteImage(int id) : IRequest;

    public class DeleteImageHandler(IWebHostEnvironment environment, AppDbContext context) : IRequestHandler<DeleteImage>
    {
        public Task Handle(DeleteImage request, CancellationToken cancellationToken)
        {
            var imagePath = Path.Combine(environment.WebRootPath, "Images");
            var item = context.Items.FirstOrDefault(i => i.Id == request.id);

            if (item == null)
            {
                return Task.FromException(new InvalidDataException());
            }

            var fileName = item.Image;
            var filePath = Path.Combine(imagePath, Path.GetFileName(fileName!));

            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }

            return Task.CompletedTask;
        }
    }
}
