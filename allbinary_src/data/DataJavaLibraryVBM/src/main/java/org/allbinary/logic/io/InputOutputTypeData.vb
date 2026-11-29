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

    Public Class InputOutputTypeData
        Public f_NAME As String
        Public f_FILE As String
        Public f_RESPONSE As String
        Public f_DB As String
        Public f_JSP As String
        Public f_JSP_FRAGMENT As String
        Public f_PHP As String
        Public f_ASP As String
        Public f_PL As String
        Public f_DEFAULT As String
        Public f_DEFAULT_FRAGMENT As String
        Public Shared f_instance As InputOutputTypeData

        Shared Sub New()
            InputOutputTypeData.f_instance = New InputOutputTypeData()
        End Sub

        Private Sub jfields_InputOutputTypeData()
            Me.f_NAME = "INPUT_OUTPUT_TYPE_NAME"
            Me.f_FILE = "INPUT_OUTPUT_TYPE_FILE"
            Me.f_RESPONSE = "INPUT_OUTPUT_TYPE_RESPONSE"
            Me.f_DB = "INPUT_OUTPUT_TYPE_DB"
            Me.f_JSP = "jsp"
            Me.f_JSP_FRAGMENT = "jspf"
            Me.f_PHP = "php"
            Me.f_ASP = "asp"
            Me.f_PL = "pl"
            Me.f_DEFAULT = Me.f_JSP
            Me.f_DEFAULT_FRAGMENT = Me.f_JSP_FRAGMENT
        End Sub
    

        Public Shared Overloads Function getInstance() As InputOutputTypeData
        Return InputOutputTypeData.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_InputOutputTypeData()
        End Sub
    End Class

End Namespace

