
using System;
using System.Collections.Generic;
using HttpResponseHandler.Models;
using HttpResponseHandler.Exceptions;

namespace HttpResponseHandler.Services
{
    public class HttpResponseService
    {
        // Static counters
        private static int totalRequests;
        private static int successfulResponses;
        private static int redirectionResponses;
        private static int clientSideErrors;
        private static int serverSideErrors;

        // Request history
        private static List<string> requestHistory = new List<string>();

        // Cache simulation
        private static ApiResponse? cachedResponse = new ApiResponse(
            200,
            "OK",
            "Previously cached profile resource.",
            new { Profile = "Cached Profile Data" },
            DateTime.Now
        );

        // Process Request
        public ApiResponse ProcessRequest(int statusCode, string requestUrl)
        {
            try
            {
                // Pass the same URL throughout the request.
                ApiResponse response = HandleResponse(statusCode, requestUrl);

                requestHistory.Add(
                    $"{response.StatusCode} - {response.StatusName} - {requestUrl}"
                );

                return response;
            }
            catch (HttpResponseException ex)
            {
                requestHistory.Add(
                    $"{ex.StatusCode} - {ex.StatusName} - {ex.RequestUrl}"
                );

                throw;
            }
            finally
            {
                // Count only supported HTTP status codes
                if (IsSupportedStatusCode(statusCode))
                {
                    totalRequests++;

                    if (statusCode >= 200 && statusCode <= 299)
                    {
                        successfulResponses++;
                    }
                    else if (statusCode >= 300 && statusCode <= 399)
                    {
                        redirectionResponses++;
                    }
                    else if (statusCode >= 400 && statusCode <= 499)
                    {
                        clientSideErrors++;
                    }
                    else if (statusCode >= 500 && statusCode <= 599)
                    {
                        serverSideErrors++;
                    }
                }
            }
        }

        // Check Supported Status Codes
        private bool IsSupportedStatusCode(int statusCode)
        {
            return statusCode == 200 ||
                   statusCode == 201 ||
                   statusCode == 202 ||
                   statusCode == 204 ||
                   statusCode == 301 ||
                   statusCode == 302 ||
                   statusCode == 303 ||
                   statusCode == 304 ||
                   statusCode == 307 ||
                   statusCode == 308 ||
                   statusCode == 400 ||
                   statusCode == 401 ||
                   statusCode == 403 ||
                   statusCode == 404 ||
                   statusCode == 405 ||
                   statusCode == 408 ||
                   statusCode == 409 ||
                   statusCode == 422 ||
                   statusCode == 429 ||
                   statusCode == 500 ||
                   statusCode == 501 ||
                   statusCode == 502 ||
                   statusCode == 503 ||
                   statusCode == 504;
        }

        // Handle HTTP Status Codes
        // Required public method
        public ApiResponse HandleResponse(int statusCode)
        {
            string requestUrl = GetRequestUrl(statusCode);

            return HandleResponse(statusCode, requestUrl);
        }

        // Handle HTTP Status Codes with the supplied URL
        private ApiResponse HandleResponse(int statusCode, string requestUrl)
        {
            switch (statusCode)
            {
                // Successful Responses
                case 200:
                    return CreateSuccessResponse(
                        200,
                        "OK",
                        "Request processed successfully.",
                        new { Message = "Profile retrieved successfully." }
                    );

                case 201:
                    return CreateSuccessResponse(
                        201,
                        "Created",
                        "Resource created successfully.",
                        new { ResourceId = 101 }
                    );

                case 202:
                    return CreateSuccessResponse(
                        202,
                        "Accepted",
                        "Request has been accepted for processing.",
                        new { Status = "Processing" }
                    );

                case 204:
                    return CreateSuccessResponse(
                        204,
                        "No Content",
                        "Request processed successfully. No content available.",
                        null
                    );

                // Redirection Responses
                case 301:
                case 302:
                case 303:
                case 307:
                case 308:
                    return RedirectRequest(
                        statusCode,
                        requestUrl,
                        "/api/v2/profile",
                        "POST"
                    );

                // 304 Not Modified
                case 304:
                    Console.WriteLine(
                        "Resource has not changed. Reusing cached response."
                    );

                    return new ApiResponse(
                        304,
                        "Not Modified",
                        "Previously cached response reused.",
                        cachedResponse?.Data,
                        DateTime.Now
                    );

                // Client-Side Errors
                case 400:
                    ValidateRequest(requestUrl, false);
                    break;

                case 401:
                    AuthenticateUser(requestUrl, false);
                    break;

                case 403:
                    AuthorizeUser(requestUrl, false);
                    break;

                case 404:
                    FindResource(requestUrl, false);
                    break;

                case 405:
                    throw new MethodNotAllowedException(requestUrl);

                case 408:
                    throw new RequestTimeoutException(requestUrl);

                case 409:
                    throw new ConflictException(requestUrl);

                case 422:
                    throw new UnprocessableContentException(requestUrl);

                case 429:
                    throw new TooManyRequestsException(requestUrl);

                // Server-Side Errors
                case 500:
                    throw new InternalServerErrorException(requestUrl);

                case 501:
                    throw new HttpResponseHandler.Exceptions.NotImplementedException(
                        requestUrl
                    );

                case 502:
                    throw new BadGatewayException(requestUrl);

                case 503:
                    throw new ServiceUnavailableException(requestUrl);

                case 504:
                    throw new GatewayTimeoutException(requestUrl);

                // Unsupported Status Code
                default:
                    throw new ArgumentOutOfRangeException(
                        nameof(statusCode),
                        statusCode,
                        "Unsupported HTTP status code."
                    );
            }

            throw new HttpResponseException(
                statusCode,
                "Unknown Error",
                requestUrl,
                "The request could not be processed."
            );
        }

