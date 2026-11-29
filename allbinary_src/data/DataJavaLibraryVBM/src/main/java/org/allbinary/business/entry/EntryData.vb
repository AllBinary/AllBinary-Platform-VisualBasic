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

    Public Class EntryData
        Public f_ID As String
        Public f_ENCRYPTION As String
        Public f_TIMECREATED As String
        Public f_LASTMODIFIED As String
        Public f_DEFAULT As String
        Public f_SPECIAL As String
        Public f_ENABLE As String
        Public f_YES As String
        Public f_NO As String
        Public Shared f_instance As EntryData

        Shared Sub New()
            EntryData.f_instance = New EntryData()
        End Sub

        Private Sub jfields_EntryData()
            Me.f_ID = "ENTRY_ID"
            Me.f_ENCRYPTION = "ENTRY_ENCRYPTION"
            Me.f_TIMECREATED = "ENTRY_TIMECREATED"
            Me.f_LASTMODIFIED = "ENTRY_LASTMODIFIED"
            Me.f_DEFAULT = "ENTRY_DEFAULT"
            Me.f_SPECIAL = "ENTRY_SPECIAL"
            Me.f_ENABLE = "ENTRY_ENABLE"
            Me.f_YES = "Yes"
            Me.f_NO = "No"
        End Sub
    

        Public Shared Overloads Function getInstance() As EntryData
        Return EntryData.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_EntryData()
        End Sub
    End Class

End Namespace

