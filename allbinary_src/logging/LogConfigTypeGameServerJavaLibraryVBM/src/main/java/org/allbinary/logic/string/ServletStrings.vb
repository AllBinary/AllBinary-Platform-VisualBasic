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

    Public Class ServletStrings
        Public f_DOPOST As String
        Public f_DOGET As String
        Public f_REQUEST_EXCEPTION As String
        Public Shared f_instance As ServletStrings

        Shared Sub New()
            ServletStrings.f_instance = New ServletStrings()
        End Sub

        Public Sub New()
            Me.jfields_ServletStrings()
        End Sub

        Private Sub jfields_ServletStrings()
            Me.f_DOPOST = "doPost"
            Me.f_DOGET = "doGet"
            Me.f_REQUEST_EXCEPTION = "Request Failed"
        End Sub
    

        Public Shared Overloads Function getInstance() As ServletStrings
        Return ServletStrings.f_instance
        End Function
    End Class

End Namespace

