namespace Promptopia.Models
{
    public class Prompt
    {
        public int Id { get; set; }
        public string PromptTitle { get; set; }
        public string PromptText { get; set; }
        public string PromptDescription { get; set; }

        public Prompt()
        {

        }
    }
}
