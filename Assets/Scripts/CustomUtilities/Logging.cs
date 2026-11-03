using System;
using System.Collections;
using UnityEngine;
using System.Runtime.CompilerServices;
using Object = UnityEngine.Object;

namespace CustomUtility
{
    public static class Logging
    {
        private static Action LoggingMethods;

        static Logging()
        {
            
        }
        #region Public Functions
        
        /// <summary>
        /// Creates a message in the Unity console regarding <see cref="NullReferenceException"/> error with a variable / function / other.
        /// For now to send the name of the variable, users have to type the name of the variable / function manually.
        /// Users can circumvent this by using the 'nameof()' function to send the string name of a variable, function,
        /// class or more. This is to be replaced with the attribute [CallerArgumentExpression] in future .NET SDKS. 
        /// </summary>
        /// <param name="errorObjectName">Variable that has some sort of error</param>
        /// <param name="parentObject">The GameObject / UnityEngine.Object that contains
        /// this variable. Parameter can be left null</param>
        /// <param name="severity">How severe is the error encountered?</param>
        /// <param name="extraLoggingFunction">Function that can be sent
        /// if the user wants extra logging capability or other. This parameter can be left null</param>
        public static void LogNullReferenceError(string errorObjectName = "object",ErrorSeverity severity = ErrorSeverity.None,
            Object parentObject = null, Action extraLoggingFunction = null)
        {
#if UNITY_EDITOR
            StandardLoggingOutPut(errorObjectName, severity, ErrorSubject.Reference, parentObject, extraLoggingFunction);
#endif
            return;
        }

        /// <summary>
        /// Creates a message in the Unity console regarding the destruction of a Singleton class.
        /// For now to send the name of the variable, users have to type the name of the class.
        /// Users can circumvent this by using the 'nameof()' function to send the string name of a variable, function,
        /// class or more. This is to be replaced with the attribute [CallerArgumentExpression] in future .NET SDKS. 
        /// </summary>
        /// <param name="errorObjectName">Variable from where the error originated</param>
        /// <param name="parentObject">The GameObject / UnityEngine.Object that contains
        /// this variable. Parameter can be left null</param>
        /// <param name="severity">How severe is the error encountered?</param>
        /// <param name="extraLoggingFunction">Function that can be sent
        /// if the user wants extra logging capability or other. Parameter can be left null</param>
        public static void LogSingletonError(string errorObjectName = "object",ErrorSeverity severity = ErrorSeverity.None,
            Object parentObject = null, Action extraLoggingFunction = null)
        {
#if UNITY_EDITOR
            StandardLoggingOutPut(errorObjectName, severity, ErrorSubject.Singleton, parentObject, extraLoggingFunction);
#endif
            return;
        }

        /// <summary>
        /// Creates a message in the Unity console regarding a variable having a higher than expected value.
        /// For now to send the name of the variable, users have to type the name of the variable.
        /// Users can circumvent this by using the 'nameof()' function to send the string name of a variable, function,
        /// class or more. This is to be replaced with the attribute [CallerArgumentExpression] in future .NET SDKS.
        /// This function is intended to be used on primitive datatypes such as int, float, long e.t.c 
        /// </summary>
        /// <param name="errorObjectName">Variable with the higher than expected value</param>
        /// <param name="parentObject">The GameObject / UnityEngine.Object that contains
        /// this variable. Parameter can be left null</param>
        /// <param name="severity">How severe is the error encountered?</param>
        /// <param name="extraLoggingFunction">Function that can be sent
        /// if the user wants extra logging capability or other. Parameter can be left null</param>
        public static void LogPrimitiveHighValueError(string errorObjectName = "object",ErrorSeverity severity = ErrorSeverity.None,
            Object parentObject = null, Action extraLoggingFunction = null)
        {
#if UNITY_EDITOR
            StandardLoggingOutPut(errorObjectName, severity, ErrorSubject.PrimitivesHighValue, parentObject, extraLoggingFunction);
#endif
            return;
        }

