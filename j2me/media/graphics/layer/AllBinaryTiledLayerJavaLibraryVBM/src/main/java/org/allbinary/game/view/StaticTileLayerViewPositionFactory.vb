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

    Public Class StaticTileLayerViewPositionFactory
        Implements ViewPositionFactoryInterface

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Function getInstance() As ViewPositionBase
        Return New StaticTileLayerIntoPositionViewPosition()
        End Function

        Private Function jimpl_ViewPositionFactoryInterface_getInstance_1() As ViewPositionBase Implements ViewPositionFactoryInterface.getInstance
            Return Me.getInstance()
        End Function
    End Class

End Namespace

