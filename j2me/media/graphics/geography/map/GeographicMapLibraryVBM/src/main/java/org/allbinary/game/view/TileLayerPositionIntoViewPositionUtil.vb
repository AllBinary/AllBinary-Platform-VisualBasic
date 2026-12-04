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

    Public Class TileLayerPositionIntoViewPositionUtil

        Public Sub New()
        End Sub
    

        Public Shared Overloads Sub init(ByVal gameCanvasInterface As AllBinaryGameCanvas, ByVal viewPosition_ As TileLayerPositionIntoViewPosition)
        Dim geographicMapCompositeInterface_ As GeographicMapCompositeInterface = CType(gameCanvasInterface.getLayerManager(), GeographicMapCompositeInterface)
        Dim geographicMapInterface_ As BasicGeographicMap = geographicMapCompositeInterface_.getGeographicMapInterface()(0)
        Dim tiledLayer As AllBinaryTiledLayer = geographicMapInterface_.getAllBinaryTiledLayer()
        viewPosition_.setTiledLayer(tiledLayer)
        End Sub
    End Class

End Namespace

