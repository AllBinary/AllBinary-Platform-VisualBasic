' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

'
' AllBinary Open License Version 1
' Copyright (c) 2011 AllBinary
' 
' By agreeing to this license you and any business entity you represent are
' legally bound to the AllBinary Open License Version 1 legal agreement.
' 
' You may obtain the AllBinary Open License Version 1 legal agreement from
' AllBinary or the root directory of AllBinary's AllBinary Platform repository.
' 
' Created By: Travis Berthelot
'  
Namespace AllBinary

    Public Class URLGLOBALS
        Public Shared f_urlGlobalsInterface As UrlGlobalsInterface

        Shared Sub New()
            URLGLOBALS.f_urlGlobalsInterface = AppUrlGlobals.f_NULL_APP_URL_GLOBALS
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Sub init(ByVal urlGlobalsInterface_ As UrlGlobalsInterface)
        URLGLOBALS.f_urlGlobalsInterface = urlGlobalsInterface_
        End Sub
    

        Public Shared Overloads Function isTestingMode() As Boolean
        Return URLGLOBALS.f_urlGlobalsInterface.isTestingMode()
        End Function
    

        Public Shared Overloads Function getWebappPath() As String
        Return URLGLOBALS.f_urlGlobalsInterface.getWebappPath()
        End Function
    

        Public Shared Overloads Function getTestHtmlPath() As String
        Return URLGLOBALS.f_urlGlobalsInterface.getTestHtmlPath()
        End Function
    

        Public Shared Overloads Function getMainPath() As String
        Return URLGLOBALS.f_urlGlobalsInterface.getMainPath()
        End Function
    End Class

End Namespace

