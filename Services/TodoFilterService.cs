using System;
using System.Collections.Generic;
using System.Text;
using TaskUserMonitor.Models;

namespace TaskUserMonitor.Services
{
    public class TodoFilterService
    {
        public List<Todo> Filter(List<Todo> todos, string enteredText, string enteredStatusValue)
        {
            string enteredSearchValue = enteredText?.Trim().ToLower() ?? "";
            var enteredStatus = enteredStatusValue ?? "All";
            bool? status = enteredStatus switch
            {
                "Completed" => true,
                "Not completed" => false,
                _ => null
            };

            if (string.IsNullOrWhiteSpace(enteredSearchValue) && enteredStatus == "All")
            {
                return todos.ToList();
            }
            var filtertedTodos = todos
                .Where(x =>
                {

                    bool matchesSearch;
                    bool matchesStatus;

                    matchesSearch = string.IsNullOrWhiteSpace(enteredSearchValue)
                    || (!string.IsNullOrWhiteSpace(x.TodoText) && x.TodoText.ToLower().Contains(enteredSearchValue))
                    || (x.UserId.ToString().Contains(enteredSearchValue));

                    if (status == null)
                    {
                        matchesStatus = true;
                    }
                    else
                    {
                        matchesStatus = (x.Completed == status);
                    }


                    return matchesSearch && matchesStatus;
                })
                .ToList();
            return filtertedTodos;
        }

        public List<Todo> Sort(List<Todo> allTodos, string sortType)
        {
            return sortType switch
            {
                "A-Z" => allTodos.OrderBy(x => x.TodoText).ToList(),
                "Z-A" => allTodos.OrderByDescending(x => x.TodoText).ToList()
            };
        }
    }
}
