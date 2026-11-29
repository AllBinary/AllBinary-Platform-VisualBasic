' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2025 AllBinary 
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

    Public Class NullDemoPaintable
        Implements DemoPaintableInterface
        Public Shared f_NULL_DEMO_PAINTABLE As NullDemoPaintable

        Shared Sub New()
            NullDemoPaintable.f_NULL_DEMO_PAINTABLE = New NullDemoPaintable()
        End Sub

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Sub showGamePaintable()
        End Sub

        Private Sub jimpl_DemoPaintableInterface_showGamePaintable_1() Implements DemoPaintableInterface.showGamePaintable
            Me.showGamePaintable()
        End Sub
    End Class

End Namespace

