namespace ProjectName.DTO
{
    public class EntityDefinition
    {
        public string TableName { get; set; }
        public string Title { get; set; }
        public string[] Fields { get; set; }
        public string[] Labels { get; set; }

        public EntityDefinition(string tableName, string title, string[] fields, string[] labels)
        {
            TableName = tableName;
            Title = title;
            Fields = fields;
            Labels = labels;
        }
    }
}
