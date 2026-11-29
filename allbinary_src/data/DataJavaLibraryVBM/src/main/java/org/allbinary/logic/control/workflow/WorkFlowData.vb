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

    Public Class WorkFlowData
        Public f_WORKFLOWS As String
        Public f_WORKFLOW As String
        Public f_NAME As String
        Public f_DATA As String
        Public Shared f_instance As WorkFlowData

        Shared Sub New()
            WorkFlowData.f_instance = New WorkFlowData()
        End Sub

        Private Sub jfields_WorkFlowData()
            Me.f_WORKFLOWS = "WORKFLOWS"
            Me.f_WORKFLOW = "WORKFLOW"
            Me.f_NAME = "WORKFLOW_NAME"
            Me.f_DATA = "WORKFLOW_DATA"
        End Sub
    

        Public Shared Overloads Function getInstance() As WorkFlowData
        Return WorkFlowData.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_WorkFlowData()
        End Sub
    End Class

End Namespace

