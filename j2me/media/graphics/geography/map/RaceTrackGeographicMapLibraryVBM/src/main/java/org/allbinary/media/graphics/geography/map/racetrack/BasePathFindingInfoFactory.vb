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

    Public Class BasePathFindingInfoFactory
        Public f_logUtil As LogUtil

        Public Sub New()
            Me.jfields_BasePathFindingInfoFactory()
        End Sub

        Private Sub jfields_BasePathFindingInfoFactory()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Overridable Overloads Sub init(ByVal geographicMapInterface_ As BasicGeographicMap, ByVal pathFindingInfo_ As PathFindingInfo, ByVal mapArray As Integer()())
        ' Java local class RaceTrackGeographicMapCellPositionFactoryInitVisitor is not converted
        geographicMapInterface_.getGeographicMapCellPositionFactory().visit(New RaceTrackGeographicMapCellPositionFactoryInitVisitor(Me, geographicMapInterface_, pathFindingInfo_, mapArray))
        End Sub
    

        Public Overloads Sub addStartPathFindingNode(ByVal pathFindingInfo_ As PathFindingInfo, ByVal startGeographicMapCellPosition As GeographicMapCellPosition)
        pathFindingInfo_.addStartPathFindingNode(New PathFindingNode(NullUtil.getInstance().f_NULL_OBJECT, startGeographicMapCellPosition))
        End Sub
    

        Public Overloads Sub addEndPathFindingNode(ByVal pathFindingInfo_ As PathFindingInfo, ByVal endGeographicMapCellPosition As GeographicMapCellPosition)
        pathFindingInfo_.addEndPathFindingNode(New PathFindingNode(NullUtil.getInstance().f_NULL_OBJECT, endGeographicMapCellPosition))
        End Sub
    

        Public Overridable Overloads Function getInstancePathFindingInfo(ByVal geographicMapInterface_ As BasicGeographicMap, ByVal graphArray As Integer()()) As PathFindingInfo
        Throw JR.toThrow(New JRuntimeException())
        End Function
    End Class

End Namespace

