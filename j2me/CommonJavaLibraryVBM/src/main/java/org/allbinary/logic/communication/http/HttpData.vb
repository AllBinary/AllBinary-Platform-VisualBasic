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

    Public Class HttpData
        Public f_EQUALS As String
        Public f_PARAM_SEP As String
        Public f_URL_PARAM_SEP As String
        Public f_URL_LABEL As String
        Public Shared f_instance As HttpData

        Shared Sub New()
            HttpData.f_instance = New HttpData()
        End Sub

        Private Sub jfields_HttpData()
            Me.f_URL_LABEL = "Url: "
        End Sub
    

        Public Shared Overloads Function getInstance() As HttpData
        Return HttpData.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_HttpData()
        Dim commonSeps_ As CommonSeps = CommonSeps.getInstance()
        Me.f_EQUALS = commonSeps_.f_EQUALS
        Me.f_PARAM_SEP = commonSeps_.f_AMPERSAND
        Me.f_URL_PARAM_SEP = commonSeps_.f_QUESTION
        End Sub
    End Class

End Namespace