        /// <summary>
        /// Creates a message in the Unity console regarding a variable having a lower than expected value.
        /// For now to send the name of the variable, users have to type the name of the variable.
        /// Users can circumvent this by using the 'nameof()' function to send the string name of a variable, function,
        /// class or more. This is to be replaced with the attribute [CallerArgumentExpression] in future .NET SDKS.
        /// This function is intended to be used on primitive datatypes such as int, float, long e.t.c 
        /// </summary>
        /// <param name="errorObjectName">Variable with the lower than expected value</param>
        /// <param name="parentObject">The GameObject / UnityEngine.Object that contains
        /// this variable. Parameter can be left null</param>
        /// <param name="severity">How severe is the error encountered?</param>
        /// <param name="extraLoggingFunction">Function that can be sent
        /// if the user wants extra logging capability or other</param>
        public static void LogPrimitiveLowValueError(string errorObjectName = "object",ErrorSeverity severity = ErrorSeverity.None,
            Object parentObject = null, Action extraLoggingFunction = null)
        {
#if UNITY_EDITOR
            StandardLoggingOutPut(errorObjectName, severity, ErrorSubject.PrimitivesLowValue, parentObject, extraLoggingFunction);
#endif
            return;
        }

        /// <summary>
        /// Creates a message in the Unity console regarding a variable having a strange value.
        /// For now to send the name of the variable, users have to type the name of the variable.
        /// Users can circumvent this by using the 'nameof()' function to send the string name of a variable, function,
        /// class or more. This is to be replaced with the attribute [CallerArgumentExpression] in the future .NET SDKS.
        /// This function is intended to be used on primitive datatypes such as int, float, long e.t.c  
        /// </summary>
        /// <param name="errorObjectName">Variable with the strange value</param>
        /// <param name="parentObject">The GameObject / UnityEngine.Object that contains
        /// this variable Parameter can be left null</param>
        /// <param name="severity">How severe is the error encountered?</param>
        /// <param name="extraLoggingFunction">Function that can be sent
        /// if the user wants extra logging capability or other. Parameter can be left null</param>
        public static void LogPrimitiveOddValueError(string errorObjectName = "object",ErrorSeverity severity = ErrorSeverity.None,
            Object parentObject = null, Action extraLoggingFunction = null)
        {
#if UNITY_EDITOR
            StandardLoggingOutPut(errorObjectName, severity, ErrorSubject.PrimitivesOddValue, parentObject, extraLoggingFunction);
#endif
            return;
        }
        
        /// <summary>
        /// Creates a message in the Unity console regarding <see cref="IndexOutOfRangeException"/> error with a collection.
        /// For now to send the name of the variable, users have to type the name of the collection.
        /// Users can circumvent this by using the 'nameof()' function to send the string name of a variable, function,
        /// class or more. This is to be replaced with the attribute [CallerArgumentExpression] in future .NET SDKS. 
        /// </summary>
        /// <param name="errorObjectName">Variable containing an empty collection</param>
        /// <param name="parentObject">The GameObject / UnityEngine.Object that contains
        /// this variable. Parameter can be left null</param>
        /// <param name="severity">How severe is the error encountered?</param>
        /// <param name="extraLoggingFunction">Function that can be sent
        /// if the user wants extra logging capability or other. Parameter can be left null</param>
        public static void LogEmptyCollectionError(string errorObjectName = "object",ErrorSeverity severity = ErrorSeverity.None,
            Object parentObject = null, Action extraLoggingFunction = null)
        {
#if UNITY_EDITOR
            StandardLoggingOutPut(errorObjectName, severity, ErrorSubject.EmptyCollection, parentObject, extraLoggingFunction);
#endif
            return;
        }

        /// <summary>
        /// Creates a message in the Unity console regarding a general error with a variable / function / other.
        /// For now to send the name of the variable, users have to type the name of the variable / function.
        /// Users can circumvent this by using the 'nameof()' function to send the string name of a variable, function,
        /// class or more. This is to be replaced with the attribute [CallerArgumentExpression] in the future .NET SDKS. 
        /// </summary>
        /// <param name="errorObjectName">Variable that has some sort of error</param>
        /// <param name="parentObject">The GameObject / UnityEngine.Object that contains
        /// this variable. Parameter can be left null</param>
        /// <param name="severity">How severe is the error encountered?</param>
        /// <param name="extraLoggingFunction">Function that can be sent
        /// if the user wants extra logging capability or other. Parameter can be left null</param>
        public static void LogUnknownError(string errorObjectName = "object",ErrorSeverity severity = ErrorSeverity.None,
            Object parentObject = null, Action extraLoggingFunction = null)
        {
#if UNITY_EDITOR
            StandardLoggingOutPut(errorObjectName, severity, ErrorSubject.UnknownError, parentObject, extraLoggingFunction);
#endif
            return;
        }
        
