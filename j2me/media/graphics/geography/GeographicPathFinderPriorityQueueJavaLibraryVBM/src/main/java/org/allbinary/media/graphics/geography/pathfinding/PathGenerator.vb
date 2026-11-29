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

    Public Class PathGenerator
        Implements PathGeneratorInterface
        Public Shared f_SINGLETON As PathGenerator

        Shared Sub New()
            PathGenerator.f_SINGLETON = New PathGenerator()
        End Sub
    

        Public Shared Overloads Function getInstance() As PathGenerator
        Return PathGenerator.f_SINGLETON
        End Function
    

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Sub init(ByVal geographicMapInterface As Object, ByVal totalPaths As Integer)
        End Sub
    

        Public Overridable Overloads Function getInstanceNoCache(ByVal geographicMapInterface As BasicGeographicMap, ByVal pathFindingInfo As PathFindingInfo, ByVal totalPaths As Integer) As BasicArrayList
        Dim geographicMapCellPositionBasicArrayList As BasicArrayList = Me.create(geographicMapInterface, pathFindingInfo, totalPaths)
        Return geographicMapCellPositionBasicArrayList
        End Function
    

        Public Overridable Overloads Function createList(ByVal geographicMapInterface As BasicGeographicMap, ByVal geographicMapCellHistory As GeographicMapCellHistory, ByVal pathFindingInfo As PathFindingInfo, ByVal totalPaths As Integer) As BasicArrayList
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overloads Function create(ByVal geographicMapInterface As BasicGeographicMap, ByVal pathFindingInfo As PathFindingInfo, ByVal totalPaths As Integer) As BasicArrayList
        Dim startPathFindingNodeList As BasicArrayList = pathFindingInfo.getStartPathFindingNodeList()
        Dim endPathFindingNodeList As BasicArrayList = pathFindingInfo.getEndPathFindingNodeList()
        Dim geographicPathFinderInterface As GeographicPathFinderBase = pathFindingInfo.getPathFinder()
        Dim geographicMapCellPositionBasicArrayList As BasicArrayList = geographicPathFinderInterface.searchTotalPath(startPathFindingNodeList, endPathFindingNodeList, totalPaths)
        Return geographicMapCellPositionBasicArrayList
        End Function
    

        Public Overridable Overloads Function createN(ByVal geographicMapInterface As BasicGeographicMap, ByVal pathFindingInfo As PathFindingInfo, ByVal totalPaths As Integer, ByVal multipassState As MultipassState) As BasicArrayList
        Dim startPathFindingNodeList As BasicArrayList = pathFindingInfo.getStartPathFindingNodeList()
        Dim endPathFindingNodeList As BasicArrayList = pathFindingInfo.getEndPathFindingNodeList()
        Dim geographicPathFinderInterface As GeographicPathFinderBase = pathFindingInfo.getPathFinder()
        Dim geographicMapCellPositionBasicArrayList As BasicArrayList = geographicPathFinderInterface.searchTotalPathN(startPathFindingNodeList, endPathFindingNodeList, totalPaths, multipassState)
        Return geographicMapCellPositionBasicArrayList
        End Function
    

        Public Overloads Function isValid(ByVal pathList As BasicArrayList, ByVal geographicMapCellHistory As GeographicMapCellHistory) As Boolean
        Throw JR.toThrow(New JRuntimeException())
        End Function

        Private Function jimpl_PathGeneratorInterface_createList_1(ByVal jp0 As BasicGeographicMap, ByVal jp1 As GeographicMapCellHistory, ByVal jp2 As PathFindingInfo, ByVal jp3 As Integer) As BasicArrayList Implements PathGeneratorInterface.createList
            Return Me.createList(jp0, jp1, jp2, jp3)
        End Function
    End Class

End Namespace

