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

    Public Class GeographicMapCellHistoryProgress
        Inherits GeographicMapCellHistoryProgressBase
        Public f_totalVisitedArray As Integer()
        Public f_geographicMapCellHistoryArray As GeographicMapCellHistory()

        Private Sub jfields_GeographicMapCellHistoryProgress()
            Me.f_totalVisitedArray = NullUtil.getInstance().f_NULL_INT_ARRAY
            Me.f_geographicMapCellHistoryArray = GeographicMapCellHistory.f_NULL_GEOGRPAHIC_MAP_HISTORY_ARRAY
        End Sub
    

        Public Sub New(ByVal geographicMapCellHistoryArray As GeographicMapCellHistory())
            Me.jfields_GeographicMapCellHistoryProgress()
        Me.f_geographicMapCellHistoryArray = geographicMapCellHistoryArray
        Me.init()
        End Sub
    

        Public Overloads Overrides Sub init()
        Me.f_totalVisitedArray = New Integer((Me.f_geographicMapCellHistoryArray.Length) - 1) {}
        End Sub
    

        Public Overloads Overrides Function isAnyProgress() As Boolean
        Dim isProgressing As Boolean = False
        Dim size As Integer = Me.f_geographicMapCellHistoryArray.Length
        Dim currentTotalVisited As Integer = 0
        Dim totalVisited As Integer = 0
        If True Then
        Dim index As Integer = 0
        Do While index < size
            totalVisited = Me.f_geographicMapCellHistoryArray(index).getTotalVisited()
            currentTotalVisited = Me.f_totalVisitedArray(index)
            If currentTotalVisited < totalVisited Then
                isProgressing = True
                Me.f_totalVisitedArray(index) = totalVisited
            End If
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Return isProgressing
        End Function
    End Class

End Namespace

