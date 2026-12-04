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

    Public Class BasicLayerProcessor
        Public f_logUtil As LogUtil
        Public f_list As BasicArrayList
        Public Shared f_NULL_LAYER_PROCESSOR As BasicLayerProcessor

        Shared Sub New()
            BasicLayerProcessor.f_NULL_LAYER_PROCESSOR = New BasicLayerProcessor()
        End Sub

        Private Sub jfields_BasicLayerProcessor()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_list = New BasicArrayListD()
        End Sub
    

        Public Sub New()
            Me.jfields_BasicLayerProcessor()
        End Sub
    

        Public Overridable Overloads Sub add(ByVal layerInterface_ As AllBinaryLayer)
        If Not (Me.f_list.contains(layerInterface_)) Then
            Me.f_list.add(layerInterface_)
        End If
        End Sub
    

        Public Overridable Overloads Sub process(ByVal allBinaryLayerManager_ As AllBinaryLayerManager)
        Throw JR.toThrow(New JException(CommonStrings.getInstance().f_NOT_IMPLEMENTED))
        End Sub
    

        Public Overridable Overloads Function getList() As BasicArrayList
        Return Me.f_list
        End Function
    End Class

End Namespace

