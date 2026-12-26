using System;
using HttpResponseHandler.Models;
using HttpResponseHandler.Services;
using HttpResponseHandler.Exceptions;

using CustomNotImplementedException =
    HttpResponseHandler.Exceptions.NotImplementedException;

namespace HttpResponseHandler
{
    class Program
    {
        static HttpResponseService service = new HttpResponseService();

        static void Main(string[] args)
        {
            bool running = true;

            while (running)
            {
                Console.WriteLine();
                Console.WriteLine("========================================");
                Console.WriteLine("      HTTP RESPONSE HANDLING SYSTEM");
                Console.WriteLine("========================================");

                Console.WriteLine("1. Simulate Successful Response");
                Console.WriteLine("2. Simulate Redirection Response");
                Console.WriteLine("3. Simulate Client-Side Error");
                Console.WriteLine("4. Simulate Server-Side Error");
                Console.WriteLine("5. Enter Custom HTTP Status Code");
                Console.WriteLine("6. Display Request History");
                Console.WriteLine("7. Display Response Statistics");
                Console.WriteLine("8. Exit");

                Console.Write("\nEnter your choice: ");

                if (!int.TryParse(Console.ReadLine(), out int choice))
                {
                    Console.WriteLine("Please enter a valid menu number.");
                    continue;
                }

                switch (choice)
                {
                    case 1:
                        ProcessCategory(
                            "Successful Responses",
                            new int[] { 200, 201, 202, 204 }
                        );
                        break;

                    case 2:
                        ProcessCategory(
                            "Redirection Responses",
                            new int[] { 301, 302, 303, 304, 307, 308 }
                        );
                        break;

                    case 3:
                        ProcessCategory(
                            "Client-Side Errors",
                            new int[]
                            {
                                400, 401, 403, 404, 405,
                                408, 409, 422, 429
                            }
                        );
                        break;

                    case 4:
                        ProcessCategory(
                            "Server-Side Errors",
                            new int[] { 500, 501, 502, 503, 504 }
                        );
                        break;

                    case 5:
                        ProcessCustomStatusCode();
                        break;

                    case 6:
                        service.DisplayRequestHistory();
                        break;

                    case 7:
                        service.DisplayStatistics();
                        break;

                    case 8:
                        running = false;
                        Console.WriteLine(
                            "\nThank you for using HTTP Response Handling System!"
                        );
                        break;

                    default:
                        Console.WriteLine("Invalid menu choice.");
                        break;
                }
            }
        }

        // Process selected category
        static void ProcessCategory(
            string category,
            int[] statusCodes
        )
        {
            Console.WriteLine();
            Console.WriteLine($"Available {category}:");

            foreach (int code in statusCodes)
            {
                Console.WriteLine($"{code} - {GetStatusName(code)}");
            }

            Console.Write("\nEnter HTTP Status Code: ");

            if (!int.TryParse(Console.ReadLine(), out int statusCode))
            {
                Console.WriteLine("Invalid status code.");
                return;
            }

            if (Array.IndexOf(statusCodes, statusCode) == -1)
            {
                Console.WriteLine("Please select a status code from this category.");
                return;
            }

            ProcessRequest(statusCode);
        }

        // Process custom status code
        static void ProcessCustomStatusCode()
        {
            Console.Write("\nEnter Custom HTTP Status Code: ");

            if (!int.TryParse(Console.ReadLine(), out int statusCode))
            {
                Console.WriteLine("Invalid status code.");
                return;
            }

            ProcessRequest(statusCode);
        }

