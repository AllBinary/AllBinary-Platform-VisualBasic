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

    Public Class PathFindingInfoFactory
        Inherits BasePathFindingInfoFactory
        Public Shared f_instance As PathFindingInfoFactory

        Shared Sub New()
            PathFindingInfoFactory.f_instance = New PathFindingInfoFactory()
        End Sub
    

        Public Shared Overloads Function getInstance() As PathFindingInfoFactory
        Return PathFindingInfoFactory.f_instance
        End Function
    

        Public Sub New()
        End Sub
    

        Public Overloads Overrides Function getInstancePathFindingInfo(ByVal geographicMapInterface_ As BasicGeographicMap, ByVal graphArray As Integer()()) As PathFindingInfo
        Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
        PreLogUtil.put(commonStrings_.f_START, Me, commonStrings_.f_GET_INSTANCE)
        Dim pathFindingInfo_ As PathFindingInfo = New PathFindingInfo(New PathFindingNodeCostInfoFactoryBase(), New BasicArrayListS(1), New BasicArrayListS(1))
        RaceTrackRoadsGeographicMapCellHistoryFactory.getInstance().init()
        Me.init(geographicMapInterface_, pathFindingInfo_, graphArray)
        Return pathFindingInfo_
        End Function
    End Class

End Namespace

