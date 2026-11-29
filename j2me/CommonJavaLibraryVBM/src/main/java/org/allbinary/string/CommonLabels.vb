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

    Public Class CommonLabels
        Public f_WIDTH_LABEL As String
        Public f_HEIGHT_LABEL As String
        Public f_END_LABEL As String
        Public f_TOTAL_LABEL As String
        Public f_INDEX_LABEL As String
        Public f_START_LABEL As String
        Public f_COMMAND_LABEL As String
        Public f_NAME_LABEL As String
        Public f_START As String
        Public f_ELAPSED As String
        Public f_CURRENT As String
        Public f_NEXT As String
        Public f_ITEM_LABEL As String
        Public f_RESULT_ As String
        Public f_COLON_SEP As String
        Public Shared f_instance As CommonLabels

        Shared Sub New()
            CommonLabels.f_instance = New CommonLabels()
        End Sub

        Public Sub New()
            Me.jfields_CommonLabels()
        End Sub

        Private Sub jfields_CommonLabels()
            Me.f_WIDTH_LABEL = " Width: "
            Me.f_HEIGHT_LABEL = " Height: "
            Me.f_END_LABEL = "End: "
            Me.f_TOTAL_LABEL = "Total: "
            Me.f_INDEX_LABEL = "index: "
            Me.f_START_LABEL = "Start: "
            Me.f_COMMAND_LABEL = "Command: "
            Me.f_NAME_LABEL = "Name: "
            Me.f_START = Me.f_START_LABEL
            Me.f_ELAPSED = " Elapsed: "
            Me.f_CURRENT = " Current: "
            Me.f_NEXT = "Next"
            Me.f_ITEM_LABEL = "Item: "
            Me.f_RESULT_ = "Result: "
            Me.f_COLON_SEP = ": "
        End Sub
    

        Public Shared Overloads Function getInstance() As CommonLabels
        Return CommonLabels.f_instance
        End Function
    End Class

End Namespace

