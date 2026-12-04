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

    Public Class BasePathFinderGraphVisitor
        Inherits PathFinderGraphVisitorBase
        Public f_geographicMapInterface As BasicGeographicMap
        Public f_edgeMinimum As Integer
        Public f_minPathWeight As Integer
        Public f_maxPathWeight As Integer
    

        Public Sub New(ByVal geographicMapInterface_ As BasicGeographicMap, ByVal edgeMinimum As Integer, ByVal minPathWeight As Integer, ByVal maxPathWeight As Integer)
        Me.f_geographicMapInterface = geographicMapInterface_
        Me.f_edgeMinimum = edgeMinimum
        Me.f_minPathWeight = minPathWeight
        Me.f_maxPathWeight = maxPathWeight
        End Sub
    

        Public Overloads Overrides Sub visit(ByVal graph_ As SimpleWeightedGraph, ByVal startPathFindingNodeList As BasicArrayList, ByVal endPathFindingNodeList As BasicArrayList)
        End Sub
    

        Public Overloads Overrides Sub fixPath(ByVal startPathFindingNodeList As BasicArrayList, ByVal endPathFindingNodeList As BasicArrayList, ByVal pathList As BasicArrayList)
        If True Then
        Dim index As Integer = startPathFindingNodeList.size() - 1
        Do While index >= 0
            Dim startPathFindingNode As PathFindingNode = CType(startPathFindingNodeList.[get](index), PathFindingNode)
            pathList.remove(startPathFindingNode.f_geographicMapCellPosition)
            pathList.addAt(0, startPathFindingNode.f_geographicMapCellPosition)
        jcontinue1:
            index -= 1
        Loop
        End If
        jbreak1:
        End Sub
    

        Public Overloads Overrides Function isValid(ByVal graphPath_ As GraphPath) As Boolean
        If ((graphPath_.getEdgeList().size() > Me.f_edgeMinimum) AndAlso (graphPath_.getWeight() < Me.f_maxPathWeight)) AndAlso (graphPath_.getWeight() > Me.f_minPathWeight) Then
            Return True
        Else
            Return False
        End If
        End Function
    

        Public Overloads Overrides Function getInvalidReason(ByVal graphPath_ As GraphPath) As String
        Dim stringBuffer As StringMaker = New StringMaker()
        If graphPath_.getEdgeList().size() < Me.f_edgeMinimum Then
            stringBuffer.append("Ignoring Small: " & JR.str(graphPath_.getEdgeList().size()))
        End If
        If graphPath_.getWeight() <= Me.f_minPathWeight Then
            stringBuffer.append(" Low Weighted Path: " & JR.str(graphPath_.getWeight()))
        End If
        If graphPath_.getWeight() >= Me.f_maxPathWeight Then
            stringBuffer.append(" To High Weighted Path: " & JR.str(graphPath_.getWeight()))
        End If
        Return JR.toString(stringBuffer)
        End Function
    End Class

End Namespace

