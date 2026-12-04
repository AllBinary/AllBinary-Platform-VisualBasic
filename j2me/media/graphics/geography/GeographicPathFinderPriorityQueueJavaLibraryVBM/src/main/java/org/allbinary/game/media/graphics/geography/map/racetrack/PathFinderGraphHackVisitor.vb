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

    Public Class PathFinderGraphHackVisitor
        Inherits BasePathFinderGraphVisitor
    

        Public Sub New(ByVal geographicMapInterface_ As BasicGeographicMap, ByVal edgeMinimum As Integer, ByVal minPathWeight As Integer, ByVal maxPathWeight As Integer)
            MyBase.New(geographicMapInterface_, edgeMinimum, minPathWeight, maxPathWeight)
        
        End Sub
    

        Public Overloads Overrides Sub visit(ByVal graph As Object, ByVal startPathFindingNodeList As BasicArrayList, ByVal endPathFindingNodeList As BasicArrayList)
        Me.fixStart(graph, startPathFindingNodeList)
        Me.fixEnd(graph, endPathFindingNodeList)
        Me.fixOverPassEdges(graph)
        End Sub
    

        Public Overloads Sub fixStart(ByVal graph As Object, ByVal startPathFindingNodeList As BasicArrayList)
        End Sub
    

        Public Overloads Sub fixEnd(ByVal graph As Object, ByVal endPathFindingNodeList As BasicArrayList)
        End Sub
    

        Public Overloads Sub fixOverPassEdges(ByVal graph As Object)
        End Sub
    

        Public Overloads Overrides Sub fixPath(ByVal startPathFindingNodeList As BasicArrayList, ByVal endPathFindingNodeList As BasicArrayList, ByVal pathList As BasicArrayList)
        End Sub
    

        Public Overloads Sub removeOverPassEdges(ByVal pathList As BasicArrayList)
        End Sub
    

        Public Overloads Overrides Function isValid(ByVal graphPath As Object) As Boolean
        Return False
        End Function
    End Class

End Namespace

