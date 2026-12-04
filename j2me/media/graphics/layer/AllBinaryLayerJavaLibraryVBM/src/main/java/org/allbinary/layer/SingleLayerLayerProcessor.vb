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

    Public Class SingleLayerLayerProcessor
        Inherits LayerProcessor
    

        Public Sub New()
            MyBase.New(New SingleLayerLayerManager())
        
        End Sub
    

        Public Overloads Overrides Sub process(ByVal allBinaryLayerManager_ As AllBinaryLayerManager)
        Dim layerManager_ As LayerManager = Me.getLayerManager()
        Me.processAt(allBinaryLayerManager_, CType(layerManager_.getLayerAt(0), AllBinaryLayer), 0)
        End Sub
    End Class

End Namespace

