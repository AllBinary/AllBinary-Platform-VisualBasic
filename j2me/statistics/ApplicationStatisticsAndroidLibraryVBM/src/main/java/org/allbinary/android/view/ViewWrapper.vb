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

    Public Class ViewWrapper
        Inherits BaseViewWrapper
        Public f_view As View
    

        Public Sub New(ByVal view As View)
        Me.f_view = view
        End Sub
    

        Public Overloads Overrides Sub invalidate()
        Me.f_view.invalidate()
        End Sub
    

        Public Overloads Overrides Sub postInvalidate()
        Me.f_view.postInvalidate()
        End Sub
    End Class

End Namespace

