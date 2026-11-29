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

    Public Class Portion
        Public f_current As Object
        Public f_total As Object
    

        Public Sub New(ByVal hashMap As HashMap)
        Me.f_current = CObj(hashMap.[get]("current"))
        Me.f_total = CObj(hashMap.[get]("total"))
        End Sub
    

        Public Overridable Overloads Function getCurrent() As Object
        Return Me.f_current
        End Function
    

        Public Overridable Overloads Function getTotal() As Object
        Return Me.f_total
        End Function
    End Class

End Namespace