        /// <summary>
        /// Creates a message in the Unity console according to a specified format.
        /// Useful when users when to log information according to some naming / writing convention.
        /// </summary>
        /// <param name="message">The string the user wants to log alongside extra formatting</param>
        /// <param name="severity">How severe is the message?</param>
        /// <param name="parentObject">From what GameObject / Unity.Object did this message originate from?</param>
        public static void LogRegularStringMessage(string message, ErrorSeverity severity = ErrorSeverity.None, Object parentObject = null)
        {
#if UNITY_EDITOR
            LogStandardStringMessageSwitch(message, severity, parentObject);
#endif
            return;
        }
        
        /// <summary>
        /// Returns the error string of a weak error subject
        /// </summary>
        /// <param name="errorObjectName">Name of object that caused an error</param>
        /// <param name="error">What kind of error occured?</param>
        public static string StandardStringMessageWeak(string errorObjectName, ErrorSubject error)
        {
            switch (error)
            {
                case ErrorSubject.Singleton:
                    return $"Object ''{errorObjectName}'' was destroyed because a different object of the same type already exists in memory";
                case ErrorSubject.Reference:
                    return $"Reference: ''{errorObjectName}'' is null. This reference can be left null";
                case ErrorSubject.PrimitivesHighValue:
                    return $"value of: ''{errorObjectName}'' is too high. Consider lowering the value";
                case ErrorSubject.PrimitivesLowValue:
                    return $"value of: ''{errorObjectName}'' is too low. Consider increasing the value";
                case ErrorSubject.PrimitivesOddValue:
                    return $"value of: ''{errorObjectName}'' was unexpected. Consider changing the value";
                case ErrorSubject.EmptyCollection:
                    return $"Collection: ''{errorObjectName}'' is empty. This collection can be left empty";
                case ErrorSubject.UnknownError:
                    return $"Unknown Error: ''{errorObjectName}''";
                default:
                    return $"The origin of this error is unknown";
            }
        }
        
        /// <summary>
        /// Returns string representation of a 'warning' error message
        /// </summary>
        /// <param name="errorObjectName">Name of object that caused an error</param>
        /// <param name="error">What kind of error occured?</param>
        public static string StandardStringMessageWarning(string errorObjectName,
            ErrorSubject error = ErrorSubject.Reference)
        {
            switch (error)
            {
                case ErrorSubject.Singleton:
                    return $"Object ''{errorObjectName}'' was destroyed because a different object" +
                           " of the same type already exists in memory";
                case ErrorSubject.Reference:
                    return $"Reference: '{errorObjectName}' is null. Please fill this reference";
                case ErrorSubject.PrimitivesHighValue:
                    return $"value of: '{errorObjectName}' is too high. This value should be lowered";
                case ErrorSubject.PrimitivesLowValue:
                    return $"value of: '{errorObjectName}' is too low. This value should be increased";
                case ErrorSubject.PrimitivesOddValue:
                    return $"value of: '{errorObjectName}' was unexpected. This value should be changed to something else";
                case ErrorSubject.EmptyCollection:
                    return $"Collection: '{errorObjectName}' is empty. This collection should not be left empty";
                case ErrorSubject.UnknownError:
                    return $"Unknown Error: '{errorObjectName}'. This error should be investigated";
                default:
                    return "The origin of this error is unknown. This error should be investigated";
            }
        }
        
        /// <summary>
        /// Returns string representation of an 'Error' error message
        /// </summary>
        /// <param name="errorObjectName">Name of object that caused an error</param>
        /// <param name="error">What kind of error occured?</param>
        public static string StandardStringMessageError(string errorObjectName,
            ErrorSubject error = ErrorSubject.Reference)
        {
            switch (error)
            {
                case ErrorSubject.Singleton:
                    return $"***Object: '{errorObjectName}' was destroyed because a different object" +
                           $" of the same type already exists in memory!***";
                case ErrorSubject.Reference:
                    return $"***Reference: '{errorObjectName}' is null. This reference needs to be filled!***";
                case ErrorSubject.PrimitivesHighValue:
                    return $"***Value of: '{errorObjectName}' is too high. This value MUST be lowered!***";
                case ErrorSubject.PrimitivesLowValue:
                    return $"***Value of: '{errorObjectName}' is too low. This value MUST be increased!***";
                case ErrorSubject.PrimitivesOddValue:
                    return $"***Value of: '{errorObjectName}' was unexpected. This value MUST be changed to something else!***";
                case ErrorSubject.EmptyCollection:
                    return $"***Collection: '{errorObjectName}' is empty. This collection MUST NOT be empty!***";
                case ErrorSubject.UnknownError:
                    return $"***Unknown Error: '{errorObjectName}'. The cause of this error MUST be investigated!***";
                default:
                    return $"***The origin of this error is unknown. The cause of this error Must be investigated!***";
            }   
        }
        
