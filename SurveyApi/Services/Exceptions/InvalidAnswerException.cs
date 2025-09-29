using System;

namespace SurveyManagementAPI.Services.Exceptions
{
    public class InvalidAnswerException : Exception
    {
        public InvalidAnswerException(string message) : base(message) { }
    }
}