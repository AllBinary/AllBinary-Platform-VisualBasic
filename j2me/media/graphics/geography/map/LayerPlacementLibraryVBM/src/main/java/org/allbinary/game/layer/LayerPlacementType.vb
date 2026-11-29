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

    Public Class LayerPlacementType
        Public f_type As Integer
    

        Public Sub New(ByVal type As Integer)
        Me.f_type = type
        End Sub
    

        Public Overridable Overloads Function [getType]() As Integer
        Return Me.f_type
        End Function
    

        Public Overridable Overloads Sub setType(ByVal type As Integer)
        Me.f_type = type
        End Sub
    End Class

End Namespace

