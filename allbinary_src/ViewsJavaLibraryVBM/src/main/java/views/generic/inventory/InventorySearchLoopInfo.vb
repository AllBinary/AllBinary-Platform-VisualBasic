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

    Public Class InventorySearchLoopInfo
        Public f_lastPage As Integer
        Public f_currentPage As Integer
        Public f_numberOfResultsOnCurrentPage As Integer
        Public f_numberOfResults As Integer
        Public f_CURRENT As String
        Public f_NUM As String
        Public f_LAST As String

        Public Sub New()
            Me.jfields_InventorySearchLoopInfo()
        End Sub

        Private Sub jfields_InventorySearchLoopInfo()
            Me.f_lastPage = -1
            Me.f_currentPage = -1
            Me.f_numberOfResultsOnCurrentPage = 0
            Me.f_numberOfResults = 0
            Me.f_CURRENT = "current: "
            Me.f_NUM = " num: "
            Me.f_LAST = " last: "
        End Sub
    

        Public Overrides Function ToString() As String
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(Me.f_CURRENT)
        stringBuffer.appendint(Me.f_currentPage)
        stringBuffer.append(Me.f_NUM)
        stringBuffer.appendint(Me.f_numberOfResults)
        stringBuffer.append(Me.f_LAST)
        stringBuffer.appendint(Me.f_lastPage)
        Return JR.toString(stringBuffer)
        End Function
    End Class

End Namespace

