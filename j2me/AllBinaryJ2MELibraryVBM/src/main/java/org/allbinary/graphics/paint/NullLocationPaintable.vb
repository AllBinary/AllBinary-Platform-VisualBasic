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

    Public Class NullLocationPaintable
        Inherits LocationPaintable
        Public Shared f_instanceC As NullLocationPaintable

        Shared Sub New()
            NullLocationPaintable.f_instanceC = New NullLocationPaintable()
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As NullLocationPaintable
        Return NullLocationPaintable.f_instanceC
        End Function
    End Class

End Namespace

