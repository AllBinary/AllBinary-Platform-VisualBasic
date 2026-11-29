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

    Public Class WebAppUrlGlobals
        Inherits UrlGlobalsInterface
        Public f_path As String
        Public f_isWebappPathSet As Boolean

        Public Sub New()
            Me.jfields_WebAppUrlGlobals()
        End Sub

        Private Sub jfields_WebAppUrlGlobals()
            Me.f_isWebappPathSet = False
        End Sub
    

        Public Overloads Overrides Function isTestingMode() As Boolean
        Return InitInfo.getInstance().isTesting()
        End Function
    

        Public Overloads Overrides Function getWebappPath() As String
        Return Me.f_path
        End Function
    

        Public Overridable Overloads Sub setWebappPath(ByVal path As String)
        path = path
        Me.f_isWebappPathSet = True
        End Sub
    

        Public Overloads Overrides Function getTestHtmlPath() As String
        Return InitInfo.getInstance().getTestHtmlPath()
        End Function
    

        Public Overloads Overrides Function getMainPath() As String
        Dim mainPath As String = InitInfo.getInstance().getMainPath()
        If Not (StringValidationUtil.getInstance().isEmpty(mainPath)) Then
            Return mainPath
        ElseIf Me.f_isWebappPathSet Then
            Return Me.getWebappPath()
        Else
            Throw JR.toThrow(New JException("Webapp Path is not set"))
        End If
        End Function
    End Class

End Namespace

