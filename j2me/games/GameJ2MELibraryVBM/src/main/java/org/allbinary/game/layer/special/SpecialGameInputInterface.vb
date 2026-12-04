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

    Public Interface SpecialGameInputInterface
        Inherits PaintableInterface
        Overloads Sub up()
        Overloads Sub down()
        Overloads Sub right()
        Overloads Sub left()
        Overloads Sub strafeLeft()
        Overloads Sub strafeRight()
        Overloads Sub fire(ByVal layerManager_ As AllBinaryLayerManager, ByVal gameKeyEvent_ As GameKeyEvent)
        Overloads Sub special1(ByVal layerManager_ As AllBinaryLayerManager, ByVal gameKeyEvent_ As GameKeyEvent)
        Overloads Sub special2(ByVal layerManager_ As AllBinaryLayerManager, ByVal gameKeyEvent_ As GameKeyEvent)
        Overloads Sub special3(ByVal layerManager_ As AllBinaryLayerManager, ByVal gameKeyEvent_ As GameKeyEvent)
        Overloads Sub special4(ByVal layerManager_ As AllBinaryLayerManager, ByVal gameKeyEvent_ As GameKeyEvent)
        Overloads Sub special5(ByVal layerManager_ As AllBinaryLayerManager, ByVal gameKeyEvent_ As GameKeyEvent)
    End Interface

End Namespace