        // Create Successful Response
        private ApiResponse CreateSuccessResponse(
            int statusCode,
            string statusName,
            string message,
            object? data
        )
        {
            ApiResponse response = new ApiResponse(
                statusCode,
                statusName,
                message,
                data,
                DateTime.Now
            );

            // Store successful response in cache
            if (statusCode == 200)
            {
                cachedResponse = response;
            }

            return response;
        }

        // Validate Request
        public void ValidateRequest(
            string requestUrl,
            bool isValid = true
        )
        {
            if (!isValid)
            {
                throw new BadRequestException(requestUrl);
            }
        }

        // Authenticate User
        public void AuthenticateUser(
            string requestUrl,
            bool hasValidToken = true
        )
        {
            if (!hasValidToken)
            {
                throw new UnauthorizedException(requestUrl);
            }
        }

        // Authorize User
        public void AuthorizeUser(
            string requestUrl,
            bool hasPermission = true
        )
        {
            if (!hasPermission)
            {
                throw new ForbiddenException(requestUrl);
            }
        }

        // Find Resource
        public void FindResource(
            string requestUrl,
            bool exists = true
        )
        {
            if (!exists)
            {
                throw new NotFoundException(requestUrl);
            }
        }

        // Redirect Request
        public ApiResponse RedirectRequest(
            int statusCode,
            string requestUrl,
            string redirectUrl,
            string httpMethod = "GET"
        )
        {
            switch (statusCode)
            {
                case 301:
                    throw new MovedPermanentlyException(
                        requestUrl,
                        redirectUrl
                    );

                case 302:
                    throw new FoundRedirectException(
                        requestUrl,
                        redirectUrl
                    );

                case 303:
                    throw new SeeOtherException(
                        requestUrl,
                        redirectUrl
                    );

                case 307:
                    throw new TemporaryRedirectException(
                        requestUrl,
                        redirectUrl,
                        httpMethod
                    );

                case 308:
                    throw new PermanentRedirectException(
                        requestUrl,
                        redirectUrl,
                        httpMethod
                    );

                default:
                    throw new ArgumentOutOfRangeException(
                        nameof(statusCode),
                        "Unsupported redirection status code."
                    );
            }
        }

        // Display Successful Response
        public void DisplayResponse(ApiResponse response)
        {
            Console.WriteLine();
            Console.WriteLine("========================================");
            Console.WriteLine("              HTTP RESPONSE");
            Console.WriteLine("========================================");

            Console.WriteLine($"Status Code : {response.StatusCode}");
            Console.WriteLine($"Status Name : {response.StatusName}");
            Console.WriteLine("Category    : Success");
            Console.WriteLine($"Message     : {response.Message}");
            Console.WriteLine($"Data        : {response.Data ?? "null"}");
            Console.WriteLine($"Timestamp   : {response.Timestamp}");

            Console.WriteLine();
            Console.WriteLine("Record ToString():");
            Console.WriteLine(response.ToString());
        }

        // Display Request History
        public void DisplayRequestHistory()
        {
            Console.WriteLine();
            Console.WriteLine("========================================");
            Console.WriteLine("             REQUEST HISTORY");
            Console.WriteLine("========================================");

            if (requestHistory.Count == 0)
            {
                Console.WriteLine("No requests have been processed.");
                return;
            }

            for (int i = 0; i < requestHistory.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {requestHistory[i]}");
            }
        }

        // Get Response Statistics
        public (
            int TotalRequests,
            int SuccessfulResponses,
            int RedirectionResponses,
            int ClientSideErrors,
            int ServerSideErrors
        ) GetResponseStatistics()
        {
            return (
                totalRequests,
                successfulResponses,
                redirectionResponses,
                clientSideErrors,
                serverSideErrors
            );
        }

        // Display Response Statistics
        public void DisplayStatistics()
        {
            var statistics = GetResponseStatistics();

            Console.WriteLine();
            Console.WriteLine("========================================");
            Console.WriteLine("          RESPONSE STATISTICS");
            Console.WriteLine("========================================");

            Console.WriteLine(
                $"Total Requests        : {statistics.TotalRequests}"
            );

            Console.WriteLine(
                $"Successful Responses  : {statistics.SuccessfulResponses}"
            );

            Console.WriteLine(
                $"Redirection Responses : {statistics.RedirectionResponses}"
            );

            Console.WriteLine(
                $"Client-Side Errors    : {statistics.ClientSideErrors}"
            );

            Console.WriteLine(
                $"Server-Side Errors    : {statistics.ServerSideErrors}"
            );
        }

        // Get Request URL
        private string GetRequestUrl(int statusCode)
        {
            return statusCode switch
            {
                200 => "/api/profile",
                201 => "/api/register",
                202 => "/api/orders",
                204 => "/api/logout",

                301 or 302 or 303 or 307 or 308 =>
                    "/api/v1/profile",

                304 => "/api/profile",

                400 => "/api/register",
                401 => "/api/login",
                403 => "/api/admin/dashboard",
                404 => "/api/resource/999",
                405 => "/api/resource",
                408 => "/api/payment",
                409 => "/api/register",
                422 => "/api/register",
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
