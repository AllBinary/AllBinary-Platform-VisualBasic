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

    Public Class PointsLayerCircularStaticPool
        Inherits AllBinaryLayerCircularPool
    

        Public Sub New(ByVal allbinaryLayerFactoryInterface_ As AllBinaryLayerFactoryInterface, ByVal total As Integer)
        MyBase.initAllBinaryLayerCircularPool(allbinaryLayerFactoryInterface_, total)
        End Sub
    

        Public Overridable Overloads Sub visit(ByVal sourceLayerInterface As AllBinaryLayer)
        Dim pointsLayer_ As PointsLayer = CType(Me.getNextInstance(), PointsLayer)
        Dim scoreableInterface_ As ScoreableInterface = CType(sourceLayerInterface, ScoreableInterface)
        pointsLayer_.visit(scoreableInterface_)
        End Sub
    End Class

End Namespace

