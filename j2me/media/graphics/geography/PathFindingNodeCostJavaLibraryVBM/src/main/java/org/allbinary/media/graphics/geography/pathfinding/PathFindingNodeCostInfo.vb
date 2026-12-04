' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

'
' AllBinary Open License Version 1
' Copyright (c) 2006 AllBinary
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

    Public Class PathFindingNodeCostInfo
        Implements Comparable
        Public f_pathFindingNodeCostInfoData As PathFindingNodeCostInfoData
        Public f_costFromStartP As Long
        Public f_costToEndP As Long
        Public f_totalCostP As Long

        Private Sub jfields_PathFindingNodeCostInfo()
            Me.f_pathFindingNodeCostInfoData = PathFindingNodeCostInfoData.getInstance()
        End Sub
    

        Public Sub New(ByVal costFromStart As Long, ByVal costToGoal As Long)
            Me.jfields_PathFindingNodeCostInfo()
        Me.f_costFromStartP = costFromStart
        Me.f_costToEndP = costToGoal
        Me.setCalculatedTotalCost()
        End Sub
    

        Public Overridable Overloads Sub setCostToEnd(ByVal costToEnd As Long)
        Me.f_costToEndP = costToEnd
        End Sub
    

        Public Overridable Overloads Sub setTotalCost(ByVal totalCost As Long)
        Me.f_totalCostP = totalCost
        End Sub
    

        Public Overridable Overloads Sub setCalculatedTotalCost()
        Me.f_totalCostP = Me.f_costFromStartP + Me.f_costToEndP
        If Me.f_totalCostP > Me.f_pathFindingNodeCostInfoData.f_MAX_NODE_COST Then
            Throw JR.toThrow(New JException("Max Cost Exceeded"))
        End If
        End Sub
    

        Public Overridable Overloads Sub setCostFromStart(ByVal cost As Long)
        Me.f_costFromStartP = cost
        End Sub
    

        Public Overridable Overloads Sub addCostFromStart(ByVal cost As Long)
        Me.f_costFromStartP = Me.f_costFromStartP + cost
        End Sub
    

        Public Overridable Overloads Function compareTo(ByVal pathFindingNodeCostInfo_ As PathFindingNodeCostInfo) As Integer
        If Me.f_totalCostP < pathFindingNodeCostInfo_.f_totalCostP Then
            Return -1
        ElseIf Me.f_totalCostP > pathFindingNodeCostInfo_.f_totalCostP Then
            Return 1
        End If
        Return 0
        End Function
    

        Public Overrides Function ToString() As String
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(JR.getClass(Me))
        stringBuffer.append(CommonLabels.getInstance().f_COLON_SEP)
        stringBuffer.append("CostFromStart: ")
        stringBuffer.appendlong(Me.f_costFromStartP)
        stringBuffer.append(" CostToEnd: ")
        stringBuffer.appendlong(Me.f_costToEndP)
        stringBuffer.append(" TotalCost: ")
        stringBuffer.appendlong(Me.f_totalCostP)
        Return JR.toString(stringBuffer)
        End Function

        Private Function jimpl_Comparable_compareTo_1(ByVal jp0 As Object) As Integer Implements Comparable.compareTo
            Return Me.compareTo(jp0)
        End Function
    End Class

End Namespace