                /// <summary>
        /// Returns string representation of a 'PivotalError' error message
        /// </summary>
        /// <param name="errorObjectName">Name of object that caused an error</param>
        /// <param name="error">What kind of error occured?</param>
        public static string StandardStringMessagePivotalError(string errorObjectName, ErrorSubject error = ErrorSubject.Reference)
        {
            switch (error)
            {
                case ErrorSubject.Singleton:
                    return $"****Object: '{errorObjectName}' was destroyed because a different object" +
                           $" of the same type already exists in memory!****";
                case ErrorSubject.Reference:
                    return $"****Object '{errorObjectName}' is null. This reference was expected" +
                           $" to be part of the scene but wasn't found. Ensure that said " +
                           $"reference / component is present in the current scene!'***";
                case ErrorSubject.PrimitivesHighValue:
                    return $"****Value of: '{errorObjectName}' is too high. This value MUST be lowered" +
                           $" inorder to ensure that things function normally!****";
                case ErrorSubject.PrimitivesLowValue:
                    return $"****Value of: '{errorObjectName}' it too low. This value MUST be increased" +
                           $" inorder to ensure that things function normally!****";
                case ErrorSubject.PrimitivesOddValue:
                    return $"****Value of: '{errorObjectName}' was unexpected. This value MUST be changed" +
                           $" in order to ensure that things function normally!****";
                case ErrorSubject.EmptyCollection:
                    return $"****Collection: '{errorObjectName}' is empty. This collection was" +
                           $" expected to be filled. Fill this collection in order" +
                           $" to ensure that thing function normally!****";
                case ErrorSubject.UnknownError:
                    return $"****Unknown Error: '{errorObjectName}'. The cause of" +
                           $" this error MUST be investigated!****";
                default:
                    return $"****The origin of this error is unknown. The cause of" +
                           $" this error Must be investigated!****";
            }
        }
                
        /// <summary>
        /// Returns string representation of a 'FatalError' error message
        /// </summary>
        /// <param name="errorObjectName">Name of object that caused an error</param>
        /// <param name="error">What kind of error occured?</param>
        public static string StandardStringMessageFatalError(string errorObjectName,
            ErrorSubject error = ErrorSubject.Reference)
        {
            const string ending = "Building the game will result in catastrophic errors. DO NOT BUILD";
            switch (error)
            {
                case ErrorSubject.Singleton:
                    return $"*****Object: {errorObjectName} was DESTROYED because ONLY ONE can exist in the scene. {ending}*****";
                case ErrorSubject.Reference:
                    return $"*****Object '{errorObjectName}' is null. This reference MUST" +
                           $"be part of the scene. Ensure that said " +
                           $"reference / component is present in the current scene. {ending}*****";
                case ErrorSubject.PrimitivesHighValue:
                    return $"*****Value of: '{errorObjectName}' is too high. This value MUST be lowered" +
                           $" inorder to ensure that things function normally. {ending}*****";
                case ErrorSubject.PrimitivesLowValue:
                    return $"*****Value of: '{errorObjectName}' it too low. This value MUST be increased" +
                           $" inorder to ensure that things function normally. {ending} *****";
                case ErrorSubject.PrimitivesOddValue:
                    return $"*****Value of: '{errorObjectName}' was unexpected. This value MUST be changed" +
                           $" in order to ensure that things function normally. {ending}*****";
                case ErrorSubject.EmptyCollection:
                    return $"*****Collection: '{errorObjectName}' is empty. This collection was" +
                           $" expected to be filled. Fill this collection in order" +
                           $" to ensure that thing function normally. {ending}*****";
                case ErrorSubject.UnknownError:
                    return $"*****Unknown Error: '{errorObjectName}'. The cause of" +
                           $" this error MUST be investigated. {ending}*****";
                default:
                    return $"*****The origin of this error is unknown. The cause of" +
                           $" this error Must be investigated. {ending}*****";
            }
        }

