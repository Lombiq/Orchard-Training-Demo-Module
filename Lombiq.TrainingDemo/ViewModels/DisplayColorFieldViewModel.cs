using Lombiq.TrainingDemo.Fields;
using OrchardCore.ContentManagement;
using OrchardCore.ContentManagement.Metadata.Models;

namespace Lombiq.TrainingDemo.ViewModels;

public class DisplayColorFieldViewModel
{
    public required ColorField Field { get; set; }
    public required ContentPart Part { get; set; }
    public required ContentPartFieldDefinition PartFieldDefinition { get; set; }
}
