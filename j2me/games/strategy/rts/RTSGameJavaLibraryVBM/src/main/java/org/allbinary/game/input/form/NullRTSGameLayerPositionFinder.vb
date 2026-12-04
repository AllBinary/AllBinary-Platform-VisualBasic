' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2003 AllBinary 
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

    Public Class NullRTSGameLayerPositionFinder
        Implements LayerPositionFinderInterface
        Public Shared f_instance As NullRTSGameLayerPositionFinder

        Shared Sub New()
            NullRTSGameLayerPositionFinder.f_instance = New NullRTSGameLayerPositionFinder()
        End Sub
    

        Public Shared Overloads Function getInstance() As NullRTSGameLayerPositionFinder
        Return NullRTSGameLayerPositionFinder.f_instance
        End Function
    

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Function getLayerInterface(ByVal geographicMapCellPosition_ As GeographicMapCellPosition) As AllBinaryLayer
        Dim layerInterface_ As AllBinaryLayer = DropCellPositionHistory.getInstance().getLayerInterface(geographicMapCellPosition_)
        Return layerInterface_
        End Function

        Private Function jimpl_LayerPositionFinderInterface_getLayerInterface_1(ByVal jp0 As GeographicMapCellPosition) As AllBinaryLayer Implements LayerPositionFinderInterface.getLayerInterface
            Return Me.getLayerInterface(jp0)
        End Function
    End Class

End Namespace