        /// <summary>
        /// Standardized error logging format to be used for anything logging related.
        /// </summary>
        /// <param name="message">Message to be inputted into the format</param>
        /// <param name="severity">How severe is a given error?</param>
        /// <returns>String representation of error</returns>
        public static string StandardStandardMessageFormat(string message, ErrorSeverity severity)
        {
            switch (severity)
            {
                case ErrorSeverity.None:
                    return $"{message}";
                case ErrorSeverity.Warning:
                    return $"Warning {message}";
                case ErrorSeverity.Error:
                    return $"***Error! {message}***";
                case ErrorSeverity.ScenePivotal:
                    return $"**** Pivotal Error! {message} ****";
                case ErrorSeverity.FatalError:
                    return $"***** Fatal Error!!! {message} *****";
                default:
                    return "Unknown error";
            }
        }


         /// <summary>
         /// String representation for all defined errors and error types. Expected to be used for unit tests but could also be used in projects.
         /// </summary>
         /// <param name="errorObjectName">Name of object that caused an error</param>
         /// <param name="error">What kind of error occured?</param>
         /// <param name="severity">How severe is the error encountered?</param>
        public static string AllErrorSubjectSeverityStrings(string errorObjectName,
            ErrorSubject error = ErrorSubject.Reference, ErrorSeverity severity = ErrorSeverity.None)
        {
            switch (severity)
            {
                case ErrorSeverity.None:
                    return StandardStringMessageWeak(errorObjectName, error);
                case ErrorSeverity.Warning:
                    return StandardStringMessageWarning(errorObjectName, error);
                case ErrorSeverity.Error:
                    return StandardStringMessageError(errorObjectName, error);
                case ErrorSeverity.ScenePivotal:
                    return StandardStringMessagePivotalError(errorObjectName, error);
                case ErrorSeverity.FatalError:
                    return StandardStringMessageFatalError(errorObjectName, error);
                default:
                    return $"Severity: {severity.ToString()} could not be found???";
            }
        }
        #endregion

        #region Private Functions

        /// <summary>
        /// Method Containing standard responses to parameters defined in method signature. Logs a standardized message
        /// in the unity console hinting at the fact that said error is not serious
        /// </summary>
        /// <param name="errorObjectName">Name of object that caused an error</param>
        /// <param name="error">What kind of error occured?</param>
        /// <param name="parentObject">UnityEngine.Object where this error occured. Consider providing a reference to simplify debugging</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static void LogStandardStringMessageWeak(string errorObjectName, ErrorSubject error = ErrorSubject.Reference, Object parentObject = null)
        {
            Debug.Log(StandardStringMessageWeak(errorObjectName, error), parentObject);
        }
        
        /// <summary>
        /// Method Containing standard responses to parameters defined in method signature. Logs a standardized message
        /// in the unity console hinting at the fact that said error can cause issues
        /// </summary>
        /// <param name="errorObjectName">Name of object that caused an error</param>
        /// <param name="error">What kind of error occured?</param>
        /// <param name="parentObject">UnityEngine.Object where this error occured. Consider providing a reference to simplify debugging</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static void LogWarningStandardStringMessage(string errorObjectName, ErrorSubject error = ErrorSubject.Reference, Object parentObject = null)
        {
            Debug.LogWarning(StandardStringMessageWarning(errorObjectName, error), parentObject);
        }
        
        /// <summary>
        /// Method Containing standard responses to parameters defined in method signature. Logs a standardized message
        /// in the unity console hinting at the fact that said error can cause considerable issues
        /// </summary>
        /// <param name="errorObjectName">Name of object that caused an error</param>
        /// <param name="error">What kind of error occured?</param>
        /// <param name="parentObject">UnityEngine.Object where this error occured. Consider providing a reference to simplify debugging</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static void LogErrorStandardStringMessage(string errorObjectName, ErrorSubject error = ErrorSubject.Reference, Object parentObject = null)
        {
            Debug.LogError(StandardStringMessageError(errorObjectName, error), parentObject);
        }

        /// <summary>
        /// Method Containing standard responses to parameters defined in method signature. Logs a standardized message
        /// in the unity console hinting at the fact that said error can cause very serious issues
        /// </summary>
        /// <param name="errorObjectName">Name of object that caused an error</param>
        /// <param name="error">What kind of error occured?</param>
        /// <param name="parentObject">UnityEngine.Object where this error occured. Consider providing a reference to simplify debugging</param>
        private static void LogPivotalStringMessage(string errorObjectName, ErrorSubject error,
            Object parentObject = null)
        {
            Debug.LogError(StandardStringMessagePivotalError(errorObjectName, error), parentObject);
        }