        // Process request and handle exceptions
        static void ProcessRequest(int statusCode)
        {
            string requestUrl = GetRequestUrl(statusCode);

            try
            {
                ApiResponse response = service.ProcessRequest(
                    statusCode,
                    requestUrl
                );

                service.DisplayResponse(response);

                // Demonstrate record ToString()
                Console.WriteLine("\nRecord ToString():");
                Console.WriteLine(response.ToString());
            }

            // Exception filters: Authentication error
            catch (UnauthorizedException ex)
                when (ex.StatusCode == 401)
            {
                DisplayException("AUTHENTICATION ERROR", ex);
            }

            // Exception filters: Rate limit error
            catch (TooManyRequestsException ex)
                when (ex.StatusCode == 429)
            {
                DisplayException("RATE LIMIT ERROR", ex);
            }

            // Exception filters: Temporary server failure
            catch (ServiceUnavailableException ex)
                when (ex.StatusCode == 503)
            {
                DisplayException("SERVER UNAVAILABLE", ex);
            }

            // Exception filters: Gateway timeout
            catch (GatewayTimeoutException ex)
                when (ex.StatusCode == 504)
            {
                DisplayException("GATEWAY TIMEOUT", ex);
            }

            // Other specific client-side exceptions
            catch (BadRequestException ex)
            {
                DisplayException("CLIENT-SIDE ERROR", ex);
            }

            catch (ForbiddenException ex)
            {
                DisplayException("CLIENT-SIDE ERROR", ex);
            }

            catch (NotFoundException ex)
            {
                DisplayException("CLIENT-SIDE ERROR", ex);
            }

            catch (MethodNotAllowedException ex)
            {
                DisplayException("CLIENT-SIDE ERROR", ex);
            }

            catch (RequestTimeoutException ex)
            {
                DisplayException("CLIENT-SIDE ERROR", ex);
            }

            catch (ConflictException ex)
            {
                DisplayException("CLIENT-SIDE ERROR", ex);
            }

            catch (UnprocessableContentException ex)
            {
                DisplayException("CLIENT-SIDE ERROR", ex);
            }

            // Other specific server-side exceptions
            catch (InternalServerErrorException ex)
            {
                DisplayException("SERVER-SIDE ERROR", ex);
            }

            catch (CustomNotImplementedException ex)
            {
                DisplayException("SERVER-SIDE ERROR", ex);
            }

            catch (BadGatewayException ex)
            {
                DisplayException("SERVER-SIDE ERROR", ex);
            }

            // Redirection exception
            catch (RedirectionException ex)
            {
                Console.WriteLine();
                Console.WriteLine("========================================");
                Console.WriteLine("          REDIRECTION RESPONSE");
                Console.WriteLine("========================================");

                Console.WriteLine($"Request URL  : {ex.RequestUrl}");
                Console.WriteLine($"Status Code  : {ex.StatusCode}");
                Console.WriteLine($"Status Name  : {ex.StatusName}");
                Console.WriteLine($"Redirect URL : {ex.RedirectUrl}");
                Console.WriteLine($"HTTP Method  : {ex.HttpMethod}");
                Console.WriteLine($"Message      : {ex.Message}");

                if (ex.StatusCode == 307 || ex.StatusCode == 308)
                {
                    Console.WriteLine(
                        "HTTP Method Preservation: Original method is maintained."
                    );
                }
            }

            // Parent client exception
            catch (ClientErrorException ex)
            {
                DisplayException("CLIENT-SIDE ERROR", ex);
            }

            // Parent server exception
            catch (ServerErrorException ex)
            {
                DisplayException("SERVER-SIDE ERROR", ex);
            }

            // Base HTTP response exception
            catch (HttpResponseException ex)
            {
                DisplayException("HTTP RESPONSE ERROR", ex);
            }

            // General exception
            catch (Exception ex)
            {
                Console.WriteLine();
                Console.WriteLine("Unexpected Error: " + ex.Message);
            }

            finally
            {
                var statistics = service.GetResponseStatistics();

                Console.WriteLine();
                Console.WriteLine("----------------------------------------");
                Console.WriteLine("Request execution completed.");
                Console.WriteLine($"Execution Timestamp : {DateTime.Now}");
                Console.WriteLine(
                    $"Total Processed Requests : {statistics.TotalRequests}"
                );
                Console.WriteLine("----------------------------------------");
            }
        }

        // Display custom exception details
        static void DisplayException(
            string heading,
            HttpResponseException ex
        )
        {
            Console.WriteLine();
            Console.WriteLine("========================================");
            Console.WriteLine($"          {heading}");
            Console.WriteLine("========================================");

            Console.WriteLine($"Request URL : {ex.RequestUrl}");
            Console.WriteLine($"Status Code : {ex.StatusCode}");
            Console.WriteLine($"Status Name : {ex.StatusName}");
            Console.WriteLine(
                $"Exception   : {ex.GetType().Name}"
            );
            Console.WriteLine($"Message     : {ex.Message}");
            Console.WriteLine($"Timestamp   : {ex.Timestamp}");
        }

        // Get status name
        static string GetStatusName(int statusCode)
        {
            return statusCode switch
            {
                200 => "OK",
                201 => "Created",
                202 => "Accepted",
                204 => "No Content",

                301 => "Moved Permanently",
                302 => "Found",
                303 => "See Other",
                304 => "Not Modified",
                307 => "Temporary Redirect",
                308 => "Permanent Redirect",

                400 => "Bad Request",
                401 => "Unauthorized",
                403 => "Forbidden",
                404 => "Not Found",
                405 => "Method Not Allowed",
                408 => "Request Timeout",
                409 => "Conflict",
                422 => "Unprocessable Content",
                429 => "Too Many Requests",

                500 => "Internal Server Error",
                501 => "Not Implemented",
                502 => "Bad Gateway",
                503 => "Service Unavailable",
                504 => "Gateway Timeout",

                _ => "Unknown Status"
            };
        }

        // Get request URL
        static string GetRequestUrl(int statusCode)
        {
            return statusCode switch
            {
                200 => "/api/profile",
                201 => "/api/register",
                202 => "/api/orders",
                204 => "/api/logout",

                301 or 302 or 303 or 304 or 307 or 308 =>
                    "/api/v1/profile",

                400 or 422 => "/api/register",
                401 => "/api/login",
                403 => "/api/admin/dashboard",
                404 => "/api/resource/999",
                405 => "/api/resource",
                408 => "/api/payment",
                409 => "/api/register",
                429 => "/api/products",

                500 => "/api/reports",
                501 => "/api/feature",
                502 => "/api/external-service",
                503 => "/api/maintenance",
                504 => "/api/gateway",

                _ => "/api/custom"
            };
        }
    }
}