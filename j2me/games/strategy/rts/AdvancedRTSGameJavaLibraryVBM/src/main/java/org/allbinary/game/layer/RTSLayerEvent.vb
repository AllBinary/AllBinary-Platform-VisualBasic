' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2002 AllBinary 
'  
' By agreeing to this license you and any business entity you represent are 
' legally bound to the AllBinary Open License Version 1 legal agreement. 
'  
' You may obtain the AllBinary Open License Version 1 legal agreement from 
' AllBinary or the root directory of AllBinary's AllBinary Platform repository. 
'  
' Created By: Travis Berthelot  
Namespace AllBinary

    Public Class RTSLayerEvent
        Inherits AllBinaryEventObject
        Public f_rtsLayer As PathFindingLayerInterface

        Private Sub jfields_RTSLayerEvent()
            Me.f_rtsLayer = NullPathFindingLayer.f_NULL_PATH_FINDING_LAYER
        End Sub
    

        Public Sub New(ByVal rtsLayer As PathFindingLayerInterface)
            MyBase.New(rtsLayer)
            Me.jfields_RTSLayerEvent()
        
        End Sub
    

        Public Overrides Function ToString() As String
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(("RTSLayerEvent: " & ChrW(10) & ""))
        stringBuffer.append("RTSLayer: ")
        stringBuffer.append(JR.toString(Me.getRtsLayer()))
        Return JR.toString(stringBuffer)
        End Function
    

        Public Overridable Overloads Function getRtsLayer() As PathFindingLayerInterface
        Return Me.f_rtsLayer
        End Function
    

        Public Overridable Overloads Sub setRtsLayer(ByVal rtsLayer As PathFindingLayerInterface)
        Me.f_rtsLayer = rtsLayer
        End Sub
    End Class

End Namespace

