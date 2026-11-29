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

    Public Class PathFindingInfo
        Implements PathFindingInfoInterface
        Public f_pathFinder As GeographicPathFinderBase
        Public f_startPathFindingNodeList As BasicArrayList
        Public f_endPathFindingNodeList As BasicArrayList
        Public f_pathFindingNodeCostInfoFactoryInterface As PathFindingNodeCostInfoFactoryBase
        Public Shared f_NULL_PATH_FINDING_INFO As PathFindingInfo

        Shared Sub New()
            PathFindingInfo.f_NULL_PATH_FINDING_INFO = New PathFindingInfo(PathFindingNodeCostInfoFactoryBase.f_NULL_PATH_FINDING_NODE_COST_INFO_FACTORY_BASE, BasicArrayListUtil.getInstance().getImmutableInstance(), BasicArrayListUtil.getInstance().getImmutableInstance())
        End Sub

        Private Sub jfields_PathFindingInfo()
            Me.f_pathFinder = GeographicPathFinderBase.f_NULL_GEOGRAPHIC_PATH_FINDER_BASE
        End Sub
    

        Public Sub New(ByVal pathFindingNodeCostInfoFactoryInterface As PathFindingNodeCostInfoFactoryBase, ByVal startPathFindingNodeList As BasicArrayList, ByVal endPathFindingNodeList As BasicArrayList)
            Me.jfields_PathFindingInfo()
        Me.f_pathFindingNodeCostInfoFactoryInterface = pathFindingNodeCostInfoFactoryInterface
        Me.f_startPathFindingNodeList = startPathFindingNodeList
        Me.f_endPathFindingNodeList = endPathFindingNodeList
        End Sub
    

        Public Overridable Overloads Function getStartPathFindingNodeList() As BasicArrayList
        Return Me.f_startPathFindingNodeList
        End Function
    

        Public Overridable Overloads Function getEndPathFindingNodeList() As BasicArrayList
        Return Me.f_endPathFindingNodeList
        End Function
    

        Public Overridable Overloads Function getPathFinder() As GeographicPathFinderBase
        Return Me.f_pathFinder
        End Function
    

        Public Overridable Overloads Sub addStartPathFindingNode(ByVal startPathFindingNode As PathFindingNode)
        Me.f_startPathFindingNodeList.add(startPathFindingNode)
        End Sub
    

        Public Overridable Overloads Sub addEndPathFindingNode(ByVal endPathFindingNode As PathFindingNode)
        Me.f_endPathFindingNodeList.add(endPathFindingNode)
        End Sub
    

        Public Overridable Overloads Sub setPathFinder(ByVal pathFinder As GeographicPathFinderBase)
        Me.f_pathFinder = pathFinder
        End Sub
    

        Public Overridable Overloads Function getPathFindingNodeCostInfoFactoryInterface() As PathFindingNodeCostInfoFactoryBase
        Return Me.f_pathFindingNodeCostInfoFactoryInterface
        End Function

        Private Function jimpl_PathFindingInfoInterface_getStartPathFindingNodeList_1() As BasicArrayList Implements PathFindingInfoInterface.getStartPathFindingNodeList
            Return Me.getStartPathFindingNodeList()
        End Function

        Private Function jimpl_PathFindingInfoInterface_getEndPathFindingNodeList_2() As BasicArrayList Implements PathFindingInfoInterface.getEndPathFindingNodeList
            Return Me.getEndPathFindingNodeList()
        End Function

        Private Function jimpl_PathFindingInfoInterface_getPathFinder_3() As GeographicPathFinderBase Implements PathFindingInfoInterface.getPathFinder
            Return Me.getPathFinder()
        End Function
    End Class

End Namespace

