using Core.DomainObjects;

namespace Data.DbContexts.MainContext.Entities;

public class QuestionResponse : Entity
{
    public string Question { get; set; }
    public string Response { get; set; }

    public QuestionResponse()
    {
    }

    public QuestionResponse(string question, string response)
    {
        Question = question;
        Response = response;
    }
}