        /// <summary>
        /// Method Containing standard responses to parameters defined in method signature. Logs a standardized message
        /// in the unity console hinting at the fact that said error should cause the finished build to not run at all!
        /// </summary>
        /// <param name="errorObjectName">Name of object that caused an error</param>
        /// <param name="error">What kind of error occured?</param>
        /// <param name="parentObject">UnityEngine.Object where this error occured. Consider providing a reference to simplify debugging</param>
        private static void LogFatalErrorStringMessage(string errorObjectName, ErrorSubject error,
            Object parentObject = null)
        {
            Debug.LogError(StandardStringMessageFatalError(errorObjectName, error), parentObject);
        }

        /// <summary>
        /// Standard design of a switch case designed to forward responsibility to appropriate functions handling specified severity
        /// </summary>
        /// <param name="severity">How severe is the issue encountered?</param>
        /// <param name="errorObjectName">Name of the object / reference that caused the error</param>
        /// <param name="error">What was the type of error that was caused</param>
        /// <param name="parentObject">UnityEngine.Object where the error occured. Include to make debugging easier</param>
        private static void StandardSwitch(ErrorSeverity severity, string errorObjectName, ErrorSubject error, Object parentObject = null)
        {
            switch (severity)
            {
                case ErrorSeverity.None:
                    LogStandardStringMessageWeak(errorObjectName, error, parentObject);
                    break;
                case ErrorSeverity.Warning:
                    LogWarningStandardStringMessage(errorObjectName, error, parentObject);
                    break;
                case ErrorSeverity.Error:
                    LogErrorStandardStringMessage(errorObjectName, error, parentObject);
                    break;
                case ErrorSeverity.ScenePivotal:
                    LogPivotalStringMessage(errorObjectName, error, parentObject);
                    break;
                case ErrorSeverity.FatalError:
                    LogFatalErrorStringMessage(errorObjectName, error, parentObject);
                    HandleBuildFailures();
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(severity), severity, null);
            }
        }
        
        /// <summary>
        /// Forwards responsibility to other function to log error
        /// </summary>
        /// <param name="severity">How severe is the issue encountered?</param>
        /// <param name="errorObjectName">Name of the object / reference that caused the error</param>
        /// <param name="subject">What was the type of error that was caused</param>
        /// <param name="parentObject">UnityEngine.Object where the error occured. Include to make debugging easier</param>
        /// <param name="extraLoggingFunction">Extra function to be passed in if needed. Completely optional</param>
        private static void StandardLoggingOutPut(string errorObjectName, ErrorSeverity severity = ErrorSeverity.None, ErrorSubject subject = ErrorSubject.Reference,
            Object parentObject = null, Action extraLoggingFunction = null)
        {
            StandardSwitch(severity, errorObjectName, subject, parentObject);
            extraLoggingFunction?.Invoke();
        }

        /// <summary>
        /// Handles output for a standardized logging format. To be used when user wants
        /// to display information in the Unity terminal in a standardized manner
        /// </summary>
        /// <param name="message">Message to be output alongside other formating</param>
        /// <param name="severity">How severe is the message the user wants to convey</param>
        /// <param name="parentObject">Where does this message come from? E.g. what GameObject? Parameter can be left null</param>
        private static void LogStandardStringMessageSwitch(string message, ErrorSeverity severity = ErrorSeverity.None,
            Object parentObject = null)
        {
            string output = StandardStandardMessageFormat(message, severity);
            switch (severity)
            {
                case ErrorSeverity.None:
                    Debug.Log(output, parentObject);                 
                    break;
                case ErrorSeverity.Warning:
                    Debug.LogWarning(output, parentObject);
                    break;
                case ErrorSeverity.Error:
                case ErrorSeverity.ScenePivotal:
                case ErrorSeverity.FatalError:
                    Debug.LogError(output, parentObject);
                    HandleBuildFailures();
                    break;
                default:
                    // I don't know what this means kind of
                    throw new ArgumentOutOfRangeException(nameof(severity), severity, null);
            }
        }

        /// <summary>
        /// Handles quiting application is and logging message explaining what needs to be fixed vaguely.
        /// </summary>
        private static void HandleBuildFailures()
        {
            Application.Quit((int)ExitCodes.UndefinedError);
        }
        #endregion
    }

}