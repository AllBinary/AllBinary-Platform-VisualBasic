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

    Public Class AppUrlGlobals
        Inherits UrlGlobalsInterface
        Public f_path As String
        Public Shared f_NULL_APP_URL_GLOBALS As AppUrlGlobals

        Shared Sub New()
            AppUrlGlobals.f_NULL_APP_URL_GLOBALS = New AppUrlGlobals()
        End Sub

        Public Sub New()
            Me.jfields_AppUrlGlobals()
        End Sub

        Private Sub jfields_AppUrlGlobals()
            Me.f_path = StringUtil.getInstance().f_EMPTY_STRING
        End Sub
    

        Public Overloads Overrides Function isTestingMode() As Boolean
        Return False
        End Function
    

        Public Overloads Overrides Function getWebappPath() As String
        Return Me.f_path
        End Function
    

        Public Overridable Overloads Sub setWebappPath(ByVal path As String)
        Me.f_path = path
        If Not ((JString.endsWith(Me.f_path, ("" & "\" & "")) OrElse JString.endsWith(Me.f_path, "/"))) Then
            Me.f_path = JR.str(Me.f_path) & JR.str(("" & "\" & ""))
        End If
        End Sub
    

        Public Overloads Overrides Function getTestHtmlPath() As String
        Return StringUtil.getInstance().f_EMPTY_STRING
        End Function
    

        Public Overloads Overrides Function getMainPath() As String
        Return Me.f_path
        End Function
    End Class

End Namespace

