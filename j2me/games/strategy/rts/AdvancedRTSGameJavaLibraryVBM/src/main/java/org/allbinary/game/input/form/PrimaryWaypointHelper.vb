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

    Public Class PrimaryWaypointHelper
        Public f_waypointLayer As PathFindingLayerInterface
        Public Shared f_instance As PrimaryWaypointHelper

        Shared Sub New()
            PrimaryWaypointHelper.f_instance = New PrimaryWaypointHelper()
        End Sub

        Private Sub jfields_PrimaryWaypointHelper()
            Me.f_waypointLayer = NullPathFindingLayer.f_NULL_PATH_FINDING_LAYER
        End Sub
    

        Public Shared Overloads Function getInstance() As PrimaryWaypointHelper
        Return PrimaryWaypointHelper.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_PrimaryWaypointHelper()
        End Sub
    

        Public Overridable Overloads Function getWaypointLayer() As PathFindingLayerInterface
        Return Me.f_waypointLayer
        End Function
    

        Public Overridable Overloads Sub setWaypointLayer(ByVal waypointLayer_ As WaypointLayer)
        Me.f_waypointLayer = waypointLayer_
        End Sub
    End Class

End Namespace

