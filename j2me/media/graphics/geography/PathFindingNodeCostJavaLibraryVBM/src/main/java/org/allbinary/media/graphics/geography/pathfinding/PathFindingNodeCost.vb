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

    Public Class PathFindingNodeCost
        Inherits PathFindingNode
        Implements Comparable
        Public f_commonSeps As CommonSeps
        Public f_pathFindingNodeCostInfoP As PathFindingNodeCostInfo
        Public Shared f_NULL_PATH_FINDING_NODE_COST_ARRAY_ARRAY As PathFindingNodeCost()()

        Shared Sub New()
            PathFindingNodeCost.f_NULL_PATH_FINDING_NODE_COST_ARRAY_ARRAY = JR.newArray2(Of PathFindingNodeCost)(0, 0)
        End Sub

        Private Sub jfields_PathFindingNodeCost()
            Me.f_commonSeps = CommonSeps.getInstance()
        End Sub
    

        Public Sub New(ByVal parent As Object, ByVal geographicMapCellPosition_ As GeographicMapCellPosition, ByVal pathFindingNodeCostInfo_ As PathFindingNodeCostInfo)
            MyBase.New(parent, geographicMapCellPosition_)
            Me.jfields_PathFindingNodeCost()
        
        Me.f_pathFindingNodeCostInfoP = pathFindingNodeCostInfo_
        If Me.f_geographicMapCellPosition Is Nothing Then
            Throw JR.toThrow(New JException("No GeographicMapCellPosition"))
        End If
        If Me.getPathFindingNodeCostInfo() Is Nothing Then
            Throw JR.toThrow(New JException("No PathFindingNodeCostInfo"))
        End If
        End Sub
    

        Public Overridable Overloads Function getPathFindingNodeCostInfo() As PathFindingNodeCostInfo
        Return Me.f_pathFindingNodeCostInfoP
        End Function
    

        Public Overridable Overloads Sub setPathFindingNodeCostInfo(ByVal pathFindingNodeCostInfo_ As PathFindingNodeCostInfo)
        Me.f_pathFindingNodeCostInfoP = pathFindingNodeCostInfo_
        End Sub
    

        Public Overridable Overloads Function compareTo(ByVal pathFindingNodeCost_ As PathFindingNodeCost) As Integer
        Return Me.f_pathFindingNodeCostInfoP.compareTo(pathFindingNodeCost_.f_pathFindingNodeCostInfoP)
        End Function
    

        Public Overrides Function ToString() As String
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(JR.getClass(Me))
        stringBuffer.append(CommonLabels.getInstance().f_COLON_SEP)
        stringBuffer.append(JR.toString(Me.getPathFindingNodeCostInfo()))
        stringBuffer.append(" Path: ")
        stringBuffer.append(JR.toString(Me.f_geographicMapCellPosition))
        Dim pathFindingNode_ As PathFindingNode = CType(Me.f_parent, PathFindingNode)
        Do While pathFindingNode_ IsNot Nothing
            stringBuffer.append(JR.toString(pathFindingNode_.f_geographicMapCellPosition))
            stringBuffer.append(Me.f_commonSeps.f_SPACE)
            pathFindingNode_ = CType(pathFindingNode_.f_parent, PathFindingNode)
        jcontinue1:
        Loop
        jbreak1:
        Return JR.toString(stringBuffer)
        End Function

        Private Function jimpl_Comparable_compareTo_1(ByVal jp0 As Object) As Integer Implements Comparable.compareTo
            Return Me.compareTo(jp0)
        End Function
    End Class

End Namespace

