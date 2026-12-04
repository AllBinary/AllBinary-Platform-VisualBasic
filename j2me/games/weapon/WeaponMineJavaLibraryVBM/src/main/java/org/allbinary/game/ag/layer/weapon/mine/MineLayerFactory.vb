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

    Public Class MineLayerFactory
        Implements AllBinaryLayerFactoryInterface
        Public f_viewPositionFactoryInterface As ViewPositionFactoryInterface
    

        Public Sub New(ByVal viewPositionFactoryInterface_ As ViewPositionFactoryInterface)
        Me.f_viewPositionFactoryInterface = viewPositionFactoryInterface_
        End Sub
    

        Public Overridable Overloads Function getInstance() As AllBinaryLayer
        Return New MineLayer(Me.f_viewPositionFactoryInterface.getInstance())
        End Function

        Private Function jimpl_AllBinaryLayerFactoryInterface_getInstance_1() As AllBinaryLayer Implements AllBinaryLayerFactoryInterface.getInstance
            Return Me.getInstance()
        End Function
    End Class

End Namespace

