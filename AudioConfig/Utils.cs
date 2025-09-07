using MartinGC94.AudioConfig.API;
using System;
using System.ComponentModel;
using System.IO;
using System.Management.Automation;
using System.Runtime.InteropServices;
using System.Security;

namespace MartinGC94.AudioConfig
{
    internal static class Utils
    {
        public const string deviceIdPatternText = @"^{[\d|\.]+}\.{[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}}$";
        public const string deviceIdPatternWithDefaultText = @"^Default$|^{[\d|\.]+}\.{[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}}$";

        public static ErrorCategory GetErrorCategory(Exception exception)
        {
            switch (exception)
            {
                case Win32Exception nativeError:
                    switch (nativeError.NativeErrorCode)
                    {
                        case 2:
                            return ErrorCategory.ObjectNotFound;

                        case 5:
                        case 1314:
                            return ErrorCategory.PermissionDenied;

                        case 6:
                        case 50:
                            return ErrorCategory.InvalidOperation;

                        case 87:
                        case 1610:
                            return ErrorCategory.InvalidArgument;

                        case -1071241844:
                            return ErrorCategory.ResourceUnavailable;

                        case -2147467259:
                        case 31:
                            return ErrorCategory.DeviceError;

                        default:
                            return ErrorCategory.NotSpecified;
                    }

                case COMException comError:
                    switch (comError.ErrorCode)
                    {
                        case -2004287484: // AUDCLNT_E_DEVICE_INVALIDATED
                        case -2147023279: // ERROR_DEVICE_REMOVED
                        case -2004287472: // AUDCLNT_E_SERVICE_NOT_RUNNING
                            return ErrorCategory.ResourceUnavailable;

                        case -2147023728: // ERROR_NOT_FOUND
                            return ErrorCategory.ObjectNotFound;

                        default:
                            return ErrorCategory.NotSpecified;
                    }

                case ApiException apiError:
                    return GetErrorCategory(apiError.InnerException);

                case ArgumentNullException _:
                case ArgumentException _:
                    return ErrorCategory.InvalidArgument;

                case IOException _:
                case ObjectDisposedException _:
                    return ErrorCategory.ResourceUnavailable;

                case InvalidOperationException _:
                    return ErrorCategory.InvalidOperation;

                case UnauthorizedAccessException _:
                case SecurityException _:
                    return ErrorCategory.PermissionDenied;

                case InvalidCastException _:
                    return ErrorCategory.InvalidType;

                default:
                    return ErrorCategory.NotSpecified;
            }
        }
    }
}